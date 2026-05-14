using System;
using UnityEngine;

// Token: 0x02000C6E RID: 3182
[Serializable]
public class ItemAmountRandom
{
	// Token: 0x06005C33 RID: 23603 RVA: 0x0020A200 File Offset: 0x00208400
	public int RandomAmount()
	{
		return Mathf.RoundToInt(this.amount.Evaluate(UnityEngine.Random.Range(0f, 1f)));
	}

	// Token: 0x04004A9A RID: 19098
	[global::ItemSelector]
	public global::ItemDefinition itemDef;

	// Token: 0x04004A9B RID: 19099
	public AnimationCurve amount = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 1f)
	});
}
