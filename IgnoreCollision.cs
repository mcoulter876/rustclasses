using System;
using UnityEngine;

// Token: 0x02001252 RID: 4690
public class IgnoreCollision : MonoBehaviour
{
	// Token: 0x06006E5D RID: 28253 RVA: 0x0027448C File Offset: 0x0027268C
	protected void OnTriggerEnter(Collider other)
	{
		Physics.IgnoreCollision(other, this.collider, true);
	}

	// Token: 0x040067C2 RID: 26562
	public Collider collider;
}
