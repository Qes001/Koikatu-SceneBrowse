using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KK_SceneBrowser
{
	/// <summary>
	/// BA（蔚蓝档案）前端风格的 Unity uGUI 组件移植（仅在启用 BA 主题时挂载）：
	/// 白色顶栏 + 4px 黄色标题下划线、卡片青色左斜边与浅蓝三角、斜切按钮高光、蓝色进度条。
	/// </summary>
	internal static class BaDecor
	{
		private static Sprite _tri;
		private static Sprite _shine;

		/// <summary>左下浅蓝三角（.ba-card 的 card-foot.svg 近似）。</summary>
		private static Sprite TriangleSprite()
		{
			if (_tri != null) return _tri;
			Texture2D tex = new Texture2D(40, 40, TextureFormat.ARGB32, false);
			tex.filterMode = FilterMode.Bilinear;
			for (int y = 0; y < 40; y++)
			{
				for (int x = 0; x < 40; x++)
				{
					bool inside = x + y <= 38;
					tex.SetPixel(x, y, new Color32(0xEA, 0xF4, 0xFF, (byte)(inside ? 255 : 0)));
				}
			}
			tex.Apply();
			Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, 40f, 40f), new Vector2(0.5f, 0.5f));
			sp.name = "ba_triangle";
			return _tri = sp;
		}

		/// <summary>按钮斜向高光条（.ba-button::after 的 120° 白色斜带）。</summary>
		private static Sprite ShineSprite()
		{
			if (_shine != null) return _shine;
			Texture2D tex = new Texture2D(32, 32, TextureFormat.ARGB32, false);
			tex.filterMode = FilterMode.Bilinear;
			for (int y = 0; y < 32; y++)
			{
				for (int x = 0; x < 32; x++)
				{
					int d = (x - y + 32) % 32;
					byte a = (byte)(d >= 10 && d <= 15 ? 55 : 0);
					tex.SetPixel(x, y, new Color32(0xFF, 0xFF, 0xFF, a));
				}
			}
			tex.Apply();
			Sprite sp = Sprite.Create(tex, new Rect(0f, 0f, 32f, 32f), new Vector2(0.5f, 0.5f));
			sp.name = "ba_shine";
			return _shine = sp;
		}

		private static Image Rect(RectTransform parent, string name, float w, float h, float x, float y, Color color, Sprite sp = null, bool tiled = false)
		{
			GameObject go = new GameObject(name);
			RectTransform rt = go.AddComponent<RectTransform>();
			rt.SetParent(parent, false);
			rt.sizeDelta = new Vector2(w, h);
			rt.anchoredPosition = new Vector2(x, y);
			Image img = go.AddComponent<Image>();
			if (sp != null)
			{
				img.sprite = sp;
				img.type = tiled ? Image.Type.Tiled : Image.Type.Simple;
			}
			img.color = color;
			img.raycastTarget = false;
			return img;
		}

		/// <summary>主面板：顶栏浅蓝底 + 标题下方 4px 黄色细线 + 青色顶沿细线。</summary>
		public static void AddPanelDecor(RectTransform panel, float w, float h, Color cyan, Color yellow, Color pale)
		{
			Rect(panel, "BA_HeaderTint", w - 2f, 104f, 0f, h / 2f - 54f, pale);
			Rect(panel, "BA_TopCyanLine", w - 2f, 3f, 0f, h / 2f - 2f, cyan);
			Rect(panel, "BA_TitleYellowLine", 260f, 4f, -w / 2f + 156f, 426f, yellow);
		}

		/// <summary>网格工作区：左侧 8px 青色斜边 + 左下浅蓝三角装饰。</summary>
		public static void AddGridDecor(RectTransform gridBg, float w, float h, Color cyan)
		{
			Rect(gridBg, "BA_CyanEdge", 8f, h - 2f, -w / 2f + 5f, 0f, cyan);
			Rect(gridBg, "BA_CardFoot", 56f, 56f, -w / 2f + 32f, -h / 2f + 30f, Color.white, TriangleSprite());
		}

		/// <summary>详情预览：青色左边条 + 浅蓝三角。</summary>
		public static void AddPreviewDecor(RectTransform preview, float w, float h, Color cyan)
		{
			Rect(preview, "BA_PreviewEdge", 6f, h - 2f, -w / 2f + 4f, 0f, cyan);
			Rect(preview, "BA_PreviewFoot", 44f, 44f, -w / 2f + 26f, -h / 2f + 24f, Color.white, TriangleSprite());
		}

		/// <summary>蓝色进度条（.ba-progress）：浅灰底 + 青蓝填充 + 斜向扫光。</summary>
		public static void AddWaitBar(RectTransform parent, float w, float x, float y, Color cyan, Color track,
			out GameObject barGo, out RectTransform sweep, out RectTransform meterFill)
		{
			GameObject bar = new GameObject("BA_Progress");
			RectTransform br = bar.AddComponent<RectTransform>();
			br.SetParent(parent, false);
			br.sizeDelta = new Vector2(w, 7f);
			br.anchoredPosition = new Vector2(x, y);
			Image bg = br.gameObject.AddComponent<Image>();
			bg.color = track;
			bg.raycastTarget = false;

			GameObject mf = new GameObject("BA_Fill");
			meterFill = mf.AddComponent<RectTransform>();
			meterFill.SetParent(br, false);
			meterFill.anchorMin = new Vector2(0f, 0.5f);
			meterFill.anchorMax = new Vector2(0f, 0.5f);
			meterFill.pivot = new Vector2(0f, 0.5f);
			meterFill.sizeDelta = new Vector2(0f, 7f);
			meterFill.anchoredPosition = new Vector2(-w / 2f, 0f);
			Image mi = mf.AddComponent<Image>();
			mi.color = cyan;
			mi.raycastTarget = false;

			GameObject sw = new GameObject("BA_Shine");
			sweep = sw.AddComponent<RectTransform>();
			sweep.SetParent(br, false);
			sweep.sizeDelta = new Vector2(w * 0.22f, 7f);
			Image si = sw.AddComponent<Image>();
			si.sprite = ShineSprite();
			si.type = Image.Type.Tiled;
			si.color = Color.white;
			si.raycastTarget = false;

			barGo = bar;
		}

		/// <summary>按钮斜切高光与悬停浅蓝反馈（.ba-button:hover / ::after）。</summary>
		public static void AttachHover(Button btn, Color normalBg, Color normalFg)
		{
			if (btn == null) return;
			Image bg = btn.GetComponent<Image>();
			Transform labelT = btn.transform.Find("Label");
			Text lbl = (labelT != null) ? labelT.GetComponent<Text>() : null;
			if (bg == null || lbl == null) return;
			BaHover h = btn.GetComponent<BaHover>();
			if (h == null) h = btn.gameObject.AddComponent<BaHover>();
			Image shine = btn.transform.Find("BA_Shine") != null ? btn.transform.Find("BA_Shine").GetComponent<Image>() : null;
			if (shine == null)
			{
				shine = Rect(btn.GetComponent<RectTransform>(), "BA_Shine",
					btn.GetComponent<RectTransform>().sizeDelta.x - 4f, btn.GetComponent<RectTransform>().sizeDelta.y - 4f,
					0f, 0f, Color.white, ShineSprite(), true);
				shine.gameObject.SetActive(false);
			}
			h.Bg = bg;
			h.Lbl = lbl;
			h.Shine = shine;
			h.NormalBg = normalBg;
			h.NormalFg = normalFg;
			h.HoverBg = UiTheme.Hover;
			h.HoverFg = UiTheme.OnAccent;
			h.Primary = ColorsNear(normalBg, UiTheme.Accent) || ColorsNear(normalBg, UiTheme.Gold);
			ColorBlock cb = btn.colors;
			cb.highlightedColor = Color.white;
			cb.colorMultiplier = 1f;
			btn.colors = cb;
		}

		private static bool ColorsNear(Color a, Color b)
		{
			return Mathf.Abs(a.r - b.r) < 0.08f && Mathf.Abs(a.g - b.g) < 0.08f && Mathf.Abs(a.b - b.b) < 0.08f;
		}

		private class BaHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
		{
			public Image Bg;
			public Text Lbl;
			public Image Shine;
			public Color NormalBg;
			public Color NormalFg;
			public Color HoverBg;
			public Color HoverFg;
			public bool Primary;

			public void OnPointerEnter(PointerEventData e)
			{
				if (Bg == null || Lbl == null) return;
				if (!Primary)
				{
					Bg.color = HoverBg;
					Lbl.color = HoverFg;
				}
				if (Shine != null) Shine.gameObject.SetActive(true);
			}

			public void OnPointerExit(PointerEventData e)
			{
				if (Bg == null || Lbl == null) return;
				if (!Primary)
				{
					Bg.color = NormalBg;
					Lbl.color = NormalFg;
				}
				if (Shine != null) Shine.gameObject.SetActive(false);
			}

			private void OnDestroy()
			{
				Bg = null;
				Lbl = null;
				Shine = null;
			}
		}
	}
}
