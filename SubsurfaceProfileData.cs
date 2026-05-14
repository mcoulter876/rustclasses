using System;
using UnityEngine;

// Token: 0x02000EE6 RID: 3814
[Serializable]
public struct SubsurfaceProfileData
{
	// Token: 0x170007DA RID: 2010
	// (get) Token: 0x060065A9 RID: 26025 RVA: 0x00249E1C File Offset: 0x0024801C
	public static global::SubsurfaceProfileData Default
	{
		get
		{
			return new global::SubsurfaceProfileData
			{
				ScatterRadius = 1.2f,
				SubsurfaceColor = new Color(0.48f, 0.41f, 0.28f),
				FalloffColor = new Color(1f, 0.37f, 0.3f),
				TransmissionTint = new Color(0.48f, 0.41f, 0.28f)
			};
		}
	}

	// Token: 0x170007DB RID: 2011
	// (get) Token: 0x060065AA RID: 26026 RVA: 0x00249E90 File Offset: 0x00248090
	public static global::SubsurfaceProfileData Invalid
	{
		get
		{
			return new global::SubsurfaceProfileData
			{
				ScatterRadius = 0f,
				SubsurfaceColor = Color.clear,
				FalloffColor = Color.clear,
				TransmissionTint = Color.clear
			};
		}
	}

	// Token: 0x040054D8 RID: 21720
	[Range(0.1f, 100f)]
	public float ScatterRadius;

	// Token: 0x040054D9 RID: 21721
	[ColorUsage(false, false)]
	public Color SubsurfaceColor;

	// Token: 0x040054DA RID: 21722
	[ColorUsage(false, false)]
	public Color FalloffColor;

	// Token: 0x040054DB RID: 21723
	[ColorUsage(false, true)]
	public Color TransmissionTint;
}
