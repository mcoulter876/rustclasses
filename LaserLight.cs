using System;
using UnityEngine;

// Token: 0x020007A0 RID: 1952
public class LaserLight : global::AudioVisualisationEntity
{
	// Token: 0x0600457E RID: 17790 RVA: 0x0019CB20 File Offset: 0x0019AD20
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x040032A0 RID: 12960
	public Animator LaserAnimator;

	// Token: 0x040032A1 RID: 12961
	public LineRenderer[] LineRenderers;

	// Token: 0x040032A2 RID: 12962
	public MeshRenderer[] DotRenderers;

	// Token: 0x040032A3 RID: 12963
	public MeshRenderer FlareRenderer;

	// Token: 0x040032A4 RID: 12964
	public Light[] LightSources;

	// Token: 0x040032A5 RID: 12965
	public global::LaserLight.ColourSetting RedSettings;

	// Token: 0x040032A6 RID: 12966
	public global::LaserLight.ColourSetting GreenSettings;

	// Token: 0x040032A7 RID: 12967
	public global::LaserLight.ColourSetting BlueSettings;

	// Token: 0x040032A8 RID: 12968
	public global::LaserLight.ColourSetting YellowSettings;

	// Token: 0x040032A9 RID: 12969
	public global::LaserLight.ColourSetting PinkSettings;

	// Token: 0x020007A1 RID: 1953
	[Serializable]
	public struct ColourSetting
	{
		// Token: 0x040032AA RID: 12970
		public Material LaserMaterial;

		// Token: 0x040032AB RID: 12971
		public Color PointLightColour;

		// Token: 0x040032AC RID: 12972
		[ColorUsage(false, true)]
		public Color DotColour;

		// Token: 0x040032AD RID: 12973
		public Color FlareColour;
	}
}
