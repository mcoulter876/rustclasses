using System;
using UnityEngine;

// Token: 0x02000600 RID: 1536
public class Socket_Specific : global::Socket_Base
{
	// Token: 0x0600400C RID: 16396 RVA: 0x00184494 File Offset: 0x00182694
	private void OnDrawGizmos()
	{
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = Color.red;
		Gizmos.DrawLine(Vector3.zero, Vector3.forward * 0.2f);
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(Vector3.zero, Vector3.right * 0.1f);
		Gizmos.color = Color.green;
		Gizmos.DrawLine(Vector3.zero, Vector3.up * 0.1f);
		Gizmos.DrawIcon(base.transform.position, "light_circle_green.png", false);
	}

	// Token: 0x0600400D RID: 16397 RVA: 0x00184530 File Offset: 0x00182730
	public override bool TestTarget(global::Construction.Target target)
	{
		if (!base.TestTarget(target))
		{
			return false;
		}
		global::Socket_Specific_Female socket_Specific_Female = target.socket as global::Socket_Specific_Female;
		global::SocketMod_BoatBuildingBlock.BoatBuildFailReason boatBuildFailReason;
		return !(socket_Specific_Female == null) && (!this.blockPlacementOnChildEntities || !(target.entity != null) || !(target.entity.GetParentEntity() != null)) && (!this.blockPlacementOnChildEntities || !(target.entity != null) || !global::SocketMod_BoatBuildingBlock.Contained(target.entity.transform.position, 2f, 134217728, QueryTriggerInteraction.Ignore, false, true, out boatBuildFailReason)) && socket_Specific_Female.CanAccept(this);
	}

	// Token: 0x0600400E RID: 16398 RVA: 0x001845D0 File Offset: 0x001827D0
	public override global::Construction.Placement DoPlacement(global::Construction.Target target)
	{
		Quaternion rhs = target.socket.rotation;
		if (target.socket.male && target.socket.female)
		{
			rhs = target.socket.rotation * Quaternion.Euler(180f, 0f, 180f);
		}
		global::Socket_Specific_Female socket_Specific_Female = target.socket as global::Socket_Specific_Female;
		Transform transform = socket_Specific_Female.parentToBone ? target.entity.FindBone(socket_Specific_Female.boneName) : target.entity.transform;
		Vector3 vector = transform.localToWorldMatrix.MultiplyPoint3x4(target.socket.localPosition);
		Quaternion lhs;
		if (this.useFemaleRotation)
		{
			lhs = transform.rotation * rhs;
		}
		else
		{
			Vector3 a = new Vector3(vector.x, 0f, vector.z);
			Vector3 b = new Vector3(target.player.eyes.position.x, 0f, target.player.eyes.position.z);
			lhs = Quaternion.LookRotation((a - b).normalized) * rhs;
		}
		global::Construction.Placement result = new global::Construction.Placement(target);
		Quaternion quaternion = lhs * Quaternion.Inverse(this.rotation);
		if (this.canRotate)
		{
			quaternion *= Quaternion.Euler(target.rotation);
		}
		Vector3 b2 = quaternion * this.position;
		result.position = vector - b2;
		result.rotation = quaternion;
		return result;
	}

	// Token: 0x04002C7A RID: 11386
	public bool useFemaleRotation = true;

	// Token: 0x04002C7B RID: 11387
	public string targetSocketName;

	// Token: 0x04002C7C RID: 11388
	public bool blockPlacementOnChildEntities;

	// Token: 0x04002C7D RID: 11389
	public bool canRotate;
}
