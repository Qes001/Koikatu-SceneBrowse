using UnityEngine;

namespace KK_SceneBrowser;

public sealed class LoadingSpinner : MonoBehaviour
{
	private float _start;
	private void OnEnable() { _start = Time.realtimeSinceStartup; }
	private void Update()
	{
		float angle = -((Time.realtimeSinceStartup - _start) * 240f % 360f);
		transform.localRotation = Quaternion.Euler(0f, 0f, angle);
	}
}
