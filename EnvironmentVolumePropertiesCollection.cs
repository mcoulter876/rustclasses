using System;
using UnityEngine;

// Token: 0x02000EF1 RID: 3825
[CreateAssetMenu(menuName = "Rust/Environment Volume Properties Collection")]
public class EnvironmentVolumePropertiesCollection : ScriptableObject
{
	// Token: 0x040054FB RID: 21755
	public float TransitionSpeed = 1f;

	// Token: 0x040054FC RID: 21756
	public LayerMask ReflectionMask = 1084293120;

	// Token: 0x040054FD RID: 21757
	[Horizontal(1, 0)]
	public global::EnvironmentVolumePropertiesCollection.EnvironmentMultiplier[] ReflectionMultipliers;

	// Token: 0x040054FE RID: 21758
	public float DefaultReflectionMultiplier = 1f;

	// Token: 0x040054FF RID: 21759
	[Horizontal(1, 0)]
	public global::EnvironmentVolumePropertiesCollection.EnvironmentMultiplier[] AmbientMultipliers;

	// Token: 0x04005500 RID: 21760
	public float DefaultAmbientMultiplier = 1f;

	// Token: 0x04005501 RID: 21761
	public global::EnvironmentVolumePropertiesCollection.OceanParameters OceanOverrides;

	// Token: 0x04005502 RID: 21762
	public global::EnvironmentVolumePropertiesCollection.OceanParameters OceanOverridesDeepSea;

	// Token: 0x02000EF2 RID: 3826
	[Serializable]
	public class EnvironmentMultiplier
	{
		// Token: 0x04005503 RID: 21763
		public global::EnvironmentType Type;

		// Token: 0x04005504 RID: 21764
		public float Multiplier;
	}

	// Token: 0x02000EF3 RID: 3827
	[Serializable]
	public class OceanParameters
	{
		// Token: 0x04005505 RID: 21765
		[Header("Lighting")]
		public AnimationCurve TransitionCurveLighting = AnimationCurve.Linear(0f, 0f, 40f, 1f);

		// Token: 0x04005506 RID: 21766
		[Range(0f, 1f)]
		public float DirectionalLightMultiplier = 0.25f;

		// Token: 0x04005507 RID: 21767
		[Range(0f, 1f)]
		public float AmbientLightMultiplier;

		// Token: 0x04005508 RID: 21768
		[Range(0f, 1f)]
		public float ReflectionMultiplier = 1f;

		// Token: 0x04005509 RID: 21769
		[Header("Sun/Moon")]
		public AnimationCurve TransitionCurveSunMoon = AnimationCurve.Linear(0f, 0f, 40f, 1f);

		// Token: 0x0400550A RID: 21770
		[Range(0f, 1f)]
		public float SunMeshBrightnessMultiplier = 1f;

		// Token: 0x0400550B RID: 21771
		[Range(0f, 1f)]
		public float MoonMeshBrightnessMultiplier = 1f;

		// Token: 0x0400550C RID: 21772
		[Header("Atmosphere")]
		public AnimationCurve TransitionCurveAtmosphere = AnimationCurve.Linear(0f, 0f, 40f, 1f);

		// Token: 0x0400550D RID: 21773
		[Range(0f, 1f)]
		public float AtmosphereBrightnessMultiplier = 1f;

		// Token: 0x0400550E RID: 21774
		[Header("Colors")]
		public AnimationCurve TransitionCurve = AnimationCurve.Linear(0f, 0f, 40f, 1f);

		// Token: 0x0400550F RID: 21775
		[Range(0f, 1f)]
		public float LightColorMultiplier = 1f;

		// Token: 0x04005510 RID: 21776
		public Color LightColor = Color.black;

		// Token: 0x04005511 RID: 21777
		[Range(0f, 1f)]
		public float SunRayColorMultiplier = 1f;

		// Token: 0x04005512 RID: 21778
		public Color SunRayColor = Color.black;

		// Token: 0x04005513 RID: 21779
		[Range(0f, 1f)]
		public float MoonRayColorMultiplier = 1f;

		// Token: 0x04005514 RID: 21780
		public Color MoonRayColor = Color.black;
	}
}
