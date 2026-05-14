using System;
using UnityEngine;

// Token: 0x020006E9 RID: 1769
public class DevWeatherAdjust : MonoBehaviour
{
	// Token: 0x06004325 RID: 17189 RVA: 0x00193C68 File Offset: 0x00191E68
	protected void Awake()
	{
		SingletonComponent<global::Climate>.Instance.Overrides.Clouds = 0f;
		SingletonComponent<global::Climate>.Instance.Overrides.Fog = 0f;
		SingletonComponent<global::Climate>.Instance.Overrides.Wind = 0f;
		SingletonComponent<global::Climate>.Instance.Overrides.Rain = 0f;
	}

	// Token: 0x06004326 RID: 17190 RVA: 0x00193CC8 File Offset: 0x00191EC8
	protected void OnGUI()
	{
		float num = (float)Screen.width * 0.2f;
		GUILayout.BeginArea(new Rect((float)Screen.width - num - 20f, 20f, num, 400f), "", "box");
		GUILayout.Box("Weather", Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		GUILayout.Label("Clouds", Array.Empty<GUILayoutOption>());
		SingletonComponent<global::Climate>.Instance.Overrides.Clouds = GUILayout.HorizontalSlider(SingletonComponent<global::Climate>.Instance.Overrides.Clouds, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.Label("Fog", Array.Empty<GUILayoutOption>());
		SingletonComponent<global::Climate>.Instance.Overrides.Fog = GUILayout.HorizontalSlider(SingletonComponent<global::Climate>.Instance.Overrides.Fog, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.Label("Wind", Array.Empty<GUILayoutOption>());
		SingletonComponent<global::Climate>.Instance.Overrides.Wind = GUILayout.HorizontalSlider(SingletonComponent<global::Climate>.Instance.Overrides.Wind, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.Label("Rain", Array.Empty<GUILayoutOption>());
		SingletonComponent<global::Climate>.Instance.Overrides.Rain = GUILayout.HorizontalSlider(SingletonComponent<global::Climate>.Instance.Overrides.Rain, 0f, 1f, Array.Empty<GUILayoutOption>());
		GUILayout.FlexibleSpace();
		GUILayout.EndArea();
	}
}
