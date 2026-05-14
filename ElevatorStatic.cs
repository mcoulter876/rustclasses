using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000359 RID: 857
public class ElevatorStatic : global::Elevator
{
	// Token: 0x170003BC RID: 956
	// (get) Token: 0x06003463 RID: 13411 RVA: 0x0014F9B4 File Offset: 0x0014DBB4
	public override bool IsStatic
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06003464 RID: 13412 RVA: 0x0014F9B8 File Offset: 0x0014DBB8
	public override void Spawn()
	{
		base.Spawn();
		base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.StaticTop, false, true);
		if (!Rust.Application.isLoadingSave)
		{
			this.UpdateFloorPositions();
		}
	}

	// Token: 0x06003465 RID: 13413 RVA: 0x0014F9F0 File Offset: 0x0014DBF0
	private void UpdateFloorPositions()
	{
		if (!base.IsTop)
		{
			return;
		}
		this.floorPositions.Clear();
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(base.transform.position, -Vector3.up), 0f, list, 200f, 262144, QueryTriggerInteraction.Collide, null);
		foreach (RaycastHit raycastHit in list)
		{
			if (raycastHit.transform.parent != null)
			{
				global::ElevatorStatic component = raycastHit.transform.parent.GetComponent<global::ElevatorStatic>();
				if (!(component == null) && !(component == this) && !component.isClient && !component.IsDestroyed)
				{
					this.floorPositions.Add(component);
				}
			}
		}
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		this.floorPositions.Reverse();
		base.Floor = this.floorPositions.Count;
		for (int i = 0; i < this.floorPositions.Count; i++)
		{
			this.floorPositions[i].SetFloorDetails(i, this);
		}
	}

	// Token: 0x06003466 RID: 13414 RVA: 0x0014FB28 File Offset: 0x0014DD28
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.Invoke(new Action(this.UpdateFloorPositions), 1f);
	}

	// Token: 0x06003467 RID: 13415 RVA: 0x0014FB48 File Offset: 0x0014DD48
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		base.UpdateChildEntities(base.IsTop);
	}

	// Token: 0x06003468 RID: 13416 RVA: 0x0014FB5C File Offset: 0x0014DD5C
	public override bool IsValidFloor(int targetFloor)
	{
		return targetFloor >= 0 && targetFloor <= base.Floor;
	}

	// Token: 0x06003469 RID: 13417 RVA: 0x0014FB70 File Offset: 0x0014DD70
	public override Vector3 GetWorldSpaceFloorPosition(int targetFloor)
	{
		if (targetFloor == base.Floor)
		{
			return base.transform.position + Vector3.up * 1f;
		}
		Vector3 position = base.transform.position;
		position.y = this.floorPositions[targetFloor].transform.position.y + 1f;
		return position;
	}

	// Token: 0x0600346A RID: 13418 RVA: 0x0014FBDC File Offset: 0x0014DDDC
	public void SetFloorDetails(int floor, global::ElevatorStatic owner)
	{
		this.ownerElevator = owner;
		base.Floor = floor;
	}

	// Token: 0x0600346B RID: 13419 RVA: 0x0014FBEC File Offset: 0x0014DDEC
	public override void CallElevator()
	{
		if (this.ownerElevator != null)
		{
			float num;
			this.ownerElevator.RequestMoveLiftTo(base.Floor, out num, this);
			return;
		}
		if (base.IsTop)
		{
			float num2;
			base.RequestMoveLiftTo(base.Floor, out num2, this);
		}
	}

	// Token: 0x0600346C RID: 13420 RVA: 0x0014FC38 File Offset: 0x0014DE38
	public global::ElevatorStatic ElevatorAtFloor(int floor)
	{
		if (floor == base.Floor)
		{
			return this;
		}
		if (floor >= 0 && floor < this.floorPositions.Count)
		{
			return this.floorPositions[floor];
		}
		return null;
	}

	// Token: 0x0600346D RID: 13421 RVA: 0x0014FC68 File Offset: 0x0014DE68
	protected override void OpenDoorsAtFloor(int floor)
	{
		base.OpenDoorsAtFloor(floor);
		if (floor == this.floorPositions.Count)
		{
			this.OpenLiftDoors();
			return;
		}
		this.floorPositions[floor].OpenLiftDoors();
	}

	// Token: 0x0600346E RID: 13422 RVA: 0x0014FC98 File Offset: 0x0014DE98
	public override void OnMoveBegin()
	{
		base.OnMoveBegin();
		global::ElevatorStatic elevatorStatic = this.ElevatorAtFloor(base.LiftPositionToFloor());
		if (elevatorStatic != null)
		{
			elevatorStatic.OnLiftLeavingFloor();
		}
		base.NotifyLiftEntityDoorsOpen(false);
	}

	// Token: 0x0600346F RID: 13423 RVA: 0x0014FCD0 File Offset: 0x0014DED0
	public void OnLiftLeavingFloor()
	{
		this.ClearPowerOutput();
		if (base.IsInvoking(new Action(this.ClearPowerOutput)))
		{
			base.CancelInvoke(new Action(this.ClearPowerOutput));
		}
	}

	// Token: 0x06003470 RID: 13424 RVA: 0x0014FD00 File Offset: 0x0014DF00
	public override void ClearBusy()
	{
		base.ClearBusy();
		global::ElevatorStatic elevatorStatic = this.ElevatorAtFloor(base.LiftPositionToFloor());
		if (elevatorStatic != null)
		{
			elevatorStatic.OnLiftArrivedAtFloor();
		}
		base.NotifyLiftEntityDoorsOpen(true);
	}

	// Token: 0x06003471 RID: 13425 RVA: 0x0014FD38 File Offset: 0x0014DF38
	protected override void OpenLiftDoors()
	{
		base.OpenLiftDoors();
		this.OnLiftArrivedAtFloor();
	}

	// Token: 0x06003472 RID: 13426 RVA: 0x0014FD48 File Offset: 0x0014DF48
	public void OnLiftArrivedAtFloor()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		this.MarkDirty();
		base.Invoke(new Action(this.ClearPowerOutput), 10f);
	}

	// Token: 0x06003473 RID: 13427 RVA: 0x0014FD78 File Offset: 0x0014DF78
	public void ClearPowerOutput()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.MarkDirty();
	}

	// Token: 0x06003474 RID: 13428 RVA: 0x0014FD90 File Offset: 0x0014DF90
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			return 0;
		}
		return 1;
	}

	// Token: 0x06003475 RID: 13429 RVA: 0x0014FDA4 File Offset: 0x0014DFA4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		}
	}

	// Token: 0x04001F4B RID: 8011
	public bool StaticTop;

	// Token: 0x04001F4C RID: 8012
	public const global::BaseEntity.Flags LiftRecentlyArrived = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001F4D RID: 8013
	public List<global::ElevatorStatic> floorPositions = new List<global::ElevatorStatic>();

	// Token: 0x04001F4E RID: 8014
	public global::ElevatorStatic ownerElevator;
}
