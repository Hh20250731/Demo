# RPG 小骑士 · 核心系统代码集

> 基于 Unity 2D 开发的横版动作 RPG 核心玩法脚本：背包、商店、技能树、角色成长与战斗系统。

![Unity](https://img.shields.io/badge/Unity-2D-000000?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-100%25-239120?logo=csharp&logoColor=white)
![TextMeshPro](https://img.shields.io/badge/UI-TextMeshPro-ff6b6b)
![ScriptableObject](https://img.shields.io/badge/Data-ScriptableObject-00b894)
![Architecture](https://img.shields.io/badge/Architecture-Event--Driven-0984e3)
![Language](https://img.shields.io/badge/文档-中文-4b6584)

---

## 📖 项目简介

本仓库收录了个人 Unity 2D 游戏《RPG 小骑士》中四个核心玩法系统的 **30 个 C# 脚本**，集中展示游戏客户端逻辑开发能力，重点包括：

- **数据驱动设计**：使用 `ScriptableObject` 配置道具与技能数据，新增内容无需改动代码
- **事件驱动解耦**：升级、拾取、消费技能点、开关商店等跨系统交互全部通过 C# 静态事件广播
- **完整的道具闭环**：地面掉落 → 拾取入包 → 堆叠管理 → 使用生效 → 丢弃再生成 → 商店买卖
- **战斗与成长联动**：近战 / 弓箭 / 击退 / 敌人状态机 / 经验升级 / 技能点加点 / 属性面板实时刷新

> 说明：本仓库为**代码作品展示**，仅保留上述系统的 `.cs` 源码，不含 `.unity` 场景、`.asset` 数值资源、`.meta` 文件及美术素材，因此不能单独直接运行，需配合原 Unity 工程使用（见[接入说明](#-接入说明)）。

---

## ✨ 功能一览

| 系统 | 核心能力 |
| :--- | :--- |
| 🎒 **背包 Inventory** | 7 格物品栏、同类堆叠、金币独立计数、使用 / 出售 / 丢弃三态分发、地面掉落与拾取动画、背包满时原地重试拾取 |
| 🛒 **商店 Shop** | 靠近触发区开启、商品货架初始化、金币与背包容量双重校验、买入 / 半价卖出、鼠标跟随式物品详情浮窗 |
| 🌳 **技能树 SkillTree** | 前置技能依赖与满级解锁、技能点消耗与加点、等级上限、锁定 / 解锁 UI 状态、升级效果实时作用到角色属性 |
| ⚔️ **战斗 Combat** | 玩家移动与翻转、近战攻击冷却与动画事件判定、弓箭瞄准发射与命中附着、受击击退与硬直、治疗技能与冷却 |
| 🤖 **敌人 AI** | `Idle → move → Attack` 有限状态机、独立触发器感知玩家、追击与朝向翻转、攻击动画事件、死亡广播经验奖励 |
| 📈 **成长 Stats** | 经验曲线按 1.5 倍递增、升级广播、全局数值中心、属性面板（攻击力 / 速度 / 攻击范围 / 攻速）实时刷新 |

---

## 🎮 操作说明

按键名对应 Unity **Input Manager** 中配置的自定义 Button / Axis（见[接入说明](#-接入说明)）。

| 操作 | 按键 / 输入 |
| :--- | :--- |
| 移动 / 瞄准方向 | `Horizontal` / `Vertical`（WASD 或方向键） |
| 近战挥砍 | `slash` |
| 发射弓箭 | `shoot`（按 `arrowCooldown` 冷却） |
| 主动治疗 | `zhiliao`（受治疗量与冷却时间控制） |
| 打开 / 关闭商店 | 靠近商店触发区 + `openShop` |
| 打开 / 关闭技能树 | `openSkill` |
| 打开 / 关闭属性面板 | `openStats` |
| 使用第 1–7 格物品 | 主键盘或小键盘 `1`–`7` |
| 出售第 1–7 格物品 | 商店打开时按 `1`–`7` |
| 丢弃第 1–7 格物品 | 按住 `Tab` + `1`–`7`（在脚边生成可再次拾取的掉落物） |
| 调试：获得 10 经验 | `M`（`ExpManager` 内置测试入口） |

> 打开商店、技能树、属性面板时会自动将 `Time.timeScale` 置为 `0` 暂停游戏，三者之间做了互斥判断，避免界面叠加。

---

## 📁 目录结构

```text
Assets/Scenes/
├── Inventory/                 # 背包系统
│   ├── ItemSo.cs              # 道具 ScriptableObject 数据定义
│   ├── ItemSlot.cs            # 单个槽位数据与 UI 刷新
│   ├── InventoryManager.cs    # 背包核心：增删、堆叠、金币、使用入口（单例）
│   ├── InventoryInput.cs      # 输入分发：数字键的使用 / 出售 / 丢弃
│   ├── InventoryDropper.cs    # 丢弃逻辑：动态复刻并生成地面掉落物
│   └── Loot.cs                # 地面掉落物：拾取延迟、动画、拾取事件
├── shop/                      # 商店系统
│   ├── ShopManager.cs         # 货架初始化、买入、卖出（含 ShopItem 定义）
│   ├── ShopOpen.cs            # 触发区检测、商店面板开关与状态广播
│   ├── ShopSlot.cs            # 商品槽位初始化、点击购买、悬停回调
│   ├── ShopInfo.cs            # 鼠标跟随的物品详情浮窗
│   └── UseItem.cs             # 道具属性应用与限时增益回滚
├── SkillTree/                 # 技能树系统
│   ├── SkillSo.cs             # 技能 ScriptableObject 数据定义
│   ├── SkillSlot.cs           # 技能槽：前置依赖、等级、锁定 / 解锁
│   ├── SkillTreeManager.cs    # 技能点分配、升级解锁、点数 UI
│   ├── SkillManager.cs        # 将技能加点映射为角色属性变化
│   └── SkillUI.cs             # 技能面板开关与暂停控制
└── scripts/                   # 角色、敌人与通用成长
    ├── StarsManager.cs        # 全局数值中心（单例）：属性 / 战斗参数
    ├── StarsUi.cs             # 属性面板 UI
    ├── ExpManager.cs          # 经验、等级、升级事件
    ├── PlayerMove.cs          # 玩家移动、翻转、受击击退
    ├── PlayerCombat.cs       # 近战攻击冷却、动画事件命中判定
    ├── PlayerBow.cs          # 弓箭瞄准与发射
    ├── PlayerHealth.cs        # 玩家生命值、受伤、治疗技能
    ├── Arrow.cs               # 箭矢飞行、碰撞、命中附着
    ├── EnemyMove.cs          # 敌人 Idle / move / Attack 状态机
    ├── EnemyCombat.cs        # 敌人攻击范围判定与扣血击退
    ├── EnemyHealth.cs        # 敌人生命值、死亡经验广播
    ├── EnemyKnockback.cs     # 敌人受击击退协程
    ├── FindBox.cs             # 敌人感知玩家的独立触发器
    └── FloorTransition.cs            # 上楼场景：边界碰撞与渲染层级切换
```

---

## 🧩 架构与实现亮点

### 1. 事件驱动的系统解耦

跨模块交互不直接硬耦合，而是通过 `static event` + `OnEnable / OnDisable` 订阅退订完成，避免空引用与重复监听：

| 事件 | 发布者 | 订阅者 | 作用 |
| :--- | :--- | :--- | :--- |
| `OnItemLooted` | `Loot` | `InventoryManager` | 地面拾取 → 入包 |
| `OnEnemyDefeated` | `EnemyHealth` | `ExpManager.GainExp` | 击杀敌人 → 获得经验 |
| `OnLevelUp` | `ExpManager` | `SkillTreeManager` | 升级 → 发放技能点 |
| `OnAbilityPOintSpent` | `SkillSlot` | `SkillTreeManager` / `SkillManager` | 加点 → 扣点 + 属性生效 |
| `OnSkillMaxed` | `SkillSlot` | `SkillTreeManager` | 技能满级 → 解锁后继技能 |
| `shopChanged` | `ShopOpen` | `InventoryInput` | 商店开关 → 切换数字键行为（使用 / 出售） |

```mermaid
flowchart LR
    L["Loot<br/>地面掉落"] -->|OnItemLooted| IM["InventoryManager<br/>背包数据"]
    II["InventoryInput<br/>数字键分发"] -->|使用 / 出售| IM
    II -->|Tab + 数字| ID["InventoryDropper<br/>丢弃生成 Loot"]
    ID -.->|生成| L
    SM["ShopManager<br/>买卖"] -->|金币 / 加物品| IM
    IM -->|ApplyItem| UI["UseItem<br/>属性与限时增益"]
    UI -->|数值变更| ST["StarsManager<br/>全局数值中心"]

    EH["EnemyHealth<br/>敌人死亡"] -->|OnEnemyDefeated| EM["ExpManager<br/>经验 / 升级"]
    EM -->|OnLevelUp| STM["SkillTreeManager<br/>技能点"]
    STM --> SS["SkillSlot<br/>前置 / 等级"]
    SS -->|OnAbilityPOintSpent| SKM["SkillManager<br/>技能效果"]
    SKM -->|数值变更| ST
```

### 2. ScriptableObject 数据驱动

`ItemSo` 与 `SkillSo` 将数值与表现配置从逻辑中剥离：

- **道具**：名称、图标、多行描述、是否金币、堆叠上限、售价、6 项属性加成（最大生命 / 当前生命 / 移速 / 攻击力 / 攻击冷却减免 / 持续时间）
- **技能**：技能名、最大等级、图标；`SkillManager` 依据技能名映射到对应属性成长

新增道具或技能只需在 Inspector 创建资产，无需修改任何脚本。

### 3. 单例数值中心

`StarsManager` 与 `InventoryManager` 采用懒汉式单例并在重复实例时自动销毁，集中管理玩家战斗参数、当前生命、移速、技能治疗量以及背包数据；所有 UI 面板通过单例实时刷新，避免数据多份不同步。

### 4. 有限状态机 + 动画事件

- `EnemyMove` 定义 `Idle / move / Attack` 三态，由子物体 `FindBox` 的独立触发器检测玩家，进入攻击距离后切换状态并由动画事件 `AttackEnd` 解除攻击锁定
- `PlayerCombat` 通过动画事件 `AttackHitEvent` 在挥砍动画的指定帧做 `OverlapCircleAll` 范围判定，保证伤害与视觉同步
- 命中统一走「扣血 + 击退协程」：`EnemyKnockback` / `PlayerMove.Knockback` 临时禁用移动脚本、施加冲量、等待硬直后恢复

### 5. 背包职责分离

按 MVC 思路拆成三个通过 `[RequireComponent]` 协作的组件：

- `InventoryManager`：只管数据存储、堆叠、拾取与使用情况
- `InventoryInput`：只管按键分发，根据商店是否打开决定「使用 / 出售 / 丢弃」
- `InventoryDropper`：只管丢弃与地面掉落物生成

### 6. 细节与边界处理

- **丢弃不丢物**：先生成地面掉落物、再从槽位扣减；生成失败（找不到玩家）直接中止
- **复刻掉落物结构**：动态生成的 `Loot` 复刻原场景动画绑定的 `Circle` 子物体局部坐标与碰撞体偏移，保证拾取动画和判定区不错位
- **拾取延迟**：丢弃物 1 秒内不可捡，避免站在原地立刻捡回
- **满包不吞物**：`Loot` 在 `OnTriggerStay2D` 持续重试，背包腾出格子后原地即可拾取
- **空槽清理**：物品用完时清空 sprite 并隐藏图标，防止残留旧图标
- **防御性校验**：`CanAddItem` 先于 `AddItem`、购买前校验金币与容量、`Awake` 自动补齐缺失组件

### 7. 命名规范与 Unity 序列化兼容

- 类名与文件名统一为 `PascalCase`，每个脚本的文件名与其主类名严格一致
- 方法名与私有字段按 C# 惯例统一；`Attack` / `AttackHitEvent` / `AttackEnd` 等方法由 Animator 动画事件按字符串绑定，保留原名以免破坏动画配置
- 对已在场景中序列化的字段（如 `HealAmount`、`HealCooldown`、`StatSlots`、`LaunchPoint`、`DetectionBox`、`VerticalBoundaryColliders`、`playerCombat` 等）使用 `[FormerlySerializedAs]` 标注旧字段名，重命名后可平滑读取旧场景与预制体上的 Inspector 数据，不丢失引用
- 注释只保留设计意图、数据契约与边界约束（如动画绑定路径、拾取延迟、满包不吞物），删除解释基础语法的冗余注释

---

## 🚀 接入说明

本仓库只提供 C# 脚本，要在 Unity 中使用需满足：

1. **环境与依赖**：Unity 2D 项目，导入 **TextMeshPro**（`TMPro`）、`UnityEngine.UI`，场景中具备 `EventSystem`。
2. **放入目录**：将 `Assets/Scenes/` 下四个目录整体拷贝到工程的 `Assets/Scenes/`（或任意目录，命名空间无强绑定）。
3. **Input Manager 配置**：
   - Axis：`Horizontal`、`Vertical`
   - Button：`slash`、`shoot`、`zhiliao`、`openShop`、`openSkill`、`openStats`
4. **场景约定**：
   - 玩家对象打上 `Player` Tag，并挂载 `Rigidbody2D`、`Animator`、`PlayerMove`、`PlayerCombat`、`PlayerHealth`、`PlayerBow`，并为弓箭设置发射点
   - 敌人挂 `Rigidbody2D`、`Animator`、`EnemyMove`、`EnemyCombat`、`EnemyHealth`、`EnemyKnockback`，子物体挂 `FindBox` 与 Trigger 碰撞器
   - 箭矢 Prefab 挂 `Arrow`，通过 Inspector 配置 `enemyLayer` / `obstacleLayer`
   - 全局数值与背包各挂载一份 `StarsManager` / `InventoryManager`，通过 Inspector 关联 UI 引用
5. **数据资产**：在 Project 面板右键创建 `Inventory/Item`（`ItemSo`）与 `SkillTree/Skill`（`SkillSo`）资产，填入数值后拖入对应槽位与商店列表。

---

## 👤 作者

**Hh20250731** · [GitHub 主页](https://github.com/Hh20250731)

本项目为个人学习与作品展示用途，欢迎交流指正。

---

<div align="center">

⭐ 如果这份代码对你有帮助，欢迎点个 Star

</div>
