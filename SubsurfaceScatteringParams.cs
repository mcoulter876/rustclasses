using System;

// Token: 0x02000EDE RID: 3806
[Serializable]
public struct SubsurfaceScatteringParams
{
	// Token: 0x040054C4 RID: 21700
	public bool enabled;

	// Token: 0x040054C5 RID: 21701
	public bool halfResolution;

	// Token: 0x040054C6 RID: 21702
	public float radiusScale;

	// Token: 0x040054C7 RID: 21703
	public static global::SubsurfaceScatteringParams Default = new global::SubsurfaceScatteringParams
	{
		enabled = true,
		halfResolution = true,
		radiusScale = 1f
	};

	// Token: 0x02000EDF RID: 3807
	public enum Quality
	{
		// Token: 0x040054C9 RID: 21705
		Low,
		// Token: 0x040054CA RID: 21706
		Medium,
		// Token: 0x040054CB RID: 21707
		High
	}
}
