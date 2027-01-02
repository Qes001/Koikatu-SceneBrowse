using UnityEngine;
using UnityEngine.UI;

namespace KK_SceneBrowser;

// Reveal the list from its button edge while keeping option text at its normal size.
public sealed class DropReveal : MonoBehaviour
{
	private RectTransform _rect;
	private CanvasGroup _group;
	private float _height, _progress;
	private bool _closing;

	public void Begin(float height)
	{
		_rect = GetComponent<RectTransform>();
		_height = height;
		_group = gameObject.AddComponent<CanvasGroup>();
		gameObject.AddComponent<RectMask2D>();
		_progress = 0f;
		Apply();
	}

	public void Close()
	{
		_closing = true;
		if (_group != null) { _group.interactable = false; _group.blocksRaycasts = false; }
	}

	private void Apply()
	{
		float p = 1f - (1f - _progress) * (1f - _progress) * (1f - _progress);
		Vector2 size = _rect.sizeDelta;
		size.y = Mathf.Max(1f, _height * p);
		_rect.sizeDelta = size;
		_group.alpha = Mathf.Clamp01(_progress * 2.5f);
	}

	private void Update()
	{
		if (_rect == null) return;
		_progress = Mathf.Clamp01(_progress + Time.unscaledDeltaTime / (_closing ? -.14f : .20f));
		Apply();
		if (_closing && _progress <= 0f) Destroy(gameObject);
	}
}
