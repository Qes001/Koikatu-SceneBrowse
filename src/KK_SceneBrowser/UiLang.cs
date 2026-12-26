using System.Collections.Generic;

namespace KK_SceneBrowser
{
	/// <summary>
	/// 界面语言切换：以原中文文案为键，英文模式下查表替换，中文模式原样返回。
	/// </summary>
	internal static class UiLang
	{
		internal enum Lang
		{
			Zh,
			En
		}

		internal static Lang Current { get; private set; } = Lang.Zh;

		internal static string Code => Current == Lang.En ? "en" : "zh";

		internal static void Set(string code)
		{
			Current = string.Equals(code, "en", System.StringComparison.OrdinalIgnoreCase) ? Lang.En : Lang.Zh;
		}

		internal static void Toggle()
		{
			Current = Current == Lang.Zh ? Lang.En : Lang.Zh;
		}

		internal static string T(string zh)
		{
			if (Current == Lang.Zh || string.IsNullOrEmpty(zh)) return zh;
			string en;
			return En.TryGetValue(zh, out en) ? en : zh;
		}

		private static readonly Dictionary<string, string> En = new Dictionary<string, string>
		{
			// 标题栏 / 右上角开关
			{ "SD卡管理器 <size=13><color=#74869A>v", "SD Card Manager <size=13><color=#74869A>v" },
			{ "更新索引", "Refresh Index" },
			{ "兼容模式：开", "Compat: ON" },
			{ "兼容模式：关", "Compat: OFF" },
			{ "覆盖确认：开", "Confirm: ON" },
			{ "覆盖确认：关", "Confirm: OFF" },
			{ "覆盖前二次确认：开", "Confirm: ON" },
			{ "覆盖前二次确认：关", "Confirm: OFF" },
			{ "主题：白天", "Theme: Light" },
			{ "主题：夜晚", "Theme: Dark" },
			{ "覆盖数据", "Overwrite Data" },

			// 路径 / 状态 / 计数
			{ "未分类", "Unsorted" },
			{ "scene 根", "scene root" },
			{ " 张", " cards" },
			{ " 个目录   ·   ", " folders   ·   " },
			{ " 张   ·   ", " cards   ·   " },
			{ "   ·   存卡 → ", "   ·   Save to → " },
			{ " 张  ·  Esc 关闭", " cards  ·  Esc to close" },
			{ "搜索「", "Search \"" },
			{ "」  ", "\"  " },
			{ "已索引 ", "Indexed " },
			{ "索引中  ", "Indexing  " },
			{ "  ·  ", "  ·  " },
			{ " 对象", " objects" },
			{ " 个", " items" },
			{ " 分 ", " min " },
			{ " 秒", " s" },

			// 卡片信息
			{ "KKS 场景卡 · 本作无法读取", "KKS scene card · Incompatible" },
			{ "KKS 场景卡", "KKS card" },
			{ "KK 场景卡", "KK card" },
			{ "解析中…", "Parsing…" },
			{ "未知", "Unknown" },
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>同目录 ", "<color=#FFFFFF00><size=1>\u180e</size></color>Same Folder: " },
			{ "同目录 0 张", "Same Folder: 0" },
			{ "★ 已收藏", "★ Favorited" },
			{ "★ 收藏", "★ Favorite" },

			// 侧栏 / 筛选条 / 搜索
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>作者 / 目录", "<color=#FFFFFF00><size=1>\u180e</size></color>Authors / Folders" },
			{ "全部作者", "All Authors" },
			{ "（根目录）", "(Root)" },
			{ "作者", "Author" },
			{ "缩略图", "Thumbs" },
			{ "创建日期 ↓", "Created ↓" },
			{ "未选择", "None" },
			{ "未选择卡片", "No card selected" },
			{ "全选", "Select All" },
			{ "本页全选", "Page All" },
			{ "取消", "Cancel" },
			{ "搜索", "Search" },
			{ "名字  ▼", "Name  ▼" },
			{ "作者  ▼", "Author  ▼" },
			{ "卡名", "Card name" },
			{ "作者名", "Author name" },
			{ "输入卡名…", "Search card name…" },
			{ "输入作者名…", "Search author…" },
			{ " 列", " cols" },
			{ "名字", "Name" },
			{ "对象", "Objects" },
			{ "大小", "Size" },
			{ "时长", "Duration" },
			{ "创建", "Created" },
			{ "修改", "Modified" },
			{ "版本", "Version" },
			{ "类型", "Folder" },
			{ "读取此卡", "Load Scene" },
			{ "导入", "Import" },
			{ "全部", "All" },

			// 快捷筛选标签
			{ "最近", "Recent" },
			{ "版本：", "Version: " },
			{ "大小：", "Size: " },
			{ "时长：", "Duration: " },
			{ "分类：", "Collection: " },
			{ "全部 KKS", "All KKS" },
			{ "全部 KK", "All KK" },

			// 下拉菜单
			{ "修改时间", "Modified" },
			{ "创建日期", "Created" },
			{ "名称", "Name" },
			{ "全部版本", "All Versions" },
			{ "KKS（1.1.x）", "KKS (1.1.x)" },
			{ "KK（1.0.x）", "KK (1.0.x)" },
			{ "全部大小", "All Sizes" },
			{ "5–20MB", "5–20MB" },
			{ "20–50MB", "20–50MB" },
			{ "小    < 5 MB", "S    < 5 MB" },
			{ "中    5–20 MB", "M    5–20 MB" },
			{ "大    20–50 MB", "L    20–50 MB" },
			{ "特大  > 50 MB", "XL   > 50 MB" },
			{ "全部时长", "All Durations" },
			{ "< 10 秒", "< 10s" },
			{ "10–15 秒", "10–15s" },
			{ "15–30 秒", "15–30s" },
			{ "30–60 秒", "30–60s" },
			{ "> 60 秒", "> 60s" },
			{ "极短  < 10 秒", "Tiny  < 10s" },
			{ "短    10–15 秒", "Short  10–15s" },
			{ "中    15–30 秒", "Med    15–30s" },
			{ "长    30–60 秒", "Long   30–60s" },
			{ "超长  > 60 秒", "Epic   > 60s" },
			{ "自定义…（秒）", "Custom… (sec)" },
			{ "全部卡片", "All Cards" },
			{ "＋ 新建分类…", "+ New Collection…" },
			{ "自定义时长（秒）", "Custom duration (sec)" },
			{ "例：15-45  20-  -40", "e.g. 15-45  20-  -40" },
			{ "到", "to" },
			{ "秒", "sec" },
			{ "自定义", "Custom" },
			{ "跳到第几页", "Go to page" },

			// 分类库
			{ "新建分类", "New Collection" },
			{ "重命名分类", "Rename Collection" },
			{ "分类名…", "Collection name…" },
			{ "给选中的 ", "Assign collection to " },
			{ " 张卡指定收藏夹", " selected cards" },
			{ "给这张卡指定收藏夹", "Assign collection to this card" },
			{ "     共 ", "     Total " },
			{ "  ·  已选 ", "  ·  Selected " },
			{ "改", "Rename" },
			{ "删", "Del" },
			{ "加入", "Add" },
			{ "移动", "Move" },
			{ "移除", "Remove" },
			{ "关闭", "Close" },

			// 右键菜单
			{ "取消收藏  ", "Unfavorite  " },
			{ "加入收藏  ", "Favorite  " },
			{ "移出「", "Remove from \"" },
			{ "」", "\"" },
			{ "移入其它分类…  ", "Move to Collection…  " },
			{ "复制 ", "Copy " },
			{ " 个卡名", " card names" },
			{ " 条路径", " paths" },
			{ "只看这个作者", "Filter by this author" },
			{ "删除选中的 ", "Delete " },
			{ "打开所在文件夹", "Open Folder" },
			{ "复制卡名", "Copy Card Name" },
			{ "复制完整路径", "Copy Full Path" },
			{ "读取", "Load" },
			{ "卡片详情", "Card Details" },
			{ "取消收藏", "Unfavorite" },
			{ "加入收藏", "Favorite" },
			{ "移动到其他分类", "Move to Collection" },
			{ "加入分类", "Add to Collection" },
			{ "删除", "Delete" },

			// 弹窗 / 提示 / 加载
			{ "确定覆盖保存？", "Overwrite this scene?" },
			{ "\n原卡文件会被直接替换，且无法从本插件恢复", "\nThe original card will be replaced and cannot be recovered." },
			{ "原卡文件会被直接替换，且无法从本插件恢复", "The original card will be replaced and cannot be recovered." },
			{ "覆盖保存", "Overwrite" },
			{ "无法读取这张卡", "Cannot load this card" },
			{ "知道了", "OK" },
			{ "确定", "OK" },
			{ "确认", "Confirm" },
			{ "版本不匹配", "Version Mismatch" },
			{ "这是 KKS（1.1.x）场景卡，当前运行的是 Koikatsu。\n强行读取可能导致场景异常或卡死。\n可先用下面的在线工具把卡转成 KK 版：", "This is a KKS (1.1.x) scene card, but you are running Koikatsu.\nLoading it may break the scene or freeze Studio.\nConvert it with the tool below first:" },
			{ "SD KKStoKK：", "SD KKStoKK: " },
			{ "这是 Koikatsu（1.0.x）场景卡，当前运行的是 Koikatsu Sunshine。\n可能被场景保护插件拦截，或读取后出现异常，确定继续吗？", "This is a Koikatsu (1.0.x) scene card, but you are running Koikatsu Sunshine.\nIt may be blocked by scene protection or cause errors. Continue?" },
			{ "仍要读取", "Load Anyway" },
			{ "这张卡读取失败，场景可能缺少对应 mod，或卡版本与当前游戏不匹配。", "Failed to load this card: a required mod may be missing, or the card version does not match this game." },
			{ "读取没有开始：这张卡可能来自其他游戏版本，或被场景保护插件拦截。", "Loading did not start: this card may be from another game version or was blocked by a scene protection plugin." },
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>批量模式：点卡片勾选，Shift 连选，Esc 退出", "<color=#FFFFFF00><size=1>\u180e</size></color>Batch mode: click to select, Shift for range, Esc to exit" },
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>已选 ", "<color=#FFFFFF00><size=1>\u180e</size></color>Selected " },
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>未选择", "<color=#FFFFFF00><size=1>\u180e</size></color>None" },
			{ "正在读取场景卡", "Loading Scene Card" },
			{ "<color=#FFFFFF00><size=1>\u180e</size></color>正在读取场景卡", "<color=#FFFFFF00><size=1>\u180e</size></color>Loading Scene Card" },
			{ "读取完成后窗口自动关闭", "This window closes automatically when loading finishes" },
			{ "确定删除选中的 ", "Delete " },
			{ " 张卡？\n（移入回收站，可从回收站恢复）", " cards?\n(Moved to Recycle Bin; can be restored)" },
			{ "确定删除这张卡？\n", "Delete this card?\n" },
			{ "\n（移入回收站，可从回收站恢复）", "\n(Moved to Recycle Bin; can be restored)" },
		};
	}
}
