# MCC (Minecraft Console Client) 机器人脚本

用于在一台 Linux 服务器上运行多个 Minecraft Console Client (MCC) 实例（多账号机器人）的脚本与配置集合。

> 从服务器 `/server/mcc` 整理而来。为避免泄露和超限，仅提交源码/脚本/配置模板，**不含** 二进制程序（MinecraftClient）、运行时日志、`.net` 缓存与会话数据。

## 内容

- `loop_*.py` — 多组机器人循环控制脚本（8 组 / bot2 / yzf / monthzifang 等）
- `autologin*.sh`、`watch_login.sh` — 服务器登录弹窗自动应答脚本
- `docker-compose.yml` — 机器人容器编排
- `mcp.py`、`menu.py`、`detail.py`、`send.sh` — 辅助工具脚本
- `*/MinecraftClient.ini` — MCC 各实例配置模板（账号密码均为占位符，离线模式 `-`）
- `yzfbot1/*.cs`、`yzfbot2/*.cs` — 机器人自动化 C# 脚本（采集、合成、移动等）

## 安全说明

- 原脚本中硬编码的服务器登录密码已替换为环境变量 `MCC_SERVER_PASSWORD`：

  ```bash
  export MCC_SERVER_PASSWORD='你的服务器登录密码'
  ./autologin.sh
  ```

- `.ini` 中的 `Login = ... / Password = "-"` 为 MCC 官方模板占位符（离线模式），Token 字段为 `"your bot token here"` 示例值，并非真实凭据。
- 如你曾在此目录存放真实账号/Token，请在部署机上另行保管，勿提交到公开仓库。

## 运行

在部署机上按原流程运行即可（本仓库只保存源码，需自行放置 MinecraftClient 二进制）：

```bash
docker compose up -d
./autologin_multi.sh
```
