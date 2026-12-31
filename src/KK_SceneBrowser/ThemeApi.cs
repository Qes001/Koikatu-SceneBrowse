using System;
using System.Collections.Generic;
using UnityEngine;

namespace KK_SceneBrowser
{
	/// <summary>
	/// 供外部主题插件调用的公开接口：按「主题组 → 配色变体」注册主题，
	/// 设置窗口中先选主题组（默认主题 / 终末地主题 / 其他主题），组内配色以下拉展开。
	/// </summary>
	public static class ThemeApi
	{
		public const string DefaultGroupName = "默认主题";

		public struct Palette
		{
			public Color Window;
			public Color Page;
			public Color Surface;
			public Color Sunken;
			public Color SurfaceAlt;
			public Color Field;
			public Color Hover;
			public Color Border;
			public Color BorderSoft;
			public Color Text;
			public Color TextSub;
			public Color TextDim;
			public Color Accent;
			public Color AccentSoft;
			public Color AccentLine;
			public Color Green;
			public Color GreenSoft;
			public Color Gold;
			public Color Danger;
			public Color ThumbBg;
			public Color OnAccent;
			public int RadiusPanel;
			public int RadiusCard;
			public int RadiusItem;
			public int RadiusChip;

			public static Palette Make(Color bg, Color panel, Color track, Color line, Color ink, Color muted,
				Color key, Color danger, Color success, Color warning, bool dark)
			{
				Palette p = new Palette();
				p.Window = bg;
				p.Page = bg;
				p.Surface = panel;
				p.Sunken = bg;
				p.SurfaceAlt = dark ? Lerp(panel, track, 0.35f) : Lerp(panel, track, 0.55f);
				p.Field = track;
				p.Hover = dark ? Lerp(panel, line, 0.75f) : Lerp(panel, line, 0.65f);
				p.Border = line;
				p.BorderSoft = dark ? Lerp(bg, line, 0.55f) : Lerp(panel, line, 0.55f);
				p.Text = ink;
				p.TextSub = muted;
				p.TextDim = dark ? Lerp(muted, bg, 0.28f) : Lerp(muted, panel, 0.22f);
				p.Accent = key;
				p.AccentSoft = Alpha(key, dark ? 0.26f : 0.24f);
				p.AccentLine = Alpha(key, 0.72f);
				p.Green = success;
				p.GreenSoft = Alpha(success, 0.28f);
				p.Gold = warning;
				p.Danger = danger;
				p.ThumbBg = dark ? bg : Lerp(bg, line, 0.35f);
				p.OnAccent = new Color(0.07f, 0.07f, 0.06f, 1f);
				p.RadiusPanel = 4;
				p.RadiusCard = 4;
				p.RadiusItem = 4;
				p.RadiusChip = 2;
				return p;
			}

			private static Color Lerp(Color a, Color b, float t)
			{
				return Color.Lerp(a, b, Mathf.Clamp01(t));
			}

			private static Color Alpha(Color c, float a)
			{
				c.a = a;
				return c;
			}
		}

		public struct ThemeVariant
		{
			public string Name;
			public Palette Dark;
			public Palette Light;
		}

		public struct ThemeGroup
		{
			public string Name;
			public ThemeVariant[] Variants;
			public bool CutCorner;
			public bool EndfieldDecor;
			public bool BaDecor;
		}

		private static readonly List<ThemeGroup> Groups = new List<ThemeGroup>();

		public static string ActiveGroup { get; private set; } = DefaultGroupName;

		public static string ActiveVariant { get; private set; } = "";

		/// <summary>主题插件调用：注册一个主题组（同名则替换）。</summary>
		public static void RegisterGroup(ThemeGroup group)
		{
			if (string.IsNullOrEmpty(group.Name) || group.Name == DefaultGroupName) return;
			for (int i = 0; i < Groups.Count; i++)
			{
				if (Groups[i].Name == group.Name)
				{
					Groups[i] = group;
					if (ActiveGroup == group.Name) UseVariant(group.Name, ActiveVariant);
					return;
				}
			}
			Groups.Add(group);
		}

