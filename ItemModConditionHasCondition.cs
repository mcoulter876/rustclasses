using System;
using UnityEngine;

// Token: 0x02000C28 RID: 3112
public class ItemModConditionHasCondition : global::ItemMod
{
	// Token: 0x06005B5A RID: 23386 RVA: 0x00205D44 File Offset: 0x00203F44
	public override bool Passes(global::Item item)
	{
		if (!item.hasCondition)
		{
			return false;
		}
		if (this.conditionFractionTarget > 0f)
		{
			return (!this.lessThan && item.conditionNormalized > this.conditionFractionTarget) || (this.lessThan && item.conditionNormalized < this.conditionFractionTarget);
		}
		return (!this.lessThan && item.condition >= this.conditionTarget) || (this.lessThan && item.condition < this.conditionTarget);
	}

	// Token: 0x04004979 RID: 18809
	public float conditionTarget = 1f;

	// Token: 0x0400497A RID: 18810
	[Tooltip("If set to above 0 will check for fraction instead of raw value")]
	public float conditionFractionTarget = -1f;

	// Token: 0x0400497B RID: 18811
	public bool lessThan;
}
