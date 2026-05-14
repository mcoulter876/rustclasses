using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C2D RID: 3117
public class ItemModConsumable : MonoBehaviour
{
	// Token: 0x06005B65 RID: 23397 RVA: 0x00205F10 File Offset: 0x00204110
	public float GetIfType(global::MetabolismAttribute.Type typeToPick)
	{
		for (int i = 0; i < this.effects.Count; i++)
		{
			if (this.effects[i].type == typeToPick)
			{
				return this.effects[i].amount;
			}
		}
		return 0f;
	}

	// Token: 0x04004982 RID: 18818
	public int amountToConsume = 1;

	// Token: 0x04004983 RID: 18819
	public float conditionFractionToLose;

	// Token: 0x04004984 RID: 18820
	public string achievementWhenEaten;

	// Token: 0x04004985 RID: 18821
	public bool chickenCoopFood;

	// Token: 0x04004986 RID: 18822
	public List<global::ItemModConsumable.ConsumableEffect> effects = new List<global::ItemModConsumable.ConsumableEffect>();

	// Token: 0x04004987 RID: 18823
	public List<global::ModifierDefintion> modifiers = new List<global::ModifierDefintion>();

	// Token: 0x02000C2E RID: 3118
	[Serializable]
	public class ConsumableEffect
	{
		// Token: 0x04004988 RID: 18824
		public global::MetabolismAttribute.Type type;

		// Token: 0x04004989 RID: 18825
		public float amount;

		// Token: 0x0400498A RID: 18826
		public float time;

		// Token: 0x0400498B RID: 18827
		public float onlyIfHealthLessThan = 1f;
	}
}
