using System;
using Facepunch;
using UnityEngine;

// Token: 0x0200059A RID: 1434
public class SoundModulation : MonoBehaviour, IClientComponent
{
	// Token: 0x04002A9C RID: 10908
	private const int parameterCount = 4;

	// Token: 0x0200059B RID: 1435
	public enum Parameter
	{
		// Token: 0x04002A9E RID: 10910
		Gain,
		// Token: 0x04002A9F RID: 10911
		Pitch,
		// Token: 0x04002AA0 RID: 10912
		Spread,
		// Token: 0x04002AA1 RID: 10913
		MaxDistance
	}

	// Token: 0x0200059C RID: 1436
	[Serializable]
	public class Modulator : Pool.IPooled
	{
		// Token: 0x06003ECB RID: 16075 RVA: 0x0017C6C0 File Offset: 0x0017A8C0
		void Pool.IPooled.LeavePool()
		{
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x0017C6C4 File Offset: 0x0017A8C4
		void Pool.IPooled.EnterPool()
		{
			this.param = global::SoundModulation.Parameter.Gain;
			this.value = 1f;
		}

		// Token: 0x04002AA2 RID: 10914
		public global::SoundModulation.Parameter param;

		// Token: 0x04002AA3 RID: 10915
		public float value = 1f;
	}
}
