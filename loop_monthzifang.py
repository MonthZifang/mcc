#!/usr/bin/env python3
"""Guarded MCC loop: buy eight 16-bone shop units, craft, sell, repeat finite cycles."""
import argparse, fcntl, json, re, signal, subprocess, sys, time
from pathlib import Path

MCP = "/server/mcc/mcp.py"
LOG = Path("/server/mcc/loop_monthzifang.log")
LOCK = "/server/mcc/loop_monthzifang.lock"
CYCLE_BONES = 7 * 64             # one bulk buy of 7 stacks = 448 bones
PURCHASE_BATCH = 7 * 64          # bulk page slot 6 buys 7 stacks at once
BONE_PRICE_PER_16 = 30.0
MEAL_PRICE_PER_16 = 20.0
STOP_REQUESTED = False
STAGGER_SECONDS = 21


class StalledError(Exception):
    """A single order/menu step exceeded the 60 second budget."""

def request_stop(signum, frame):
    global STOP_REQUESTED
    STOP_REQUESTED = True
    log(f"stop requested (signal {signum}); will finish the current cycle")


def log(msg):
    line = time.strftime("%Y-%m-%d %H:%M:%S") + " " + msg
    print(line, flush=True)
    with LOG.open("a", encoding="utf-8") as f:
        f.write(line + "\n")


def call(tool, params):
    p = subprocess.run(["python3", MCP, tool, json.dumps(params, ensure_ascii=False)],
                       text=True, capture_output=True, timeout=40)
    if p.returncode != 0:
        raise RuntimeError(f"{tool} rc={p.returncode}: {p.stderr[-500:]} {p.stdout[-500:]}")
    try:
        obj = json.loads(p.stdout)
    except Exception as e:
        raise RuntimeError(f"{tool} returned non-JSON: {p.stdout[-500:]}") from e
    if not obj.get("success"):
        raise RuntimeError(f"{tool} failed: {obj}")
    data = obj.get("data", {})
    if isinstance(data, dict) and data.get("success") is False:
        raise RuntimeError(f"{tool} action rejected: {data}")
    return data


def command(text):
    result = call("mcc_run_internal_command", {"command": text})
    if result.get("status") != "Done":
        raise RuntimeError(f"internal command not executed: {text}: {result}")
    return result


def windows():
    return call("mcc_inventories_list", {}).get("inventories", [])


def active_window():
    return next((w for w in windows() if w.get("active") and w.get("id", 0) > 0), None)


def wait_window(fragment, timeout=15):
    until = time.time() + timeout
    last = None
    while time.time() < until:
        last = active_window()
        if last and fragment in last.get("title", ""):
            touch(f"window {fragment}")
            return last
        if stalled():
            raise StalledError(f"window {fragment!r} not reached within {STALL_SECONDS:.0f}s; last={last}")
        time.sleep(0.4)
    raise RuntimeError(f"expected window {fragment!r}, got {last}")


STALL_SECONDS = 60.0
_stall_since = time.time()
_stall_label = "init"


def touch(label):
    """Mark progress; the watchdog resets whenever a step advances."""
    global _stall_since, _stall_label
    _stall_since = time.time()
    _stall_label = label


def stalled(limit=STALL_SECONDS):
    return (time.time() - _stall_since) > limit


def reset_gui(reason):
    """Abandon the current order/page: close every window and drop shop icons."""
    log(f"order reset after {STALL_SECONDS:.0f}s stall: {reason}")
    close_all_windows()
    clear_shop_cursor_icon()
    touch("gui reset")


def close_all_windows():
    """Best-effort close of every tracked server window.

    A window can disappear between listing it and closing it (the server may
    close it on its own), which surfaces as invalid_state. That is harmless and
    must never abort a cycle.
    """
    for _ in range(30):
        try:
            stale = [w for w in windows() if w.get("id", 0) > 0]
        except Exception:
            return
        if not stale:
            return
        for w in stale:
            wid = w.get("id")
            try:
                r = call("mcc_container_close", {"inventoryId": wid, "timeoutMs": 4000})
            except RuntimeError as exc:
                msg = str(exc)
                if "invalid_state" in msg or "invalid_args" in msg:
                    continue  # already gone; nothing to close
                raise
            if r.get("closed", False):
                time.sleep(0.08)
            # A not-closed result is tolerated: the retry loop will re-list.
    try:
        remain = [w for w in windows() if w.get("id", 0) > 0]
    except Exception:
        return
    if remain:
        log(f"warning: {len(remain)} window(s) still listed after cleanup: {remain[:3]}")


