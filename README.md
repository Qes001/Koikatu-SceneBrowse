<h1 align="center">SD卡管理器</h1>

<p align="center">SD Scene Browser v1.4.1 · <a href="README.en.md">English</a></p>

Koikatsu（CharaStudio）/ Koikatsu Sunshine 场景卡浏览器。用自绘的卡片网格替换「设置 → 读取数据 → 场景卡」原生面板，支持递归扫描、作者目录树、搜索、排序筛选、收藏、自定义分类与数据备份，界面支持中英文和白天/夜晚双主题。

> **通用版本**：同一份 `KK_SceneBrowser.dll` 同时支持 Koikatsu 与 Koikatsu Sunshine（KKS），无需区分版本。PNG 解码已做双引擎兼容（KK 走 `Texture2D.LoadImage`，KKS 自动切到 `ImageConversion.LoadImage`）。

## 界面

- **标题栏（两行）**：上行是标题 `SD Scene Browser v1.4.1`、索引状态（`已索引 N 张`）和 `×` 关闭；下行左侧是当前路径/目录统计，右侧依次是 `语言`、`主题`、`设置`、`帮助` 四个按钮，右边缘与关闭按钮对齐。
- **帮助窗口**：点击 `帮助` 打开用法与注意事项说明（首次使用建议先看）。
- **设置窗口**：
  - 功能开关：`兼容模式`、`覆盖确认`、`叠加筛选`（开=旧版点目录仍叠加收藏/分类筛选，关=新版点目录自动清除收藏/分类）、`更新索引`
  - 数据备份：`导出数据`、`导入数据`、`打开目录`（打开 `BepInEx\config`）
- **筛选条**：上排左侧是搜索框（名字 / 作者模式 + 一键清空）与缩略图列数滑杆（4~10 列），右侧是排序键、升降序与批量按钮（`全选 / 本页全选 / 取消`）；下排是筛选 chip（全部 / ★收藏 / 最近 / 版本 / 大小 / 时长 / 分类）。
- **左侧**：作者 / 目录树，逐级展开，行尾显示卡数；悬浮青绿下划线，选中项青绿高亮；**双击目录行在资源管理器中打开该文件夹**。
- **中间**：卡片网格（缩略图 + 卡名 + 大小/对象/目录），悬浮时青绿描边渐入渐隐，选中/批量勾选时显示青绿 overlay；右侧有滚动条与页码跳转。
- **右侧**：详情卡（预览、元数据、完整路径、同目录张数、读取/导入/收藏）。
- **底栏**：当前选中 / 批量数量提示与「当前页 / 总数」统计。

<p align="center">
  <img src="docs/images/ui-grid.png" width="880" alt="卡片网格界面">
</p>

## 功能

### 扫描与列表
- 递归扫描 `UserData\studio\scene`，顶层目录名即作者名
- 网格 4~10 列滑杆调列数，滚轮 / 拖动滚动条连续滚动
- 重新打开面板时比对根目录修改时间与 PNG 数量，有变化才重扫
- 记住上次浏览的作者 / 子目录与滚动位置

### 排序、筛选、搜索
- 排序：修改时间 / 创建日期 / 名称 / 大小 / 版本 / 时长，方向可切换
- 筛选可叠加：版本、大小、时长；开关型：收藏、最近
- 自定义时长区间支持 `15-45`、`20-`、`-40`、`30`（全角符号、波浪号、「到」「秒」均可）
- 搜索分 `名字`（匹配卡名）与 `作者`（匹配作者 / 目录 / 子目录）两种模式，不区分英文大小写

### 卡片操作
- **单击卡片**弹出菜单：读取、导入、卡片详情、加入/取消收藏、分类操作、删除
  - 普通视图为 `加入分类`；在分类视图内为 `移动到其他分类`（加入目标并从原分类移除），并额外显示 `移出「分类名」`
- **右键卡片**：只看这个作者、打开所在文件夹、复制卡名、复制完整路径；批量模式下为整批操作
- **双击卡片**直接读取；删除卡片走回收站（`SHFileOperation` + `FOF_ALLOWUNDO`），并二次确认
- 菜单项点击后立即销毁菜单，不播收起动画

### 收藏与分类
- 收藏与分类按文件路径持久化，一张卡可属于多个分类，不改动磁盘文件
- 分类窗口「指定分类项目」：左侧为可滚动分类列表（状态点、分类名、`分类内 N 张 · 已含选中 x/y`），右侧竖排按钮从上到下为：
  1. `加入`（或分类视图移动时的 `移动`）
  2. `移出`（把当前卡片从选中分类移出）
  3. `新建分类`（不会跳转到新分类的空视图）
  4. `重命名`（重命名选中分类）
  5. `删除`（删除整个分类，带二次确认；不会删除分类内的场景卡，也不会关闭分类窗口）
