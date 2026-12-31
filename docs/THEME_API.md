# SD Scene Browser 主题扩展接口（ThemeApi）

`KK_SceneBrowser.dll` 从 v1.4.1 起公开 `KK_SceneBrowser.ThemeApi`，允许独立的 BepInEx 插件 DLL 注册自定义主题，并在「设置 → 主题」中供用户切换。默认界面始终是内置主题，未安装任何主题插件时行为不变。

## 基本结构

主题按「**主题组 → 配色变体**」两级组织，与设置窗口一致：

- 顶层主题组顺序：`默认主题` → 插件注册的各个主题组（如 `终末地主题`）→ 其他主题组
- 选中带多个配色的主题组后，设置窗口会出现「配色：xxx ▾」下拉，列出该组的全部变体
- 主题组及变体选择写入配置 `BepInEx\config\kk.scene.browser.cfg`：
  - `UI / Theme group`（默认 `默认主题`）
  - `UI / Theme variant`（默认空）
- 切换主题后立即重建已打开的界面，并保留白天 / 夜晚开关状态（分别对应 `Palette.Light` 与 `Palette.Dark`）

## 公开 API

命名空间：`KK_SceneBrowser`，类：`public static class ThemeApi`（定义见 `src/KK_SceneBrowser/ThemeApi.cs`）。

### `Palette` 色板

| 字段 | 用途 |
|---|---|
| `Window` / `Page` | 背景遮罩 / 主面板底色 |
| `Surface` / `SurfaceAlt` | 卡片表面 / 选中卡片 |
| `Sunken` | 网格工作区凹底 |
| `Field` / `Hover` | 输入框、控件底 / 悬停态、侧栏选中 |
| `Border` / `BorderSoft` | 主描边 / 弱分隔线 |
| `Text` / `TextSub` / `TextDim` | 正文 / 次要文字 / 弱化文字 |
| `Accent` / `AccentSoft` / `AccentLine` | 强调色 / 强调色半透明底 / 强调色边线 |
| `Green` / `GreenSoft` | 成功 / 成功半透明底 |
| `Gold` | 版本角标、KK 标签 |
| `Danger` | 危险操作 |
| `ThumbBg` | 缩略图占位底 |
| `OnAccent` | **强调色背景上的文字色**。信号黄等浅亮强调色必须配深色（如 `new Color(0.07f, 0.07f, 0.06f, 1f)`），否则白字看不清 |
| `RadiusPanel` / `RadiusCard` / `RadiusItem` / `RadiusChip` | 面板 / 卡片 / 行 / 按钮圆角半径（正值；Endfield 风格用 2~4） |

便捷构造：

```csharp
public static Palette Make(
    Color bg, Color panel, Color track, Color line, Color ink, Color muted,
    Color key, Color danger, Color success, Color warning, bool dark)
```

由背景、面板、轨道、线条、正文、次要字、强调色、危险色、成功色、警告色推导出整套色板（含 `OnAccent`、圆角与半透明变体）。

### `ThemeVariant` / `ThemeGroup`

```csharp
public struct ThemeVariant
{
    public string Name;      // 下拉里显示的名称，如「信号黄」
    public Palette Dark;     // 夜晚配色
    public Palette Light;    // 白天配色
}

public struct ThemeGroup
{
    public string Name;              // 顶层主题组名称，不能为「默认主题」
    public ThemeVariant[] Variants;  // 至少一个变体
    public bool CutCorner;           // true=右下 7px 切角卡片（替代圆角）
    public bool EndfieldDecor;       // true=启用 Endfield 界面组件（见下）
    public bool BaDecor;             // true=启用 BA（蔚蓝档案）界面组件（见下）
}
```

### 方法

| 方法 | 说明 |
|---|---|
| `RegisterGroup(ThemeGroup group)` | 注册或替换一个主题组；同名则覆盖，若当前正选中该组会立即刷新 |
| `UnregisterGroup(string name)` | 注销主题组；若当前正选中该组则回退 `默认主题` |
| `HasGroup(string name)` | 判断主题组是否已注册（`默认主题` 恒为 true） |
| `GroupNames()` | 返回 `默认主题` + 已注册组名，顺序即设置窗口轮换顺序 |
| `VariantNames(string groupName)` | 返回某组全部配色名 |
| `ActiveVariantIndex()` | 当前变体在组内的下标 |
| `Restore(string group, string variant)` | 恢复持久化选择；组未注册时保持默认主题 |
| `UseGroup(string groupName)` | 切换到主题组（选其首个变体） |
| `UseVariant(string groupName, string variantName)` | 切换到指定组的指定变体 |
| `CycleGroup()` | 切换到下一个顶层主题组，返回组名 |
| `RefreshUi()` | 按当前色板重建界面 |

## 最小示例

