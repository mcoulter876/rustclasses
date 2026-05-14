using System;
using UnityEngine;

// Token: 0x020005C1 RID: 1473
public class ConstructionSocket_Elevator : global::ConstructionSocket
{
	// Token: 0x06003F34 RID: 16180 RVA: 0x0017F3F4 File Offset: 0x0017D5F4
	protected override bool CanConnectToEntity(global::Construction.Target target)
	{
		global::Elevator elevator = target.entity as global::Elevator;
		if (elevator != null && elevator.Floor >= this.MaxFloor)
		{
			return false;
		}
		Vector3 worldPosition = target.GetWorldPosition();
		Quaternion worldRotation = target.GetWorldRotation(true);
		return !global::GamePhysics.CheckOBB(new OBB(worldPosition, new Vector3(2f, 0.5f, 2f), worldRotation), 2097152, QueryTriggerInteraction.UseGlobal) && base.CanConnectToEntity(target);
	}

	// Token: 0x06003F35 RID: 16181 RVA: 0x0017F464 File Offset: 0x0017D664
	public override bool CanConnect(Vector3 position, Quaternion rotation, global::Socket_Base socket, Vector3 socketPosition, Quaternion socketRotation)
	{
		if (!base.CanConnect(position, rotation, socket, socketPosition, socketRotation))
		{
			return false;
		}
		Vector3 position2 = Matrix4x4.TRS(position, rotation, Vector3.one).MultiplyPoint3x4(this.worldPosition);
		return !global::GamePhysics.CheckOBB(new OBB(position2, new Vector3(2f, 0.5f, 2f), rotation), 2097152, QueryTriggerInteraction.UseGlobal);
	}

	// Token: 0x04002B97 RID: 11159
	public int MaxFloor = 5;
}
