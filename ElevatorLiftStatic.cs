using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x02000358 RID: 856
public class ElevatorLiftStatic : global::ElevatorLift
{
	// Token: 0x06003460 RID: 13408 RVA: 0x0014F8A8 File Offset: 0x0014DAA8
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.ElevatorDoorRef.isValid && this.ElevatorDoorLocation != null && !Rust.Application.isLoadingSave)
		{
			using (List<global::BaseEntity>.Enumerator enumerator = this.children.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current is global::Door)
					{
						return;
					}
				}
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.ElevatorDoorRef.resourcePath, this.ElevatorDoorLocation.localPosition, this.ElevatorDoorLocation.localRotation, true);
			baseEntity.SetParent(this, false, false);
			baseEntity.Spawn();
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, true, false, true);
	}

	// Token: 0x06003461 RID: 13409 RVA: 0x0014F980 File Offset: 0x0014DB80
	public override void NotifyNewFloor(int newFloor, int totalFloors)
	{
		base.NotifyNewFloor(newFloor, totalFloors);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, newFloor < totalFloors, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, newFloor > 0, false, true);
	}

	// Token: 0x04001F46 RID: 8006
	public global::GameObjectRef ElevatorDoorRef;

	// Token: 0x04001F47 RID: 8007
	public Transform ElevatorDoorLocation;

	// Token: 0x04001F48 RID: 8008
	public bool BlockPerFloorMovement;

	// Token: 0x04001F49 RID: 8009
	private const global::BaseEntity.Flags CanGoUp = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001F4A RID: 8010
	private const global::BaseEntity.Flags CanGoDown = global::BaseEntity.Flags.Reserved4;
}
