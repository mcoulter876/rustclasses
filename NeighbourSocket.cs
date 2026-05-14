using System;
using UnityEngine;

// Token: 0x020005DE RID: 1502
public class NeighbourSocket : global::Socket_Base
{
	// Token: 0x06003F84 RID: 16260 RVA: 0x00180938 File Offset: 0x0017EB38
	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawWireCube(this.selectCenter, this.selectSize);
	}

	// Token: 0x06003F85 RID: 16261 RVA: 0x0018095C File Offset: 0x0017EB5C
	public override bool TestTarget(global::Construction.Target target)
	{
		return false;
	}

	// Token: 0x06003F86 RID: 16262 RVA: 0x00180960 File Offset: 0x0017EB60
	public override bool CanConnect(Vector3 position, Quaternion rotation, global::Socket_Base socket, Vector3 socketPosition, Quaternion socketRotation)
	{
		if (!base.CanConnect(position, rotation, socket, socketPosition, socketRotation))
		{
			return false;
		}
		OBB selectBounds = this.GetSelectBounds(position, rotation);
		OBB selectBounds2 = socket.GetSelectBounds(socketPosition, socketRotation);
		return selectBounds.Intersects(selectBounds2);
	}
}
