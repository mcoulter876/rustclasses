using System;
using UnityEngine;

namespace Smaa
{
	// Token: 0x020013A6 RID: 5030
	[Serializable]
	public class PredicationPreset
	{
		// Token: 0x04006D69 RID: 28009
		[Min(0.0001f)]
		public float Threshold = 0.01f;

		// Token: 0x04006D6A RID: 28010
		[Range(1f, 5f)]
		public float Scale = 2f;

		// Token: 0x04006D6B RID: 28011
		[Range(0f, 1f)]
		public float Strength = 0.4f;
	}
}
