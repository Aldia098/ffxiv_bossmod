# Boss Mod（中文版）

<img align="right" width="150" height="150" src="/Data/icon.png">

Boss Mod（vbm）是一款最终幻想 14 卫月（Dalamud）插件，提供首领战雷达、机制提示、自动循环、冷却规划与 AI 自动走位。所有模块均可单独开关。本仓库是面向国服玩家的简体中文汉化版本，基于 [awgil/ffxiv_bossmod](https://github.com/awgil/ffxiv_bossmod)。

插件内部名称保持为 `BossMod`，因此依赖原版 BossMod 的插件（例如 Saucy）仍可识别。聊天命令仍为 `/vbm`。

_基于 ![BSD 3-Clause License](/LICENSE) 授权_

# 雷达

<img align="right" height="200" src="/Data/radar.png">

雷达是本插件的核心。它会在屏幕上显示区域小地图，标出玩家位置、首领位置、即将到来的范围伤害及其他机制。这样你不必记住技能名称，也能直观看到自己是否会被范围伤害擦到。

雷达模块还会以文字形式显示接下来的机制，并从团队与个人视角给出处理提示。

# 自动循环

<img align="right" height="300" src="/Data/autorotation_config.png">

对已支持的职业，自动循环模块会尽可能执行完整且最优的循环。各职业支持情况可在插件内查看。主要特性包括：

- 在需要精确站位的阶段不会自动使用位移技能
- 能力技会排到下一个空闲窗口，避免推迟 GCD
- 咏唱时阻止移动，从而实现完美滑步咏唱
- 地面指向技能会立即释放并正确排队
- 技能会自动选择“最佳”目标

# 冷却规划

<img align="right" height="200" src="/Data/cd_planner.png">

冷却规划可以把自动循环配置变成针对特定首领战的计划。例如，在首领释放全体伤害前自动使用团队减伤。

自动循环中的全部选项都可用于冷却规划，包括职能技能、极限技、冷却技能等轨道。这些都按首领单独配置。

# AI

<img align="right" height="250" src="/Data/ai.png">

AI 模块用于在首领战中自动走位。在其他插件配合下，只要每个首领都有对应模块，就可以自动化整场迷宫。

AI 会根据首领模块判定的安全区域移动角色，这些区域也会显示在雷达上。战斗中它还会尽量让你保持在攻击目标的距离内。

<br />
<hr />

# 安装（卫月自定义插件源）

1. 打开游戏，输入 `/xlsettings`，进入 **实验性功能 / Experimental**。
2. 在 **自定义插件仓库 / Custom Plugin Repositories** 中添加以下地址并保存：

```
https://raw.githubusercontent.com/Aldia098/ffxiv_bossmod/master/pluginmaster.json
```

也可以使用最新发行版中的插件源文件：

```
https://github.com/Aldia098/ffxiv_bossmod/releases/latest/download/pluginmaster.json
```

3. 打开插件安装器（`/xlplugins`），搜索 `Boss Mod` 或 `Boss Mod (中文版)` 并安装。
4. 设置可通过插件安装器打开，或使用聊天命令 `/vbm`。

> 首次合并到 `master` 后，GitHub Actions 会自动编译、创建 Release 并生成上述 `pluginmaster.json`。在此之前插件源可能尚不可用。

# 获取帮助

发现错误或插件异常时，请：

1. 将日志等级设为 Debug（输入 `/xldev`，选择 Dalamud -> Set log level -> Debug）
2. 开始录制回放（输入 `/vbm r`，点击“开始录制”）
3. 复现问题
4. 停止录制
5. 找到日志（通常位于 `C:\Users\用户名\AppData\Roaming\XIVLauncher\dalamud.log`）
6. 找到回放（通常位于 `C:\Users\用户名\AppData\Roaming\XIVLauncher\pluginConfigs\BossMod\replays`）
7. 在本仓库提交 Issue，并附上日志与回放

# 参与贡献

为本插件贡献首领模块是很好的方式。可在仓库的模块目录中查看尚未支持的首领。编写模块时，建议参考原仓库 Wiki 中的模块制作指南。