def inventory(window_id=0):
    return call("mcc_inventory_snapshot", {"inventoryId": window_id})


def total(data, item):
    return sum(s.get("count", 0) for s in data.get("slots", []) if s.get("type") == item)


def slot(data, number):
    return next((s for s in data.get("slots", []) if s.get("slot") == number), None)


def lore(item):
    return item.get("nbt", {}).get("minecraft:lore", {}).get("Lines", [])


def clear_shop_cursor_icon():
    data = inventory()
    cursor = data.get("cursor")
    if not cursor:
        return
    cursor_type = cursor.get("type", "")
    custom_name = cursor.get("nbt", {}).get("minecraft:custom_name", {}).get("CustomName", "")
    lines = lore(cursor)
    is_shop_icon = (
        ("购买价格" in " ".join(lines) and "出售价格" in " ".join(lines))
        or (cursor.get("count") == 1 and "§l" in custom_name and any(k in custom_name for k in ("染料", "生物掉落物", "确认", "取消", "你的余额")))
        or cursor_type.endswith(("StainedGlass", "StainedGlassPane"))
    )
    if not is_shop_icon:
        log(f"cursor holds a real item ({cursor_type} x{cursor.get('count')}); stowing it instead of discarding")
        rescue_cursor()
        return
    occupied = {s["slot"] for s in data.get("slots", [])}
    empty = next((i for i in range(36, 45) if i not in occupied), None)
    if empty is None:
        empty = next((i for i in range(9, 36) if i not in occupied and i not in {0,1,2,3,4}), None)
    if empty is None:
        raise RuntimeError("no empty inventory slot available to stow shop icon")
    call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": empty, "actionType": "LeftClick"})
    time.sleep(0.12)
    after = inventory()
    if after.get("cursor"):
        raise RuntimeError(f"failed to stow shop icon: {after['cursor']}")
    item = slot(after, empty)
    if not item or item.get("type") != cursor_type:
        raise RuntimeError(f"stowed shop icon not found in slot {empty}: {item}")
    command(f"inventory player drop {empty} all")
    time.sleep(0.15)
    final = inventory()
    if slot(final, empty):
        raise RuntimeError(f"failed to discard shop icon in slot {empty}")
    log(f"discarded non-craftable shop display icon {cursor_type} from slot {empty}")


def open_shop_category(category_slot, title_fragment, attempts=3):
    last = None
    for attempt in range(1, attempts + 1):
        close_all_windows()
        clear_shop_cursor_icon()
        command("send /shopgui")
        main = wait_window("商店菜单")
        item = slot(inventory(main["id"]), category_slot)
        if not item:
            last = f"shop category slot {category_slot} missing in window {main['id']}"
            log(f"navigation attempt {attempt}/{attempts}: {last}")
            continue
        command(f"inventory {main['id']} click {category_slot} left")
        try:
            return wait_window(title_fragment, timeout=6)
        except RuntimeError as exc:
            last = str(exc)
            log(f"navigation attempt {attempt}/{attempts} to {title_fragment!r} failed; resetting GUI")
            close_all_windows()
            clear_shop_cursor_icon()
            time.sleep(0.2)
    raise RuntimeError(f"unable to open shop category {title_fragment!r} after {attempts} attempts: {last}")


def wait_count(item, expected, timeout=10):
    until = time.time() + timeout
    observed = None
    while time.time() < until:
        observed = total(inventory(), item)
        if observed == expected:
            touch(f"{item}={expected}")
            return observed
        if stalled():
            raise StalledError(f"{item} count did not reach {expected} within {STALL_SECONDS:.0f}s; observed={observed}")
        time.sleep(0.12)
    raise RuntimeError(f"{item} count mismatch: expected {expected}, observed {observed}")


