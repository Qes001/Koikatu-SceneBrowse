using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KK_SceneBrowser
{
	/// <summary>
	/// Endfield 前端风格的 Unity uGUI 组件移植（仅在启用 Endfield 主题时挂载）：
	/// 工程网格 .ef-grid、顶沿信号条 .ef-strip、标尺 .ef-ruler、斜纹等待条 .ef-wait、
	/// 分段仪表 .ef-meter、预览角标 .ef-frame、按钮悬停擦除 .ef-btn:hover。
	/// </summary>
	internal static class EndfieldDecor
	{
		private static Sprite _grid;
		private static Sprite _ruler;
		private static Sprite _hatch;
		private static Sprite _bracket;

		public static Sprite GridSprite()
		{
			if (_grid != null) return _grid;
			Texture2D tex = Tex(40, 40);
			for (int y = 0; y < 40; y++)
			{
				for (int x = 0; x < 40; x++)
				{
					bool line = x == 0 || y == 0;
					byte a = (byte)(line ? 26 : 0);
					tex.SetPixel(x, y, new Color32(0xF2, 0xF2, 0xF2, a));
				}
			}
			return _grid = Finish(tex, "ef_grid");
		}

		public static Sprite RulerSprite()
		{
			if (_ruler != null) return _ruler;
			Texture2D tex = Tex(100, 12);
			for (int y = 0; y < 12; y++)
			{
				for (int x = 0; x < 100; x++)
				{
					byte a = 0;
					if (x % 20 == 0) a = (byte)(y >= 4 ? 150 : 0);
					else if (x % 5 == 0) a = (byte)(y >= 8 ? 80 : 0);
					tex.SetPixel(x, y, new Color32(0xA1, 0xA1, 0xA1, a));
				}
			}
			return _ruler = Finish(tex, "ef_ruler");
		}

		public static Sprite HatchSprite()
		{
			if (_hatch != null) return _hatch;
			Texture2D tex = Tex(12, 12);
			for (int y = 0; y < 12; y++)
			{
				for (int x = 0; x < 12; x++)
				{
					int d = (x + y) % 6;
					tex.SetPixel(x, y, new Color32(0xA1, 0xA1, 0xA1, (byte)(d < 2 ? 95 : 0)));
				}
			}
			return _hatch = Finish(tex, "ef_hatch");
		}

		/// <summary>38px 左上直角括号（Endfield .ef-frame）。右下角用 180° 旋转复用。</summary>
		public static Sprite BracketSprite()
		{
			if (_bracket != null) return _bracket;
			Texture2D tex = Tex(38, 38);
			for (int y = 0; y < 38; y++)
			{
				for (int x = 0; x < 38; x++)
				{
					bool on = (x < 2 && y >= 0) || (y >= 36 && x >= 0);
					tex.SetPixel(x, y, new Color32(0xFF, 0xFF, 0xFF, (byte)(on ? 255 : 0)));
				}
			}
			return _bracket = Finish(tex, "ef_bracket");
		}

		private static Texture2D Tex(int w, int h)
		{
			Texture2D t = new Texture2D(w, h, TextureFormat.ARGB32, false);
			t.wrapMode = TextureWrapMode.Repeat;
			t.filterMode = FilterMode.Point;
			return t;
		}

		private static Sprite Finish(Texture2D tex, string name)
		{
			tex.Apply();
			Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
			sp.name = name;
			return sp;
		}

		private static Image Tiled(RectTransform parent, string name, float w, float h, float x, float y, Sprite sp, Color color)
		{
			GameObject go = new GameObject(name);
			RectTransform rt = go.AddComponent<RectTransform>();
			rt.SetParent(parent, false);
			rt.sizeDelta = new Vector2(w, h);
			rt.anchoredPosition = new Vector2(x, y);
			Image img = go.AddComponent<Image>();
			img.sprite = sp;
			img.type = Image.Type.Tiled;
			img.color = color;
			img.raycastTarget = false;
			return img;
		}

		private static void Brackets(RectTransform parent, float w, float h, Color color)
		{
			Sprite sp = BracketSprite();
			GameObject a = new GameObject("EF_BracketTL");
			RectTransform r1 = a.AddComponent<RectTransform>();
			r1.SetParent(parent, false);
			r1.sizeDelta = new Vector2(38f, 38f);
			r1.anchoredPosition = new Vector2(-w / 2f + 21f, h / 2f - 21f);
			Image i1 = a.AddComponent<Image>();
			i1.sprite = sp;
			i1.color = color;
			i1.raycastTarget = false;

			GameObject b = new GameObject("EF_BracketBR");
			RectTransform r2 = b.AddComponent<RectTransform>();
			r2.SetParent(parent, false);
			r2.sizeDelta = new Vector2(38f, 38f);
			r2.anchoredPosition = new Vector2(w / 2f - 21f, -h / 2f + 21f);
			r2.localEulerAngles = new Vector3(0f, 0f, 180f);
			Image i2 = b.AddComponent<Image>();
			i2.sprite = sp;
			i2.color = color;
			i2.raycastTarget = false;
		}

		/// <summary>主面板：顶沿 3px 信号黄短细带 + 标尺条。</summary>
		public static void AddPanelDecor(RectTransform panel, float w, float h, Color accent)
		{
			GameObject strip = new GameObject("EF_Strip");
			RectTransform sr = strip.AddComponent<RectTransform>();
			sr.SetParent(panel, false);
			sr.sizeDelta = new Vector2(320f, 3f);
			sr.anchoredPosition = new Vector2(-w / 2f + 170f, h / 2f - 2f);
			Image si = strip.AddComponent<Image>();
			si.color = accent;
			si.raycastTarget = false;

			Tiled(panel, "EF_Ruler", w - 28f, 12f, 0f, 414f, RulerSprite(), new Color(1f, 1f, 1f, 0.45f));
		}

		/// <summary>网格工作区：工程网格底纹 + 预览框角标。</summary>
		public static void AddGridDecor(RectTransform gridBg, float w, float h, Color accent)
		{
			Tiled(gridBg, "EF_Grid", w - 2f, h - 2f, 0f, 0f, GridSprite(), new Color(1f, 1f, 1f, 0.85f));
			Brackets(gridBg, w, h, accent);
		}

		/// <summary>详情预览图：四角取景角标。</summary>
		public static void AddPreviewBrackets(RectTransform preview, float w, float h, Color accent)
		{
			Brackets(preview, w, h, accent);
		}

		/// <summary>斜纹等待条 + 信号黄扫描块 + 分段仪表填充，返回扫描块与分段填充用于逐帧更新。</summary>
		public static void AddWaitBar(RectTransform parent, float w, float x, float y, Color accent,
			out GameObject barGo, out RectTransform sweep, out RectTransform meterFill)
		{
			GameObject bar = new GameObject("EF_WaitBar");
			RectTransform br = bar.AddComponent<RectTransform>();
			br.SetParent(parent, false);
			br.sizeDelta = new Vector2(w, 9f);
			br.anchoredPosition = new Vector2(x, y);
			Image bg = bar.AddComponent<Image>();
			bg.color = new Color(0.12f, 0.12f, 0.12f, 1f);
			bg.raycastTarget = false;
			Tiled(br, "EF_Hatch", w, 9f, 0f, 0f, HatchSprite(), new Color(1f, 1f, 1f, 0.7f));

			GameObject sw = new GameObject("EF_Sweep");
			sweep = sw.AddComponent<RectTransform>();
			sweep.SetParent(br, false);
			sweep.sizeDelta = new Vector2(w * 0.28f, 9f);
			Image si = sw.AddComponent<Image>();
			si.color = accent;
			si.raycastTarget = false;

			GameObject mf = new GameObject("EF_MeterFill");
			meterFill = mf.AddComponent<RectTransform>();
			meterFill.SetParent(br, false);
			meterFill.anchorMin = new Vector2(0f, 0.5f);
			meterFill.anchorMax = new Vector2(0f, 0.5f);
			meterFill.pivot = new Vector2(0f, 0.5f);
			meterFill.sizeDelta = new Vector2(0f, 9f);
			meterFill.anchoredPosition = new Vector2(-w / 2f, 0f);
			Image mi = mf.AddComponent<Image>();
			mi.color = accent;
			mi.raycastTarget = false;

			barGo = bar;
		}

		/// <summary>按钮悬停：非主按钮悬停时擦入强调色底 + 深色字（.ef-btn:hover:after）。</summary>
		public static void AttachHover(Button btn, Color normalBg, Color normalFg)
		{
			if (btn == null) return;
			Image bg = btn.GetComponent<Image>();
			Transform labelT = btn.transform.Find("Label");
			Text lbl = (labelT != null) ? labelT.GetComponent<Text>() : null;
			if (bg == null || lbl == null) return;
			EndfieldHover h = btn.GetComponent<EndfieldHover>();
			if (h == null) h = btn.gameObject.AddComponent<EndfieldHover>();
			h.Bg = bg;
			h.Lbl = lbl;
			h.NormalBg = normalBg;
			h.NormalFg = normalFg;
			h.AccentBg = UiTheme.Accent;
			h.AccentFg = UiTheme.OnAccent;
			h.Primary = ColorsNear(normalBg, UiTheme.Accent) || ColorsNear(normalBg, UiTheme.Danger);
			ColorBlock cb = btn.colors;
			cb.highlightedColor = Color.white;
			cb.colorMultiplier = 1f;
			btn.colors = cb;
		}

		private static bool ColorsNear(Color a, Color b)
		{
			return Mathf.Abs(a.r - b.r) < 0.08f && Mathf.Abs(a.g - b.g) < 0.08f && Mathf.Abs(a.b - b.b) < 0.08f;
		}

		private class EndfieldHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
		{
			public Image Bg;
			public Text Lbl;
			public Color NormalBg;
			public Color NormalFg;
			public Color AccentBg;
			public Color AccentFg;
			public bool Primary;

			public void OnPointerEnter(PointerEventData e)
			{
				if (Primary || Bg == null || Lbl == null) return;
				Bg.color = AccentBg;
				Lbl.color = AccentFg;
			}

			public void OnPointerExit(PointerEventData e)
			{
				if (Primary || Bg == null || Lbl == null) return;
				Bg.color = NormalBg;
				Lbl.color = NormalFg;
			}

			private void OnDestroy()
			{
				Bg = null;
				Lbl = null;
			}
		}
	}
}
