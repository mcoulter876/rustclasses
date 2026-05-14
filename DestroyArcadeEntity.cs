using System;
using UnityEngine;

// Token: 0x020003C2 RID: 962
public class DestroyArcadeEntity : global::BaseMonoBehaviour
{
	// Token: 0x060035F2 RID: 13810 RVA: 0x00155BF4 File Offset: 0x00153DF4
	private void Start()
	{
		base.Invoke(new Action(this.DestroyAction), this.TimeToDie, this.TimeToDieVariance * 0.5f);
	}

	// Token: 0x060035F3 RID: 13811 RVA: 0x00155C1C File Offset: 0x00153E1C
	private void DestroyAction()
	{
		if (this.ent != null & this.ent.host)
		{
			UnityEngine.Object.Destroy(this.ent.gameObject);
		}
	}

	// Token: 0x04002164 RID: 8548
	public global::ArcadeEntity ent;

	// Token: 0x04002165 RID: 8549
	public float TimeToDie = 1f;

	// Token: 0x04002166 RID: 8550
	public float TimeToDieVariance;
}
