using System;
using UnityEngine;

// Token: 0x0200056B RID: 1387
public class BlendedLoopEngineSound : MonoBehaviour, IClientComponent
{
	// Token: 0x06003E49 RID: 15945 RVA: 0x0017AB10 File Offset: 0x00178D10
	public global::BlendedLoopEngineSound.EngineLoop[] GetEngineLoops()
	{
		return this.engineLoops;
	}

	// Token: 0x06003E4A RID: 15946 RVA: 0x0017AB18 File Offset: 0x00178D18
	public float GetLoopGain(int idx)
	{
		if (this.engineLoops != null && this.engineLoops[idx] != null && this.engineLoops[idx].gainMod != null)
		{
			return this.engineLoops[idx].gainMod.value;
		}
		return 0f;
	}

	// Token: 0x06003E4B RID: 15947 RVA: 0x0017AB54 File Offset: 0x00178D54
	public float GetLoopPitch(int idx)
	{
		if (this.engineLoops != null && this.engineLoops[idx] != null && this.engineLoops[idx].pitchMod != null)
		{
			return this.engineLoops[idx].pitchMod.value;
		}
		return 0f;
	}

	// Token: 0x1700047D RID: 1149
	// (get) Token: 0x06003E4C RID: 15948 RVA: 0x0017AB90 File Offset: 0x00178D90
	public float maxDistance
	{
		get
		{
			return this.loopDefinition.engineLoops[0].soundDefinition.maxDistance;
		}
	}

	// Token: 0x04002948 RID: 10568
	public global::BlendedEngineLoopDefinition loopDefinition;

	// Token: 0x04002949 RID: 10569
	public bool engineOn;

	// Token: 0x0400294A RID: 10570
	[Range(0f, 1f)]
	public float RPMControl;

	// Token: 0x0400294B RID: 10571
	public float smoothedRPMControl;

	// Token: 0x0400294C RID: 10572
	private global::BlendedLoopEngineSound.EngineLoop[] engineLoops;

	// Token: 0x0400294D RID: 10573
	public bool debugPlayImmediately;

	// Token: 0x0200056C RID: 1388
	public class EngineLoop
	{
		// Token: 0x0400294E RID: 10574
		public global::BlendedEngineLoopDefinition.EngineLoopDefinition definition;

		// Token: 0x0400294F RID: 10575
		public global::BlendedLoopEngineSound parent;

		// Token: 0x04002950 RID: 10576
		public global::Sound sound;

		// Token: 0x04002951 RID: 10577
		public global::SoundModulation.Modulator gainMod;

		// Token: 0x04002952 RID: 10578
		public global::SoundModulation.Modulator pitchMod;
	}
}