```csharp
using BepInEx;
using KK_SceneBrowser;
using UnityEngine;

[BepInPlugin("my.scene.browser.theme", "My Theme", "1.0.0")]
public class MyThemePlugin : BaseUnityPlugin
{
    private const string Group = "我的主题";

    private void Awake()
    {
        var dark = ThemeApi.Palette.Make(
            Hex("#141414"), Hex("#202020"), Hex("#333333"), Hex("#3B3B3B"),
            Hex("#F2F2F2"), Hex("#A1A1A1"), Hex("#FFFA00"),
            Hex("#FF9487"), Hex("#54E699"), Hex("#FFA061"), true);
        var light = ThemeApi.Palette.Make(
            Hex("#F4F4F2"), Hex("#FFFFFF"), Hex("#E6E6E1"), Hex("#D9D9D6"),
            Hex("#161616"), Hex("#5C5C5C"), Hex("#C99700"),
            Hex("#AA3025"), Hex("#006539"), Hex("#994200"), false);

        ThemeApi.RegisterGroup(new ThemeApi.ThemeGroup
        {
            Name = Group,
            Variants = new[]
            {
                new ThemeApi.ThemeVariant { Name = "信号黄", Dark = dark, Light = light }
            },
            CutCorner = true,
            EndfieldDecor = true
        });

        // 恢复上次持久化选择（通常保持「默认主题」即可，由用户在设置里切换）
        ThemeApi.Restore(SceneBrowserPlugin.GetThemeGroup(), SceneBrowserPlugin.GetThemeVariant());
    }

    private void OnDestroy()
    {
        ThemeApi.UnregisterGroup(Group);
    }

    private static Color Hex(string s)
    {
        return new Color32(
            byte.Parse(s.Substring(1, 2), System.Globalization.NumberStyles.HexNumber),
            byte.Parse(s.Substring(3, 2), System.Globalization.NumberStyles.HexNumber),
            byte.Parse(s.Substring(5, 2), System.Globalization.NumberStyles.HexNumber), 255);
    }
}
```

## `EndfieldDecor` 附带的界面组件

`ThemeGroup.EndfieldDecor = true` 时，除配色和切角外还会启用以下组件（实现见 `src/KK_SceneBrowser/EndfieldDecor.cs`，移植自 Endfield-frontend-style）：

| 组件 | 对应前端样式 | 位置 |
|---|---|---|
| 40px 工程网格底纹 | `.ef-grid` | 卡片网格工作区 |
| 顶沿 3px 信号黄短细带 + 标尺条 | `.ef-strip` / `.ef-ruler` | 主面板顶部 |
| 斜纹等待条 + 1.3s 扫描块 + 5% 分段仪表 | `.ef-wait` / `.ef-meter` | 索引扫描时显示在网格下方 |
| 38px 直角取景角标 | `.ef-frame` / `bracket.svg` | 网格工作区与卡片详情预览 |
| 按钮悬停擦除（强调色底 + 深色字） | `.ef-btn:hover` | 普通按钮（主按钮 / 危险按钮不覆盖） |

关闭 `EndfieldDecor` 则只应用配色与切角；切回「默认主题」时以上组件全部撤除。

### `BaDecor` 附带的界面组件

`ThemeGroup.BaDecor = true` 时启用 BA（蔚蓝档案）风格组件（实现见 `src/KK_SceneBrowser/BaDecor.cs`，移植自 ba-frontend-style-main）：

| 组件 | 对应前端样式 | 位置 |
|---|---|---|
| 顶栏浅蓝底 + 3px 青色顶沿 + 4px 黄色标题下划线 | `.ba-topbar` / `.ba-heading::after` | 主面板顶部 |
| 8px 青色左斜边 + 左下浅蓝三角 | `.ba-card::after` / `card-foot.svg` | 网格工作区、详情预览 |
| 按钮斜切高光与悬停浅蓝反馈 | `.ba-button:hover` / `::after` | 普通按钮 |
| 蓝色进度条（浅灰轨 + 青蓝填充 + 斜向扫光） | `.ba-progress` | 索引扫描时 |

参考实现：`src/KK_SceneBrowser.BATheme/BAThemePlugin.cs` 与 `tools/build-ba-theme.ps1`，注册主题组「蔚蓝档案主题」，含「青蓝 / 黄 / 浅蓝」三种配色。

## 编译与加载顺序

- 主题 DLL 引用 `KK_SceneBrowser.dll`、`BepInEx.dll`、`UnityEngine.dll`（不需要引用 `UnityEngine.UI.dll`）。
- 参考实现：`src/KK_SceneBrowser.EndfieldTheme/EndfieldThemePlugin.cs`，构建脚本 `tools/build-theme.ps1`（把 `assets/tokens.json` 作为嵌入资源打包进 DLL）。
- 部署位置：与 `KK_SceneBrowser.dll` 同目录（当前为 `BepInEx\plugins\KK_SceneBrowser\`）。
- 加载顺序无关：无论主题插件先于还是后于 `KK_SceneBrowser` 的 `Awake`，`RegisterGroup` 与 `Restore` 都能正确生效；插件禁用 / 卸载时调用 `UnregisterGroup` 会自动回退内置主题。