- 操作后左栏底部显示即时反馈（如「已加入分类：xxx」）
- 批量模式：`Ctrl+点击` 多选、`Shift+点击` 范围选择、`Esc` 退出；底栏提供 `全选 / 本页全选 / 取消`
- 最近加载：内存内最多 40 条

### 版本与拦截
- 默认按当前运行的游戏自动筛选版本（KK → 1.0.x，KKS → 1.1.x），跨版本读取弹二次确认
- `兼容模式：开` 一键关掉全部拦截：不弹版本不匹配确认、版本筛选回到「全部」，读取行为与原生面板一致。多个整合包或 KK / KKS 混用时打开即可
- `覆盖确认` 控制「覆盖数据」是否先弹二次确认

### 数据备份（v1.4 新增）
- 设置窗口可一键导出/导入备份文件 `BepInEx\config\kk.scene.browser.backup.txt`
- 备份内容包含：语言、主题、兼容模式、覆盖确认、列数、递归扫描、按作者保存、收藏列表、全部分类及其路径
- 可用于换机/重装防丢失，或分享收藏与分类给他人；`打开目录` 直接定位备份文件所在文件夹

### 其它
- 工作室「保存数据」下增加「覆盖数据」，把当前场景写回刚读取的卡
- 保存场景卡时默认存进最后读取那张卡的作者目录（可关）
- 缩略图后台解码、每帧限额、LRU 缓存；索引缓存 `kk.scene.browser.index.txt` 只重新解析变化过的卡
- 弹层统一圆角描边卡片 + 青绿主按钮，出现/消失带缩放动画，跟随主题

## 安装

1. 把 `KK_SceneBrowser.dll` 放进 `<游戏根目录>\BepInEx\plugins\`
2. 启动 `CharaStudio.exe`，打开「设置 → 读取数据 → 场景卡」
3. 生效确认：`BepInEx\LogOutput.log` 中出现 `KK Scene Browser` 加载信息

只在 `CharaStudio.exe` 内加载，需要 BepInEx 5.4.x（x64）。KK 与 KKS 装同一份 DLL 即可。

## 快捷键

| 按键 | 作用 |
|---|---|
| `↑` `↓` `←` `→` | 网格内移动选中 |
| `PageUp` / `PageDown` | 翻三行 |
| `Home` / `End` | 首张 / 末张 |
| `Enter` | 读取选中卡 |
| `Ctrl+点击` / `Shift+点击` | 多选 / 范围选择 |
| `Esc` | 依次关闭弹层 / 退出批量 / 清空搜索 / 关闭面板 |

## 数据与配置

`BepInEx\config\` 下纯文本，删除即重置：

| 文件 | 内容 |
|---|---|
| `kk.scene.browser.favs.txt` | 收藏 |
| `kk.scene.browser.collections.txt` | 分类库（`#分类名` + 逐行路径） |
| `kk.scene.browser.state.txt` | 上次浏览位置、时长档位、自定义区间 |
| `kk.scene.browser.index.txt` | 索引缓存（版本 / 对象数 / 时长） |
| `kk.scene.browser.backup.txt` | 设置 + 收藏 + 分类的导出/导入备份 |

`kk.scene.browser.cfg`：

| 键 | 默认 | 说明 |
|---|---|---|
| `General / Enabled` | true | 总开关 |
| `General / Recursive scan` | true | 递归扫描 |
| `General / Compatibility mode (no blocking)` | false | 兼容模式（设置窗口开关同步） |
| `General / Keep double filter on folder click` | false | 叠加筛选：开=旧版点目录叠加收藏/分类筛选，关=新版点目录清除收藏/分类（设置窗口同步） |
| `Performance / Thumbnail budget per frame (ms)` | 6 | 每帧解码缩略图的时间上限 |
| `UI / Grid columns` | 4 | 每行卡片数（4~10） |
| `UI / Hide BrowserFolders bottom menu` | true | 面板打开时隐藏 BrowserFolders 底部按钮条 |
| `UI / Hide native scene panel` | true | 面板打开时隐藏原生场景卡面板 |
| `UI / Light theme` | false | 白天（浅色）配色（标题栏开关同步） |
| `UI / Language` | zh | 界面语言：`zh` / `en`（标题栏开关同步） |
| `Save / Save scene to current author folder` | true | 存卡到当前作者目录 |
| `Save / Confirm before overwrite` | true | 覆盖数据前二次确认（设置窗口开关同步） |

