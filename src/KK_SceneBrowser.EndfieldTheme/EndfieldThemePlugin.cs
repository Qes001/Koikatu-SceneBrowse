using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using KK_SceneBrowser;
using UnityEngine;

namespace KK_SceneBrowser.EndfieldTheme
{
	/// <summary>
	/// 为 SD Scene Browser 注册「终末地前端风格」主题方案。
	/// 默认仍使用插件内置主题；安装本 DLL 后可在「设置」窗口的「主题方案」中切换。
	/// 配色直接取自 Endfield-frontend-style 的 assets/tokens.json（随 DLL 内嵌）。
	/// </summary>
	[BepInPlugin("kk.scene.browser.endfield.theme", "Endfield Theme for SD Scene Browser", "1.4.1")]
	public class EndfieldThemePlugin : BaseUnityPlugin
	{
		private const string ResourceName = "EndfieldTheme.tokens.json";

		public const string GroupName = "终末地主题";
		private static readonly string[] Tones = new string[] { "signal", "gold", "orange" };
		private static readonly string[] ToneNames = new string[] { "信号黄", "工业金", "暖橙" };

		private ConfigEntry<bool> _enabledCfg;
		private ConfigEntry<bool> _cutCornerCfg;
		private ConfigEntry<bool> _decorCfg;

		private void Awake()
		{
			_enabledCfg = Config.Bind("Theme", "Enabled", true, "注册 Endfield 主题方案（在 SD Scene Browser 设置窗口切换）");
			_cutCornerCfg = Config.Bind("Theme", "Cut corners", true, "面板与卡片使用右下切角（Endfield 风格）");
			_decorCfg = Config.Bind("Theme", "Components", true, "启用 Endfield 界面组件：工程网格、顶沿信号条、标尺、斜纹加载条、预览角标、按钮悬停擦除");
			if (!_enabledCfg.Value) return;
			try
			{
				string json = LoadTokens();
				ThemeApi.ThemeVariant[] variants = new ThemeApi.ThemeVariant[Tones.Length];
				for (int i = 0; i < Tones.Length; i++)
				{
					variants[i] = new ThemeApi.ThemeVariant
					{
						Name = ToneNames[i],
						Dark = Build(ReadPalette(json, Tones[i], "dark"), true),
						Light = Build(ReadPalette(json, Tones[i], "light"), false)
					};
				}
				ThemeApi.RegisterGroup(new ThemeApi.ThemeGroup
				{
					Name = GroupName,
					Variants = variants,
					CutCorner = _cutCornerCfg.Value,
					EndfieldDecor = _decorCfg.Value
				});
				ThemeApi.Restore(SceneBrowserPlugin.GetThemeGroup(), SceneBrowserPlugin.GetThemeVariant());
				Logger.LogInfo("Endfield theme group registered (switch in Settings): " + GroupName + " / " + string.Join(", ", ToneNames));
			}
			catch (Exception ex)
			{
				Logger.LogError("Endfield theme register failed: " + ex);
			}
		}

		private void OnDestroy()
		{
			ThemeApi.UnregisterGroup(GroupName);
		}

		private static string LoadTokens()
		{
			using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
			{
				if (s == null) throw new Exception("embedded tokens.json missing");
				using (StreamReader r = new StreamReader(s))
				{
					return r.ReadToEnd();
				}
			}
		}

		private static Dictionary<string, string> ReadPalette(string json, string tone, string mode)
		{
			bool inPalettes = false;
			string curTone = null;
			string curMode = null;
			Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string raw in json.Split('\n'))
			{
				string line = raw.Trim().TrimEnd(',');
				if (line.StartsWith("\"palettes\"", StringComparison.Ordinal)) { inPalettes = true; continue; }
				if (!inPalettes) continue;
				if (line.StartsWith("\"durationMs\"", StringComparison.Ordinal) || line.StartsWith("\"easing\"", StringComparison.Ordinal)) break;
				int q = line.IndexOf("\":");
				if (q > 1 && line.StartsWith("\"", StringComparison.Ordinal))
				{
					string section = line.Substring(1, q - 1);
					if (section == "signal" || section == "gold" || section == "orange")
					{
						curTone = section;
						curMode = null;
						continue;
					}
				}
				if (curTone != tone) continue;
				if (line.StartsWith("\"light\"", StringComparison.OrdinalIgnoreCase)) { curMode = "light"; continue; }
				if (line.StartsWith("\"dark\"", StringComparison.OrdinalIgnoreCase)) { curMode = "dark"; continue; }
				if (curMode != mode) continue;
				int colon = line.IndexOf(':');
				if (colon <= 0) continue;
				string key = line.Substring(0, colon).Trim().Trim('"');
				string val = line.Substring(colon + 1).Trim().Trim('"');
				if (key.Length > 0 && val.Length > 0 && val[0] == '#')
				{
					map[key] = val;
				}
			}
			return map;
		}

		private static ThemeApi.Palette Build(Dictionary<string, string> m, bool dark)
		{
			Color bg = Hex(Get(m, "bg"), "#141414");
			Color panel = Hex(Get(m, "panel"), "#202020");
			Color track = Hex(Get(m, "track"), "#333333");
			Color line = Hex(Get(m, "line"), "#3B3B3B");
			Color ink = Hex(Get(m, "ink"), "#F2F2F2");
			Color muted = Hex(Get(m, "muted"), "#A1A1A1");
			Color key = Hex(Get(m, "key"), "#FFFA00");
			Color danger = Hex(Get(m, "danger"), "#FF9487");
			Color success = Hex(Get(m, "success"), "#54E699");
			Color warning = Hex(Get(m, "warning"), "#FFA061");
			return ThemeApi.Palette.Make(bg, panel, track, line, ink, muted, key, danger, success, warning, dark);
		}

		private static string Get(Dictionary<string, string> m, string key)
		{
			string v;
			return m.TryGetValue(key, out v) ? v : null;
		}

		private static Color Hex(string s, string fallback)
		{
			if (string.IsNullOrEmpty(s) || s[0] != '#') s = fallback;
			if (s == null || s.Length < 7) return Color.white;
			byte r, g, b;
			if (!byte.TryParse(s.Substring(1, 2), NumberStyles.HexNumber, null, out r)) return Color.white;
			if (!byte.TryParse(s.Substring(3, 2), NumberStyles.HexNumber, null, out g)) return Color.white;
			if (!byte.TryParse(s.Substring(5, 2), NumberStyles.HexNumber, null, out b)) return Color.white;
			return new Color32(r, g, b, 255);
		}
	}
}
