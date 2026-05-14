using System;
using UnityEngine;

// Token: 0x02001262 RID: 4706
public class MoveForward : MonoBehaviour
{
	// Token: 0x06006E87 RID: 28295 RVA: 0x00274D1C File Offset: 0x00272F1C
	protected void Update()
	{
		base.GetComponent<Rigidbody>().velocity = this.Speed * base.transform.forward;
	}

	// Token: 0x040067F1 RID: 26609
	public float Speed = 2f;
}
