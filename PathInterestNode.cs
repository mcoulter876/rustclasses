using System;
using UnityEngine;

// Token: 0x02000454 RID: 1108
public class PathInterestNode : MonoBehaviour, global::IAIPathInterestNode
{
	// Token: 0x170003FC RID: 1020
	// (get) Token: 0x0600388C RID: 14476 RVA: 0x001623D4 File Offset: 0x001605D4
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x170003FD RID: 1021
	// (get) Token: 0x0600388D RID: 14477 RVA: 0x001623E4 File Offset: 0x001605E4
	// (set) Token: 0x0600388E RID: 14478 RVA: 0x001623EC File Offset: 0x001605EC
	public float NextVisitTime { get; set; }

	// Token: 0x0600388F RID: 14479 RVA: 0x001623F8 File Offset: 0x001605F8
	public void OnDrawGizmos()
	{
		Gizmos.color = new Color(0f, 1f, 1f, 0.5f);
		Gizmos.DrawSphere(base.transform.position, 0.5f);
	}
}
