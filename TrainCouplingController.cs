using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020009EA RID: 2538
public class TrainCouplingController
{
	// Token: 0x1700063F RID: 1599
	// (get) Token: 0x06005176 RID: 20854 RVA: 0x001D4C34 File Offset: 0x001D2E34
	public bool IsCoupled
	{
		get
		{
			return this.IsFrontCoupled || this.IsRearCoupled;
		}
	}

	// Token: 0x17000640 RID: 1600
	// (get) Token: 0x06005177 RID: 20855 RVA: 0x001D4C48 File Offset: 0x001D2E48
	public bool IsFrontCoupled
	{
		get
		{
			return this.owner.HasFlag(global::BaseEntity.Flags.Reserved2);
		}
	}

	// Token: 0x17000641 RID: 1601
	// (get) Token: 0x06005178 RID: 20856 RVA: 0x001D4C5C File Offset: 0x001D2E5C
	public bool IsRearCoupled
	{
		get
		{
			return this.owner.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
	}

	// Token: 0x06005179 RID: 20857 RVA: 0x001D4C70 File Offset: 0x001D2E70
	public TrainCouplingController(global::TrainCar owner)
	{
		this.owner = owner;
		this.frontCoupling = new global::TrainCoupling(owner, true, this, owner.frontCoupling, owner.frontCouplingPivot, global::BaseEntity.Flags.Reserved2);
		this.rearCoupling = new global::TrainCoupling(owner, false, this, owner.rearCoupling, owner.rearCouplingPivot, global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x0600517A RID: 20858 RVA: 0x001D4CC8 File Offset: 0x001D2EC8
	public bool IsCoupledTo(global::TrainCar them)
	{
		return this.frontCoupling.IsCoupledTo(them) || this.rearCoupling.IsCoupledTo(them);
	}

	// Token: 0x0600517B RID: 20859 RVA: 0x001D4CE8 File Offset: 0x001D2EE8
	public bool TryCouple(global::TrainCar them, global::TriggerTrainCollisions.Location ourLocation)
	{
		global::TrainCoupling trainCoupling = (ourLocation == global::TriggerTrainCollisions.Location.Front) ? this.frontCoupling : this.rearCoupling;
		if (!trainCoupling.isValid)
		{
			return false;
		}
		if (trainCoupling.IsCoupled)
		{
			return false;
		}
		if (trainCoupling.timeSinceCouplingBlock < 1.5f)
		{
			return false;
		}
		if (them == this.owner)
		{
			return false;
		}
		float num = Vector3.Angle(this.owner.transform.forward, them.transform.forward);
		if (num > 25f && num < 155f)
		{
			return false;
		}
		bool flag = num < 90f;
		global::TrainCoupling trainCoupling2;
		if (flag)
		{
			trainCoupling2 = ((ourLocation == global::TriggerTrainCollisions.Location.Front) ? them.coupling.rearCoupling : them.coupling.frontCoupling);
		}
		else
		{
			trainCoupling2 = ((ourLocation == global::TriggerTrainCollisions.Location.Front) ? them.coupling.frontCoupling : them.coupling.rearCoupling);
		}
		float num2 = them.GetTrackSpeed();
		if (!flag)
		{
			num2 = -num2;
		}
		if (Mathf.Abs(num2 - this.owner.GetTrackSpeed()) > global::TrainCouplingController.max_couple_speed)
		{
			trainCoupling.timeSinceCouplingBlock = 0f;
			trainCoupling2.timeSinceCouplingBlock = 0f;
			return false;
		}
		if (!trainCoupling2.isValid)
		{
			return false;
		}
		if (Vector3.SqrMagnitude(trainCoupling.couplingPoint.position - trainCoupling2.couplingPoint.position) > 0.5f)
		{
			return false;
		}
		global::TrainTrackSpline frontTrackSection = this.owner.FrontTrackSection;
		global::TrainTrackSpline frontTrackSection2 = them.FrontTrackSection;
		return (!(frontTrackSection2 != frontTrackSection) || frontTrackSection.HasConnectedTrack(frontTrackSection2)) && trainCoupling.TryCouple(trainCoupling2, true);
	}

	// Token: 0x0600517C RID: 20860 RVA: 0x001D4E68 File Offset: 0x001D3068
	public void Uncouple(bool front)
	{
		if (front)
		{
			this.frontCoupling.Uncouple(true);
			return;
		}
		this.rearCoupling.Uncouple(true);
	}

	// Token: 0x0600517D RID: 20861 RVA: 0x001D4E88 File Offset: 0x001D3088
	public void GetAll(ref List<global::TrainCar> result)
	{
		result.Add(this.owner);
		global::TrainCoupling trainCoupling = this.rearCoupling.CoupledTo;
		while (trainCoupling != null && trainCoupling.IsCoupled && !result.Contains(trainCoupling.owner))
		{
			result.Insert(0, trainCoupling.owner);
			trainCoupling = trainCoupling.GetOppositeCoupling();
			trainCoupling = trainCoupling.CoupledTo;
		}
		global::TrainCoupling trainCoupling2 = this.frontCoupling.CoupledTo;
		while (trainCoupling2 != null && trainCoupling2.IsCoupled && !result.Contains(trainCoupling2.owner))
		{
			result.Add(trainCoupling2.owner);
			trainCoupling2 = trainCoupling2.GetOppositeCoupling();
			trainCoupling2 = trainCoupling2.CoupledTo;
		}
	}

	// Token: 0x04003F9E RID: 16286
	public const global::BaseEntity.Flags Flag_CouplingFront = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04003F9F RID: 16287
	public const global::BaseEntity.Flags Flag_CouplingRear = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04003FA0 RID: 16288
	public readonly global::TrainCoupling frontCoupling;

	// Token: 0x04003FA1 RID: 16289
	public readonly global::TrainCoupling rearCoupling;

	// Token: 0x04003FA2 RID: 16290
	private readonly global::TrainCar owner;

	// Token: 0x04003FA3 RID: 16291
	[ServerVar(Help = "Maximum difference in velocity for train cars to couple")]
	public static float max_couple_speed = 9f;
}
