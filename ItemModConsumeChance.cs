using System;
using UnityEngine;

// Token: 0x02000C30 RID: 3120
public class ItemModConsumeChance : global::ItemModConsume
{
	// Token: 0x06005B6D RID: 23405 RVA: 0x002062E8 File Offset: 0x002044E8
	private bool GetChance()
	{
		UnityEngine.Random.State state = UnityEngine.Random.state;
		UnityEngine.Random.InitState(Time.frameCount);
		bool result = UnityEngine.Random.Range(0f, 1f) <= this.chanceForSecondaryConsume;
		UnityEngine.Random.state = state;
		return result;
	}

	// Token: 0x06005B6E RID: 23406 RVA: 0x00206328 File Offset: 0x00204528
	public override global::ItemModConsumable GetConsumable()
	{
		if (this.GetChance())
		{
			return this.secondaryConsumable;
		}
		return base.GetConsumable();
	}

	// Token: 0x06005B6F RID: 23407 RVA: 0x00206340 File Offset: 0x00204540
	public override global::GameObjectRef GetConsumeEffect()
	{
		if (this.GetChance())
		{
			return this.secondaryConsumeEffect;
		}
		return base.GetConsumeEffect();
	}

	// Token: 0x04004991 RID: 18833
	public float chanceForSecondaryConsume = 0.5f;

	// Token: 0x04004992 RID: 18834
	public global::GameObjectRef secondaryConsumeEffect;

	// Token: 0x04004993 RID: 18835
	public global::ItemModConsumable secondaryConsumable;
}