def read_balance(main_id):
    d = inventory(main_id)
    s = slot(d, 34)
    if not s:
        raise RuntimeError("shop balance slot 34 missing")
    lines = lore(s)
    if not lines:
        raise RuntimeError(f"balance lore missing: {s}")
    plain = re.sub(r"§.", "", lines[0])
    match = re.search(r"\$([0-9,]+(?:\.[0-9]+)?)", plain)
    if not match:
        raise RuntimeError(f"cannot parse balance from {lines[0]!r}")
    return float(match.group(1).replace(",", ""))


def buy_cycle_bones():
    """Buy the whole cycle in one shot via the shop's bulk (7-group) page."""
    close_all_windows()
    clear_shop_cursor_icon()
    command("send /shopgui")
    main = wait_window("商店菜单")
    balance = read_balance(main["id"])
    cost = CYCLE_BONES / 16 * BONE_PRICE_PER_16
    if balance < cost:
        raise RuntimeError(f"balance ${balance:.2f} below required ${cost:.2f}")
    before = total(inventory(), "Bone")
    if before != 0:
        raise RuntimeError(f"refusing duplicate purchase; already have {before} bones")

    purchase = None
    for attempt in range(1, 4):
        drops = open_shop_category(22, "生物掉落物")
        command(f"inventory {drops['id']} click 11 left")
        try:
            purchase = wait_window("购买", timeout=10)
            break
        except RuntimeError as exc:
            log(f"purchase page attempt {attempt}/3 failed: {exc}")
            reset_gui("purchase page not opened")
            time.sleep(1.5)
    if purchase is None:
        raise RuntimeError("could not open the bone purchase page after 3 attempts")
    touch("purchase page")

    # Open the bulk page, then pick "buy 7 groups" (slot 6).
    bulk = None
    for attempt in range(1, 4):
        cur = inventory(purchase["id"])
        if not slot(cur, 49):
            raise RuntimeError("bulk purchase button (slot 49) missing on purchase page")
        command(f"inventory {purchase['id']} click 49 left")
        try:
            bulk = wait_window("成组", timeout=10)
            break
        except RuntimeError as exc:
            log(f"bulk page attempt {attempt}/3 failed: {exc}")
            # Reopen the purchase page from scratch and try again.
            purchase = None
            for retry in range(1, 4):
                drops = open_shop_category(22, "生物掉落物")
                command(f"inventory {drops['id']} click 11 left")
                try:
                    purchase = wait_window("购买", timeout=10)
                    break
                except RuntimeError as exc2:
                    log(f"reopen purchase attempt {retry}/3 failed: {exc2}")
                    reset_gui("reopen purchase")
                    time.sleep(1.5)
            if purchase is None:
                raise RuntimeError("could not reopen bone purchase page")
            time.sleep(0.8)
    if bulk is None:
        raise RuntimeError("could not open bulk purchase page after 3 attempts")
    touch("bulk page")
    cur = inventory(bulk["id"])
    option = slot(cur, 6)
    if not option or option.get("type") != "Bone" or option.get("count") != 7:
        raise RuntimeError(f"bulk option slot 6 is not 7 groups: {option}")
    name = option.get("nbt", {}).get("minecraft:custom_name", {}).get("CustomName", "")
    lines = lore(option)
    if "7 组" not in name:
        raise RuntimeError(f"bulk option name unexpected: {name!r}")
    if not any("840" in x for x in lines):
        raise RuntimeError(f"bulk option price unexpected: {lines}")

    expected = before + CYCLE_BONES
    touch("confirm bulk purchase")
    command(f"inventory {bulk['id']} click 6 left")
    wait_count("Bone", expected, timeout=20)
    # The server may still be stacking the delivered items while the GUI closes.
    # Require the count to stay correct across several consecutive reads.
    stable = 0
    deadline = time.time() + 20
    observed = 0
    while time.time() < deadline:
        observed = total(inventory(), "Bone")
        if observed == expected:
            stable += 1
            if stable >= 3:
                break
        else:
            stable = 0
        time.sleep(0.4)
    close_all_windows()
    clear_shop_cursor_icon()
    current = inventory()
    if current.get("cursor"):
        raise RuntimeError(f"cursor not clear after bulk purchase: {current['cursor']}")
    observed = total(current, "Bone")
    if observed != expected:
        raise RuntimeError(f"bone count after bulk purchase: expected {expected}, got {observed}")
    log(f"bought {CYCLE_BONES} bones in one bulk order; balance before cycle ${balance:.2f}")
    return CYCLE_BONES, balance


