# CustomSpeed - 星露谷物语自定义移速 Mod

一款适用于《星露谷物语》（Stardew Valley）1.6+ 的轻量级 SMAPI Mod，支持在游戏内通过快捷键实时开关和微调角色移动速度。专为游玩 **Stardew Valley Expanded (SVE)**、**Immersive Farm 2 Remastered** 等大地图拓展包的玩家设计，跑图更轻松。

## 核心特性

* **无冲突叠加**：基于 1.6 独立 `BuffId` 实现，不占用食物或饮品栏位，可与咖啡、香辣鳗鱼、速度类书籍及骑马加速叠加。
* **界面清爽**：隐形常驻 Buff，不会在右上角 HUD 增加多余图标。
* **实时调速**：支持游戏内随时开关与按 `0.5` 步长增减移速，调整后自动保存至配置文件。
* **自动维持状态**：读档、每日起床以及切图（如矿洞晕倒或节日结束后）均会自动检测并补回加速效果。

## 前置要求

安装本 Mod 前，请确保你的环境满足以下条件：

* **游戏版本**：Stardew Valley **1.6.0 或更高版本**（不兼容 1.5 及更早版本）。
* **前置工具**：[SMAPI](https://smapi.io/) **4.0.0 或更高版本**。

## 安装步骤（普通玩家）

1. 前往本仓库右侧的 **[Releases](https://github.com/<DUO518>/<Stardew-CustomSpeed>/releases)** 页面，下载最新版本的 `.zip` 压缩包。
2. 解压压缩包，得到 `CustomSpeed` 文件夹（内含 `CustomSpeed.dll` 和 `manifest.json`）。
3. 将整个 `CustomSpeed` 文件夹放入游戏根目录下的 `Mods` 文件夹中。
   * 正确的目录结构示例：
     ```text
     Stardew Valley/Mods/CustomSpeed/
     ├── CustomSpeed.dll
     └── manifest.json
     ```
4. 通过 SMAPI 启动游戏即可生效。

## 默认快捷键与使用方法

进入存档且未打开菜单/对话框时，可使用以下快捷键：

| 按键 | 功能 | 说明 |
| :--- | :--- | :--- |
| **`F5`** | 开启 / 关闭加速 | 实时切换移速加成状态 |
| **`]`** | 提高移速 | 每次增加 `+0.5`（最高 `+10.0`） |
| **`[`** | 降低移速 | 每次减少 `-0.5`（最低 `0.0`） |

* 首次运行后，Mod 会在 `Mods/CustomSpeed/` 目录下自动生成 `config.json`：
  ```json
  {
    "Enabled": true,
    "ExtraSpeed": 2.5,
    "ToggleKey": "F5",
    "SpeedUpKey": "OemCloseBrackets",
    "SpeedDownKey": "OemOpenBrackets"
  }
  ```
* 你可以直接用记事本修改 `config.json` 中的默认速度和按键绑定（按键名称遵循 [SMAPI 按键列表](https://stardewvalleywiki.com/Modding:Player_Guide/Key_Bindings)），修改后重启游戏生效。

## 注意事项与兼容性

* **移速建议**：游戏原版基础移速为 `5`，喝咖啡为 `+1`。大地图拓展包下通常设在 `+2.0` ~ `+3.5` 手感较佳；数值过高（如超过 `+6.0`）时，进出窄门或精准交互可能会比较容易跑过头。
* **联机模式**：本 Mod 仅对本地玩家生效，一般可在联机模式下作为客户端 Mod 单独使用（具体表现仍以实际联机环境为准，建议联机前先与房主沟通）。
* **大型拓展包兼容**：不修改游戏原生数据表与地图文件，通常与 SVE、Ridgeside Village、Content Patcher 类 Mod 良好兼容。
* **更新与卸载**：卸载时直接删除 `Mods/CustomSpeed` 文件夹即可，不会破坏原有存档数据。

## 从源码构建（开发者）

如果你希望修改源码并自行编译：

1. 安装 **.NET 6.0 SDK**（或兼容的更高版本 .NET SDK）。
2. 克隆本仓库：
   ```bash
   git clone [https://github.com/](https://github.com/)<DUO518>/<Stardew-CustomSpeed>.git
   cd <Stardew-CustomSpeed>
   ```
3. 如果游戏未安装在 Steam 默认路径，打开 `CustomSpeed.csproj`，取消 `<GamePath>` 注释并填入本地游戏路径。
4. 在项目根目录执行：
   ```bash
   dotnet build -c Release
   ```
5. 将 `bin/Release/net6.0/` 中生成的 `CustomSpeed.dll` 和 `manifest.json` 复制到游戏的 `Mods/CustomSpeed/` 目录中。

## 开源协议

本项目基于 [MIT License](LICENSE) 开源。