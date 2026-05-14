using System;
using UnityEngine;

// Token: 0x02000796 RID: 1942
public class AudioVisualisationEntityLight : global::AudioVisualisationEntity
{
	// Token: 0x0400326C RID: 12908
	public Light TargetLight;

	// Token: 0x0400326D RID: 12909
	public Light SecondaryLight;

	// Token: 0x0400326E RID: 12910
	public MeshRenderer[] TargetRenderer;

	// Token: 0x0400326F RID: 12911
	public global::AudioVisualisationEntityLight.LightColourSet RedColour;

	// Token: 0x04003270 RID: 12912
	public global::AudioVisualisationEntityLight.LightColourSet GreenColour;

	// Token: 0x04003271 RID: 12913
	public global::AudioVisualisationEntityLight.LightColourSet BlueColour;

	// Token: 0x04003272 RID: 12914
	public global::AudioVisualisationEntityLight.LightColourSet YellowColour;

	// Token: 0x04003273 RID: 12915
	public global::AudioVisualisationEntityLight.LightColourSet PinkColour;

	// Token: 0x04003274 RID: 12916
	public float lightMinIntensity = 0.05f;

	// Token: 0x04003275 RID: 12917
	public float lightMaxIntensity = 1f;

	// Token: 0x02000797 RID: 1943
	[Serializable]
	public struct LightColourSet
	{
		// Token: 0x04003276 RID: 12918
		[ColorUsage(true, true)]
		public Color LightColor;

		// Token: 0x04003277 RID: 12919
		[ColorUsage(true, true)]
		public Color SecondaryLightColour;

		// Token: 0x04003278 RID: 12920
		[ColorUsage(true, true)]
		public Color EmissionColour;
	}
}