def clear_grid():
    """Return any items stuck in the 2x2 crafting grid back to the inventory."""
    for slot_id in (1, 2, 3, 4):
        for _ in range(3):
            d = inventory()
            it = slot(d, slot_id)
            if not it:
                break
            call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": slot_id, "actionType": "LeftClick"})
            time.sleep(0.2)
            cur = inventory()
            if (cur.get("cursor") or {}).get("type"):
                occ = {x["slot"] for x in cur["slots"]}
                target = next((i for i in range(9, 36) if i not in occ), None)
                if target is None:
                    break
                call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": target, "actionType": "LeftClick"})
                time.sleep(0.2)


def craft_cycle_bones():
    last_error = None
    for attempt in range(1, 4):
        try:
            return craft_cycle_bones_once()
        except (RuntimeError, StalledError) as exc:
            last_error = exc
            log(f"craft pass attempt {attempt}/3 failed: {exc}")
            if attempt == 3:
                break
            try:
                clear_grid()
            except Exception as exc2:
                log(f"grid clear failed: {exc2}")
            time.sleep(1.5)
    raise RuntimeError(f"crafting failed after 3 attempts: {last_error}")


def craft_cycle_bones_once():
    close_all_windows()
    data = inventory()
    if data.get("cursor"):
        raise RuntimeError(f"cursor not empty before crafting: {data['cursor']}")
    grid = [s for s in data.get("slots", []) if s.get("slot") in {0,1,2,3,4}]
    if grid:
        raise RuntimeError(f"player crafting grid must be empty: {grid}")
    initial_bones = total(data, "Bone")
    initial_meal = total(data, "BoneMeal")
    if initial_bones == 0:
        raise RuntimeError("no bones available to craft")
    if initial_bones < CYCLE_BONES:
        log(f"warning: crafting {initial_bones} bones instead of {CYCLE_BONES}")
    crafted_bones = 0
    while crafted_bones < initial_bones:
        data = inventory()
        sources = [s for s in data.get("slots", []) if s.get("type") == "Bone" and s.get("slot", -1) >= 9]
        if not sources:
            break
        source = max(sources, key=lambda s: s["count"])
        n = min(source["count"], initial_bones - crafted_bones)
        call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": source["slot"], "actionType": "LeftClick"})
        pick_deadline = time.time() + 8
        cursor = {}
        while time.time() < pick_deadline:
            cur = inventory()
            cursor = cur.get("cursor") or {}
            if cursor.get("type") == "Bone" and cursor.get("count") == n:
                break
            time.sleep(0.15)
        if cursor.get("type") != "Bone" or cursor.get("count") != n:
            raise RuntimeError(f"failed to pick bone stack: expected {n}, cursor={cursor}")
        input_slot = None
        result_slot = None
        for place_try in range(1, 4):
            call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": 1, "actionType": "LeftClick"})
            deadline = time.time() + 15
            while time.time() < deadline:
                cur = inventory()
                input_slot = slot(cur, 1)
                result_slot = slot(cur, 0)
                if input_slot and input_slot.get("type") == "Bone" and input_slot.get("count") == n \
                        and result_slot and result_slot.get("type") == "BoneMeal" and result_slot.get("count") == 3:
                    break
                time.sleep(0.3)
            if input_slot and input_slot.get("type") == "Bone" and input_slot.get("count") == n \
                    and result_slot and result_slot.get("type") == "BoneMeal":
                break
            log(f"grid placement attempt {place_try}/3 did not settle: input={input_slot}")
            time.sleep(0.5)
        if not input_slot or input_slot.get("type") != "Bone" or input_slot.get("count") != n:
            raise RuntimeError(f"craft input placement mismatch: input={input_slot}")
        if not result_slot or result_slot.get("type") != "BoneMeal":
            raise RuntimeError(f"no bone meal recipe preview for {n} bones: {result_slot}")
        target_remaining = initial_bones - crafted_bones - n
        last_change = time.time()
        last_bones = total(cur, "Bone")
        last_meal = total(cur, "BoneMeal")
        while True:
            call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": 0, "actionType": "ShiftClick"})
            time.sleep(0.15)
            cur = inventory()
            now_bones = total(cur, "Bone")
            now_meal = total(cur, "BoneMeal")
            if now_bones == target_remaining:
                if now_meal - initial_meal < (crafted_bones + n) * 3:
                    raise RuntimeError(f"output count too low after stack craft: {now_meal}")
                break
            if now_bones != last_bones or now_meal != last_meal:
                last_change = time.time()
                last_bones, last_meal = now_bones, now_meal
            elif time.time() - last_change > 12:
                # Nothing moved for 12s: the grid state is unsalvageable, reset it.
                raise StalledError(f"craft grid stopped progressing: bones={now_bones}, meal={now_meal}")
            if time.time() % 5 < 0.25:
                time.sleep(0.08)
        crafted_bones += n
        log(f"crafted {crafted_bones}/{CYCLE_BONES} bones; bone meal={total(cur,'BoneMeal')}")
    final = inventory()
    final_bones = total(final, "Bone")
    final_meal = total(final, "BoneMeal")
    if final_bones != 0 or final_meal - initial_meal != CYCLE_BONES * 3:
        raise RuntimeError(f"craft total mismatch bones={final_bones}, meal {initial_meal}->{final_meal}")
    return initial_meal, final_meal


