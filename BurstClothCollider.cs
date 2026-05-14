using System;
using UnityEngine;

// Token: 0x0200032E RID: 814
public class BurstClothCollider : MonoBehaviour, IClientComponent
{
	// Token: 0x0600338A RID: 13194 RVA: 0x0014C5A8 File Offset: 0x0014A7A8
	public void GetParams(out Vector3 pointA, out Vector3 pointB, out Vector3 up, out float halfHeight)
	{
		Vector3 position = base.transform.position;
		halfHeight = this.Height / 2f;
		up = base.transform.rotation * Vector3.up;
		pointA = position + up * halfHeight;
		pointB = position - up * halfHeight;
	}

	// Token: 0x04001E81 RID: 7809
	public float Height;

	// Token: 0x04001E82 RID: 7810
	public float Radius;
}
