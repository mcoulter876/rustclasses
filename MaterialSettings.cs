using System;
using UnityEngine;

namespace Rust.Water5
{
	// Token: 0x0200180F RID: 6159
	[Serializable]
	public struct MaterialSettings
	{
		// Token: 0x040088B6 RID: 34998
		public Color color;

		// Token: 0x040088B7 RID: 34999
		public Color specColor;

		// Token: 0x040088B8 RID: 35000
		public float smoothness;

		// Token: 0x040088B9 RID: 35001
		public Color waterColor;

		// Token: 0x040088BA RID: 35002
		public Color waterExtinction;

		// Token: 0x040088BB RID: 35003
		public float scatteringCoefficient;

		// Token: 0x040088BC RID: 35004
		public Color subSurfaceColor;

		// Token: 0x040088BD RID: 35005
		public float subSurfaceFalloff;

		// Token: 0x040088BE RID: 35006
		public float subSurfaceBase;

		// Token: 0x040088BF RID: 35007
		public float subSurfaceSun;

		// Token: 0x040088C0 RID: 35008
		public float subSurfaceAmount;

		// Token: 0x040088C1 RID: 35009
		public float foamAmount;

		// Token: 0x040088C2 RID: 35010
		public float foamScale;

		// Token: 0x040088C3 RID: 35011
		public Color foamColor;

		// Token: 0x040088C4 RID: 35012
		public Color baseFoamColor;
	}
}
