using System;
using UnityEngine;

namespace Rust.Water5
{
	// Token: 0x0200180E RID: 6158
	[Serializable]
	public struct SpectrumSettings
	{
		// Token: 0x040088AF RID: 34991
		[Range(0f, 1f)]
		public float scale;

		// Token: 0x040088B0 RID: 34992
		public float windSpeed;

		// Token: 0x040088B1 RID: 34993
		public float fetch;

		// Token: 0x040088B2 RID: 34994
		[Range(0f, 1f)]
		public float spreadBlend;

		// Token: 0x040088B3 RID: 34995
		[Range(0f, 1f)]
		public float swell;

		// Token: 0x040088B4 RID: 34996
		public float peakEnhancement;

		// Token: 0x040088B5 RID: 34997
		public float shortWavesFade;
	}
}
