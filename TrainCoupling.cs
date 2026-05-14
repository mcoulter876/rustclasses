using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x020009E9 RID: 2537
public class TrainCoupling
{
	// Token: 0x1700063C RID: 1596
	// (get) Token: 0x0600516A RID: 20842 RVA: 0x001D49E8 File Offset: 0x001D2BE8
	public bool IsCoupled
	{
		get
		{
			return this.owner.HasFlag(this.flag);
		}
	}

	// Token: 0x1700063D RID: 1597
	// (get) Token: 0x0600516B RID: 20843 RVA: 0x001D49FC File Offset: 0x001D2BFC
	public bool IsUncoupled
	{
		get
		{
			return !this.owner.HasFlag(this.flag);
		}
	}

	// Token: 0x0600516C RID: 20844 RVA: 0x001D4A14 File Offset: 0x001D2C14
	public TrainCoupling(global::TrainCar owner, bool isFrontCoupling, global::TrainCouplingController controller) : this(owner, isFrontCoupling, controller, null, null, global::BaseEntity.Flags.Placeholder)
	{
	}

	// Token: 0x0600516D RID: 20845 RVA: 0x001D4A24 File Offset: 0x001D2C24
	public TrainCoupling(global::TrainCar owner, bool isFrontCoupling, global::TrainCouplingController controller, Transform couplingPoint, Transform couplingPivot, global::BaseEntity.Flags flag)
	{
		this.owner = owner;
		this.isFrontCoupling = isFrontCoupling;
		this.controller = controller;
		this.couplingPoint = couplingPoint;
		this.couplingPivot = couplingPivot;
		this.flag = flag;
		this.isValid = (couplingPoint != null);
	}

	// Token: 0x1700063E RID: 1598
	// (get) Token: 0x0600516E RID: 20846 RVA: 0x001D4A74 File Offset: 0x001D2C74
	// (set) Token: 0x0600516F RID: 20847 RVA: 0x001D4A7C File Offset: 0x001D2C7C
	public global::TrainCoupling CoupledTo { get; private set; }

	// Token: 0x06005170 RID: 20848 RVA: 0x001D4A88 File Offset: 0x001D2C88
	public bool IsCoupledTo(global::TrainCar them)
	{
		return this.CoupledTo != null && this.CoupledTo.owner == them;
	}

	// Token: 0x06005171 RID: 20849 RVA: 0x001D4AA8 File Offset: 0x001D2CA8
	public bool IsCoupledTo(global::TrainCoupling them)
	{
		return this.CoupledTo != null && this.CoupledTo == them;
	}

	// Token: 0x06005172 RID: 20850 RVA: 0x001D4AC0 File Offset: 0x001D2CC0
	public bool TryCouple(global::TrainCoupling theirCoupling, bool reflect)
	{
		if (!this.isValid)
		{
			return false;
		}
		if (this.CoupledTo == theirCoupling)
		{
			return true;
		}
		if (this.IsCoupled)
		{
			return false;
		}
		object obj = Interface.CallHook("CanTrainCarCouple", this.owner, theirCoupling.owner);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (reflect && !theirCoupling.TryCouple(this, false))
		{
			return false;
		}
		this.CoupledTo = theirCoupling;
		this.owner.SetFlag(this.flag, true, false, false);
		this.owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x06005173 RID: 20851 RVA: 0x001D4B4C File Offset: 0x001D2D4C
	public void Uncouple(bool reflect)
	{
		if (this.IsUncoupled)
		{
			return;
		}
		if (reflect && this.CoupledTo != null)
		{
			this.CoupledTo.Uncouple(false);
		}
		this.CoupledTo = null;
		this.owner.SetFlag(this.flag, false, false, false);
		this.owner.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.timeSinceCouplingBlock = 0f;
	}

	// Token: 0x06005174 RID: 20852 RVA: 0x001D4BB0 File Offset: 0x001D2DB0
	public global::TrainCoupling GetOppositeCoupling()
	{
		if (!this.isFrontCoupling)
		{
			return this.controller.frontCoupling;
		}
		return this.controller.rearCoupling;
	}

	// Token: 0x06005175 RID: 20853 RVA: 0x001D4BD4 File Offset: 0x001D2DD4
	public bool TryGetCoupledToID(out NetworkableId id)
	{
		if (this.CoupledTo != null && this.CoupledTo.owner != null && this.CoupledTo.owner.IsValid())
		{
			id = this.CoupledTo.owner.net.ID;
			return true;
		}
		id = default(NetworkableId);
		return false;
	}

	// Token: 0x04003F95 RID: 16277
	public readonly global::TrainCar owner;

	// Token: 0x04003F96 RID: 16278
	public readonly bool isFrontCoupling;

	// Token: 0x04003F97 RID: 16279
	public readonly global::TrainCouplingController controller;

	// Token: 0x04003F98 RID: 16280
	public readonly Transform couplingPoint;

	// Token: 0x04003F99 RID: 16281
	public readonly Transform couplingPivot;

	// Token: 0x04003F9A RID: 16282
	public readonly global::BaseEntity.Flags flag;

	// Token: 0x04003F9B RID: 16283
	public readonly bool isValid;

	// Token: 0x04003F9D RID: 16285
	public TimeSince timeSinceCouplingBlock;
}
