using UnityEngine;
using UnityEngine.UI;

namespace KK_SceneBrowser;

// A shared, soft white band is sampled separately by each placeholder bar.
public sealed class SkeletonShimmer : MonoBehaviour
{
	private static Texture2D _band;
	private RawImage[] _shines;
	private float[] _left;
	private float[] _width;
	private float _span;

	public void Configure(RawImage[] shines, float[] left, float[] width, float span)
	{
		_shines = shines;
		_left = left;
		_width = width;
		_span = span;
		Texture2D band = Band();
		for (int i = 0; i < shines.Length; i++) shines[i].texture = band;
	}

	private static Texture2D Band()
	{
		if (_band != null) return _band;
		_band = new Texture2D(128, 1, TextureFormat.RGBA32, false);
		_band.hideFlags = HideFlags.HideAndDontSave;
		_band.wrapMode = TextureWrapMode.Clamp;
		_band.filterMode = FilterMode.Bilinear;
		for (int i = 0; i < 128; i++)
		{
			float x = (i / 127f - .5f) * 2f;
			float a = Mathf.Max(0f, 1f - x * x);
			_band.SetPixel(i, 0, new Color(1f, 1f, 1f, .48f * a * a * a));
		}
		_band.Apply();
		return _band;
	}

	private void Update()
	{
		if (_shines == null) return;
		float bandWidth = _span * .48f;
		float center = -bandWidth + (Time.unscaledTime % 2f) * .5f * (_span + 2f * bandWidth);
		for (int i = 0; i < _shines.Length; i++)
			_shines[i].uvRect = new Rect((_left[i] - center) / bandWidth + .5f, 0f, _width[i] / bandWidth, 1f);
	}
}
