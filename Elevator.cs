using System;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000351 RID: 849
public class Elevator : global::IOEntity, global::IFlagNotify
{
	// Token: 0x170003B8 RID: 952
	// (get) Token: 0x0600342B RID: 13355 RVA: 0x0014EC40 File Offset: 0x0014CE40
	public virtual bool IsStatic
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x0600342C RID: 13356 RVA: 0x0014EC44 File Offset: 0x0014CE44
	// (set) Token: 0x0600342D RID: 13357 RVA: 0x0014EC4C File Offset: 0x0014CE4C
	public int Floor { get; set; }

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x0600342E RID: 13358 RVA: 0x0014EC58 File Offset: 0x0014CE58
	public bool IsTop
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
	}

	// Token: 0x0600342F RID: 13359 RVA: 0x0014EC68 File Offset: 0x0014CE68
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.elevator != null)
		{
			this.Floor = info.msg.elevator.floor;
			this.liftEntity.uid = info.msg.elevator.spawnedLift;
		}
		if (this.FloorBlockerVolume != null)
		{
			this.FloorBlockerVolume.SetActive(this.Floor > 0);
		}
	}

	// Token: 0x06003430 RID: 13360 RVA: 0x0014ECDC File Offset: 0x0014CEDC
	public override int ConsumptionAmount()
	{
		return 5;
	}

	// Token: 0x06003431 RID: 13361 RVA: 0x0014ECE0 File Offset: 0x0014CEE0
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		global::Elevator elevatorInDirection = this.GetElevatorInDirection(global::Elevator.Direction.Down);
		if (elevatorInDirection != null)
		{
			elevatorInDirection.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			this.Floor = elevatorInDirection.Floor + 1;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		this.UpdateChildEntities(true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.RefreshPowerStatus();
	}

	// Token: 0x06003432 RID: 13362 RVA: 0x0014ED48 File Offset: 0x0014CF48
	public virtual void CallElevator()
	{
		base.EntityLinkBroadcast<global::Elevator, global::ConstructionSocket>(delegate(global::Elevator elevatorEnt)
		{
			if (elevatorEnt.IsTop)
			{
				if (Interface.CallHook("OnElevatorCall", this, elevatorEnt) != null)
				{
					return;
				}
				float num;
				elevatorEnt.RequestMoveLiftTo(this.Floor, out num, this);
			}
		}, (global::ConstructionSocket socket) => socket.socketType == global::ConstructionSocket.Type.Elevator);
	}

	// Token: 0x06003433 RID: 13363 RVA: 0x0014ED7C File Offset: 0x0014CF7C
	public void Server_RaiseLowerElevator(global::Elevator.Direction dir, bool goTopBottom)
	{
		if (base.IsBusy())
		{
			return;
		}
		int num = this.LiftPositionToFloor();
		if (dir != global::Elevator.Direction.Up)
		{
			if (dir == global::Elevator.Direction.Down)
			{
				num--;
				if (goTopBottom)
				{
					num = 0;
				}
			}
		}
		else
		{
			num++;
			if (goTopBottom)
			{
				num = this.Floor;
			}
		}
		float num2;
		this.RequestMoveLiftTo(num, out num2, this);
	}

	// Token: 0x06003434 RID: 13364 RVA: 0x0014EDC8 File Offset: 0x0014CFC8
	public bool RequestMoveLiftTo(int targetFloor, out float timeToTravel, global::Elevator fromElevator)
	{
		timeToTravel = 0f;
		if (Interface.CallHook("OnElevatorMove", this, targetFloor) != null)
		{
			return false;
		}
		if (base.IsBusy())
		{
			return false;
		}
		if (!this.IsStatic && !this.IsPowered())
		{
			return false;
		}
		if (!this.IsValidFloor(targetFloor))
		{
			return false;
		}
		int num = this.LiftPositionToFloor();
		if (num == targetFloor)
		{
			this.OpenDoorsAtFloor(num);
			return false;
		}
		if (!this.liftEntity.IsValid(base.isServer))
		{
			return false;
		}
		global::ElevatorLift elevatorLift = this.liftEntity.Get(base.isServer);
		if (!elevatorLift.CanMove())
		{
			return false;
		}
		Vector3 worldSpaceFloorPosition = this.GetWorldSpaceFloorPosition(targetFloor);
		if (!global::GamePhysics.LineOfSight(elevatorLift.transform.position, worldSpaceFloorPosition, 2097152, null))
		{
			return false;
		}
		this.OnMoveBegin();
		timeToTravel = this.TimeToTravelDistance(Mathf.Abs(elevatorLift.transform.position.y - worldSpaceFloorPosition.y));
		LeanTween.moveY(elevatorLift.gameObject, worldSpaceFloorPosition.y, timeToTravel).delay = this.LiftMoveDelay;
		timeToTravel += this.LiftMoveDelay;
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		if (targetFloor < this.Floor)
		{
			elevatorLift.ToggleHurtTrigger(true);
		}
		elevatorLift.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), timeToTravel + this.LiftEndMoveDelay);
		elevatorLift.NotifyNewFloor(targetFloor, this.Floor);
		base.EntityLinkBroadcast<global::Elevator, global::ConstructionSocket>(delegate(global::Elevator elevatorEnt)
		{
			elevatorEnt.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		}, (global::ConstructionSocket socket) => socket.socketType == global::ConstructionSocket.Type.Elevator);
		return true;
	}

	// Token: 0x06003435 RID: 13365 RVA: 0x0014EF70 File Offset: 0x0014D170
	protected virtual void OpenLiftDoors()
	{
		this.NotifyLiftEntityDoorsOpen(true);
	}

	// Token: 0x06003436 RID: 13366 RVA: 0x0014EF7C File Offset: 0x0014D17C
	public virtual void OnMoveBegin()
	{
	}

	// Token: 0x06003437 RID: 13367 RVA: 0x0014EF80 File Offset: 0x0014D180
	public float TimeToTravelDistance(float distance)
	{
		return distance / this.LiftSpeedPerMetre;
	}

	// Token: 0x06003438 RID: 13368 RVA: 0x0014EF8C File Offset: 0x0014D18C
	public virtual Vector3 GetWorldSpaceFloorPosition(int targetFloor)
	{
		int num = this.Floor - targetFloor;
		Vector3 b = Vector3.up * ((float)num * this.FloorHeight);
		b.y -= 1f;
		return base.transform.position - b;
	}

	// Token: 0x170003BB RID: 955
	// (get) Token: 0x06003439 RID: 13369 RVA: 0x0014EFD8 File Offset: 0x0014D1D8
	public virtual float FloorHeight
	{
		get
		{
			return 3f;
		}
	}

	// Token: 0x0600343A RID: 13370 RVA: 0x0014EFE0 File Offset: 0x0014D1E0
	public virtual void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		if (this.liftEntity.IsValid(base.isServer))
		{
			this.liftEntity.Get(base.isServer).ToggleHurtTrigger(false);
			this.liftEntity.Get(base.isServer).SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		}
		base.EntityLinkBroadcast<global::Elevator, global::ConstructionSocket>(delegate(global::Elevator elevatorEnt)
		{
			elevatorEnt.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		}, (global::ConstructionSocket socket) => socket.socketType == global::ConstructionSocket.Type.Elevator);
	}

	// Token: 0x0600343B RID: 13371 RVA: 0x0014F088 File Offset: 0x0014D288
	public virtual bool IsValidFloor(int targetFloor)
	{
		return targetFloor <= this.Floor && targetFloor >= 0;
	}

	// Token: 0x0600343C RID: 13372 RVA: 0x0014F09C File Offset: 0x0014D29C
	public global::Elevator GetElevatorInDirection(global::Elevator.Direction dir)
	{
		global::EntityLink entityLink = base.FindLink((dir == global::Elevator.Direction.Down) ? "elevator/sockets/elevator-male" : "elevator/sockets/elevator-female");
		if (entityLink != null && !entityLink.IsEmpty())
		{
			global::BaseEntity owner = entityLink.connections[0].owner;
			if (owner != null && owner.isServer)
			{
				global::Elevator elevator = owner as global::Elevator;
				if (elevator != null && elevator != this)
				{
					return elevator;
				}
			}
		}
		return null;
	}

	// Token: 0x0600343D RID: 13373 RVA: 0x0014F104 File Offset: 0x0014D304
	public void UpdateChildEntities(bool isTop)
	{
		if (isTop)
		{
			if (!this.liftEntity.IsValid(base.isServer))
			{
				this.FindExistingLiftChild();
			}
			if (!this.liftEntity.IsValid(base.isServer))
			{
				global::ElevatorLift elevatorLift = global::GameManager.server.CreateEntity(this.LiftEntityPrefab.resourcePath, this.GetWorldSpaceFloorPosition(this.Floor), this.LiftRoot.rotation, true) as global::ElevatorLift;
				elevatorLift.SetOwnerElevator(this);
				elevatorLift.Spawn();
				this.liftEntity.Set(elevatorLift);
			}
			if (this.liftEntity.IsValid(base.isServer))
			{
				if (this.liftEntity.Get(base.isServer).GetParentEntity() == this)
				{
					this.liftEntity.Get(base.isServer).SetParent(null, true, false);
				}
				this.liftEntity.Get(base.isServer).SetOwnerElevator(this);
				this.liftEntity.Get(base.isServer).SetFlag(global::BaseEntity.Flags.Reserved5, this.IsPowered() || this.IsStatic, false, true);
				return;
			}
		}
		else if (this.liftEntity.IsValid(base.isServer))
		{
			this.liftEntity.Get(base.isServer).Kill(global::BaseNetworkable.DestroyMode.None);
			this.liftEntity.Set(null);
		}
	}

	// Token: 0x0600343E RID: 13374 RVA: 0x0014F258 File Offset: 0x0014D458
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.elevator == null)
		{
			info.msg.elevator = Pool.Get<ProtoBuf.Elevator>();
		}
		info.msg.elevator.floor = this.Floor;
		info.msg.elevator.spawnedLift = this.liftEntity.uid;
	}

	// Token: 0x0600343F RID: 13375 RVA: 0x0014F2BC File Offset: 0x0014D4BC
	public override int DesiredPower(int inputIndex = 0)
	{
		return 5;
	}

	// Token: 0x06003440 RID: 13376 RVA: 0x0014F2C0 File Offset: 0x0014D4C0
	public int LiftPositionToFloor()
	{
		if (!this.liftEntity.IsValid(base.isServer))
		{
			return 0;
		}
		Vector3 position = this.liftEntity.Get(base.isServer).transform.position;
		int result = -1;
		float num = float.MaxValue;
		for (int i = 0; i <= this.Floor; i++)
		{
			float num2 = Vector3.Distance(this.GetWorldSpaceFloorPosition(i), position);
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	// Token: 0x06003441 RID: 13377 RVA: 0x0014F334 File Offset: 0x0014D534
	public override void DestroyShared()
	{
		this.Cleanup();
		base.DestroyShared();
	}

	// Token: 0x06003442 RID: 13378 RVA: 0x0014F344 File Offset: 0x0014D544
	private void Cleanup()
	{
		global::Elevator elevatorInDirection = this.GetElevatorInDirection(global::Elevator.Direction.Down);
		if (elevatorInDirection != null)
		{
			elevatorInDirection.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		}
		global::Elevator elevatorInDirection2 = this.GetElevatorInDirection(global::Elevator.Direction.Up);
		if (elevatorInDirection2 != null)
		{
			elevatorInDirection2.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
		this.previousPowerAmount[2] = 0;
		this.RefreshPowerStatus();
	}

	// Token: 0x06003443 RID: 13379 RVA: 0x0014F398 File Offset: 0x0014D598
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		this.UpdateChildEntities(this.IsTop);
	}

	// Token: 0x06003444 RID: 13380 RVA: 0x0014F3BC File Offset: 0x0014D5BC
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		if (inputAmount > 0 && (inputSlot == 0 || inputSlot == 1) && this.previousPowerAmount[inputSlot] == 0)
		{
			this.CallElevator();
		}
		if (inputSlot == 2 && this.previousPowerAmount[inputSlot] != inputAmount)
		{
			this.previousPowerAmount[inputSlot] = inputAmount;
			base.SetFlag(global::BaseEntity.Flags.Reserved8, this.HasPowerInput(), false, true);
			this.RefreshPowerStatus();
		}
		this.previousPowerAmount[inputSlot] = inputAmount;
	}

	// Token: 0x06003445 RID: 13381 RVA: 0x0014F420 File Offset: 0x0014D620
	private void RefreshPowerStatus()
	{
		bool anyHasPower = false;
		base.EntityLinkBroadcast<global::Elevator, global::ConstructionSocket>(delegate(global::Elevator elevatorEnt)
		{
			if (elevatorEnt.HasPowerInput())
			{
				anyHasPower = true;
			}
		}, (global::ConstructionSocket socket) => socket.socketType == global::ConstructionSocket.Type.Elevator);
		base.EntityLinkBroadcast<global::Elevator, global::ConstructionSocket>(delegate(global::Elevator elevatorEnt)
		{
			elevatorEnt.SetFlag(global::BaseEntity.Flags.Reserved8, anyHasPower, false, true);
		}, (global::ConstructionSocket socket) => socket.socketType == global::ConstructionSocket.Type.Elevator);
	}

	// Token: 0x06003446 RID: 13382 RVA: 0x0014F49C File Offset: 0x0014D69C
	private bool HasPowerInput()
	{
		return this.previousPowerAmount[2] >= this.ConsumptionAmount();
	}

	// Token: 0x06003447 RID: 13383 RVA: 0x0014F4B4 File Offset: 0x0014D6B4
	private void OnPhysicsNeighbourChanged()
	{
		if (this.IsStatic)
		{
			return;
		}
		if (this.GetElevatorInDirection(global::Elevator.Direction.Down) == null && !this.HasFloorSocketConnection())
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x06003448 RID: 13384 RVA: 0x0014F4E0 File Offset: 0x0014D6E0
	public bool HasFloorSocketConnection()
	{
		global::EntityLink entityLink = base.FindLink("elevator/sockets/block-male");
		return entityLink != null && !entityLink.IsEmpty();
	}

	// Token: 0x06003449 RID: 13385 RVA: 0x0014F508 File Offset: 0x0014D708
	public void NotifyLiftEntityDoorsOpen(bool state)
	{
		if (this.liftEntity.IsValid(base.isServer))
		{
			foreach (global::BaseEntity baseEntity in this.liftEntity.Get(base.isServer).children)
			{
				global::Door door = baseEntity as global::Door;
				if (door != null)
				{
					door.SetOpen(state, false);
				}
			}
		}
	}

	// Token: 0x0600344A RID: 13386 RVA: 0x0014F588 File Offset: 0x0014D788
	protected virtual void OpenDoorsAtFloor(int floor)
	{
	}

	// Token: 0x0600344B RID: 13387 RVA: 0x0014F58C File Offset: 0x0014D78C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.liftEntity.Get(base.isServer) != null)
		{
			this.liftEntity.Get(base.isServer).Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x0600344C RID: 13388 RVA: 0x0014F5C4 File Offset: 0x0014D7C4
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		if (this.liftEntity.Get(base.isServer) != null)
		{
			this.liftEntity.Get(base.isServer).Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x0600344D RID: 13389 RVA: 0x0014F600 File Offset: 0x0014D800
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (!Rust.Application.isLoading && base.isServer && old.HasFlag(global::BaseEntity.Flags.Reserved1) != next.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.UpdateChildEntities(next.HasFlag(global::BaseEntity.Flags.Reserved1));
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		if (base.isServer)
		{
			global::ElevatorLift elevatorLift = this.liftEntity.Get(base.isServer);
			if (elevatorLift != null)
			{
				elevatorLift.SetFlag(global::BaseEntity.Flags.Reserved5, this.IsPowered() || this.IsStatic, false, true);
			}
		}
		if (old.HasFlag(global::BaseEntity.Flags.Reserved1) != next.HasFlag(global::BaseEntity.Flags.Reserved1) && this.FloorBlockerVolume != null)
		{
			this.FloorBlockerVolume.SetActive(next.HasFlag(global::BaseEntity.Flags.Reserved1));
		}
		this.OnFlagToggled(next.HasFlag(global::BaseEntity.Flags.Reserved8));
	}

	// Token: 0x0600344E RID: 13390 RVA: 0x0014F728 File Offset: 0x0014D928
	public void FindExistingLiftChild()
	{
		foreach (global::BaseEntity baseEntity in this.children)
		{
			global::ElevatorLift elevatorLift = baseEntity as global::ElevatorLift;
			if (elevatorLift != null)
			{
				this.liftEntity.Set(elevatorLift);
				break;
			}
		}
	}

	// Token: 0x0600344F RID: 13391 RVA: 0x0014F78C File Offset: 0x0014D98C
	public void OnFlagToggled(bool state)
	{
	}

	// Token: 0x04001F20 RID: 7968
	public Transform LiftRoot;

	// Token: 0x04001F21 RID: 7969
	public global::GameObjectRef LiftEntityPrefab;

	// Token: 0x04001F22 RID: 7970
	public Transform IoEntitySpawnPoint;

	// Token: 0x04001F23 RID: 7971
	public GameObject FloorBlockerVolume;

	// Token: 0x04001F24 RID: 7972
	public float LiftSpeedPerMetre = 1f;

	// Token: 0x04001F25 RID: 7973
	public GameObject[] PoweredObjects;

	// Token: 0x04001F26 RID: 7974
	public MeshRenderer PoweredMesh;

	// Token: 0x04001F27 RID: 7975
	[ColorUsage(true, true)]
	public Color PoweredLightColour;

	// Token: 0x04001F28 RID: 7976
	[ColorUsage(true, true)]
	public Color UnpoweredLightColour;

	// Token: 0x04001F29 RID: 7977
	public float LiftMoveDelay;

	// Token: 0x04001F2A RID: 7978
	public float LiftEndMoveDelay = 1f;

	// Token: 0x04001F2C RID: 7980
	protected const global::BaseEntity.Flags TopFloorFlag = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001F2D RID: 7981
	public global::EntityRef<global::ElevatorLift> liftEntity;

	// Token: 0x04001F2E RID: 7982
	public int[] previousPowerAmount = new int[3];

	// Token: 0x02000352 RID: 850
	public enum Direction
	{
		// Token: 0x04001F30 RID: 7984
		Up,
		// Token: 0x04001F31 RID: 7985
		Down
	}
}