def sell_cycle_meal(expected_new):
    """Sell bone meal, retrying when the server ignores the click."""
    last = None
    for attempt in range(1, 4):
        try:
            return sell_cycle_meal_once(expected_new)
        except (RuntimeError, StalledError) as exc:
            last = exc
            log(f"sell attempt {attempt}/3 failed: {exc}")
            if attempt == 3:
                break
            try:
                close_all_windows()
                clear_shop_cursor_icon()
            except Exception as exc2:
                log(f"sell reset failed: {exc2}")
            time.sleep(2)
    raise RuntimeError(f"selling failed after 3 attempts: {last}")


def sell_cycle_meal_once(expected_new):
    close_all_windows()
    before = total(inventory(), "BoneMeal")
    if before < expected_new:
        raise RuntimeError(f"not enough bone meal before sale: {before}")
    dye = open_shop_category(23, "染料")
    d = inventory(dye["id"])
    listed = slot(d, 31)
    if not listed or listed.get("type") != "BoneMeal":
        raise RuntimeError(f"dye page slot31 not BoneMeal: {listed}")
    touch("confirm sale")
    command(f"inventory {dye['id']} click 31 middle")
    time.sleep(0.8)
    after = total(inventory(), "BoneMeal")
    sold = before - after
    expected_bulk = (before // 16) * 16
    if sold != expected_bulk or sold < expected_new:
        raise RuntimeError(f"bulk sale mismatch: before={before}, after={after}, sold={sold}, expected={expected_bulk}")
    if after:
        log(f"{after} bone meal remain; shop bulk-sell unit is 16, so preserve this remainder")
    close_all_windows()
    clear_shop_cursor_icon()
    return sold, total(inventory(), "BoneMeal")


def wait_online(timeout=300):
    """Wait for MCC to reconnect instead of terminating the loop."""
    deadline = time.time() + timeout
    while time.time() < deadline:
        if STOP_REQUESTED:
            raise KeyboardInterrupt("stop requested while offline")
        try:
            data = call("mcc_session_status", {})
            if data.get("terrainEnabled"):
                log("bot online again; resuming")
                return data
        except Exception as exc:
            log(f"waiting for bot reconnect: {type(exc).__name__}")
        time.sleep(5)
    raise RuntimeError(f"bot did not come back online within {timeout}s")


def craft_available_bones():
    """Craft whatever real bones remain; returns (meal_before, meal_after)."""
    close_all_windows()
    clear_shop_cursor_icon()
    data = inventory()
    if data.get("cursor"):
        raise RuntimeError(f"cursor not empty before crafting: {data['cursor']}")
    grid = [x for x in data.get("slots", []) if x.get("slot") in {0, 1, 2, 3, 4}]
    if grid:
        raise RuntimeError(f"player crafting grid must be empty: {grid}")
    initial_meal = total(data, "BoneMeal")
    if total(data, "Bone") == 0:
        return initial_meal, initial_meal
    while True:
        data = inventory()
        sources = [x for x in data.get("slots", []) if x.get("type") == "Bone" and x.get("slot", -1) >= 9]
        if not sources:
            break
        source = max(sources, key=lambda x: x["count"])
        n = source["count"]
        call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": source["slot"], "actionType": "LeftClick"})
        time.sleep(0.08)
        cur = inventory()
        cur_item = cur.get("cursor") or {}
        if cur_item.get("type") != "Bone" or cur_item.get("count") != n:
            raise RuntimeError(f"failed to pick bone stack: {cur_item}")
        call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": 1, "actionType": "LeftClick"})
        deadline = time.time() + 30
        while time.time() < deadline:
            cur = inventory()
            inp, res = slot(cur, 1), slot(cur, 0)
            if inp and inp.get("type") == "Bone" and inp.get("count") == n and res \
                    and res.get("type") == "BoneMeal" and res.get("count") == 3:
                break
            time.sleep(0.12)
        else:
            raise RuntimeError(f"no recipe preview for stack of {n}")
        guard = 0
        while guard < 300:
            cur = inventory()
            if (slot(cur, 1) or {}).get("type") != "Bone":
                break
            b0, m0 = total(cur, "Bone"), total(cur, "BoneMeal")
            call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": 0, "actionType": "ShiftClick"})
            time.sleep(0.08)
            cur = inventory()
            if total(cur, "Bone") == b0 and total(cur, "BoneMeal") == m0:
                guard += 1
            else:
                guard = 0
        touch("craft")
    final = inventory()
    if total(final, "Bone") != 0:
        raise RuntimeError(f"bones remain after crafting: {total(final,'Bone')}")
    return initial_meal, total(final, "BoneMeal")


def rescue_cursor():
    """Put whatever the mouse is holding back into a free inventory slot."""
    data = inventory()
    cur = data.get("cursor")
    if not cur:
        return
    occupied = {s["slot"] for s in data.get("slots", [])}
    target = next((i for i in range(9, 36) if i not in occupied), None)
    if target is None:
        target = next((i for i in range(36, 45) if i not in occupied), None)
    if target is None:
        raise RuntimeError("no free slot to rescue the cursor item")
    log(f"reconcile: rescuing cursor item {cur.get('type')} x{cur.get('count')} into slot {target}")
    call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": target, "actionType": "LeftClick"})
    time.sleep(0.4)
    if inventory().get("cursor"):
        raise RuntimeError("failed to rescue the cursor item")


def salvage_grid():
    """Pull any items left in the 2x2 crafting grid back into the inventory."""
    for slot_id in (1, 2, 3, 4):
        for _ in range(4):
            d = inventory()
            if not slot(d, slot_id):
                break
            call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": slot_id, "actionType": "LeftClick"})
            time.sleep(0.3)
            rescue_cursor()
    # slot 0 is the crafting OUTPUT: it can hold a stack only in a broken state.
    for _ in range(4):
        d = inventory()
        out = slot(d, 0)
        if not out:
            break
        log(f"reconcile: clearing stuck crafting output {out.get('type')} x{out.get('count')}")
        call("mcc_inventory_window_action", {"inventoryId": 0, "slotId": 0, "actionType": "LeftClick"})
        time.sleep(0.3)
        cur = inventory().get("cursor")
        if cur:
            rescue_cursor()
        else:
            command("inventory player drop 0 all")
            time.sleep(0.3)


def reconcile_inventory():
    """Regenerate a clean boundary: rescue grid/cursor, craft spare bones, sell spare meal."""
    close_all_windows()
    rescue_cursor()
    salvage_grid()
    clear_shop_cursor_icon()
    data = inventory()
    bones, meals = total(data, "Bone"), total(data, "BoneMeal")
    if bones or meals:
        log(f"reconcile: found bones={bones} bone_meal={meals}")
    if bones:
        craft_available_bones()
    meals = total(inventory(), "BoneMeal")
    if meals:
        log(f"reconcile: selling {meals} leftover bone meal")
        sell_cycle_meal(meals)
    # Second pass in case crafting produced a remainder that could not be sold.
    for round_no in range(2):
        data = inventory()
        bones, meals = total(data, "Bone"), total(data, "BoneMeal")
        if not bones and not meals:
            break
        log(f"reconcile pass {round_no + 2}: bones={bones} bone_meal={meals}")
        if bones:
            craft_available_bones()
        meals = total(inventory(), "BoneMeal")
        if meals:
            sell_cycle_meal(meals)
    data = inventory()
    if total(data, "Bone") or total(data, "BoneMeal"):
        raise RuntimeError("reconcile failed to reach a clean state")
    log("reconcile complete: inventory aligned to zero bones/bone meal")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--cycles", type=int, default=1, help="finite number of cycles (1..100); default 1")
    parser.add_argument("--forever", action="store_true", help="repeat until stopped or a cycle fails")
    parser.add_argument("--pause", type=float, default=5.0, help="seconds between cycles in --forever mode")
    args = parser.parse_args()
    if args.pause < 0 or (not args.forever and not 1 <= args.cycles <= 100):
        raise SystemExit("--cycles must be 1..100; --pause must be non-negative")
    with open(LOCK, "w") as lock:
        try:
            fcntl.flock(lock, fcntl.LOCK_EX | fcntl.LOCK_NB)
        except BlockingIOError:
            raise SystemExit("another trade loop is already running")
        signal.signal(signal.SIGTERM, request_stop)
        signal.signal(signal.SIGINT, request_stop)
        wait_online()
        if STAGGER_SECONDS:
            log(f"staggering start by {STAGGER_SECONDS}s to avoid shop collisions")
            time.sleep(STAGGER_SECONDS)
        cycle = 1
        while not STOP_REQUESTED and (args.forever or cycle <= args.cycles):
            label = "forever" if args.forever else str(args.cycles)
            log(f"cycle {cycle}/{label} start")
            attempts = 0
            while True:
                try:
                    close_all_windows()
                    clear_shop_cursor_icon()
                    touch(f"cycle {cycle} start")
                    reconcile_inventory()
                    bought, balance = buy_cycle_bones()
                    if bought != CYCLE_BONES:
                        raise RuntimeError(f"purchased {bought}, expected {CYCLE_BONES}")
                    initial_meal, final_meal = craft_cycle_bones()
                    output = final_meal - initial_meal
                    if output != CYCLE_BONES * 3:
                        raise RuntimeError(f"crafted {output} meal, expected {CYCLE_BONES*3}")
                    sold, remaining = sell_cycle_meal(output)
                    break
                except StalledError as exc:
                    attempts += 1
                    log(f"stall in cycle {cycle} (attempt {attempts}): {exc}")
                    if attempts >= 5:
                        raise
                    reset_gui(str(exc))
                    time.sleep(2)
                except (RuntimeError, OSError) as exc:
                    text = str(exc)
                    offline_markers = ("not connected", "NotConnected", "Connection", "connection reset",
                                       "ECONNRESET", "Broken pipe", "timed out", "not connected to any server")
                    if not any(m in text for m in offline_markers):
                        raise
                    attempts += 1
                    log(f"connection lost in cycle {cycle} (attempt {attempts}): {text[:200]}")
                    if attempts >= 5:
                        raise
                    wait_online()
                    time.sleep(3)
            cost = CYCLE_BONES / 16 * BONE_PRICE_PER_16
            revenue = sold / 16 * MEAL_PRICE_PER_16
            log(f"cycle {cycle} complete; bought={bought} bones; crafted={output} bone meal; sold={sold}; remaining={remaining}; revenue=${revenue:.2f}; cost=${cost:.2f}; net=${revenue-cost:.2f}")
            cycle += 1
            if args.forever and not STOP_REQUESTED:
                time.sleep(args.pause)
        log("loop stopped cleanly")
    return 0

if __name__ == "__main__":
    try:
        raise SystemExit(main())
    except Exception as exc:
        log(f"STOP: {type(exc).__name__}: {exc}")
        raise