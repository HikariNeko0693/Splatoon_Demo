# Unity 仿 Splatoon 涂墨玩法 Demo

基于 Unity 开发的仿《Splatoon 3》涂墨玩法单机关卡 Demo。项目在开源涂墨渲染模块基础上进行客户端玩法与工具链扩展，独立实现输入管理、UI、本地存档、关卡配置、覆盖率统计、性能诊断与关卡流程闭环。

涂墨渲染核心保留开源实现，本项目主要补充客户端系统层能力：将涂墨结果接入关卡胜利判定，补充覆盖率统计性能分析，建立关卡配置数据化流程，并完善基础客户端功能。

## 技术栈

- Unity / C#
- RenderTexture / CommandBuffer
- UGUI
- JsonUtility
- Unity Profiler
- EditorWindow

## 项目演示

B 站视频：
https://www.bilibili.com/video/BV1iMXEB5E1e

## 核心设计亮点

1. 基于 RenderTexture 墨水结果实现覆盖率统计与胜利判定，并通过低分辨率统计优化同步回读与 CPU 遍历开销。
2. 将关卡胜利覆盖率、金币奖励、下一关 ID 和场景名抽离为 JSON 配置，并实现 EditorWindow 校验工具，支持 ID 唯一性、场景引用、数值合法性、解锁链路和场景绑定检查。
3. 设计全局输入状态管理机制，通过枚举状态控制不同场景下的输入响应，解决 UI 操作与角色控制同时触发的问题。
4. 构建本地 JSON 存档与客户端流程闭环，维护武器购买、装备状态、金币和关卡解锁进度，并完成地图切换、动态背包、灵敏度设置、关卡进入与结算返回等功能。

## 1. 涂墨覆盖率统计与 RenderTexture 诊断

### 设计目标

原始涂墨模块负责把笔刷结果写入 Paintable 对象的 RenderTexture。为了让涂墨结果真正参与玩法，本项目在其上层扩展了覆盖率统计、胜利判定和运行时诊断能力。

覆盖率链路如下：

- Paintable 维护 Mask / UV / Extend / Support 等 RenderTexture。
- 关卡控制器读取当前关卡配置中的 `targetInkCoverage`。
- `PaintCoverageSampler` 定时采样墨水 Mask，计算当前覆盖率。
- 覆盖率达到阈值后触发结算，`LevelManager` 根据配置发放奖励并解锁下一关。

### 运行时诊断面板

为了能够在面试和调试中说明当前涂墨系统的资源成本，项目补充了 `PaintCoverageDebugOverlay`，运行时展示：

- 当前覆盖率、统计模式和最近一次采样耗时
- 当前场景 Paintable 数量
- 每个 Paintable 持有的 RenderTexture 数量
- RenderTexture 的尺寸、格式和估算显存

![Paint Runtime Diagnostics](Images/ink-coverage/ink-coverage-runtime-diagnostics.png)

### RenderTexture 资源审计

当前场景中 3 个 Paintable 对象共持有 12 张 1024x1024 ARGB32 RenderTexture，估算显存约 48 MB。

| RT 类型 | 作用 | 当前用途 |
| --- | --- | --- |
| Mask | 存储最终涂墨结果 | 覆盖率统计主要读取对象 |
| UV | 记录投射到模型表面的 UV 信息 | 支撑笔刷落点写入 |
| Extend | 扩展 UV island 边界 | 减少边缘断裂 |
| Support | 中间辅助 RT | 避免同一 RT 读写冲突 |

### 低分辨率覆盖率统计

原始统计方式直接读取每张 1024x1024 Mask，并在 CPU 侧遍历全部像素。当前场景 3 个 Paintable 需要检查约 314 万像素，一次统计在 Profiler 中约为 14 ms，容易形成周期性尖峰。

优化后默认使用 `DownsampledReadback`：先将 Mask 缩放到 256x256 的低分辨率 RT，再读取并统计。当前场景一次统计像素数下降到约 19.6 万，采样耗时降到约 1 ms。覆盖率会带来小幅近似误差，但足够用于当前关卡胜利判定。

| 模式 | 采样分辨率 | 3 个 Paintable 统计像素 | Profiler 观测 |
| --- | ---: | ---: | ---: |
| FullResolutionReadback | 1024x1024 | 3,145,728 | 约 14 ms |
| DownsampledReadback | 256x256 | 196,608 | 约 1 ms |

![Coverage Sampling Stable](Images/ink-coverage/ink-coverage-profiler-sampling-stable.png)

![Coverage Sampling Optimized](Images/ink-coverage/ink-coverage-profiler-downsampled-sampling.png)

### 渲染基线记录

除了覆盖率采样本身，README 也保留了一张 Rendering 模块截图，用于记录当前场景的 Draw Calls、Batches、Triangles、Vertices、Render Textures 数量和估算显存。它不是本次优化目标，但能说明项目已经开始建立基本的性能观测口径。

![Rendering Baseline](Images/ink-coverage/ink-coverage-rendering-baseline.png)

### 后续可以继续优化的方向