## 从源码编译

仓库不含游戏程序集，脚本直接用内置 Roslyn（`_tools\roslyn`）对着游戏的 Managed / BepInEx 程序集编译，无需 .NET SDK：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\build.ps1 -Deploy
```

- 默认游戏目录 `E:\game\GDAkk\Koikatu`，用 `-GameRoot "<游戏根目录>"` 改
- 产物 `out\KK_SceneBrowser.dll`（含 `.pdb`）；`-Deploy` 会备份并复制到 `BepInEx\plugins\`

```
src\KK_SceneBrowser\      Koikatsu 版源码
  SceneBrowserPlugin.cs   主逻辑 + 全部界面构建
  UiTheme.cs              色板 + 运行时圆角九宫格贴图
  UiLang.cs               中 / 英文界面文案对照表
  SceneBrowserImGui.cs    IMGUI 悬浮窗实现（保留备用，默认关闭）
  PngAssist.cs            PNG 尾部元数据读取
  CellClick.cs / ScrollCatcher.cs / ScrollTrackDrag.cs / SliderDrag.cs
tools\build.ps1           编译 + 可选部署
```

`_tools\roslyn\`（csc.exe）、`_decompiled\`（本地反编译参考）和 `out\` 构建产物不入库；从源码编译前请把 Roslyn 放到 `_tools\roslyn\`，或改用 .NET SDK 的 csc。

## 主题插件扩展

安装独立的主题插件 DLL 后，可在「设置 → 主题」中选择主题组（默认主题 / 终末地主题等），带多种配色的主题组通过「配色 ▾」下拉切换。第三方主题 DLL 的接入方式见 [THEME_API.md](docs/THEME_API.md)；参考实现为 `src/KK_SceneBrowser.EndfieldTheme`。

## 已知限制

- 只在 `CharaStudio.exe` 加载
- 版本 / 对象数 / 时长来自 PNG 尾部元数据，缺数据的卡不显示这几项，也不参与相应筛选
- 默认只列当前版本的卡；跨版本读取需打开 `兼容模式`
- 「覆盖数据」需先读取过一张卡
- 收藏与分类按路径记录，卡移动/改名后条目失效
- 与 XUnity.AutoTranslator 共存时跳过本插件界面文本

## 更新记录

**v1.4.1**
- 新增主题扩展接口 `ThemeApi`（详见 [THEME_API.md](docs/THEME_API.md)）与独立主题插件 `KK_SceneBrowser.EndfieldTheme.dll`：默认保持内置主题，安装主题 DLL 后在「设置 → 主题」切换主题组，终末地主题通过下拉选择「信号黄 / 工业金 / 暖橙」
- 终末地主题除配色外还移植了工程网格、顶沿信号条与标尺、斜纹加载条与分段仪表、预览角标、按钮悬停擦除等界面组件
- 设置窗口 4 个功能开关改为 2×2 布局并修正英文文字宽度；切换主题原地刷新、不关闭设置窗口
- 非默认主题禁用顶栏白天/夜晚按钮，明暗由主题方案自带色板控制；强调色底统一使用深色文字
- 修复左侧目录悬浮下划线离开后残留小点、悬浮色不跟随主题等问题
- 同步 BepInEx 元数据与内部版本号为 1.4.1

**v1.4**
- 标题栏改为两行：上行标题/索引状态/关闭，下行路径与「语言 / 主题 / 设置 / 帮助」按钮，右边缘与关闭按钮对齐
- 新增「帮助」窗口，集中展示插件用法与注意事项
- 新增「设置」窗口，收纳兼容模式、覆盖确认、更新索引，并提供设置 + 收藏 + 分类的导出/导入备份与打开备份目录
- 分类窗口重做为「左侧可滚动分类列表 + 右侧竖排操作」，区分「移出（卡片移出分类）」与「删除（删除整个分类，带二次确认）」，新建分类不跳转空视图，操作有即时反馈
- 弹窗统一边框并加入缩放动画；菜单点击后立即销毁；分类/重命名/删除后窗口不再意外关闭
- 新增「叠加筛选」开关（默认关）：点击左侧作者/目录自动清除收藏/分类筛选，避免双重筛选导致空列表；开启可恢复旧版行为
- 修复多处文字溢出、错位与英文按钮截断问题

**v1.3.2 / v1.3.1 / v1.3 / v1.2 / v1.1**
- 历史版本记录详见 Git 提交历史
