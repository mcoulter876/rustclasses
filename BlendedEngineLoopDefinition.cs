using System;
using UnityEngine;

// Token: 0x02000569 RID: 1385
[CreateAssetMenu(menuName = "Rust/Blended Engine Loop Definition")]
public class BlendedEngineLoopDefinition : ScriptableObject
{
	// Token: 0x0400293D RID: 10557
	public global::BlendedEngineLoopDefinition.EngineLoopDefinition[] engineLoops;

	// Token: 0x0400293E RID: 10558
	public float minRPM;

	// Token: 0x0400293F RID: 10559
	public float maxRPM;

	// Token: 0x04002940 RID: 10560
	public float RPMChangeRateUp = 0.5f;

	// Token: 0x04002941 RID: 10561
	public float RPMChangeRateDown = 0.2f;

	// Token: 0x0200056A RID: 1386
	[Serializable]
	public class EngineLoopDefinition
	{
		// Token: 0x06003E47 RID: 15943 RVA: 0x0017AAFC File Offset: 0x00178CFC
		public float GetPitchForRPM(float targetRPM)
		{
			return targetRPM / this.RPM;
		}

		// Token: 0x04002942 RID: 10562
		public global::SoundDefinition soundDefinition;

		// Token: 0x04002943 RID: 10563
		public float RPM;

		// Token: 0x04002944 RID: 10564
		public float startRPM;

		// Token: 0x04002945 RID: 10565
		public float startFullRPM;

		// Token: 0x04002946 RID: 10566
		public float stopFullRPM;

		// Token: 0x04002947 RID: 10567
		public float stopRPM;
	}
}
