// ============================================================================
//  KK Scene Browser —— IMGUI 悬浮窗界面
//  参考 StudioImGuiPanel.cs（Studio SoftBody 窗口骨架）实现：
//  GUILayout.Window + IMGUIUtils.DragResizeEatWindow + 可配置快捷键开关，
//  GUISkin / 圆角矩形 / 统一文字出口，深色卡片 + 青绿强调色。
// ============================================================================

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using BepInEx;
using KKAPI.Utilities;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace KK_SceneBrowser;

public partial class SceneBrowserPlugin : BaseUnityPlugin
{
	private const int ImWindowId = 0x5C3E4;
	private const float ImSideW = 208f;
	private const float ImDetailW = 272f;
	private const float ImGap = 10f;
	private const float ImTitleH = 30f;
	private const float ImPathH = 20f;
	private const float ImFilterH = 72f;
	private const float ImFooterH = 26f;

	private bool _imEnabled = true;
	private bool _imVisible;
	private Rect _imRect;
	private bool _imPlaced;
	private float _imSideScroll;
	private bool _imSideIndicatorReady;
	private Rect _imSideIndicator;
	private int _imSideIndicatorFrame = -1;
	private float _imGridScroll;
	private readonly List<SideRow> _imSideRows = new List<SideRow>();
	private string _imSearch = "";
	private bool _imTyping;
	private int _imDropOwner = -1;
	private string _imNotice;
	private float _imNoticeUntil;
	private ImDialog _imDialog;
	private ImMenu _imMenu;
	private bool _imCollPicker;
	private bool _imDetailModal;
	private int _imDragKind;
	private float _imDragStartY;
	private float _imDragStartVal;
	private int _imLastClickIdx = -1;
	private float _imLastClickTime = -10f;
	private float _imCellW = 190f, _imCellH = 150f;
	private static string _imTipText;
	private static readonly CultureInfo ImInvariant = CultureInfo.InvariantCulture;

	private sealed class ImDialog
	{
		public string Title;
		public string Msg;
		public string YesText = "确定";
		public bool IsInput;
		public string Input;
		public string Placeholder;
		public string[] LinkLabels;
		public string[] LinkUrls;
		public UnityAction OnYes;
		public UnityAction<string> OnInput;
	}

	private sealed class ImMenu
	{
		public readonly List<string> Labels = new List<string>();
		public readonly List<Color> Colors = new List<Color>();
		public readonly List<UnityAction> Actions = new List<UnityAction>();
		public Rect Rect;
	}

	// ========================================================================
	//  外观：GUISkin + 样式 + 圆角矩形（沿用 StudioImGuiPanel.cs 的 PanelStyle）
	// ========================================================================
	private static class ImStyle
	{
		internal static Color Window = new Color(.075f, .086f, .105f),
			Card = new Color(.122f, .137f, .163f),
			Control = new Color(.205f, .228f, .266f),
			Hover = new Color(.27f, .30f, .345f),
			Accent = new Color(.25f, .76f, .72f),
			Text = new Color(.91f, .93f, .95f),
			Dim = new Color(.60f, .65f, .70f),
			Warn = new Color(.95f, .75f, .42f),
			Danger = new Color(.92f, .42f, .42f),
			OnAccent = new Color(.04f, .13f, .13f),
			Knob = new Color(.95f, .97f, .98f),
			Sel = new Color(.25f, .76f, .72f, .28f),
			Gold = new Color(.98f, .82f, .38f),
			Kk = new Color(.36f, .66f, .92f),
			Kks = new Color(.75f, .55f, .92f);

		internal static void SetLight(bool light)
		{
			if (light)
			{
				Window = new Color(.86f, .89f, .93f);
				Card = new Color(.93f, .95f, .97f);
				Control = new Color(.80f, .84f, .89f);
				Hover = new Color(.74f, .79f, .85f);
				Text = new Color(.12f, .16f, .20f);
				Dim = new Color(.36f, .42f, .48f);
				OnAccent = new Color(.98f, .99f, .99f);
				Knob = new Color(.18f, .25f, .30f);
				Sel = new Color(.25f, .76f, .72f, .35f);
			}
			else
			{
				Window = new Color(.075f, .086f, .105f);
				Card = new Color(.122f, .137f, .163f);
				Control = new Color(.205f, .228f, .266f);
				Hover = new Color(.27f, .30f, .345f);
				Text = new Color(.91f, .93f, .95f);
				Dim = new Color(.60f, .65f, .70f);
				OnAccent = new Color(.04f, .13f, .13f);
				Knob = new Color(.95f, .97f, .98f);
				Sel = new Color(.25f, .76f, .72f, .28f);
			}
		}

		internal static GUISkin Skin;
		internal static GUIStyle Label, Bold, Title, Small, Note, Caption, Center, Field, Page, Section,
			WindowStyle, Tip, Lesson;
		internal static Texture2D Reset;
		private static readonly Dictionary<int, GUIStyle> round = new Dictionary<int, GUIStyle>();

		internal static void Make()
		{
			if (Skin != null) return;
			Skin = Object.Instantiate(GUI.skin);
			Skin.hideFlags = HideFlags.HideAndDontSave;
			Label = Words(12, TextAnchor.MiddleLeft);
			Bold = Words(13, TextAnchor.MiddleLeft); Bold.fontStyle = FontStyle.Bold;
			Title = Words(15, TextAnchor.MiddleLeft); Title.fontStyle = FontStyle.Bold;
			Small = Words(10, TextAnchor.MiddleLeft);
			Note = Words(11, TextAnchor.UpperLeft); Note.wordWrap = true; Note.padding = new RectOffset(8, 8, 1, 5);
			Caption = Words(10, TextAnchor.MiddleLeft); Caption.fontStyle = FontStyle.Bold;
			Center = Words(12, TextAnchor.MiddleCenter);
			Tip = new GUIStyle(Note) { padding = new RectOffset(9, 9, 7, 8) };
			Lesson = new GUIStyle(Note) { fontSize = 12, padding = new RectOffset(8, 8, 2, 8) };
			Field = Words(12, TextAnchor.MiddleLeft);
			Field.padding = new RectOffset(5, 5, 0, 0);
			Field.border = new RectOffset(4, 4, 4, 4);
			Field.normal.background = Field.hover.background = Field.focused.background = Field.active.background = Shape(4, Color.white);
			Field.normal.textColor = Field.hover.textColor = Field.focused.textColor = Field.active.textColor = Text;

			Page = new GUIStyle { padding = new RectOffset(0, 6, 0, 6) };
			Section = new GUIStyle { padding = new RectOffset(6, 6, 6, 6), margin = new RectOffset(0, 0, 0, 8), border = new RectOffset(7, 7, 7, 7) };
			Section.normal.background = Shape(7, Color.white);
			WindowStyle = new GUIStyle { padding = new RectOffset(10, 8, 8, 10) };

			GUIStyle thumb = new GUIStyle { fixedWidth = 6f, border = new RectOffset(3, 3, 3, 3), name = "verticalscrollbarthumb" };
			thumb.normal.background = thumb.hover.background = thumb.active.background = Shape(3, new Color(.36f, .40f, .45f));
			Skin.verticalScrollbar = new GUIStyle { fixedWidth = 6f, margin = new RectOffset(2, 0, 0, 0), name = "verticalscrollbar" };
			Skin.verticalScrollbarThumb = thumb;
			Skin.scrollView = new GUIStyle { name = "scrollview" };
			Skin.settings.cursorColor = Accent;
			Skin.settings.selectionColor = new Color(Accent.r, Accent.g, Accent.b, .35f);
			Reset = MakeReset();
		}

		private static GUIStyle Words(int size, TextAnchor anchor)
		{
			return new GUIStyle { font = GUI.skin.font, fontSize = size, alignment = anchor, clipping = TextClipping.Clip, richText = false };
		}

		internal static void Fill(Rect r, Color color, int radius)
		{
			if (Event.current.type != EventType.Repaint || r.width <= 0f || r.height <= 0f) return;
			GUIStyle s;
			if (!round.TryGetValue(radius, out s))
			{
				s = new GUIStyle { border = new RectOffset(radius, radius, radius, radius) };
				s.normal.background = Shape(radius, Color.white);
				round[radius] = s;
			}
			Color was = GUI.backgroundColor;
			GUI.backgroundColor = color;
			s.Draw(r, false, false, false, false);
			GUI.backgroundColor = was;
		}