- 使用 AsyncGPUReadback 替代同步 ReadPixels，让覆盖率结果允许延迟数帧返回，减少 CPU 等 GPU 的风险。
- 结合 Dirty Region 或多 Paintable 分帧采样，只统计最近被喷墨影响的区域，避免复杂场景中单帧集中处理。

## 2. 关卡配置数据化与 Editor 校验工具

### 设计目标

早期关卡流程中，胜利涂墨率、奖励和下一关关系容易散落在逻辑代码里。这样在增加关卡或调整数值时，需要频繁修改脚本，且很难提前发现配置错误。

因此项目将关卡静态数据抽离到 `Assets/Resources/Configs/levels.json`，运行时由 `LevelConfigLoader` 读取配置，`LevelManager` 统一负责场景加载、通关奖励和关卡解锁。存档中只保存玩家进度，关卡规则由配置驱动。

### 配置结构

```json
{
  "levels": [
    {
      "levelID": 1,
      "sceneName": "Level1",
      "targetInkCoverage": 0.163,
      "rewardCoin": 100,
      "nextLevelID": 2
    }
  ]
}
```

当前 Demo 配置了 3 个覆盖率关卡：

| levelID | sceneName | targetInkCoverage | rewardCoin | nextLevelID |
| --- | --- | ---: | ---: | ---: |
| 1 | Level1 | 0.163 | 100 | 2 |
| 2 | Level2 | 0.35 | 150 | 3 |
| 3 | Level3 | 0.5 | 250 | 0 |

### 运行时流程

关卡入口读取存档中的 `unlockedLevel`，通过 `levelID` 查询配置并加载对应 `sceneName`。通关时，`LevelManager.CompleteLevel` 使用同一份配置发放 `rewardCoin`，并按 `nextLevelID` 更新进度。

![Level Config Runtime Console](Images/level-config/level-config-runtime-console.png)

### Editor 校验工具

项目新增 `LevelConfigValidatorWindow`，用于在提交配置前集中检查关卡数据和场景绑定状态。

工具支持：

- 展示当前 JSON 配置列表
- 一键 Validate
- 检查 `levelID` 是否重复
- 检查 `sceneName` 是否为空
- 检查 `sceneName` 是否存在于 Build Settings
- 检查 `targetInkCoverage` 是否在 `(0, 1]` 范围内
- 检查 `rewardCoin` 是否为负数
- 检查 `nextLevelID` 是否引用不存在
- 检查关卡链路是否可达且能终止
- 检查场景内关卡控制器 `levelID` 是否与配置一致
- 检查场景内 Paintable 引用是否漏配

正常配置：

![Level Config Validator Pass](Images/level-config/level-config-validator-pass.png)

JSON 配置错误：

![Level Config Validator Config Errors](Images/level-config/level-config-validator-config-errors.png)

场景绑定错误：

![Level Config Validator Scene Binding Error](Images/level-config/level-config-validator-scene-binding-error.png)

Paintable 漏配错误：

![Level Config Validator Paintables Error](Images/level-config/level-config-validator-paintables-error.png)

## 3. 全局输入状态管理

项目中 Gameplay、地图、背包、设置、暂停和结算界面都会响应输入。如果各模块自行判断，很容易出现打开 UI 时角色仍然移动、鼠标点击 UI 同时触发射击等问题。

因此项目引入 `GameState` 与 `InputModeManager`，将输入状态收束到统一入口：

- Gameplay：允许角色移动、相机旋转和喷墨
- UIOverlay：关闭角色输入，保留 UI 交互
- Pause：暂停玩法输入
- WinScreen：结算界面接管输入

各系统只读取当前输入状态，不直接互相调用，从而降低 UI 与玩法逻辑之间的耦合。

![Input System Architecture](input_system_architecture.png)

## 4. 本地存档与客户端流程闭环

项目使用本地 JSON 存档维护玩家动态状态，包括金币、武器购买状态、当前装备武器和关卡解锁进度。

设计边界是：关卡、武器等静态规则尽量保存在配置中，玩家进度保存在存档中，两者通过稳定 ID 关联。

目前已完成的客户端流程包括：

- 地图页面读取关卡解锁进度，并进入当前可玩关卡
- 背包页面根据存档动态展示武器购买和装备状态
- 设置页面保存鼠标灵敏度
- 关卡通关后发放金币、推进解锁进度，并返回主界面

## 运行方式

1. 使用 Unity 打开项目。
2. 确认 Build Settings 中包含 `MixAndJam`、`Level1`、`Level2`、`Level3`。
3. 从 `MixAndJam` 场景运行。
4. 通过地图入口进入关卡，完成涂墨目标后触发结算。
5. 通过 `Tools/Level Config Validator` 打开关卡配置校验窗口。

## 项目边界说明

本项目并不声明涂墨渲染核心完全自研。底层涂墨 RenderTexture 写入、投射和 Shader 流程基于开源模块，本项目重点是围绕该模块扩展客户端玩法系统、配置工具、存档流程和性能观测能力。
