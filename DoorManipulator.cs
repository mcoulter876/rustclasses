using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000A11 RID: 2577
public class DoorManipulator : global::IOEntity
{
	// Token: 0x0600523A RID: 21050 RVA: 0x001D8360 File Offset: 0x001D6560
	public virtual bool CanPairWithLockedDoors()
	{
		return true;
	}

	// Token: 0x0600523B RID: 21051 RVA: 0x001D8364 File Offset: 0x001D6564
	public override void Init()
	{
		base.Init();
		this.SetupInitialDoorConnection();
	}

	// Token: 0x0600523C RID: 21052 RVA: 0x001D8374 File Offset: 0x001D6574
	public virtual void SetupInitialDoorConnection()
	{
		if (this.targetDoor == null && !this.entityRef.IsValid(true))
		{
			this.SetTargetDoor(this.FindDoor(this.CanPairWithLockedDoors()));
		}
		if (this.targetDoor != null && !this.entityRef.IsValid(true))
		{
			this.entityRef.Set(this.targetDoor);
		}
		if (this.entityRef.IsValid(true) && this.targetDoor == null)
		{
			this.SetTargetDoor(this.entityRef.Get(true).GetComponent<global::Door>());
		}
	}

	// Token: 0x0600523D RID: 21053 RVA: 0x001D8410 File Offset: 0x001D6610
	public virtual void SetTargetDoor(global::Door newTargetDoor)
	{
		UnityEngine.Object x = this.targetDoor;
		this.targetDoor = newTargetDoor;
		base.SetFlag(global::BaseEntity.Flags.On, this.targetDoor != null, false, true);
		this.entityRef.Set(newTargetDoor);
		if (x != this.targetDoor && this.targetDoor != null)
		{
			this.DoAction(this.powerAction);
		}
	}

	// Token: 0x0600523E RID: 21054 RVA: 0x001D8474 File Offset: 0x001D6674
	public virtual global::Door FindDoor(bool allowLocked = true)
	{
		List<global::Door> list = Pool.Get<List<global::Door>>();
		global::Vis.Entities<global::Door>(base.transform.position, 1f, list, 2097152, QueryTriggerInteraction.Ignore);
		global::Door result = null;
		float num = float.PositiveInfinity;
		foreach (global::Door door in list)
		{
			if (door.isServer)
			{
				if (!allowLocked)
				{
					global::BaseLock baseLock = door.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
					if (baseLock != null && baseLock.IsLocked())
					{
						continue;
					}
				}
				if (!door.IsOnMovingObject())
				{
					float num2 = Vector3.Distance(door.transform.position, base.transform.position);
					if (num2 < num)
					{
						result = door;
						num = num2;
					}
				}
			}
		}
		Pool.FreeUnmanaged<global::Door>(ref list);
		return result;
	}

	// Token: 0x0600523F RID: 21055 RVA: 0x001D8550 File Offset: 0x001D6750
	public virtual void DoActionDoorMissing()
	{
		this.SetTargetDoor(this.FindDoor(this.CanPairWithLockedDoors()));
	}

	// Token: 0x06005240 RID: 21056 RVA: 0x001D8564 File Offset: 0x001D6764
	public virtual void DoAction(global::DoorManipulator.DoorEffect action)
	{
		bool flag = this.IsPowered();
		if (this.targetDoor == null)
		{
			this.DoActionDoorMissing();
		}
		if (this.targetDoor != null)
		{
			if (this.targetDoor.IsBusy())
			{
				base.Invoke(delegate()
				{
					this.DoAction(action);
				}, 1f);
				return;
			}
			if (action == global::DoorManipulator.DoorEffect.Open)
			{
				if (flag)
				{
					if (!this.targetDoor.IsOpen())
					{
						this.targetDoor.SetOpen(true, false);
						return;
					}
				}
				else if (this.targetDoor.IsOpen())
				{
					this.targetDoor.SetOpen(false, false);
					return;
				}
			}
			else if (action == global::DoorManipulator.DoorEffect.Close)
			{
				if (flag)
				{
					if (this.targetDoor.IsOpen())
					{
						this.targetDoor.SetOpen(false, false);
						return;
					}
				}
				else if (!this.targetDoor.IsOpen())
				{
					this.targetDoor.SetOpen(true, false);
					return;
				}
			}
			else if (action == global::DoorManipulator.DoorEffect.Toggle)
			{
				if (flag && this.toggle)
				{
					this.targetDoor.SetOpen(!this.targetDoor.IsOpen(), false);
					this.toggle = false;
					return;
				}
				if (!this.toggle)
				{
					this.toggle = true;
				}
			}
		}
	}

	// Token: 0x06005241 RID: 21057 RVA: 0x001D86A4 File Offset: 0x001D68A4
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		this.DoAction(this.powerAction);
	}

	// Token: 0x06005242 RID: 21058 RVA: 0x001D86BC File Offset: 0x001D68BC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity.genericEntRef1 = this.entityRef.uid;
		info.msg.ioEntity.genericInt1 = (int)this.powerAction;
	}

	// Token: 0x06005243 RID: 21059 RVA: 0x001D86F8 File Offset: 0x001D68F8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.entityRef.uid = info.msg.ioEntity.genericEntRef1;
			this.powerAction = (global::DoorManipulator.DoorEffect)info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x04004063 RID: 16483
	public global::EntityRef entityRef;

	// Token: 0x04004064 RID: 16484
	public global::Door targetDoor;

	// Token: 0x04004065 RID: 16485
	public global::DoorManipulator.DoorEffect powerAction;

	// Token: 0x04004066 RID: 16486
	private bool toggle = true;

	// Token: 0x02000A12 RID: 2578
	public enum DoorEffect
	{
		// Token: 0x04004068 RID: 16488
		Close,
		// Token: 0x04004069 RID: 16489
		Open,
		// Token: 0x0400406A RID: 16490
		Toggle
	}
}
