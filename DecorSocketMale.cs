using System;
using UnityEngine;

// Token: 0x02000D75 RID: 3445
public class DecorSocketMale : global::PrefabAttribute
{
	// Token: 0x06006063 RID: 24675 RVA: 0x00223854 File Offset: 0x00221A54
	protected override Type GetIndexedType()
	{
		return typeof(global::DecorSocketMale);
	}

	// Token: 0x06006064 RID: 24676 RVA: 0x00223860 File Offset: 0x00221A60
	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0.5f, 0.5f, 1f, 1f);
		Gizmos.DrawSphere(base.transform.position, 1f);
	}
}
