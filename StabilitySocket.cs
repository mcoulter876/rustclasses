using System;
using UnityEngine;

// Token: 0x02000603 RID: 1539
public class StabilitySocket : global::Socket_Base
{
	// Token: 0x06004019 RID: 16409 RVA: 0x00184A6C File Offset: 0x00182C6C
	private void OnDrawGizmosSelected()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.DrawWireCube(this.selectCenter, this.selectSize);
	}

	// Token: 0x0600401A RID: 16410 RVA: 0x00184A90 File Offset: 0x00182C90
	public override bool TestTarget(global::Construction.Target target)
	{
		return false;
	}

	// Token: 0x0600401B RID: 16411 RVA: 0x00184A94 File Offset: 0x00182C94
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

	// Token: 0x04002C85 RID: 11397
	[Range(0f, 1f)]
	public float support = 1f;
}
