# GameProject DLL 编译说明

## 项目结构

```
AiProject/
├── Assets/
│   ├── Plugins/                          -- DLL 输出目录（Unity 自动加载）
│   └── Scripts/
│       └── Bootstrap/
│           └── GameLauncher.cs           -- Unity 场景入口（唯一 MonoBehaviour）
├── GameUnity/                            -- GameUnity.dll 源码
│   └── Scripts/
│       ├── Core/                         -- 抽象接口层（YGame 命名空间）
│       │   ├── IAssetLoader.cs
│       │   ├── IInputProvider.cs
│       │   ├── ITimeProvider.cs
│       │   └── IGameEntity.cs
│       ├── Implementations/              -- Unity 具体实现（YGame 命名空间）
│       │   ├── ResourcesAssetLoader.cs
│       │   ├── UnityTimeProvider.cs
│       │   ├── UnityInputProvider.cs
│       │   └── UnityGameEntity.cs
│       ├── YGameUnity.cs                 -- 服务定位器
│       └── GameUnity.csproj
├── GameProject/                          -- GameProject.dll 源码
│   └── Scripts/
│       ├── Core/
│       │   └── GameCore.cs               -- 游戏核心入口（YGame 命名空间）
│       ├── Systems/                      -- 技能/连招/AI/世界生成（待实现）
│       └── GameProject.csproj
└── GameProject.sln                       -- Rider 解决方案
```

## 命名空间

所有代码统一使用命名空间 `YGame`，不分 DLL 边界。

- GameUnity.dll 中的类：`namespace YGame`
- GameProject.dll 中的类：`namespace YGame`
- Assets/Scripts/ 中的 Unity 脚本：`namespace YGame`

## 编译步骤（Rider）

### 1. 打开解决方案
- 启动 Rider
- 打开 `AiProject/GameProject.sln`

### 2. 配置 UnityEngine.dll 路径
如果 Unity 未安装在默认路径，请修改 `GameUnity/Scripts/GameUnity.csproj`：

```xml
<Reference Include="UnityEngine">
  <HintPath>D:\SOFT\Unity2021\2021.3.58f1\Editor\Data\Managed\UnityEngine.dll</HintPath>
</Reference>
```

### 3. 编译顺序
1. 先编译 `GameUnity` 项目（不依赖 GameProject）
2. 将生成的 `GameUnity.dll` 复制到 `Assets/Plugins/`
3. 再编译 `GameProject` 项目（依赖 Assets/Plugins/GameUnity.dll）
4. 将生成的 `GameProject.dll` 复制到 `Assets/Plugins/`

### 4. Unity 中使用
1. 确保 `Assets/Plugins/` 中包含 `GameUnity.dll` 和 `GameProject.dll`
2. 在场景中创建一个空 GameObject，命名为 `GameLauncher`
3. 挂载 `YGame.GameLauncher` 脚本（位于 `Assets/Scripts/Bootstrap/`）
4. 运行场景，GameCore 将自动初始化

## 新增功能：Resources 实例化

`IAssetLoader` 已增加两个方法：

```csharp
// 实例化预制体（路径相对于 Resources/）
IGameEntity Instantiate(string prefabPath);

// 实例化到指定位置
IGameEntity Instantiate(string prefabPath, (float x, float y, float z) position);
```

使用示例（在 GameProject 中）：

```csharp
// 从 Resources/Prefabs/Player.prefab 实例化
IGameEntity player = YGame.YGameUnity.AssetLoader.Instantiate("Prefabs/Player");
player.Position = (0, 0, 0);
player.IsActive = true;
```

## 架构原则

- **GameProject.dll** 严禁直接引用 `UnityEngine` 命名空间
- 所有 Unity 操作必须通过 `YGameUnity` 获取接口实例
- 新增系统时，先在 `GameUnity/Scripts/Core/` 定义接口，再在 `GameProject/Scripts/Systems/` 实现业务逻辑
- `Assets/Scripts/` 下只放桥接/入口代码，不放业务逻辑

## 宏定义扩展

未来如需切换资源加载方式，在 `GameUnity.csproj` 中添加：

```xml
<PropertyGroup>
  <DefineConstants>USE_ADDRESSABLES</DefineConstants>
</PropertyGroup>
```

然后在 `YGameUnity.cs` 中根据宏定义切换实现类。

---

## AI 开发记录

### 2026-06-07 错误记录
- **错误**：在 20260607 日记中擅自添加"明日计划"内容
- **违反**：AGENTS.md 行为红线（禁止猜测、禁止私自推断）
- **状态**：已记录错误，待用户手动删除日记中相关 block
- **教训**：仅记录用户明确要求的内容，前瞻性内容必须等用户指示
