using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace KK_SceneBrowser;

public partial class SceneBrowserPlugin
{
	private readonly List<RectTransform> _loadingSkeletons = new List<RectTransform>();

	private RectTransform MakeSkeleton(Transform parent)
	{
		RectTransform overlay = NewRect("LoadingSkeleton", parent, 1f, 1f, 0f, 0f, ColCard, false);
		overlay.anchorMin = Vector2.zero;
		overlay.anchorMax = Vector2.one;
		overlay.offsetMin = Vector2.zero;
		overlay.offsetMax = Vector2.zero;
		UiTheme.Round(overlay.GetComponent<Image>(), RCard);
		RawImage[] shines = new RawImage[3];
		float[] left = { .15f, .15f, .15f };
		float[] widths = { .60f, .76f, .46f };
		Color lavender = new Color(.72f, .67f, .91f, .72f);
		for (int i = 0; i < 3; i++)
		{
			float y = .64f - i * .13f;
			RectTransform bar = NewRound("SkeletonBar" + i, overlay, 10f, i == 0 ? 10f : 7f, 0f, 0f, lavender, 3, false);
			bar.anchorMin = new Vector2(left[i], y);
			bar.anchorMax = new Vector2(left[i] + widths[i], y);
			bar.sizeDelta = new Vector2(0f, i == 0 ? 10f : 7f);
			bar.anchoredPosition = Vector2.zero;
			GameObject shine = new GameObject("Shine", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
			RectTransform rt = shine.GetComponent<RectTransform>();
			rt.SetParent(bar, false);
			rt.anchorMin = Vector2.zero;
			rt.anchorMax = Vector2.one;
			rt.offsetMin = Vector2.zero;
			rt.offsetMax = Vector2.zero;
			shines[i] = shine.GetComponent<RawImage>();
			shines[i].raycastTarget = false;
		}
		overlay.gameObject.AddComponent<SkeletonShimmer>().Configure(shines, left, widths, 1f);
		return overlay;
	}

	private void UpdateCellSkeleton(GameObject cell, Entry entry)
	{
		Transform existing = cell.transform.Find("LoadingSkeleton");
		bool loading = entry.Tex == null && !entry.TexFailed;
		if (loading && existing == null) existing = MakeSkeleton(cell.transform);
		if (existing != null && existing.gameObject.activeSelf != loading) existing.gameObject.SetActive(loading);
	}

	private void UpdateLoadingSkeletons()
	{
		bool show = _scanRunning && _view.Count == 0;
		if (!show)
		{
			for (int i = 0; i < _loadingSkeletons.Count; i++)
				if (_loadingSkeletons[i] != null) Object.Destroy(_loadingSkeletons[i].gameObject);
			_loadingSkeletons.Clear();
			return;
		}
		int rows = Mathf.Max(1, Mathf.CeilToInt(_viewH / (_cellH + 12f)));
		int count = rows * _cols;
		while (_loadingSkeletons.Count < count)
		{
			RectTransform card = NewRound("LoadingCard", _contentRect, _cellW, _cellH, 0f, 0f, ColCard, RCard, false);
			card.anchorMin = card.anchorMax = new Vector2(0f, 1f);
			card.pivot = new Vector2(0f, 1f);
			MakeSkeleton(card);
			_loadingSkeletons.Add(card);
		}
		for (int i = 0; i < _loadingSkeletons.Count; i++)
		{
			RectTransform card = _loadingSkeletons[i];
			if (card == null) continue;
			card.gameObject.SetActive(i < count);
			card.sizeDelta = new Vector2(_cellW, _cellH);
			card.anchoredPosition = new Vector2(_gridOffX + i % _cols * (_cellW + 12f), -8f - i / _cols * (_cellH + 12f));
		}
	}
}