		public static void UnregisterGroup(string name)
		{
			for (int i = 0; i < Groups.Count; i++)
			{
				if (Groups[i].Name == name)
				{
					Groups.RemoveAt(i);
					if (ActiveGroup == name) UseGroup(DefaultGroupName);
					return;
				}
			}
		}

		public static bool HasGroup(string name)
		{
			if (name == DefaultGroupName) return true;
			for (int i = 0; i < Groups.Count; i++)
			{
				if (Groups[i].Name == name) return true;
			}
			return false;
		}

		public static string[] GroupNames()
		{
			string[] arr = new string[Groups.Count + 1];
			arr[0] = DefaultGroupName;
			for (int i = 0; i < Groups.Count; i++) arr[i + 1] = Groups[i].Name;
			return arr;
		}

		public static string[] VariantNames(string groupName)
		{
			ThemeGroup g;
			if (!Find(groupName, out g) || g.Variants == null) return new string[0];
			string[] arr = new string[g.Variants.Length];
			for (int i = 0; i < arr.Length; i++) arr[i] = g.Variants[i].Name;
			return arr;
		}

		public static int ActiveVariantIndex()
		{
			string[] names = VariantNames(ActiveGroup);
			for (int i = 0; i < names.Length; i++)
			{
				if (names[i] == ActiveVariant) return i;
			}
			return 0;
		}

		/// <summary>恢复持久化的主题组 / 配色；尚未注册的主题组保持默认。</summary>
		public static void Restore(string group, string variant)
		{
			if (string.IsNullOrEmpty(group) || !HasGroup(group)) return;
			UseVariant(group, variant);
		}

		public static void UseGroup(string groupName, bool deferRebuild = false, bool keepSettings = false)
		{
			if (groupName == DefaultGroupName || string.IsNullOrEmpty(groupName))
			{
				UseVariant(DefaultGroupName, "", deferRebuild, keepSettings);
				return;
			}
			string[] names = VariantNames(groupName);
			UseVariant(groupName, names.Length > 0 ? names[0] : "", deferRebuild, keepSettings);
		}

		public static void UseVariant(string groupName, string variantName, bool deferRebuild = false, bool keepSettings = false)
		{
			ThemeGroup g;
			if (groupName == DefaultGroupName || string.IsNullOrEmpty(groupName) || !Find(groupName, out g))
			{
				ActiveGroup = DefaultGroupName;
				ActiveVariant = "";
				UiTheme.ClearCustom();
			}
			else
			{
				ThemeVariant chosen = default(ThemeVariant);
				bool found = false;
				if (g.Variants != null)
				{
					for (int i = 0; i < g.Variants.Length; i++)
					{
						if (string.IsNullOrEmpty(variantName) || g.Variants[i].Name == variantName)
						{
							chosen = g.Variants[i];
							variantName = chosen.Name;
							found = true;
							break;
						}
					}
				}
				if (!found)
				{
					ActiveGroup = DefaultGroupName;
					ActiveVariant = "";
					UiTheme.ClearCustom();
				}
				else
				{
					ActiveGroup = groupName;
					ActiveVariant = variantName;
					UiTheme.SetCustom(chosen.Dark, chosen.Light, UiTheme.Light, g.CutCorner, g.EndfieldDecor, g.BaDecor);
				}
			}
			SceneBrowserPlugin.SetThemeSelection(ActiveGroup, ActiveVariant);
			if (!deferRebuild)
			{
				SceneBrowserPlugin.RequestRebuild(keepSettings);
			}
		}

		/// <summary>设置窗口点击「主题」时轮换顶层主题组。</summary>
		public static string CycleGroup()
		{
			string[] names = GroupNames();
			int idx = 0;
			for (int i = 0; i < names.Length; i++)
			{
				if (names[i] == ActiveGroup) { idx = i; break; }
			}
			string next = names[(idx + 1) % names.Length];
			UseGroup(next);
			return ActiveGroup;
		}

		public static void RefreshUi(bool keepSettings = false)
		{
			SceneBrowserPlugin.RequestRebuild(keepSettings);
		}

		private static bool Find(string name, out ThemeGroup group)
		{
			for (int i = 0; i < Groups.Count; i++)
			{
				if (Groups[i].Name == name)
				{
					group = Groups[i];
					return true;
				}
			}
			group = default(ThemeGroup);
			return false;
		}
	}
}
