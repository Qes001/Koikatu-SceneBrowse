using System.Collections.Generic;
using UnityEngine;

namespace KK_SceneBrowser;

public partial class SceneBrowserPlugin
{
	private const float KineticTau = .415f;
	private const float SampleWindow = .09f;
	private struct MotionSample { public float Time, Y; }
	private readonly List<MotionSample> _motionSamples = new List<MotionSample>();
	private bool _pointerHeld, _pointerTouch;
	private int _fingerId;
	private Vector2 _pointerStart, _pointerLast;
	private float _cardVelocity;
	private bool _gridDragging;

	private void StopCardMotion()
	{
		_pointerHeld = false;
		_gridDragging = false;
		_cardVelocity = 0f;
		_motionSamples.Clear();
	}

	private bool GridPoint(Vector2 screen, out Vector2 local)
	{
		local = Vector2.zero;
		return _viewportRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(_viewportRect, screen, null, out local);
	}

	private float CardStride { get { return Mathf.Max(1f, _cellH + 12f); } }

	private void SamplePointer(float y)
	{
		float now = Time.unscaledTime;
		_motionSamples.Add(new MotionSample { Time = now, Y = y });
		while (_motionSamples.Count > 2 && _motionSamples[1].Time < now - SampleWindow)
			_motionSamples.RemoveAt(0);
	}

	private float ReleaseVelocity()
	{
		if (_motionSamples.Count < 2) return 0f;
		float end = _motionSamples[_motionSamples.Count - 1].Time;
		float start = Mathf.Max(_motionSamples[0].Time, end - SampleWindow);
		MotionSample a = _motionSamples[0], b = _motionSamples[1];
		float y = a.Y;
		if (b.Time > a.Time) y = Mathf.Lerp(a.Y, b.Y, Mathf.Clamp01((start - a.Time) / (b.Time - a.Time)));
		float duration = end - start;
		return duration < .008f ? 0f : (_motionSamples[_motionSamples.Count - 1].Y - y) / (duration * CardStride);
	}

	private void BeginGridPointer(Vector2 screen, bool touch, int finger)
	{
		Vector2 local;
		if (!GridPoint(screen, out local) || !_viewportRect.rect.Contains(local)) return;
		_cardVelocity = 0f;
		_pointerHeld = true;
		_pointerTouch = touch;
		_fingerId = finger;
		_gridDragging = false;
		_pointerStart = _pointerLast = local;
		_motionSamples.Clear();
		SamplePointer(local.y);
	}

	private void MoveGridPointer(Vector2 screen, bool released)
	{
		Vector2 local;
		if (!GridPoint(screen, out local)) { _pointerHeld = false; return; }
		SamplePointer(local.y);
		if (!_gridDragging && Mathf.Abs(local.y - _pointerStart.y) > 5f) _gridDragging = true;
		if (_gridDragging)
		{
			_scrollY += local.y - _pointerLast.y;
			_scrollY = Mathf.Clamp(_scrollY, 0f, Mathf.Max(0f, _contentH - _viewH));
		}
		_pointerLast = local;
		if (!released) return;
		if (_gridDragging) _cardVelocity = Mathf.Clamp(ReleaseVelocity(), -30f, 30f);
		_pointerHeld = false;
		_gridDragging = false;
		_motionSamples.Clear();
	}

	private void PollCardPointer()
	{
		if (_viewportRect == null || _view.Count == 0) { if (_pointerHeld) StopCardMotion(); return; }
		if (_pointerHeld && _pointerTouch)
		{
			for (int i = 0; i < Input.touchCount; i++)
			{
				Touch t = Input.GetTouch(i);
				if (t.fingerId != _fingerId) continue;
				MoveGridPointer(t.position, t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled);
				return;
			}
			_pointerHeld = false;
			_cardVelocity = 0f;
			return;
		}
		if (!_pointerHeld && Input.touchCount > 0)
		{
			Touch t = Input.GetTouch(0);
			if (t.phase == TouchPhase.Began) BeginGridPointer(t.position, true, t.fingerId);
			return;
		}
		if (Input.GetMouseButtonDown(0)) BeginGridPointer(Input.mousePosition, false, -1);
		if (_pointerHeld && !_pointerTouch) MoveGridPointer(Input.mousePosition, Input.GetMouseButtonUp(0));
	}

	private void CardWheel(float delta)
	{
		if (_view.Count == 0 || _pointerHeld || Mathf.Abs(delta) < .0001f) return;
		float step = Mathf.Abs(delta) < .9f ? delta * 10f : delta;
		_cardVelocity = Mathf.Clamp(_cardVelocity - step * 90f / (CardStride * KineticTau), -30f, 30f);
	}

	private void TickCardMotion()
	{
		PollCardPointer();
		float dt = Mathf.Min(Time.unscaledDeltaTime, .1f);
		if (_pointerHeld) return;
		if (Mathf.Abs(_cardVelocity) > .03f)
		{
			float decay = Mathf.Exp(-dt / KineticTau);
			float next = _scrollY + _cardVelocity * CardStride * KineticTau * (1f - decay);
			_scrollY = Mathf.Clamp(next, 0f, Mathf.Max(0f, _contentH - _viewH));
			_cardVelocity = next == _scrollY ? _cardVelocity * decay : 0f;
		}
		else
		{
			_cardVelocity = 0f;
		}
	}
}