		internal static void Write(Rect r, string text, GUIStyle style, Color color)
		{
			if (Event.current.type != EventType.Repaint || String.IsNullOrEmpty(text)) return;
			style.normal.textColor = color;
			style.Draw(r, text, false, false, false, false);
		}

		internal static void Picture(Rect r, Texture2D texture, Color color)
		{
			if (Event.current.type != EventType.Repaint || texture == null) return;
			Color was = GUI.color;
			GUI.color = color;
			GUI.DrawTexture(r, texture);
			GUI.color = was;
		}

		private static Texture2D Shape(int radius, Color color)
		{
			int size = radius * 2 + 2;
			Texture2D t = Blank(size);
			for (int y = 0; y < size; ++y)
				for (int x = 0; x < size; ++x)
				{
					float px = x + .5f, py = y + .5f;
					float dx = Mathf.Max(radius - px, px - (size - radius), 0f);
					float dy = Mathf.Max(radius - py, py - (size - radius), 0f);
					color.a = radius == 0 ? 1f : Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + .5f);
					t.SetPixel(x, y, color);
				}
			t.Apply();
			return t;
		}

		private static Texture2D Blank(int size)
		{
			return new Texture2D(size, size, TextureFormat.ARGB32, false)
			{
				hideFlags = HideFlags.HideAndDontSave,
				wrapMode = TextureWrapMode.Clamp
			};
		}

