using System;
using UnityEngine;

// Token: 0x02000ECE RID: 3790
public class WaterCheck : global::PrefabAttribute
{
	// Token: 0x06006584 RID: 25988 RVA: 0x00249770 File Offset: 0x00247970
	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0f, 0f, 0.5f, 1f);
		Gizmos.DrawSphere(base.transform.position, 1f);
	}

	// Token: 0x06006585 RID: 25989 RVA: 0x002497A8 File Offset: 0x002479A8
	public bool Check(Vector3 pos)
	{
		return pos.y <= global::WaterLevel.GetWaterSurface(pos, false, false, null);
	}

	// Token: 0x06006586 RID: 25990 RVA: 0x002497C0 File Offset: 0x002479C0
	protected override Type GetIndexedType()
	{
		return typeof(global::WaterCheck);
	}

	// Token: 0x040054A2 RID: 21666
	public bool Rotate = true;
}
