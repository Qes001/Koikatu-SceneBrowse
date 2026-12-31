using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KK_SceneBrowser
{
	/// <summary>
	/// 新 UI 色板（参照 StudioImGuiPanel.cs）：深灰蓝卡片 + 青绿强调色，配圆角九宫格贴图。
	/// 布局与控件位置完全沿用原版 uGUI，只替换配色。
	/// </summary>
	internal static class UiTheme
	{
		// ── 色板（夜晚 / 白天两套，运行时通过 SetLight 切换）─────────
		public static Color Window;
		public static Color Page;
		public static Color Surface;
		public static Color Sunken;
		public static Color SurfaceAlt;
		public static Color Field;
		public static Color Hover;
		public static Color Border;
		public static Color BorderSoft;
		public static Color Text;
		public static Color TextSub;
		public static Color TextDim;

		public static Color Accent;
		public static Color AccentSoft;
		public static Color AccentLine;
		public static Color Green;
		public static Color GreenSoft;
		public static Color Gold;
		public static Color Danger;
		public static Color ThumbBg;

		/// <summary>当前是否白天模式。</summary>
		public static bool Light { get; private set; }

		/// <summary>按钮主色上的文字色。</summary>
		public static Color OnAccent = new Color(0.04f, 0.13f, 0.13f, 1f);

		/// <summary>外部主题插件是否已接管色板。</summary>
		public static bool CustomActive;

		public static bool CustomLight;

		/// <summary>是否使用切角（Endfield 风格）卡片贴图。</summary>
		public static bool CutCorner;

		/// <summary>是否启用 Endfield 装饰组件（工程网格、顶沿信号条、标尺、斜纹等待条、预览角标、悬停擦除）。</summary>
		public static bool EndfieldDecor;

		/// <summary>是否启用 BA（蔚蓝档案）装饰组件（黄色标题线、青色斜边、斜切高光、蓝色进度条）。</summary>
		public static bool BaDecor;

		private static ThemeApi.Palette _customDark;

		private static ThemeApi.Palette _customLight;

		public static int RadiusPanel = 16;
		public static int RadiusCard = 12;
		public static int RadiusItem = 9;
		public static int RadiusChip = 8;

		/// <summary>切换深浅色板。已创建的 UI 需要按新色重建才能生效。</summary>
		public static void SetLight(bool light)
		{
			Light = light;
			if (CustomActive)
			{
				ApplyCustom(light ? _customLight : _customDark);
				return;
			}
			if (light)
			{
				Window = new Color32(0xE9, 0xEE, 0xF4, 0xFC);
				Page = new Color32(0xE7, 0xEC, 0xF2, 0xFF);
				Surface = new Color32(0xF2, 0xF5, 0xF8, 0xFF);
				Sunken = new Color32(0xDE, 0xE4, 0xEB, 0xFF);
				SurfaceAlt = new Color32(0xE4, 0xE9, 0xF0, 0xFF);
				Field = new Color32(0xE4, 0xEA, 0xF1, 0xFF);
				Hover = new Color32(0xCE, 0xD8, 0xE3, 0xFF);
				Border = new Color32(0xB8, 0xC6, 0xD4, 0xFF);
				BorderSoft = new Color32(0xD1, 0xDA, 0xE3, 0xFF);
				Text = new Color32(0x1E, 0x27, 0x31, 0xFF);
				TextSub = new Color32(0x4C, 0x5A, 0x69, 0xFF);
				TextDim = new Color32(0x77, 0x86, 0x95, 0xFF);
				Accent = new Color32(0x16, 0x9E, 0x94, 0xFF);
				AccentSoft = new Color32(0x16, 0x9E, 0x94, 0x33);
				AccentLine = new Color32(0x16, 0x9E, 0x94, 0x99);
				Green = new Color32(0x23, 0x8B, 0x57, 0xFF);
				GreenSoft = new Color32(0x23, 0x8B, 0x57, 0x33);
				Gold = new Color32(0xC4, 0x8E, 0x1C, 0xFF);
				Danger = new Color32(0xD1, 0x45, 0x45, 0xFF);
				ThumbBg = new Color32(0xD5, 0xDC, 0xE4, 0xFF);
				return;
			}
			// 夜晚：与 StudioImGuiPanel.cs 的 PanelStyle 对齐（Window/Card/Control/Hover/Accent/Text/Dim/Warn）
			Window = new Color32(0x13, 0x16, 0x1B, 0xFA);
			Page = new Color32(0x13, 0x16, 0x1B, 0xFF);
			Surface = new Color32(0x1F, 0x23, 0x29, 0xFF);
			Sunken = new Color32(0x16, 0x1A, 0x20, 0xFF);
			SurfaceAlt = new Color32(0x26, 0x2C, 0x34, 0xFF);
			Field = new Color32(0x34, 0x3A, 0x44, 0xFF);
			Hover = new Color32(0x45, 0x4D, 0x58, 0xFF);
			Border = new Color32(0x3B, 0x42, 0x4D, 0xFF);
			BorderSoft = new Color32(0x2B, 0x31, 0x3A, 0xFF);
			Text = new Color32(0xE8, 0xED, 0xF2, 0xFF);
			TextSub = new Color32(0xB9, 0xC4, 0xCF, 0xFF);
			TextDim = new Color32(0x99, 0xA6, 0xB3, 0xFF);
			Accent = new Color32(0x40, 0xC2, 0xB8, 0xFF);
			AccentSoft = new Color32(0x40, 0xC2, 0xB8, 0x38);
			AccentLine = new Color32(0x40, 0xC2, 0xB8, 0x99);
			Green = new Color32(0x49, 0xC4, 0x8C, 0xFF);
			GreenSoft = new Color32(0x49, 0xC4, 0x8C, 0x38);
			Gold = new Color32(0xF2, 0xBF, 0x6B, 0xFF);
			Danger = new Color32(0xE0, 0x70, 0x70, 0xFF);
			ThumbBg = new Color32(0x0F, 0x12, 0x17, 0xFF);
		}

		/// <summary>由外部主题插件（ThemeApi）调用：注册深/浅两套自定义色板。</summary>
		internal static void SetCustom(ThemeApi.Palette dark, ThemeApi.Palette light, bool startLight, bool cutCorner, bool decor, bool baDecor = false)
		{
			_customDark = dark;
			_customLight = light;
			CustomActive = true;
			CustomLight = startLight;
			CutCorner = cutCorner;
			EndfieldDecor = decor;
			BaDecor = baDecor;
			Light = startLight;
			ApplyCustom(startLight ? light : dark);
			Cache.Clear();
		}

		internal static void ClearCustom()
		{
			CustomActive = false;
			CustomLight = false;
			CutCorner = false;
			EndfieldDecor = false;
			BaDecor = false;
			RadiusPanel = 16;
			RadiusCard = 12;
			RadiusItem = 9;
			RadiusChip = 8;
			Cache.Clear();
			SetLight(false);
		}

		private static void ApplyCustom(ThemeApi.Palette p)
		{
			Window = p.Window;
			Page = p.Page;
			Surface = p.Surface;
			Sunken = p.Sunken;
			SurfaceAlt = p.SurfaceAlt;
			Field = p.Field;
			Hover = p.Hover;
			Border = p.Border;
			BorderSoft = p.BorderSoft;
			Text = p.Text;
			TextSub = p.TextSub;
			TextDim = p.TextDim;
			Accent = p.Accent;
			AccentSoft = p.AccentSoft;
			AccentLine = p.AccentLine;
			Green = p.Green;
			GreenSoft = p.GreenSoft;
			Gold = p.Gold;
			Danger = p.Danger;
			ThumbBg = p.ThumbBg;
			OnAccent = p.OnAccent;
			RadiusPanel = p.RadiusPanel;
			RadiusCard = p.RadiusCard;
			RadiusItem = p.RadiusItem;
			RadiusChip = p.RadiusChip;
		}

		/// <summary>静态初始化时先按夜晚配色准备一套默认值。</summary>
		static UiTheme()
		{
			SetLight(false);
		}

		private static readonly Dictionary<int, Sprite> Cache = new Dictionary<int, Sprite>();

		/// <summary>圆角矩形九宫格贴图（白色，靠 Image.color 上色）。</summary>
		public static Sprite Rounded(int radius)
		{
			if (radius < 1)
			{
				radius = 1;
			}
			bool cut = CustomActive && CutCorner && radius >= 4;
			int key = cut ? -(radius + 1000) : radius;
			Sprite cached;
			if (Cache.TryGetValue(key, out cached) && (Object)(object)cached != (Object)null)
			{
				return cached;
			}
			int border = cut ? 12 : radius + 1;
			int size = cut ? 32 : radius * 2 + 6;
			Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
			tex.wrapMode = TextureWrapMode.Clamp;
			tex.filterMode = FilterMode.Bilinear;
			Color32[] buf = new Color32[size * size];
			float half = size * 0.5f;
			float inner = half - 1.5f;
			float r = radius;
			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float a;
					if (cut)
					{
						// 直角 + 右下 6~8px 切角（Endfield 风格）：x - y <= size - chamfer 为内部
						float chamfer = 7f;
						float d = (x + 0.5f) - (y + 0.5f) - (size - chamfer);
						a = Mathf.Clamp01(0.5f - d * 0.7f);
					}
					else
					{
						float dx = Mathf.Abs(x + 0.5f - half) - (inner - r);
						float dy = Mathf.Abs(y + 0.5f - half) - (inner - r);
						float ax = Mathf.Max(dx, 0f);
						float ay = Mathf.Max(dy, 0f);
						float dist = Mathf.Sqrt(ax * ax + ay * ay) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
						a = Mathf.Clamp01(0.5f - dist);
					}
					buf[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
				}
			}
			tex.SetPixels32(buf);
			tex.Apply();
			Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
			sp.name = cut ? ("kk_cut_" + radius) : ("kk_round_" + radius);
			Cache[key] = sp;
			return sp;
		}

		/// <summary>把 Image 变成圆角矩形（切片渲染）。</summary>
		public static void Round(Image img, int radius)
		{
			if ((Object)(object)img == (Object)null)
			{
				return;
			}
			Sprite sp = Rounded(radius);
			if ((Object)(object)sp == (Object)null)
			{
				return;
			}
			img.sprite = sp;
			img.type = Image.Type.Sliced;
		}

		/// <summary>按钮的悬停 / 按下反馈。</summary>
		public static void SetButtonFeedback(Button btn)
		{
			if ((Object)(object)btn == (Object)null)
			{
				return;
			}
			ColorBlock cb = btn.colors;
			cb.normalColor = Color.white;
			cb.highlightedColor = new Color(1.14f, 1.14f, 1.14f, 1f);
			cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
			cb.disabledColor = new Color(1f, 1f, 1f, 0.4f);
			cb.colorMultiplier = 1f;
			cb.fadeDuration = 0.06f;
			btn.colors = cb;
		}
	}
}
