# Unity 仿 Splatoon 涂墨玩法 Demo

一个基于 Unity 的单机关卡 Demo，参考《Splatoon3》的涂墨玩法实现。  
项目围绕客户端系统设计展开，涵盖输入管理、UI 架构、数据驱动与存档系统等模块，并整合为完整游戏流程。

---

## 核心设计亮点

- 状态驱动输入系统
- Additive Scene UI 架构
- 数据驱动背包与商店系统
- 统一存档系统（单一数据源）
- 涂墨覆盖率统计与胜利判定
- JSON 驱动关卡配置与 Editor 校验工具

---

## 项目演示

B站视频  
https://www.bilibili.com/video/BV1iMXEB5E1e

---

## 核心系统设计

### 1. 输入系统

**问题**：多个系统（移动、相机、UI）同时响应输入，导致操作冲突与状态不一致。  

**设计**：引入状态驱动输入模型，通过 `GameState` 枚举定义输入状态（Gameplay / UIOverlay / Pause / WinScreen），由 `InputModeManager` 作为唯一写入点，各系统仅读取状态决定行为。  

**本质**：将输入控制从分散判断转为统一状态驱动。  

**结构特点**：

- 单一状态源，避免多处维护导致的不一致  
- 各系统与输入控制解耦（Movement / Shooting / Camera / UI）  
- 支持输入模式扩展  

![input_system_architecture](input_system_architecture.png)

---

### 2. UI 架构（Additive Scene）

**设计**：UI 以 Additive Scene 方式常驻加载，与 Gameplay 场景解耦。  

**模块划分**：

- Map 页面（地图切换）  
- Player 页面（背包与装备）  
- Setting 页面（灵敏度配置）  

由 `CanvasController` 统一管理页面生命周期与切换。  

**优势**：

- 避免 UI 在场景切换中重复加载  
- 保证 UI 状态跨场景稳定存在  
- 输入系统可跨场景统一控制  

---

### 3. 存档系统

**实现**：基于 `JsonUtility` 的本地 JSON 序列化  

**数据内容**：

- 武器购买状态  
- 当前装备武器  
- 金币数量  
- 关卡进度  

**设计原则**：

- 存档作为唯一数据源  
- UI 层不保存状态，仅负责展示  

**数据流**：数据修改 → 写入存档 → UI 刷新

---

### 4. 背包与商店系统（数据驱动）

**核心思路**：配置数据与玩家状态分离  

- `WeaponData`：静态配置（名称、价格、描述、Prefab）  
- 存档数据：玩家拥有状态（购买、装备）  

**实现特点**：

- 使用 `weaponID` 作为统一标识  
- UI 完全由数据驱动（无冗余状态）  
- 通过 `selectedIndex` 管理选中与高亮  

**优势**：

- 支持分页与数量扩展  
- UI 与业务逻辑解耦  
- 可复用于商店与背包模块  

---

### 5. 涂墨系统与覆盖率判定

**实现说明**：涂墨渲染基于开源项目（Mix and Jam）  

**扩展内容**：

- 覆盖率统计（定时计算，避免逐帧性能开销）  
- 基于覆盖率的关卡胜利判定  

---

### 6. 关卡配置与校验工具

原始关卡流程中，场景名、胜利涂墨率、通关奖励和下一关解锁关系分散在脚本与场景字段中。新增关卡时需要同时修改流程代码、UI 逻辑和场景配置，容易出现漏配、断链或场景绑定错误。

本项目将关卡静态数据抽离到 `Assets/Resources/Configs/levels.json`，运行时由 `LevelConfigLoader` 读取配置，`LevelManager` 统一负责场景加载、通关奖励和关卡解锁。存档中只保存玩家进度，关卡规则由配置驱动。

**配置结构**

| 字段 | 作用 |
| --- | --- |
| `levelID` | 关卡唯一 ID，用于运行时查询和存档进度关联 |
| `sceneName` | Build Settings 中的场景名 |
| `targetInkCoverage` | 胜利所需涂墨覆盖率 |
| `rewardCoin` | 通关后发放的金币 |
| `nextLevelID` | 下一关 ID，`0` 表示流程终点 |

当前 Demo 配置了三关涂墨覆盖率关卡：

| 关卡 | 场景 | 胜利覆盖率 | 奖励金币 | 下一关 |
| --- | --- | ---: | ---: | ---: |
| 1 | Level1 | 0.163 | 100 | 2 |
| 2 | Level2 | 0.35 | 150 | 3 |
| 3 | Level3 | 0.5 | 250 | 0 |

**运行时流程**

关卡入口读取存档中的 `unlockedLevel`，通过 `levelID` 查询配置并加载对应 `sceneName`。通关时，`LevelManager.CompleteLevel` 使用同一份配置发放 `rewardCoin`，并按 `nextLevelID` 更新进度。

![Level Config Runtime Console](Images/level-config/level-config-runtime-console.png)

**Editor 校验工具**

实现 `Tools/Level Config Validator`，用于在编辑期集中检查关卡配置和场景绑定。工具不只检查 JSON 字段本身，还会临时以 Additive 方式打开配置中的关卡场景，读取场景内控制器和可涂墨对象引用，提前发现“配置正确但场景漏配”的问题。

校验范围包括：

- `levelID` 唯一性和合法性
- `sceneName` 是否为空、是否已加入 Build Settings
- `targetInkCoverage` 是否大于 `0` 且不超过 `1`
- `rewardCoin` 是否为负数
- `nextLevelID` 是否引用不存在的关卡
- 关卡链路是否存在循环、断链或不可达关卡
- 场景内关卡控制器 `levelID` 是否与配置一致
- 场景内可涂墨对象 `paintables` 是否漏配

正常配置下，工具会展示当前关卡列表和每项校验通过结果：

![Level Config Validator Passed](Images/level-config/level-config-validator-pass.png)

配置错误示例，包含非法场景名、非法覆盖率、负奖励和断链 `nextLevelID`：

![Level Config Validator Config Errors](Images/level-config/level-config-validator-config-errors.png)

场景绑定错误示例，工具能检查到场景控制器中的 `levelID` 与 JSON 配置不一致：

![Level Config Validator Scene Binding Error](Images/level-config/level-config-validator-scene-binding-error.png)

可涂墨对象漏配示例，工具能检查到场景控制器中的 `paintables` 引用缺失：

![Level Config Validator Paintables Error](Images/level-config/level-config-validator-paintables-error.png)

**实现边界**

涂墨渲染核心仍保留开源实现。本项目扩展的是覆盖率统计、数据化关卡流程、奖励解锁、关卡链路检查和场景绑定校验工具，用于补齐玩法 Demo 在客户端系统层面的可维护性和可验证性。

---

## 运行方式

- Unity 2022.3 及以上版本  
- 打开项目，运行 `Persistent.scene`

---

## 后续优化方向

- 输入系统抽象为通用模块（支持多设备输入）  
- 存档系统扩展为云存档架构  
- 关卡配置工具扩展为 CSV/表格导入流程  
- 引入事件系统进一步降低模块耦合  
