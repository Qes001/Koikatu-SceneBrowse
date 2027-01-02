using UnityEngine;
using UnityEngine.UI;

namespace KK_SceneBrowser;

// Runs independently of the panel update so overlay dialogs can also animate.
public sealed class PopupMotion : MonoBehaviour
{
	private RectTransform _rect;
	private CanvasGroup _group;
	private GameObject _root;
	private Image _backdrop;
	private Vector2 _rest, _from, _offset;
	private float _fromScale, _fromAlpha, _backAlpha, _backRest, _elapsed, _duration;
	private bool _prepared, _closing;
	public bool Running { get; private set; }

	public void Begin(GameObject root, Image backdrop, bool closing, float duration)
	{
		if (_rect == null) _rect = GetComponent<RectTransform>();
		if (_group == null)
		{
			_group = GetComponent<CanvasGroup>();
			if (_group == null) _group = gameObject.AddComponent<CanvasGroup>();
		}
		_root = root;
		if (backdrop != null)
		{
			if (_backdrop != backdrop) _backRest = backdrop.color.a;
			_backdrop = backdrop;
		}
		_closing = closing;
		_elapsed = 0f;
		_duration = closing ? Mathf.Clamp(duration * 1.2f, .14f, .19f) : Mathf.Clamp(duration * 1.4f, .20f, .26f);
		_offset = gameObject.name == "ContextMenu" ? new Vector2(0f, 7f) : new Vector2(0f, -10f);
		if (closing)
		{
			if (!_prepared) { _rest = _rect.anchoredPosition; _prepared = true; }
			_from = _rect.anchoredPosition;
			_fromScale = transform.localScale.x;
			_fromAlpha = _group.alpha;
			_group.interactable = false;
			_group.blocksRaycasts = false;
		}
		else
		{
			// The caller may position a context menu after creating it.
			_prepared = false;
			_group.alpha = 0f;
			_group.interactable = true;
			_group.blocksRaycasts = true;
			transform.localScale = new Vector3(.97f, .97f, 1f);
		}
		_backAlpha = _backdrop != null ? _backdrop.color.a : 0f;
		if (!closing && _backdrop != null) SetBackdrop(0f);
		Running = true;
	}

	private void SetBackdrop(float alpha)
	{
		if (_backdrop == null) return;
		Color c = _backdrop.color;
		c.a = alpha;
		_backdrop.color = c;
	}

	private void Update()
	{
		if (!Running) return;
		if (!_prepared)
		{
			_rest = _rect.anchoredPosition;
			_from = _rest + _offset;
			_fromScale = .97f;
			_fromAlpha = 0f;
			_prepared = true;
		}
		_elapsed += Time.unscaledDeltaTime;
		float t = Mathf.Clamp01(_elapsed / _duration);
		float ease = _closing ? t * t * (3f - 2f * t) : 1f - (1f - t) * (1f - t) * (1f - t);
		_rect.anchoredPosition = Vector2.Lerp(_from, _closing ? _rest + _offset : _rest, ease);
		float scale = Mathf.Lerp(_fromScale, _closing ? .97f : 1f, ease);
		transform.localScale = new Vector3(scale, scale, 1f);
		_group.alpha = Mathf.Lerp(_fromAlpha, _closing ? 0f : 1f, ease);
		SetBackdrop(_closing ? Mathf.Lerp(_backAlpha, 0f, ease) : _backRest * ease);
		if (t < 1f) return;
		Running = false;
		if (_closing) { Destroy(_root != null ? _root : gameObject); return; }
		_rect.anchoredPosition = _rest;
		transform.localScale = Vector3.one;
		_group.alpha = 1f;
		_group.interactable = true;
		_group.blocksRaycasts = true;
	}
}
