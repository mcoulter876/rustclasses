using System;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class HitNumber : MonoBehaviour
{
	// Token: 0x060035C4 RID: 13764 RVA: 0x00155144 File Offset: 0x00153344
	public int ColorToMultiplier(global::HitNumber.HitType type)
	{
		switch (type)
		{
		case global::HitNumber.HitType.Yellow:
			return 1;
		case global::HitNumber.HitType.Green:
			return 3;
		case global::HitNumber.HitType.Blue:
			return 5;
		case global::HitNumber.HitType.Purple:
			return 10;
		case global::HitNumber.HitType.Red:
			return 20;
		default:
			return 0;
		}
	}

	// Token: 0x060035C5 RID: 13765 RVA: 0x00155170 File Offset: 0x00153370
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Gizmos.DrawSphere(base.transform.position, 0.025f);
	}

	// Token: 0x040020C2 RID: 8386
	public global::HitNumber.HitType hitType;

	// Token: 0x020003A9 RID: 937
	public enum HitType
	{
		// Token: 0x040020C4 RID: 8388
		Yellow,
		// Token: 0x040020C5 RID: 8389
		Green,
		// Token: 0x040020C6 RID: 8390
		Blue,
		// Token: 0x040020C7 RID: 8391
		Purple,
		// Token: 0x040020C8 RID: 8392
		Red
	}
}
