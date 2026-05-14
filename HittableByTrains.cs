using System;
using ConVar;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020009E1 RID: 2529
public class HittableByTrains : global::EntityComponent<global::BaseCombatEntity>, global::ITrainCollidable, global::TrainTrackSpline.ITrainTrackUser, global::IOnParentDestroying, global::IOnParentSpawning
{
	// Token: 0x0600514C RID: 20812 RVA: 0x001D424C File Offset: 0x001D244C
	public bool CustomCollision(global::TrainCar train, global::TriggerTrainCollisions trainTrigger)
	{
		bool result = false;
		if (base.baseEntity.isServer)
		{
			float num = Mathf.Abs(train.GetTrackSpeed());
			this.SetHitTrain(train, trainTrigger);
			if (num < this.minVelToDestroy && !ConVar.vehicle.cinematictrains)
			{
				base.InvokeRandomized(new Action(this.PushForceTick), 0f, 0.25f, 0.025f);
			}
			else
			{
				result = true;
				base.Invoke(new Action(this.DestroyThisBarrier), 0f);
			}
		}
		return result;
	}

	// Token: 0x17000638 RID: 1592
	// (get) Token: 0x0600514D RID: 20813 RVA: 0x001D42C8 File Offset: 0x001D24C8
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x0600514E RID: 20814 RVA: 0x001D42D8 File Offset: 0x001D24D8
	// (set) Token: 0x0600514F RID: 20815 RVA: 0x001D42E0 File Offset: 0x001D24E0
	public float FrontWheelSplineDist { get; private set; }

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x06005150 RID: 20816 RVA: 0x001D42EC File Offset: 0x001D24EC
	public global::TrainCar.TrainCarType CarType
	{
		get
		{
			return global::TrainCar.TrainCarType.Other;
		}
	}

	// Token: 0x06005151 RID: 20817 RVA: 0x001D42F0 File Offset: 0x001D24F0
	public bool EqualNetID(global::BaseNetworkable other)
	{
		return base.baseEntity.EqualNetID(other);
	}

	// Token: 0x06005152 RID: 20818 RVA: 0x001D4300 File Offset: 0x001D2500
	public Vector3 GetWorldVelocity()
	{
		return base.baseEntity.GetWorldVelocity();
	}

	// Token: 0x06005153 RID: 20819 RVA: 0x001D4310 File Offset: 0x001D2510
	public void OnParentSpawning()
	{
		global::TrainTrackSpline trainTrackSpline;
		float frontWheelSplineDist;
		if (global::TrainTrackSpline.TryFindTrackNear(base.transform.position, 5f, out trainTrackSpline, out frontWheelSplineDist))
		{
			this.track = trainTrackSpline;
			this.FrontWheelSplineDist = frontWheelSplineDist;
			this.track.RegisterTrackUser(this);
		}
	}

	// Token: 0x06005154 RID: 20820 RVA: 0x001D4354 File Offset: 0x001D2554
	public void OnParentDestroying()
	{
		if (this.track != null)
		{
			this.track.DeregisterTrackUser(this);
		}
	}

	// Token: 0x06005155 RID: 20821 RVA: 0x001D4370 File Offset: 0x001D2570
	private void SetHitTrain(global::TrainCar train, global::TriggerTrainCollisions trainTrigger)
	{
		this.hitTrain = train;
		this.hitTrainTrigger = trainTrigger;
	}

	// Token: 0x06005156 RID: 20822 RVA: 0x001D4380 File Offset: 0x001D2580
	private void ClearHitTrain()
	{
		this.SetHitTrain(null, null);
	}

	// Token: 0x06005157 RID: 20823 RVA: 0x001D438C File Offset: 0x001D258C
	private void DestroyThisBarrier()
	{
		if (base.baseEntity.IsDead() || base.baseEntity.IsDestroyed)
		{
			return;
		}
		if (this.hitTrain != null)
		{
			this.hitTrain.completeTrain.ReduceSpeedBy(this.velReduction);
			if (ConVar.vehicle.cinematictrains)
			{
				this.hitTrain.Hurt(9999f, Rust.DamageType.Collision, base.baseEntity, false);
			}
			else
			{
				float amount = Mathf.Abs(this.hitTrain.GetTrackSpeed()) * this.trainDamagePerMPS;
				this.hitTrain.Hurt(amount, Rust.DamageType.Collision, base.baseEntity, false);
			}
		}
		this.ClearHitTrain();
		base.baseEntity.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x06005158 RID: 20824 RVA: 0x001D443C File Offset: 0x001D263C
	private void PushForceTick()
	{
		if (this.hitTrain == null || this.hitTrainTrigger == null || this.hitTrain.IsDead() || this.hitTrain.IsDestroyed || base.baseEntity.IsDead() || !this.hitTrain.IsOn())
		{
			this.ClearHitTrain();
			base.CancelInvoke(new Action(this.PushForceTick));
			return;
		}
		bool flag = true;
		if (!this.hitTrainTrigger.triggerCollider.bounds.Intersects(base.baseEntity.bounds))
		{
			Vector3 vector;
			if (this.hitTrainTrigger.location == global::TriggerTrainCollisions.Location.Front)
			{
				vector = this.hitTrainTrigger.owner.GetFrontOfTrainPos();
			}
			else
			{
				vector = this.hitTrainTrigger.owner.GetRearOfTrainPos();
			}
			flag = (Vector3.SqrMagnitude(base.transform.position + base.baseEntity.bounds.ClosestPoint(vector - base.transform.position) - vector) < 2f);
		}
		if (flag)
		{
			float num = this.hitTrainTrigger.owner.completeTrain.TotalForces;
			if (this.hitTrainTrigger.location == global::TriggerTrainCollisions.Location.Rear)
			{
				num *= -1f;
			}
			num = Mathf.Max(0f, num);
			base.baseEntity.Hurt(num * this.barricadeDamageMultiplier, Rust.DamageType.Generic, this.hitTrain, true);
			if (base.baseEntity.IsDead())
			{
				this.hitTrain.completeTrain.FreeStaticCollision();
				return;
			}
		}
		else
		{
			this.ClearHitTrain();
			base.CancelInvoke(new Action(this.PushForceTick));
		}
	}

	// Token: 0x06005159 RID: 20825 RVA: 0x001D45DC File Offset: 0x001D27DC
	public override void SaveComponent(global::BaseNetworkable.SaveInfo info)
	{
		bool flag = base.baseEntity.lastAttacker is global::TrainCar;
		info.msg.simpleInt = Facepunch.Pool.Get<SimpleInt>();
		info.msg.simpleInt.value = (flag ? 1 : 0);
	}

	// Token: 0x04003F5C RID: 16220
	[SerializeField]
	private float trainDamagePerMPS = 10f;

	// Token: 0x04003F5D RID: 16221
	[SerializeField]
	private float barricadeDamageMultiplier = 0.002f;

	// Token: 0x04003F5E RID: 16222
	[SerializeField]
	private float minVelToDestroy = 6f;

	// Token: 0x04003F5F RID: 16223
	[SerializeField]
	private float velReduction = 10f;

	// Token: 0x04003F60 RID: 16224
	[SerializeField]
	private global::GameObjectRef barricadeDamageEffect;

	// Token: 0x04003F62 RID: 16226
	private global::TrainCar hitTrain;

	// Token: 0x04003F63 RID: 16227
	private global::TriggerTrainCollisions hitTrainTrigger;

	// Token: 0x04003F64 RID: 16228
	private global::TrainTrackSpline track;
}
