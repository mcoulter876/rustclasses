using System;
using UnityEngine;

// Token: 0x020004EC RID: 1260
public class AICoverPoint : global::AIPoint
{
	// Token: 0x06003BAC RID: 15276 RVA: 0x0016DB30 File Offset: 0x0016BD30
	public void OnDrawGizmos()
	{
		Vector3 vector = base.transform.position + Vector3.up * 1f;
		Gizmos.color = Color.white;
		Gizmos.DrawLine(vector, vector + base.transform.forward * 0.5f);
		Gizmos.color = Color.yellow;
		Gizmos.DrawCube(base.transform.position + Vector3.up * 0.125f, new Vector3(0.5f, 0.25f, 0.5f));
		Gizmos.DrawLine(base.transform.position, vector);
		Vector3 normalized = (base.transform.forward + base.transform.right * this.coverDot * 1f).normalized;
		Vector3 normalized2 = (base.transform.forward + -base.transform.right * this.coverDot * 1f).normalized;
		Gizmos.DrawLine(vector, vector + normalized * 1f);
		Gizmos.DrawLine(vector, vector + normalized2 * 1f);
	}

	// Token: 0x040026AD RID: 9901
	public float coverDot = 0.5f;
}
