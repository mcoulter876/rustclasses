using System;
using UnityEngine;

// Token: 0x02000D74 RID: 3444
public class DecorSocketFemale : global::PrefabAttribute
{
	// Token: 0x06006060 RID: 24672 RVA: 0x00223808 File Offset: 0x00221A08
	protected override Type GetIndexedType()
	{
		return typeof(global::DecorSocketFemale);
	}

	// Token: 0x06006061 RID: 24673 RVA: 0x00223814 File Offset: 0x00221A14
	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(1f, 0.5f, 0.5f, 1f);
		Gizmos.DrawSphere(base.transform.position, 1f);
	}
}
