using System;
using UnityEngine;

// Token: 0x020005EC RID: 1516
public class SocketMod_HotSpot : global::SocketMod
{
	// Token: 0x06003FBD RID: 16317 RVA: 0x001818C4 File Offset: 0x0017FAC4
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
		Gizmos.DrawSphere(Vector3.zero, this.spotSize);
	}

	// Token: 0x06003FBE RID: 16318 RVA: 0x00181904 File Offset: 0x0017FB04
	public override void ModifyPlacement(ref global::Construction.Placement place)
	{
		Vector3 position = place.position + place.rotation * this.worldPosition;
		place.position = position;
	}

	// Token: 0x04002C28 RID: 11304
	public float spotSize = 0.1f;
}
