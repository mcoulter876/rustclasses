using System;
using UnityEngine;

// Token: 0x02000402 RID: 1026
public class PinataPayouts : global::PrefabAttribute, IServerComponent
{
	// Token: 0x060036E8 RID: 14056 RVA: 0x0015AAD8 File Offset: 0x00158CD8
	public global::PinataPayouts.Payout GetPayout()
	{
		if (this.totalChance == 0)
		{
			foreach (global::PinataPayouts.Payout payout in this.AllPayouts)
			{
				this.totalChance += payout.Chance;
			}
		}
		if (this.totalChance == 0)
		{
			return this.AllPayouts[0];
		}
		int num = UnityEngine.Random.Range(0, this.totalChance);
		int num2 = 0;
		for (int j = 0; j < this.AllPayouts.Length; j++)
		{
			global::PinataPayouts.Payout payout2 = this.AllPayouts[j];
			if (num <= num2 + payout2.Chance)
			{
				return payout2;
			}
			num2 += payout2.Chance;
		}
		return this.AllPayouts[0];
	}

	// Token: 0x060036E9 RID: 14057 RVA: 0x0015AB90 File Offset: 0x00158D90
	protected override Type GetIndexedType()
	{
		return typeof(global::PinataPayouts);
	}

	// Token: 0x040022C8 RID: 8904
	public global::PinataPayouts.Payout[] AllPayouts;

	// Token: 0x040022C9 RID: 8905
	private int totalChance;

	// Token: 0x02000403 RID: 1027
	[Serializable]
	public struct Payout
	{
		// Token: 0x040022CA RID: 8906
		public global::ItemAmount[] Reward;

		// Token: 0x040022CB RID: 8907
		public int Chance;
	}
}