		private static Texture2D MakeReset()
		{
			const int size = 14, fine = 4;
			Texture2D t = Blank(size);
			for (int y = 0; y < size; ++y)
				for (int x = 0; x < size; ++x)
				{
					int hits = 0;
					for (int i = 0; i < fine * fine; ++i)
					{
						float px = x + (i % fine + .5f) / fine - 7f;
						float py = y + (i / fine + .5f) / fine - 6.5f;
						float r = Mathf.Sqrt(px * px + py * py);
						float angle = Mathf.Atan2(py, px) * Mathf.Rad2Deg;
						bool ring = r > 4.1f && r < 5.6f && !(angle > 95f && angle < 165f);
						float along = px + 3.6f;
						bool head = along > 0f && along < 4.2f && Mathf.Abs(py - 4.85f) < along * .7f;
						if (ring || head) hits++;
					}
					t.SetPixel(x, y, new Color(1f, 1f, 1f, hits / (float)(fine * fine)));
				}
			t.Apply();
			return t;
		}
	}

	// ========================================================================
	//  初始化 / 窗口开关 / 输入隔离状态
	// ========================================================================
	private void ImInit()
	{
		// 保持原版 uGUI 全屏布局和全部控件位置，只套用 StudioImGuiPanel.cs 的新配色风格。
		// IMGUI 悬浮窗实现保留在工程内备用，默认不启用，所有入口继续走原版 uGUI 逻辑。
		_imEnabled = false;
	}

	private void ImOnNativePanelOpen()
	{
		_imVisible = true;
		_imPlaced = false;
		_imSideScroll = 0f;
		_imSideIndicatorReady = false;
		_imSideIndicatorFrame = -1;
		_imGridScroll = 0f;
		_imSideRows.Clear();
		_sideDirty = true;
		Log.LogInfo((object)"imgui window opened");
	}

	private void ImClose()
	{
		_imVisible = false;
		_imMenu = null;
		_imDropOwner = -1;
		_imDialog = null;
		_imCollPicker = false;
		_imDetailModal = false;
		RestoreNativeVisuals();
	}

	internal bool ImTextEntryActive
	{
		get
		{
			if (!_imVisible) return false;
			string focused = GUI.GetNameOfFocusedControl();
			return _imTyping || focused == "im_search" || focused == "im_input";
		}
	}

	// ========================================================================
	//  主循环：复用扫描 / 索引 / 读取 / 状态逻辑，仅替换 UI 驱动
	// ========================================================================
	private void ImUpdate()
	{
		try
		{
			ImStyle.SetLight(UiTheme.Light);
			if (_enabled == null || !_enabled.Value)
			{
				if (_imVisible) ImClose();
				return;
			}
			TryPatchBrowserFolders();
			if (_loading)
			{
				float loadElapsed = Time.realtimeSinceStartup - _loadStart;
				bool panelGone = (Object)(object)_panel == (Object)null || (Object)(object)((Component)_panel).gameObject == (Object)null;
				if (panelGone) _loadSawPanelGone = true;
				bool flag = _loadSawPanelGone && !panelGone;
				if (loadElapsed > 30f || (flag && loadElapsed > 0.5f))
				{
					FinishLoading();
				}
				else if (!_loadSawPanelGone && loadElapsed > 8f)
				{
					Log.LogWarning((object)("load never started, abort after " + loadElapsed.ToString("0.0") + "s"));
					FinishLoading();
					ShowNotice("读取没有开始：这张卡可能来自其他游戏版本，或被场景保护插件拦截。");
				}
				else if (panelGone)
				{
					return;
				}
			}
			if ((Object)(object)_panel == (Object)null) ScanForPanel();
			if (!_xuaPatched && !_xuaGaveUp && !_xuaTried) PatchXUnity();
			TryBuildOverwriteButton();

			if (_imNotice != null && Time.realtimeSinceStartup > _imNoticeUntil) _imNotice = null;
			if (!_imVisible)
			{
				if (_hiddenCanvases.Count > 0) RestoreNativeVisuals();
				return;
			}
			if (IsPanelVisible() && (_hideNativeCfg == null || _hideNativeCfg.Value)) HideNativeVisuals();
			ApplyLastPos();
			if (!_scanRunning && AllCount() == 0 && !_scanComplete) StartScan();
			if (_view.Count == 0 && AllCount() > 0)
			{
				RefreshView(keepPos: true);
				for (int i = 0; i < 8; i++) ImPumpThumbnails();
			}
			if (_needsRefresh)
			{
				_needsRefresh = false;
				ApplyLastPos();
				if (_scanComplete)
				{
					if (AllCount() > 0) { RefreshView(keepPos: true); CheckRootChangedAsync(); }
					else StartScan();
				}
				else if (AllCount() > 0) RefreshView(keepPos: true);
				else if (!_scanRunning) StartScan();
			}
			if (_rootDirty)
			{
				_rootDirty = false;
				if (!_scanRunning)
				{
					Log.LogInfo((object)"scan: root changed, rescan");
					StartScan();
				}
			}
			if (_sideDirty)
			{
				_sideDirty = false;
				ImBuildSideRows();
			}
			ImPumpThumbnails();
			ImHandleKeys();
		}
		catch (Exception ex)
		{
			Log.LogError((object)("ImUpdate: " + ex));
			_panel = null;
		}
	}

	private void ImPumpThumbnails()
	{
		if (_view.Count == 0) return;
		float budget = (_thumbBudgetMs != null) ? _thumbBudgetMs.Value : 6f;
		float start = Time.realtimeSinceStartup * 1000f;
		int cols = Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		float cellW = _imCellW;
		float cellH = _imCellH;
		int firstRow = Mathf.Max(0, Mathf.FloorToInt(_imGridScroll / (cellH + 8f)) - 1);
		int lastRow = firstRow + Mathf.CeilToInt(ImBodyHeight() / (cellH + 8f)) + 2;
		int from = firstRow * cols;
		int to = Mathf.Min(_view.Count - 1, (lastRow + 1) * cols - 1);
		int done = 0;
		for (int i = from; i <= to; i++)
		{
			Entry e = _view[i];
			if ((Object)(object)e.Tex != (Object)null || e.TexFailed) continue;
			try
			{
				e.Tex = PngAssist.LoadTexture(e.Path);
				if ((Object)(object)e.Tex == (Object)null) e.TexFailed = true;
				else TouchTex(e);
			}
			catch (Exception) { e.TexFailed = true; }
			done++;
			if (done >= 4 || Time.realtimeSinceStartup * 1000f - start > budget) break;
		}
	}

	private void ImHandleKeys()
	{
		Event e = Event.current;
		if (e == null || e.type != EventType.KeyDown) return;
		if (_imTyping || (Studio.Studio.IsInstance() && Studio.Studio.Instance.isInputNow)) return;
		if (e.keyCode == KeyCode.Escape)
		{
			if (_imMenu != null) { _imMenu = null; e.Use(); return; }
			if (_imDropOwner >= 0) { _imDropOwner = -1; e.Use(); return; }
			if (_imCollPicker || _imDetailModal) { _imCollPicker = false; _imDetailModal = false; e.Use(); return; }
			if (_imDialog != null) { _imDialog = null; e.Use(); return; }
			if (_batchMode) { _batchMode = false; _multi.Clear(); e.Use(); return; }
			if (_searchText.Length > 0) { _searchText = ""; _imSearch = ""; RefreshView(keepPos: true); e.Use(); return; }
			ImClose();
			e.Use();
			return;
		}
		if (_imDialog != null || _imCollPicker || _imDetailModal) return;
		int delta = 0;
		if (e.keyCode == KeyCode.UpArrow) delta = -1;
		else if (e.keyCode == KeyCode.DownArrow) delta = 1;
		else if (e.keyCode == KeyCode.LeftArrow) delta = -Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		else if (e.keyCode == KeyCode.RightArrow) delta = Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		else if (e.keyCode == KeyCode.PageUp) delta = -3 * Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		else if (e.keyCode == KeyCode.PageDown) delta = 3 * Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		else if (e.keyCode == KeyCode.Home) { ImSelect(0); e.Use(); return; }
		else if (e.keyCode == KeyCode.End) { ImSelect(_view.Count - 1); e.Use(); return; }
		else if (e.keyCode == KeyCode.Return && _selected >= 0 && _selected < _view.Count)
		{
			ImLoadAt(_selected);
			e.Use();
			return;
		}
		if (delta != 0)
		{
			ImSelect(Mathf.Clamp(_selected < 0 ? 0 : _selected + delta, 0, _view.Count - 1));
			e.Use();
		}
	}

	private void ImSelect(int idx)
	{
		if (idx < 0 || idx >= _view.Count) return;
		_selected = idx;
		float cellH = _imCellH;
		int cols = Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		int row = idx / cols;
		float y = row * (cellH + 8f);
		float viewH = ImBodyHeight();
		if (y < _imGridScroll) _imGridScroll = y;
		else if (y + cellH > _imGridScroll + viewH) _imGridScroll = y + cellH - viewH;
	}

	// ========================================================================
	//  OnGUI 绘制入口
	// ========================================================================
	private void ImOnGUI()
	{
		if (!_imEnabled || !_imVisible || (_enabled != null && !_enabled.Value)) return;
		GUISkin previous = GUI.skin;
		try
		{
			if (ImStyle.Skin == null)
			{
				GUI.skin = IMGUIUtils.SolidBackgroundGuiSkin;
				ImStyle.Make();
			}
			GUI.skin = ImStyle.Skin;
			if (!_imPlaced)
			{
				_imPlaced = true;
				float w = Mathf.Min(1240f, Screen.width - 80f);
				float h = Mathf.Min(760f, Screen.height - 100f);
				_imRect = new Rect(Mathf.Max(40f, (Screen.width - w) / 2f), Mathf.Max(40f, (Screen.height - h) / 2f), w, h);
			}
			_imRect = GUILayout.Window(ImWindowId, _imRect, ImDrawWindow, GUIContent.none, ImStyle.WindowStyle);
			_imRect.width = Mathf.Clamp(_imRect.width, 720f, Mathf.Max(720f, Screen.width));
			_imRect.height = Mathf.Clamp(_imRect.height, 440f, Mathf.Max(440f, Screen.height));
			_imRect.x = Mathf.Clamp(_imRect.x, 100f - _imRect.width, Screen.width - 100f);
			_imRect.y = Mathf.Clamp(_imRect.y, 0f, Screen.height - 30f);
		}
		finally
		{
			GUI.skin = previous;
		}
	}

	private static bool ImPointed(Rect r)
	{
		return Event.current != null && r.Contains(Event.current.mousePosition);
	}

	private static bool ImClick(Rect r, int button = 0)
	{
		Event e = Event.current;
		if (e == null || e.type != EventType.MouseDown || e.button != button || !r.Contains(e.mousePosition)) return false;
		e.Use();
		return true;
	}

	private static bool ImChip(Rect r, string text, bool on, string tooltip = null)
	{
		bool hover = ImPointed(r);
		if (on || hover) ImStyle.Fill(r, hover ? ImStyle.Hover : ImStyle.Accent, 5);
		else ImStyle.Fill(r, ImStyle.Control, 5);
		ImStyle.Write(r, text, ImStyle.Center, on ? ImStyle.OnAccent : (hover ? ImStyle.Text : ImStyle.Dim));
		if (!String.IsNullOrEmpty(tooltip) && hover) ImTip(tooltip);
		return ImClick(r);
	}

	private static void ImTip(string text)
	{
		_imTipText = text;
	}

	private static Color ImShade(Color c)
	{
		if (!GUI.enabled) c.a *= .45f;
		return c;
	}

	private void ImDrawWindow(int id)
	{
		Event e = Event.current;
		if (e == null) return;
		// GUILayout.Window 在 Layout 事件里按回调产生的 GUILayout 内容自动重算窗口大小。
		// 本窗口全部使用显式 Rect 绘制，必须显式占满目标尺寸，否则会塌缩到 WindowStyle.padding（18x18）的小方块。
		float padX = ImStyle.WindowStyle.padding.left + ImStyle.WindowStyle.padding.right;
		float padY = ImStyle.WindowStyle.padding.top + ImStyle.WindowStyle.padding.bottom;
		GUILayoutUtility.GetRect(Mathf.Max(1f, _imRect.width - padX), Mathf.Max(1f, _imRect.height - padY));
		_imTyping = GUI.GetNameOfFocusedControl() == "im_search" || GUI.GetNameOfFocusedControl() == "im_input";
		ImStyle.Fill(new Rect(0f, 0f, _imRect.width, _imRect.height), ImStyle.Window, 8);
		float x = 10f, w = _imRect.width - 20f, y = 8f;
		ImDrawTitle(x, y, w);
		y += ImTitleH + 2f;
		ImDrawPath(x, y, w);
		y += ImPathH + 4f;
		ImDrawFilter(x, y, w);
		y += ImFilterH + 4f;
		float bodyH = ImBodyHeight();
		ImDrawSide(10f, y, ImSideW, bodyH);
		float gridX = 10f + ImSideW + ImGap;
		float detailX = 10f + w - ImDetailW;
		float gridW = detailX - gridX - ImGap;
		ImDrawGrid(gridX, y, gridW, bodyH);
		ImDrawDetail(detailX, y, ImDetailW, bodyH);
		ImDrawFooter(10f, y + bodyH + 4f, w);

		if (_imMenu != null) ImDrawMenu();
		if (_imDropOwner >= 0) ImDrawDrop();
		if (_imCollPicker) ImDrawCollPicker();
		if (_imDetailModal) ImDrawDetailModal();
		if (_imDialog != null) ImDrawDialog();
		if (_imNotice != null) ImDrawNotice();
		if (_loading) ImDrawLoading();
		ImDrawTip();
		_imRect = IMGUIUtils.DragResizeEatWindow(id, _imRect);
	}

	private float ImBodyHeight()
	{
		return Mathf.Max(180f, _imRect.height - (8f + ImTitleH + 2f + ImPathH + 4f + ImFilterH + 4f + ImFooterH + 14f));
	}

	private void OnGUI()
	{
		ImOnGUI();
	}

	// ========================================================================
	//  标题栏 / 路径 / 筛选条
	// ========================================================================
	private void ImDrawTitle(float x, float y, float w)
	{
		Rect r = new Rect(x, y, w, ImTitleH - 2f);
		ImStyle.Fill(r, ImStyle.Card, 6);
		ImStyle.Write(new Rect(r.x + 10f, r.y, 230f, r.height), "SD卡管理器  v" + Version, ImStyle.Title, ImStyle.Text);
		ImStyle.Write(new Rect(r.x + 245f, r.y + 2f, 120f, r.height), "IMG", ImStyle.Small, ImStyle.Dim);

		string compat = CompatOn() ? "兼容：开" : "兼容：关";
		if (ImChip(new Rect(r.xMax - 358f, r.y + 3f, 72f, 22f), compat, CompatOn(), "关掉版本筛选与读取拦截")) ImToggleCompat();
		if (ImChip(new Rect(r.xMax - 282f, r.y + 3f, 72f, 22f), UiTheme.Light ? "主题：日" : "主题：夜", false, "切换深浅色")) OnClickTheme();
		bool ov = _ovConfirmCfg == null || _ovConfirmCfg.Value;
		if (ImChip(new Rect(r.xMax - 206f, r.y + 3f, 84f, 22f), ov ? "覆盖确认：开" : "覆盖确认：关", ov, "覆盖数据前二次确认")) ImToggleOvConfirm();
		if (ImChip(new Rect(r.xMax - 118f, r.y + 3f, 72f, 22f), "更新索引", false, "重新扫描场景卡")) OnClickRefreshIndex();
		if (ImChip(new Rect(r.xMax - 42f, r.y + 3f, 34f, 22f), "×", false, "关闭面板（快捷键可重新打开）")) ImClose();
	}

	private void ImDrawPath(float x, float y, float w)
	{
		StringBuilderEx sb = new StringBuilderEx();
		sb.Add("UserData / studio / scene");
		if (_author != null)
		{
			sb.Add(" / ").Add(_author.Length == 0 ? "未分类" : _author);
			if (!String.IsNullOrEmpty(_sub)) sb.Add(" / ").Add(_sub);
		}
		sb.Add("   ·   ").Add(AllCount().ToString()).Add(" 张   ·   ").Add(FormatSize(TotalSize()));
		if (_saveToAuthor != null && _saveToAuthor.Value)
		{
			string t = SaveTargetText(SceneRoot());
			if (!String.IsNullOrEmpty(t)) sb.Add("   ·   存卡 → ").Add(t);
		}
		ImStyle.Write(new Rect(x + 4f, y, w - 8f, ImPathH - 2f), sb.ToString(), ImStyle.Small, ImStyle.Dim);
	}

	private void ImDrawFilter(float x, float y, float w)
	{
		Rect card = new Rect(x, y, w, ImFilterH - 4f);
		ImStyle.Fill(card, ImStyle.Card, 6);
		float row1 = y + 4f, row2 = y + 34f;
		float cx = x + 8f;

		string[] sortNames = { "修改时间", "创建日期", "名称", "大小", "版本", "时长" };
		Rect sortR = new Rect(cx, row1, 96f, 24f);
		if (ImChip(sortR, sortNames[Mathf.Clamp(_sortMode, 0, 5)] + " ▼", false)) _imDropOwner = 6;
		cx += 102f;
		if (ImChip(new Rect(cx, row1, 24f, 24f), _sortDesc ? "↓" : "↑", _sortDesc, "升降序")) OnToggleOrder();
		cx += 30f;
		// 缩略图列数滑杆
		Rect track = new Rect(cx + 4f, row1 + 9f, 88f, 4f);
		ImStyle.Fill(track, ImStyle.Control, 2);
		int cols = Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		float t = (cols - 4f) / 6f;
		ImStyle.Fill(new Rect(track.x, track.y, Mathf.Max(4f, track.width * t), 4f), ImStyle.Accent, 2);
		ImStyle.Fill(new Rect(track.x + track.width * t - 5f, row1 + 6f, 10f, 10f), ImStyle.Knob, 5);
		Event e = Event.current;
		if (e.type == EventType.MouseDown && e.button == 0 && new Rect(cx, row1, 100f, 24f).Contains(e.mousePosition))
		{
			int c = Mathf.Clamp(4 + Mathf.RoundToInt(Mathf.Clamp01((e.mousePosition.x - track.x) / track.width) * 6f), 4, 10);
			if (_colCountCfg != null) _colCountCfg.Value = c;
			ImColsChanged(c);
			e.Use();
		}
		ImStyle.Write(new Rect(cx + 98f, row1, 44f, 24f), cols + " 列", ImStyle.Small, ImStyle.Dim);
		cx += 148f;
		if (ImChip(new Rect(cx, row1, 52f, 24f), _searchByAuthor ? "作者 ▼" : "名字 ▼", false, "搜索范围")) _imDropOwner = 8;
		cx += 58f;
		Rect searchR = new Rect(cx, row1, Mathf.Min(260f, card.xMax - cx - 150f), 24f);
		ImStyle.Fill(searchR, ImStyle.Control, 4);
		GUI.SetNextControlName("im_search");
		GUI.backgroundColor = ImStyle.Control;
		string typed = GUI.TextField(searchR, _imSearch, ImStyle.Field);
		GUI.backgroundColor = Color.white;
		if (typed != _imSearch)
		{
			_imSearch = typed;
			OnSearchChanged(typed);
		}
		if (e.type == EventType.KeyDown && GUI.GetNameOfFocusedControl() == "im_search")
		{
			if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.Escape) { GUI.FocusControl(null); e.Use(); }
		}
		ImStyle.Write(new Rect(card.xMax - 138f, row1, 130f, 24f), _view.Count + " / " + AllCount() + " 张", ImStyle.Center, ImStyle.Dim);

		float chipX = x + 8f;
		for (int i = 0; i <= 6; i++)
		{
			bool on = ChipOn(i);
			string label = ChipLabel(i);
			float cw = Mathf.Clamp(ImStyle.Center.CalcSize(new GUIContent(label)).x + 22f, 68f, 176f);
			if (ImChip(new Rect(chipX, row2, cw, 24f), label, on))
			{
				if (i >= 3) _imDropOwner = (i == 6) ? 7 : i;
				else ImChipClick(i);
			}
			chipX += cw + 6f;
			if (chipX > card.xMax - 70f) break;
		}
	}

	private void ImToggleCompat()
	{
		bool flag = !CompatOn();
		if (_compatCfg != null) _compatCfg.Value = flag;
		_verMode = flag ? 0 : (_isKks ? 1 : 2);
		Log.LogInfo((object)("compat mode: " + (flag ? "on (no blocking)" : "off")));
		RefreshView();
	}

	private void ImToggleOvConfirm()
	{
		if (_ovConfirmCfg != null) _ovConfirmCfg.Value = !_ovConfirmCfg.Value;
	}

	private void ImColsChanged(int c)
	{
		_colCount = c;
		RefreshView(keepPos: true);
	}

	private void ImChipClick(int i)
	{
		if (i == 0)
		{
			_sizeMode = 0; _durMode = 0; _collFilter = null;
		}
		else if (i == 1 || i == 2)
		{
			_collFilter = null; ResetAuthorFilter();
		}
		_chip = i;
		RefreshView();
	}

	// ========================================================================
	//  左侧作者 / 目录树
	// ========================================================================
	private void ImBuildSideRows()
	{
		_imSideRows.Clear();
		Dictionary<string, TreeNode> trees = BuildAuthorTrees();
		string root = SceneRoot();
		_imSideRows.Add(new SideRow
		{
			Label = "全部作者",
			Count = AllCount(),
			Key = "A:",
			OnClick = (UnityAction)delegate { PickAllAuthors(); }
		});
		List<KeyValuePair<string, int>> items = AuthorItems();
		for (int i = 0; i < items.Count; i++)
		{
			string key = items[i].Key;
			TreeNode tree;
			if (!trees.TryGetValue(key, out tree)) tree = new TreeNode { Name = "", Path = "" };
			string k = AuthorKey(key);
			SideRow row = new SideRow
			{
				Label = key.Length == 0 ? "未分类" : key,
				Count = items[i].Value,
				Depth = 0,
				HasChildren = tree.Children.Count > 0,
				Key = k,
				Dir = NodeDir(root, key, ""),
				Expanded = _expanded.Contains(k)
			};
			string a = key;
			row.OnClick = (UnityAction)delegate { PickAuthorToggle(a); };
			if (row.HasChildren) row.OnToggle = (UnityAction)delegate { ToggleExpand(k); };
			_imSideRows.Add(row);
			if (!row.Expanded || tree.Children.Count <= 0) continue;
			if (tree.Direct > 0)
			{
				_imSideRows.Add(new SideRow
				{
					Label = "（根目录）",
					Count = tree.Direct,
					Depth = 1,
					Key = NodeKey(key, ""),
					Dir = NodeDir(root, key, ""),
					OnClick = (UnityAction)delegate { PickNode(a, ""); }
				});
			}
			FlattenNode(tree, 1, key, root, _imSideRows);
		}
	}

	private void ImDrawSide(float x, float y, float w, float h)
	{
		Rect box = new Rect(x, y, w, h);
		ImStyle.Fill(box, ImStyle.Card, 6);
		ImStyle.Write(new Rect(x + 10f, y, w - 20f, 22f), "作者 / 目录", ImStyle.Caption, ImStyle.Dim);
		ImStyle.Fill(new Rect(x + 6f, y + 23f, w - 12f, 1f), ImStyle.Control, 0);
		float top = y + 26f;
		float viewH = h - 30f;
		float rowH = 24f;
		float maxScroll = Mathf.Max(0f, _imSideRows.Count * rowH - viewH);
		_imSideScroll = Mathf.Clamp(_imSideScroll, 0f, maxScroll);

		Event e = Event.current;
		if (e.type == EventType.ScrollWheel && box.Contains(e.mousePosition))
		{
			_imSideScroll = Mathf.Clamp(_imSideScroll + e.delta.y * 36f, 0f, maxScroll);
			e.Use();
		}
		if (maxScroll > 0f)
		{
			float thumbH = Mathf.Max(24f, viewH * viewH / (_imSideRows.Count * rowH));
			float ty = top + (viewH - thumbH) * (_imSideScroll / maxScroll);
			Rect sb = new Rect(box.xMax - 8f, ty, 5f, thumbH);
			ImStyle.Fill(sb, ImStyle.Control, 2);
			if (ImClick(sb)) { _imDragKind = 1; _imDragStartY = e.mousePosition.y; _imDragStartVal = _imSideScroll; }
		}
		if (_imDragKind == 1)
		{
			if (e.type == EventType.MouseDrag)
			{
				_imSideScroll = Mathf.Clamp(_imDragStartVal + (e.mousePosition.y - _imDragStartY) * (_imSideRows.Count * rowH / Mathf.Max(1f, viewH)), 0f, maxScroll);
				e.Use();
			}
			else if (e.type == EventType.MouseUp) { _imDragKind = 0; e.Use(); }
		}

		string current = CurrentSideKey();
		int selectedIndex = _imSideRows.FindIndex(delegate(SideRow row) {
			return string.Equals(row.Key, current, StringComparison.OrdinalIgnoreCase);
		});
		if (selectedIndex < 0) _imSideIndicatorReady = false;
		else
		{
			float inset = Mathf.Min(_imSideRows[selectedIndex].Depth, 5) * 11f;
			Rect target = new Rect(x + 4f + inset, selectedIndex * rowH, w - 16f - inset, rowH - 1f);
			if (!_imSideIndicatorReady) { _imSideIndicator = target; _imSideIndicatorReady = true; }
			else if (Event.current.type == EventType.Repaint && _imSideIndicatorFrame != Time.frameCount)
			{
				float k = 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime);
				_imSideIndicator = new Rect(
					Mathf.Lerp(_imSideIndicator.x, target.x, k),
					Mathf.Lerp(_imSideIndicator.y, target.y, k),
					Mathf.Lerp(_imSideIndicator.width, target.width, k), target.height);
			}
			if (Event.current.type == EventType.Repaint) _imSideIndicatorFrame = Time.frameCount;
			float iy = top + _imSideIndicator.y - _imSideScroll;
			float clipTop = Mathf.Max(top, iy);
			float clipBottom = Mathf.Min(top + viewH, iy + _imSideIndicator.height);
			if (clipBottom > clipTop)
				ImStyle.Fill(new Rect(_imSideIndicator.x, clipTop, _imSideIndicator.width, clipBottom - clipTop), ImStyle.Sel, 4);
		}
		for (int i = 0; i < _imSideRows.Count; i++)
		{
			float ry = top + i * rowH - _imSideScroll;
			if (ry + rowH < top) continue;
			if (ry > top + viewH) break;
			SideRow row = _imSideRows[i];
			Rect r = new Rect(x + 4f, ry, w - 16f, rowH - 1f);
			bool sel = String.Equals(row.Key, current, StringComparison.OrdinalIgnoreCase);
			bool hover = ImPointed(r);
			if (!sel && hover) ImStyle.Fill(r, new Color(1f, 1f, 1f, .05f), 4);

			int depth = Mathf.Min(row.Depth, 5);
			float left = r.x + 6f + depth * 11f;
			bool hasToggle = row.OnToggle != null;
			if (hasToggle)
			{
				Rect arrow = new Rect(left, r.y, 14f, r.height);
				ImStyle.Write(arrow, row.Expanded ? "▼" : "►", ImStyle.Small, ImStyle.Dim);
				if (ImClick(arrow)) row.OnToggle.Invoke();
				left += 14f;
			}
			float countW = row.Count >= 0 ? 46f : 0f;
			int budget = Mathf.Max(3, Mathf.FloorToInt((r.xMax - left - countW - 4f) / 6.5f));
			ImStyle.Write(new Rect(left, r.y, r.xMax - left - countW - 2f, r.height), Clip(row.Label, budget), ImStyle.Label, sel ? ImStyle.Text : ImStyle.Dim);
			if (row.Count >= 0)
				ImStyle.Write(new Rect(r.xMax - 44f, r.y, 40f, r.height), row.Count.ToString(), ImStyle.Small, sel ? ImStyle.Accent : ImStyle.Dim);
			if (ImClick(r)) OnSideRowClick(row);
		}
	}

	// ========================================================================
	//  中间卡片网格（虚拟滚动，16120 张卡只绘制可见区域）
	// ========================================================================
	private void ImDrawGrid(float x, float y, float w, float h)
	{
		Rect box = new Rect(x, y, w, h);
		ImStyle.Fill(box, ImStyle.Window, 6);
		int cols = Mathf.Clamp(_colCountCfg != null ? _colCountCfg.Value : 4, 4, 10);
		float gap = 8f;
		float cellW = Mathf.Max(96f, (w - 16f - gap * (cols - 1)) / cols);
		float cellH = cellW * 9f / 16f + 44f;
		_imCellW = cellW;
		_imCellH = cellH;
		int rows = (_view.Count + cols - 1) / cols;
		float contentH = rows == 0 ? 0f : rows * (cellH + gap) + 8f;
		float maxScroll = Mathf.Max(0f, contentH - h);
		_imGridScroll = Mathf.Clamp(_imGridScroll, 0f, maxScroll);
		Event e = Event.current;
		if (e.type == EventType.ScrollWheel && box.Contains(e.mousePosition))
		{
			_imGridScroll = Mathf.Clamp(_imGridScroll + e.delta.y * 64f, 0f, maxScroll);
			e.Use();
		}
		if (maxScroll > 0f)
		{
			float thumbH = Mathf.Max(24f, h * h / contentH);
			float ty = box.y + (h - thumbH) * (_imGridScroll / maxScroll);
			Rect sb = new Rect(box.xMax - 7f, ty, 5f, thumbH);
			ImStyle.Fill(sb, ImStyle.Control, 2);
			if (ImClick(sb)) { _imDragKind = 2; _imDragStartY = e.mousePosition.y; _imDragStartVal = _imGridScroll; e.Use(); }
		}
		if (_imDragKind == 2)
		{
			if (e.type == EventType.MouseDrag)
			{
				_imGridScroll = Mathf.Clamp(_imDragStartVal + (e.mousePosition.y - _imDragStartY) * (contentH / Mathf.Max(1f, h)), 0f, maxScroll);
				e.Use();
			}
			else if (e.type == EventType.MouseUp) { _imDragKind = 0; e.Use(); }
		}

		if (_view.Count == 0)
		{
			ImStyle.Write(box, _scanRunning ? ("正在索引 " + _scanDone + " / " + AllCount() + " 张…") : "没有符合条件的场景卡", ImStyle.Center, ImStyle.Dim);
			return;
		}
		int firstRow = Mathf.Max(0, Mathf.FloorToInt(_imGridScroll / (cellH + gap)) - 1);
		int lastRow = Mathf.Min(rows - 1, Mathf.CeilToInt((_imGridScroll + h) / (cellH + gap)) + 1);
		Texture2D ph = PlaceholderTex();
		for (int row = firstRow; row <= lastRow; row++)
		{
			for (int col = 0; col < cols; col++)
			{
				int idx = row * cols + col;
				if (idx >= _view.Count) break;
				float cx = box.x + 8f + col * (cellW + gap);
				float cy = box.y + 4f + row * (cellH + gap) - _imGridScroll;
				Rect r = new Rect(cx, cy, cellW, cellH);
				if (r.yMax < box.y || r.y > box.yMax) continue;
				Entry entry = _view[idx];
				bool sel = idx == _selected;
				bool multi = _multi.Contains(entry.Path);
				bool hover = ImPointed(r);
				Color bg = sel ? ImStyle.Sel : (hover ? ImStyle.Hover : ImStyle.Card);
				ImStyle.Fill(r, bg, 6);
				if (sel || multi)
					ImStyle.Fill(new Rect(r.x, r.y, r.width, 2f), multi ? ImStyle.Gold : ImStyle.Accent, 1);
				Rect imgR = new Rect(r.x + 4f, r.y + 4f, r.width - 8f, cellH - 48f);
				Texture2D tex = (Object)(object)entry.Tex != (Object)null ? entry.Tex : ph;
				ImStyle.Picture(imgR, tex, Color.white);
				ImStyle.Write(new Rect(r.x + 6f, r.y + cellH - 42f, r.width - 12f, 20f), Clip(entry.Name ?? "", Mathf.Max(4, Mathf.FloorToInt((r.width - 12f) / 7f))), ImStyle.Label, sel ? ImStyle.Text : ImStyle.Text);
				string meta = FormatSize(entry.Size);
				if (entry.ObjCount > 0) meta += " · " + entry.ObjCount + " 对象";
				ImStyle.Write(new Rect(r.x + 6f, r.y + cellH - 22f, r.width - 12f, 18f), meta, ImStyle.Small, ImStyle.Dim);
				if (_favs.Contains(entry.Path))
					ImStyle.Write(new Rect(r.xMax - 20f, r.y + 4f, 16f, 18f), "★", ImStyle.Center, ImStyle.Gold);
				if (_batchMode)
				{
					Rect cb = new Rect(r.x + 6f, r.y + 6f, 16f, 16f);
					ImStyle.Fill(cb, multi ? ImStyle.Accent : ImStyle.Control, 3);
					if (multi) ImStyle.Write(cb, "✓", ImStyle.Center, ImStyle.OnAccent);
				}

				if (ImClick(r, 1)) { ImSelect(idx); ImCardMenu(idx); continue; }
				if (ImClick(r, 0))
				{
					bool isDouble = idx == _imLastClickIdx && Time.realtimeSinceStartup - _imLastClickTime <= 0.4f;
					_imLastClickIdx = idx;
					_imLastClickTime = Time.realtimeSinceStartup;
					if (isDouble) { _imLastClickIdx = -1; ImLoadAt(idx); }
					else ImCellClick(idx, e.shift, e.control);
				}
			}
		}
	}

	private void ImCellClick(int idx, bool shift, bool ctrl)
	{
		if (_batchMode || shift || ctrl)
		{
			Entry entry = _view[idx];
			if (shift && _anchorIdx >= 0 && _anchorIdx < _view.Count)
			{
				int a = Mathf.Min(_anchorIdx, idx), b = Mathf.Max(_anchorIdx, idx);
				for (int i = a; i <= b; i++) _multi.Add(_view[i].Path);
			}
			else
			{
				_anchorIdx = idx;
				if (!_multi.Add(entry.Path)) _multi.Remove(entry.Path);
			}
			_selected = idx;
			return;
		}
		SelectIndex(idx);
	}

	// ========================================================================
	//  右侧详情面板
	// ========================================================================
	private void ImDrawDetail(float x, float y, float w, float h)
	{
		Rect box = new Rect(x, y, w, h);
		ImStyle.Fill(box, ImStyle.Card, 6);
		if (_selected < 0 || _selected >= _view.Count)
		{
			ImStyle.Write(box, "未选择卡片", ImStyle.Center, ImStyle.Dim);
			return;
		}
		Entry e = _view[_selected];
		float pad = 10f, cx = x + pad, cw = w - pad * 2f, cy = y + 8f;
		float imgH = cw * 9f / 16f;
		Texture2D ph = PlaceholderTex();
		ImStyle.Picture(new Rect(cx, cy, cw, imgH), (Object)(object)e.Tex != (Object)null ? e.Tex : ph, Color.white);
		if (ImClick(new Rect(cx, cy, cw, imgH))) _imDetailModal = true;
		cy += imgH + 8f;
		ImStyle.Write(new Rect(cx, cy, cw, 24f), Clip(e.Name ?? "", Mathf.Max(4, Mathf.FloorToInt(cw / 8f))), ImStyle.Bold, ImStyle.Text);
		cy += 26f;
		ImStyle.Write(new Rect(cx, cy, cw, 18f), Clip(e.Path ?? "", Mathf.Max(4, Mathf.FloorToInt(cw / 5.5f))), ImStyle.Small, ImStyle.Dim);
		cy += 24f;
		string[] keys = { "作者", "对象", "大小", "时长", "创建", "修改", "版本", "类型" };
		string[] vals = {
			String.IsNullOrEmpty(e.Author) ? "未分类" : e.Author,
			e.ObjCount > 0 ? e.ObjCount.ToString() : "-",
			FormatSize(e.Size),
			e.DurParsed > 0 && e.Dur > 0f ? FormatDur(e.Dur) : "-",
			e.CTime != DateTime.MinValue ? e.CTime.ToString("yyyy-MM-dd") : "-",
			e.MTime != DateTime.MinValue ? e.MTime.ToString("yyyy-MM-dd HH:mm") : "-",
			String.IsNullOrEmpty(e.Ver) ? "-" : e.Ver,
			String.IsNullOrEmpty(e.Sub) ? "根目录" : e.Sub
		};
		for (int i = 0; i < keys.Length; i++)
		{
			ImStyle.Write(new Rect(cx, cy, 48f, 20f), keys[i], ImStyle.Small, ImStyle.Dim);
			ImStyle.Write(new Rect(cx + 50f, cy, cw - 50f, 20f), Clip(vals[i], Mathf.Max(4, Mathf.FloorToInt((cw - 50f) / 6f))), ImStyle.Small, ImStyle.Text);
			cy += 21f;
		}
		cy += 4f;
		Rect btn1 = new Rect(cx, cy, (cw - 6f) / 2f, 28f);
		Rect btn2 = new Rect(cx + (cw + 6f) / 2f, cy, (cw - 6f) / 2f, 28f);
		if (ImAct(btn1, "读取", false)) ImLoadAt(_selected);
		if (ImAct(btn2, "导入", false)) ImImportAt(_selected);
		cy += 34f;
		Rect btn3 = new Rect(cx, cy, (cw - 6f) / 2f, 26f);
		Rect btn4 = new Rect(cx + (cw + 6f) / 2f, cy, (cw - 6f) / 2f, 26f);
		if (ImAct(btn3, _favs.Contains(e.Path) ? "★ 已收藏" : "☆ 收藏", false)) ToggleFav(e.Path);
		if (ImAct(btn4, "分类…", false)) _imCollPicker = true;
		cy += 32f;
		if (ImAct(new Rect(cx, cy, cw, 26f), "卡片操作…", false)) ImCardMenu(_selected);
	}

	private static bool ImAct(Rect r, string text, bool accent)
	{
		bool hover = ImPointed(r);
		ImStyle.Fill(r, accent ? (hover ? ImStyle.Accent : new Color(.20f, .62f, .58f)) : (hover ? ImStyle.Hover : ImStyle.Control), 5);
		ImStyle.Write(r, text, ImStyle.Center, accent ? ImStyle.OnAccent : ImStyle.Text);
		return ImClick(r);
	}

	// ========================================================================
	//  底栏
	// ========================================================================
	private void ImDrawFooter(float x, float y, float w)
	{
		Rect r = new Rect(x, y, w, ImFooterH - 4f);
		ImStyle.Fill(r, ImStyle.Card, 5);
		string status = _batchMode
			? (_multi.Count == 0 ? "批量模式：点卡片勾选，Shift 连选，Esc 退出" : ("已选 " + _multi.Count + " 张"))
			: (_selected >= 0 && _selected < _view.Count ? _view[_selected].Name + "  ·  " + FormatSize(_view[_selected].Size) : "未选择");
		ImStyle.Write(new Rect(r.x + 10f, r.y, r.width - 240f, r.height), status, ImStyle.Small, ImStyle.Dim);
		if (ImChip(new Rect(r.xMax - 226f, r.y + 2f, 66f, 20f), _batchMode ? "退出批量" : "批量", _batchMode)) ImToggleBatch();
		if (_batchMode)
		{
			if (ImChip(new Rect(r.xMax - 154f, r.y + 2f, 70f, 20f), "★ 收藏", false)) ImBatchFav(true);
			if (ImChip(new Rect(r.xMax - 78f, r.y + 2f, 70f, 20f), "删除", false)) ImBatchDelete();
		}
		else
		{
			ImStyle.Write(new Rect(r.xMax - 220f, r.y, 212f, r.height), "双击读取 · 右键菜单 · F12 开关", ImStyle.Small, ImStyle.Dim);
		}
	}

	private void ImToggleBatch()
	{
		_batchMode = !_batchMode;
		if (!_batchMode) _multi.Clear();
	}

	private void ImBatchFav(bool add)
	{
		List<Entry> list = SelEntries();
		foreach (Entry e in list)
		{
			if (add) _favs.Add(e.Path);
			else _favs.Remove(e.Path);
		}
		SaveFavs();
		RefreshView(keepPos: true);
	}

	private void ImBatchDelete()
	{
		List<Entry> list = SelEntries();
		if (list.Count == 0) return;
		_imDialog = new ImDialog
		{
			Title = "批量删除",
			Msg = "确定把选中的 " + list.Count + " 张卡移入回收站？",
			YesText = "删除",
			OnYes = (UnityAction)delegate { ImDoBatchDelete(list); }
		};
	}

	private void ImDoBatchDelete(List<Entry> list)
	{
		int ok = 0;
		foreach (Entry e in list)
		{
			if (MoveToRecycleBin(e.Path)) ok++;
		}
		lock (_all)
		{
			for (int i = _all.Count - 1; i >= 0; i--)
			{
				if (list.Contains(_all[i])) _all.RemoveAt(i);
			}
		}
		foreach (Entry e in list)
		{
			_favs.Remove(e.Path);
			_multi.Remove(e.Path);
		}
		RefreshView(keepPos: true);
		_sideDirty = true;
		ShowNotice("已移入回收站 " + ok + " 张");
	}

	// ========================================================================
	//  弹出菜单 / 下拉 / 分类 / 详情大图 / 对话框 / 提示
	// ========================================================================
	private void ImCardMenu(int idx)
	{
		if (idx < 0 || idx >= _view.Count) return;
		Entry e = _view[idx];
		_selected = idx;
		Vector2 m = Event.current.mousePosition;
		ImMenu menu = new ImMenu();
		menu.Rect = new Rect(Mathf.Min(m.x, _imRect.width - 190f), Mathf.Min(m.y, _imRect.height - 260f), 176f, 260f);
		menu.Labels.Add("读取"); menu.Colors.Add(ImStyle.Accent); menu.Actions.Add((UnityAction)delegate { ImLoadAt(idx); });
		menu.Labels.Add("导入"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { ImImportAt(idx); });
		menu.Labels.Add("卡片详情"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { _imDetailModal = true; });
		menu.Labels.Add(_favs.Contains(e.Path) ? "取消收藏" : "加入收藏"); menu.Colors.Add(ImStyle.Gold); menu.Actions.Add((UnityAction)delegate { ToggleFav(e.Path); });
		menu.Labels.Add("分类操作…"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { _imCollPicker = true; });
		menu.Labels.Add("只看这个作者"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { PickAuthorToggle(e.Author); });
		menu.Labels.Add("打开所在文件夹"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { OpenDirInExplorer(Path.GetDirectoryName(e.Path)); });
		menu.Labels.Add("复制卡名"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { CopyText(e.Name); });
		menu.Labels.Add("复制完整路径"); menu.Colors.Add(ImStyle.Text); menu.Actions.Add((UnityAction)delegate { CopyText(e.Path); });
		menu.Labels.Add("删除（回收站）"); menu.Colors.Add(ImStyle.Danger); menu.Actions.Add((UnityAction)delegate { DoDelete(e); });
		_imMenu = menu;
	}

	private void ImDrawMenu()
	{
		ImMenu menu = _imMenu;
		float rowH = 24f;
		Rect r = menu.Rect;
		r.height = menu.Labels.Count * rowH + 8f;
		if (r.y + r.height > _imRect.height - 8f) r.y = Mathf.Max(8f, _imRect.height - r.height - 8f);
		ImStyle.Fill(r, new Color(.10f, .12f, .14f, .98f), 6);
		for (int i = 0; i < menu.Labels.Count; i++)
		{
			Rect item = new Rect(r.x + 4f, r.y + 4f + i * rowH, r.width - 8f, rowH - 1f);
			bool hover = ImPointed(item);
			if (hover) ImStyle.Fill(item, ImStyle.Hover, 4);
			ImStyle.Write(new Rect(item.x + 8f, item.y, item.width - 16f, item.height), menu.Labels[i], ImStyle.Label, hover ? ImStyle.Text : menu.Colors[i]);
			if (ImClick(item))
			{
				_imMenu = null;
				UnityAction act = menu.Actions[i];
				if (act != null) act.Invoke();
				break;
			}
		}
		if (Event.current.type == EventType.MouseDown && !r.Contains(Event.current.mousePosition)) _imMenu = null;
	}

	private void ImDrawDrop()
	{
		string[] items = DropItems(_imDropOwner);
		if (items == null || items.Length == 0) { _imDropOwner = -1; return; }
		float rowH = 24f;
		float w = Mathf.Min(230f, _imRect.width - 40f);
		float h = items.Length * rowH + 8f;
		float x = Mathf.Clamp(Event.current.mousePosition.x - 40f, 8f, _imRect.width - w - 8f);
		float y = Mathf.Clamp(Event.current.mousePosition.y + 4f, 8f, _imRect.height - h - 8f);
		Rect r = new Rect(x, y, w, h);
		ImStyle.Fill(r, ImStyle.Window, 6);
		for (int i = 0; i < items.Length; i++)
		{
			Rect item = new Rect(r.x + 4f, r.y + 4f + i * rowH, r.width - 8f, rowH - 1f);
			bool hover = ImPointed(item);
			if (hover) ImStyle.Fill(item, ImStyle.Hover, 4);
			ImStyle.Write(new Rect(item.x + 8f, item.y, item.width - 16f, item.height), items[i], ImStyle.Label, hover ? ImStyle.Text : ImStyle.Dim);
			if (ImClick(item))
			{
				int owner = _imDropOwner;
				_imDropOwner = -1;
				_dropOwner = owner;
				OnDropPick(i);
				break;
			}
		}
		if (Event.current.type == EventType.MouseDown && !r.Contains(Event.current.mousePosition)) _imDropOwner = -1;
	}

	private void ImDrawCollPicker()
	{
		ImDimWindow();
		float w = Mathf.Min(420f, _imRect.width - 40f);
		float h = Mathf.Min(420f, _imRect.height - 40f);
		Rect r = new Rect((_imRect.width - w) / 2f, (_imRect.height - h) / 2f, w, h);
		ImStyle.Fill(r, ImStyle.Card, 8);
		ImStyle.Write(new Rect(r.x + 14f, r.y + 10f, w - 28f, 24f), "分类操作", ImStyle.Bold, ImStyle.Text);
		float y = r.y + 40f;
		if (ImAct(new Rect(r.x + 14f, y, w - 28f, 26f), "＋ 新建分类…", false))
		{
			_imCollPicker = false;
			_imDialog = new ImDialog
			{
				Title = "新建分类",
				IsInput = true,
				Input = "",
				OnInput = (UnityAction<string>)delegate(string v) { AddCollection(v); }
			};
		}
		y += 32f;
		for (int i = 0; i < _colls.Count; i++)
		{
			Coll c = _colls[i];
			Rect row = new Rect(r.x + 14f, y, w - 28f, 26f);
			if (ImClick(row))
			{
				_imCollPicker = false;
				ApplyToColl(c.Name, true);
				break;
			}
			ImStyle.Fill(row, ImPointed(row) ? ImStyle.Hover : ImStyle.Control, 4);
			ImStyle.Write(new Rect(row.x + 8f, row.y, row.width - 110f, row.height), c.Name, ImStyle.Label, ImStyle.Text);
			ImStyle.Write(new Rect(row.xMax - 100f, row.y, 92f, row.height), c.Paths.Count + " 张", ImStyle.Center, ImStyle.Dim);
			y += 30f;
			if (y > r.yMax - 30f) break;
		}
		if (ImChip(new Rect(r.xMax - 86f, r.y + 8f, 72f, 22f), "关闭", false)) _imCollPicker = false;
	}

	private void ImDrawDetailModal()
	{
		ImDimWindow();
		float w = Mathf.Min(620f, _imRect.width - 40f);
		float h = Mathf.Min(560f, _imRect.height - 40f);
		Rect r = new Rect((_imRect.width - w) / 2f, (_imRect.height - h) / 2f, w, h);
		ImStyle.Fill(r, ImStyle.Card, 8);
		if (_selected >= 0 && _selected < _view.Count)
		{
			Entry e = _view[_selected];
			ImStyle.Write(new Rect(r.x + 14f, r.y + 8f, w - 90f, 24f), e.Name, ImStyle.Bold, ImStyle.Text);
			float imgW = w - 28f, imgH = Mathf.Min(h - 110f, imgW * 9f / 16f);
			Texture2D tex = (Object)(object)e.Tex != (Object)null ? e.Tex : PlaceholderTex();
			Rect imgR = new Rect(r.x + 14f, r.y + 36f, imgW, imgH);
			ImStyle.Picture(imgR, tex, Color.white);
			ImStyle.Write(new Rect(r.x + 14f, imgR.yMax + 8f, w - 28f, 44f), e.Path, ImStyle.Note, ImStyle.Dim);
		}
		if (ImChip(new Rect(r.xMax - 76f, r.y + 8f, 62f, 22f), "关闭", false)) _imDetailModal = false;
	}

	private void ImDimWindow()
	{
		ImStyle.Fill(new Rect(0f, 0f, _imRect.width, _imRect.height), new Color(0f, 0f, 0f, .62f), 6);
	}

	private void ImDrawDialog()
	{
		ImDimWindow();
		ImDialog d = _imDialog;
		float w = Mathf.Min(480f, _imRect.width - 40f);
		float h = d.IsInput ? 180f : (d.LinkLabels != null ? 240f : 190f);
		Rect r = new Rect((_imRect.width - w) / 2f, (_imRect.height - h) / 2f, w, h);
		ImStyle.Fill(r, ImStyle.Card, 8);
		ImStyle.Write(new Rect(r.x + 16f, r.y + 12f, w - 32f, 26f), d.Title ?? "", ImStyle.Title, ImStyle.Text);
		ImStyle.Write(new Rect(r.x + 16f, r.y + 44f, w - 32f, 72f), d.Msg ?? "", ImStyle.Note, ImStyle.Dim);
		float y = r.y + 118f;
		if (d.IsInput)
		{
			GUI.SetNextControlName("im_input");
			GUI.backgroundColor = ImStyle.Control;
			d.Input = GUI.TextField(new Rect(r.x + 16f, y, w - 32f, 28f), d.Input ?? "", ImStyle.Field);
			GUI.backgroundColor = Color.white;
			if (Event.current.type == EventType.KeyDown && GUI.GetNameOfFocusedControl() == "im_input")
			{
				if (Event.current.keyCode == KeyCode.Return) { ImCommitDialog(); Event.current.Use(); }
				else if (Event.current.keyCode == KeyCode.Escape) { _imDialog = null; GUI.FocusControl(null); Event.current.Use(); }
			}
		}
		else if (d.LinkLabels != null)
		{
			float lx = r.x + 16f;
			for (int i = 0; i < d.LinkLabels.Length && i < d.LinkUrls.Length; i++)
			{
				Rect lr = new Rect(lx, y, 60f, 24f);
				ImStyle.Write(lr, d.LinkLabels[i], ImStyle.Center, ImStyle.Accent);
				if (ImClick(lr)) OpenUrl(d.LinkUrls[i]);
				lx += 70f;
			}
			y += 28f;
		}
		float by = r.yMax - 44f;
		bool yes = ImAct(new Rect(r.x + 16f, by, (w - 40f) / 2f, 30f), d.YesText ?? "确定", true);
		bool no = ImAct(new Rect(r.x + 24f + (w - 40f) / 2f, by, (w - 40f) / 2f, 30f), "取消", false);
		if (yes) ImCommitDialog();
		if (no) { _imDialog = null; GUI.FocusControl(null); }
	}

	private void ImCommitDialog()
	{
		ImDialog d = _imDialog;
		_imDialog = null;
		GUI.FocusControl(null);
		if (d == null) return;
		if (d.OnYes != null) d.OnYes.Invoke();
		if (d.IsInput && d.OnInput != null) d.OnInput.Invoke(d.Input ?? "");
	}

	private void ImDrawNotice()
	{
		ImDimWindow();
		float w = Mathf.Min(460f, _imRect.width - 40f), h = 140f;
		Rect r = new Rect((_imRect.width - w) / 2f, (_imRect.height - h) / 2f, w, h);
		ImStyle.Fill(r, ImStyle.Card, 8);
		ImStyle.Write(new Rect(r.x + 16f, r.y + 12f, w - 32f, 24f), "提示", ImStyle.Bold, ImStyle.Text);
		ImStyle.Write(new Rect(r.x + 16f, r.y + 42f, w - 32f, 48f), _imNotice, ImStyle.Note, ImStyle.Dim);
		if (ImAct(new Rect(r.xMax - 116f, r.yMax - 40f, 100f, 28f), "知道了", true)) _imNotice = null;
	}

	private void ImDrawLoading()
	{
		ImDimWindow();
		float w = 260f, h = 82f;
		Rect r = new Rect((_imRect.width - w) / 2f, (_imRect.height - h) / 2f, w, h);
		ImStyle.Fill(r, ImStyle.Card, 8);
		ImStyle.Write(r, "正在读取场景卡…", ImStyle.Center, ImStyle.Text);
	}

	private void ImDrawTip()
	{
		if (String.IsNullOrEmpty(_imTipText) || Event.current.type != EventType.Repaint) return;
		Vector2 m = Event.current.mousePosition;
		float w = Mathf.Min(300f, Mathf.Max(120f, ImStyle.Small.CalcSize(new GUIContent(_imTipText)).x + 18f));
		float h = ImStyle.Tip.CalcHeight(new GUIContent(_imTipText), w);
		Rect r = new Rect(Mathf.Clamp(m.x + 12f, 8f, _imRect.width - w - 8f), Mathf.Clamp(m.y + 18f, 8f, _imRect.height - h - 8f), w, h);
		ImStyle.Fill(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), ImStyle.Hover, 6);
		ImStyle.Fill(r, ImStyle.Window, 6);
		ImStyle.Write(r, _imTipText, ImStyle.Tip, ImStyle.Text);
	}

	private void ImLoadAt(int idx)
	{
		if (idx < 0 || idx >= _view.Count) return;
		if (!CardReadable(_view[idx], (UnityAction)delegate { DoLoad(idx); })) return;
		DoLoad(idx);
	}

	private void ImImportAt(int idx)
	{
		if (idx < 0 || idx >= _view.Count) return;
		if (!CardReadable(_view[idx], (UnityAction)delegate { DoImport(idx); })) return;
		DoImport(idx);
	}

	// 简单字符串拼接器（避免 LINQ / StringBuilder 依赖差异）
	private struct StringBuilderEx
	{
		private string _s;
		public StringBuilderEx Add(string v) { _s += v; return this; }
		public override string ToString() { return _s ?? ""; }
	}
}
