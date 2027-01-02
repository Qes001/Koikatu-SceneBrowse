using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using KK_SceneBrowser;
using UnityEngine;

namespace KK_SceneBrowser.BATheme
{
	/// <summary>
	/// 为 SD Scene Browser 注册「蔚蓝档案（BA Frontend Style）」主题方案。
	/// 默认仍使用内置主题；安装本 DLL 后可在「设置 → 主题」切换，配色下拉选择「青蓝 / 黄 / 浅蓝」。
	/// 配色取自 ba-frontend-style-main/assets/ba.css（随 DLL 内嵌 ba-tokens.json）。
	/// </summary>
	[BepInPlugin("kk.scene.browser.ba.theme", "BA Theme for SD Scene Browser", "1.4.3")]
	public class BAThemePlugin : BaseUnityPlugin
	{
		private const string ResourceName = "BATheme.tokens.json";
		public const string GroupName = "蔚蓝档案主题";

		private static readonly string[] ToneKeys = new string[] { "sky", "yellow", "pale" };
		private static readonly string[] ToneNames = new string[] { "青蓝", "黄", "浅蓝" };

		private ConfigEntry<bool> _enabledCfg;
		private ConfigEntry<bool> _decorCfg;

		private void Awake()
		{
			_enabledCfg = Config.Bind("Theme", "Enabled", true, "注册蔚蓝档案主题方案（在 SD Scene Browser 设置窗口切换）");
			_decorCfg = Config.Bind("Theme", "Components", true, "启用 BA 界面组件：黄色标题线、青色斜边、按钮斜切高光、蓝色进度条");
			if (!_enabledCfg.Value) return;
			try
			{
				string json = LoadTokens();
				ThemeApi.ThemeVariant[] variants = new ThemeApi.ThemeVariant[ToneKeys.Length];
				for (int i = 0; i < ToneKeys.Length; i++)
				{
					Dictionary<string, string> m = ReadPalette(json, ToneKeys[i]);
					variants[i] = new ThemeApi.ThemeVariant
					{
						Name = ToneNames[i],
						Dark = Build(m),
						Light = Build(m)
					};
				}
				ThemeApi.RegisterGroup(new ThemeApi.ThemeGroup
				{
					Name = GroupName,
					Variants = variants,
					CutCorner = false,
					EndfieldDecor = false,
					BaDecor = _decorCfg.Value
				});
				ThemeApi.Restore(SceneBrowserPlugin.GetThemeGroup(), SceneBrowserPlugin.GetThemeVariant());
				Logger.LogInfo("BA theme group registered (switch in Settings): " + GroupName + " / " + string.Join(", ", ToneNames));
			}
			catch (Exception ex)
			{
				Logger.LogError("BA theme register failed: " + ex);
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
				if (s == null) throw new Exception("embedded ba-tokens.json missing");
				using (StreamReader r = new StreamReader(s))
				{
					return r.ReadToEnd();
				}
			}
		}

		private static Dictionary<string, string> ReadPalette(string json, string tone)
		{
			bool inPalettes = false;
			string curTone = null;
			Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (string raw in json.Split('\n'))
			{
				string line = raw.Trim().TrimEnd(',');
				if (line.StartsWith("\"palettes\"", StringComparison.Ordinal)) { inPalettes = true; continue; }
				if (!inPalettes) continue;
				int q = line.IndexOf("\":");
				if (q > 1 && line.StartsWith("\"", StringComparison.Ordinal) && line.Contains(": {"))
				{
					string section = line.Substring(1, q - 1);
					if (section == "sky" || section == "yellow" || section == "pale")
					{
						curTone = section;
						continue;
					}
				}
				if (curTone != tone) continue;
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

		private static ThemeApi.Palette Build(Dictionary<string, string> m)
		{
			Color bg = Hex(Get(m, "bg"), "#EAF4FB");
			Color paper = Hex(Get(m, "paper"), "#FFFFFF");
			Color track = Hex(Get(m, "track"), "#E2EAF0");
			Color line = Hex(Get(m, "line"), "#D4E2EB");
			Color ink = Hex(Get(m, "ink"), "#2D4664");
			Color muted = Hex(Get(m, "muted"), "#4C5866");
			Color accent = Hex(Get(m, "accent"), "#72DAFF");
			Color danger = Hex(Get(m, "danger"), "#A33B3B");
			Color success = Hex(Get(m, "success"), "#3C9ACF");
			Color yellow = Hex(Get(m, "yellow"), "#FFEE00");
			ThemeApi.Palette p = ThemeApi.Palette.Make(bg, paper, track, line, ink, muted, accent, danger, success, yellow, true);
			p.Page = paper;
			p.Surface = paper;
			p.SurfaceAlt = Hex(Get(m, "pale"), "#EAF4FF");
			p.Sunken = Hex(Get(m, "field"), "#F3F8FC");
			p.Field = Hex(Get(m, "field"), "#F3F8FC");
			p.Hover = Hex(Get(m, "pale"), "#EAF4FF");
			p.BorderSoft = new Color32(0xDC, 0xE9, 0xF2, 0xFF);
			p.ThumbBg = Hex(Get(m, "pale"), "#EAF4FF");
			p.Gold = yellow;
			p.OnAccent = Hex(Get(m, "navy"), "#2D4C72");
			p.RadiusPanel = 8;
			p.RadiusCard = 6;
			p.RadiusItem = 4;
			p.RadiusChip = 4;
			return p;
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
