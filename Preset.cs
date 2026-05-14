using System;
using UnityEngine;

namespace Smaa
{
	// Token: 0x020013A7 RID: 5031
	[Serializable]
	public class Preset
	{
		// Token: 0x04006D6C RID: 28012
		public bool DiagDetection = true;

		// Token: 0x04006D6D RID: 28013
		public bool CornerDetection = true;

		// Token: 0x04006D6E RID: 28014
		[Range(0f, 0.5f)]
		public float Threshold = 0.1f;

		// Token: 0x04006D6F RID: 28015
		[Min(0.0001f)]
		public float DepthThreshold = 0.01f;

		// Token: 0x04006D70 RID: 28016
		[Range(0f, 112f)]
		public int MaxSearchSteps = 16;

		// Token: 0x04006D71 RID: 28017
		[Range(0f, 20f)]
		public int MaxSearchStepsDiag = 8;

		// Token: 0x04006D72 RID: 28018
		[Range(0f, 100f)]
		public int CornerRounding = 25;

		// Token: 0x04006D73 RID: 28019
		[Min(0f)]
		public float LocalContrastAdaptationFactor = 2f;
	}
}
