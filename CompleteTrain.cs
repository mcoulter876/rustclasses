using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x020009DC RID: 2524
public class CompleteTrain : IDisposable
{
	// Token: 0x17000631 RID: 1585
	// (get) Token: 0x06005115 RID: 20757 RVA: 0x001D23CC File Offset: 0x001D05CC
	// (set) Token: 0x06005116 RID: 20758 RVA: 0x001D23D4 File Offset: 0x001D05D4
	public global::TrainCar PrimaryTrainCar { get; set; }

	// Token: 0x17000632 RID: 1586
	// (get) Token: 0x06005117 RID: 20759 RVA: 0x001D23E0 File Offset: 0x001D05E0
	public bool TrainIsReversing
	{
		get
		{
			return this.PrimaryTrainCar != this.trainCars[0];
		}
	}

	// Token: 0x17000633 RID: 1587
	// (get) Token: 0x06005118 RID: 20760 RVA: 0x001D23FC File Offset: 0x001D05FC
	// (set) Token: 0x06005119 RID: 20761 RVA: 0x001D2404 File Offset: 0x001D0604
	public float TotalForces { get; set; }

	// Token: 0x17000634 RID: 1588
	// (get) Token: 0x0600511A RID: 20762 RVA: 0x001D2410 File Offset: 0x001D0610
	// (set) Token: 0x0600511B RID: 20763 RVA: 0x001D2418 File Offset: 0x001D0618
	public float TotalMass { get; set; }

	// Token: 0x17000635 RID: 1589
	// (get) Token: 0x0600511C RID: 20764 RVA: 0x001D2424 File Offset: 0x001D0624
	public int NumTrainCars
	{
		get
		{
			return this.trainCars.Count;
		}
	}

	// Token: 0x17000636 RID: 1590
	// (get) Token: 0x0600511D RID: 20765 RVA: 0x001D2434 File Offset: 0x001D0634
	// (set) Token: 0x0600511E RID: 20766 RVA: 0x001D243C File Offset: 0x001D063C
	public int LinedUpToUnload { get; private set; } = -1;

	// Token: 0x17000637 RID: 1591
	// (get) Token: 0x0600511F RID: 20767 RVA: 0x001D2448 File Offset: 0x001D0648
	public bool IsLinedUpToUnload
	{
		get
		{
			return this.LinedUpToUnload >= 0;
		}
	}

	// Token: 0x06005120 RID: 20768 RVA: 0x001D2458 File Offset: 0x001D0658
	public CompleteTrain(global::TrainCar trainCar)
	{
		List<global::TrainCar> list = Facepunch.Pool.Get<List<global::TrainCar>>();
		list.Add(trainCar);
		this.Init(list);
	}

	// Token: 0x06005121 RID: 20769 RVA: 0x001D24C8 File Offset: 0x001D06C8
	public CompleteTrain(List<global::TrainCar> allTrainCars)
	{
		this.Init(allTrainCars);
	}

	// Token: 0x06005122 RID: 20770 RVA: 0x001D252C File Offset: 0x001D072C
	private void Init(List<global::TrainCar> allTrainCars)
	{
		this.trainCars = allTrainCars;
		this.timeSinceLastChange = 0f;
		this.lastMovingTime = UnityEngine.Time.time;
		float num = 0f;
		this.PrimaryTrainCar = this.trainCars[0];
		for (int i = 0; i < this.trainCars.Count; i++)
		{
			global::TrainCar trainCar = this.trainCars[i];
			if (trainCar.completeTrain != null)
			{
				trainCar.savedTrackSpeed = trainCar.GetTrackSpeed();
			}
		}
		for (int j = 0; j < this.trainCars.Count; j++)
		{
			global::TrainCar trainCar2 = this.trainCars[j];
			if (trainCar2.completeTrain != this)
			{
				trainCar2.SetNewCompleteTrain(this);
				if (trainCar2.IsCoupledBackwards())
				{
					num -= trainCar2.savedTrackSpeed;
				}
				else
				{
					num += trainCar2.savedTrackSpeed;
				}
			}
		}
		this.trackSpeed = num / (float)this.trainCars.Count;
		this.prevTrackSpeed = this.trackSpeed;
		this.ParamsTick();
	}

	// Token: 0x06005123 RID: 20771 RVA: 0x001D2628 File Offset: 0x001D0828
	~CompleteTrain()
	{
		this.Cleanup();
	}

	// Token: 0x06005124 RID: 20772 RVA: 0x001D2654 File Offset: 0x001D0854
	public void Dispose()
	{
		this.Cleanup();
		System.GC.SuppressFinalize(this);
	}

	// Token: 0x06005125 RID: 20773 RVA: 0x001D2664 File Offset: 0x001D0864
	private void Cleanup()
	{
		if (this.disposed)
		{
			return;
		}
		this.EndShunting(global::CoalingTower.ActionAttemptStatus.GenericError);
		this.disposed = true;
		Facepunch.Pool.FreeUnmanaged<global::TrainCar>(ref this.trainCars);
	}

	// Token: 0x06005126 RID: 20774 RVA: 0x001D2688 File Offset: 0x001D0888
	public void RemoveTrainCar(global::TrainCar trainCar)
	{
		if (this.disposed)
		{
			return;
		}
		if (this.trainCars.Count <= 1)
		{
			Debug.LogWarning(base.GetType().Name + ": Can't remove car from CompleteTrain of length one.");
			return;
		}
		int num = this.IndexOf(trainCar);
		bool flag;
		if (num == 0)
		{
			flag = this.trainCars[1].IsCoupledBackwards();
		}
		else
		{
			flag = this.trainCars[0].IsCoupledBackwards();
		}
		this.trainCars.RemoveAt(num);
		this.timeSinceLastChange = 0f;
		this.LinedUpToUnload = -1;
		if (this.trainCars[0].IsCoupledBackwards() != flag)
		{
			this.trackSpeed *= -1f;
		}
	}

	// Token: 0x06005127 RID: 20775 RVA: 0x001D2744 File Offset: 0x001D0944
	public float GetTrackSpeedFor(global::TrainCar trainCar)
	{
		if (this.disposed)
		{
			return 0f;
		}
		if (this.trainCars.IndexOf(trainCar) < 0)
		{
			Debug.LogError(base.GetType().Name + ": Train car not found in the trainCars list.");
			return 0f;
		}
		if (trainCar.IsCoupledBackwards())
		{
			return -this.trackSpeed;
		}
		return this.trackSpeed;
	}

	// Token: 0x06005128 RID: 20776 RVA: 0x001D27A4 File Offset: 0x001D09A4
	public float GetPrevTrackSpeedFor(global::TrainCar trainCar)
	{
		if (this.trainCars.IndexOf(trainCar) < 0)
		{
			Debug.LogError(base.GetType().Name + ": Train car not found in the trainCars list.");
			return 0f;
		}
		if (trainCar.IsCoupledBackwards())
		{
			return -this.prevTrackSpeed;
		}
		return this.prevTrackSpeed;
	}

	// Token: 0x06005129 RID: 20777 RVA: 0x001D27F8 File Offset: 0x001D09F8
	public void UpdateTick(float dt)
	{
		if (this.ranUpdateTick || this.disposed)
		{
			return;
		}
		this.ranUpdateTick = true;
		if (this.IsAllAsleep() && !this.HasAnyEnginesOn() && !this.HasAnyCollisions() && !this.isShunting)
		{
			this.trackSpeed = 0f;
			return;
		}
		this.ParamsTick();
		this.MovementTick(dt);
		this.LinedUpToUnload = this.CheckLinedUpToUnload(out this.unloaderPos);
		if (this.disposed)
		{
			return;
		}
		if (Mathf.Abs(this.trackSpeed) > 0.1f)
		{
			this.lastMovingTime = UnityEngine.Time.time;
		}
		if (!this.HasAnyEnginesOn() && !this.HasAnyCollisions() && UnityEngine.Time.time > this.lastMovingTime + 10f)
		{
			this.trackSpeed = 0f;
			this.SleepAll();
		}
	}

	// Token: 0x0600512A RID: 20778 RVA: 0x001D28C8 File Offset: 0x001D0AC8
	public bool IncludesAnEngine()
	{
		if (this.disposed)
		{
			return false;
		}
		using (List<global::TrainCar>.Enumerator enumerator = this.trainCars.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.CarType == global::TrainCar.TrainCarType.Engine)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600512B RID: 20779 RVA: 0x001D292C File Offset: 0x001D0B2C
	protected bool HasAnyCollisions()
	{
		return this.frontCollisionTrigger.HasAnyContents || this.rearCollisionTrigger.HasAnyContents;
	}

	// Token: 0x0600512C RID: 20780 RVA: 0x001D2948 File Offset: 0x001D0B48
	private bool HasAnyEnginesOn()
	{
		if (this.disposed)
		{
			return false;
		}
		foreach (global::TrainCar trainCar in this.trainCars)
		{
			if (trainCar.CarType == global::TrainCar.TrainCarType.Engine && trainCar.IsOn())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600512D RID: 20781 RVA: 0x001D29B8 File Offset: 0x001D0BB8
	private bool IsAllAsleep()
	{
		if (this.disposed)
		{
			return true;
		}
		using (List<global::TrainCar>.Enumerator enumerator = this.trainCars.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.rigidBody.IsSleeping())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600512E RID: 20782 RVA: 0x001D2A20 File Offset: 0x001D0C20
	private void SleepAll()
	{
		if (this.disposed)
		{
			return;
		}
		foreach (global::TrainCar trainCar in this.trainCars)
		{
			trainCar.rigidBody.Sleep();
		}
	}

	// Token: 0x0600512F RID: 20783 RVA: 0x001D2A80 File Offset: 0x001D0C80
	public bool TryShuntCarTo(Vector3 shuntDirection, float shuntDistance, global::TrainCar shuntTarget, Action<global::CoalingTower.ActionAttemptStatus> shuntEndCallback, out global::CoalingTower.ActionAttemptStatus status)
	{
		if (this.disposed)
		{
			status = global::CoalingTower.ActionAttemptStatus.NoTrainCar;
			return false;
		}
		if (this.isShunting)
		{
			status = global::CoalingTower.ActionAttemptStatus.AlreadyShunting;
			return false;
		}
		if (Mathf.Abs(this.trackSpeed) > 0.1f)
		{
			status = global::CoalingTower.ActionAttemptStatus.TrainIsMoving;
			return false;
		}
		if (this.HasThrottleInput())
		{
			status = global::CoalingTower.ActionAttemptStatus.TrainHasThrottle;
			return false;
		}
		this.shuntDirection = shuntDirection;
		this.shuntDistance = shuntDistance;
		this.shuntTarget = shuntTarget;
		this.timeSinceShuntStart = 0f;
		this.shuntStartPos2D.x = shuntTarget.transform.position.x;
		this.shuntStartPos2D.y = shuntTarget.transform.position.z;
		this.isShunting = true;
		this.shuntEndCallback = shuntEndCallback;
		status = global::CoalingTower.ActionAttemptStatus.NoError;
		return true;
	}

	// Token: 0x06005130 RID: 20784 RVA: 0x001D2B40 File Offset: 0x001D0D40
	private void EndShunting(global::CoalingTower.ActionAttemptStatus status)
	{
		this.isShunting = false;
		if (this.shuntEndCallback != null)
		{
			this.shuntEndCallback(status);
			this.shuntEndCallback = null;
		}
		this.shuntTarget = null;
	}

	// Token: 0x06005131 RID: 20785 RVA: 0x001D2B6C File Offset: 0x001D0D6C
	public bool ContainsOnly(global::TrainCar trainCar)
	{
		return !this.disposed && this.trainCars.Count == 1 && this.trainCars[0] == trainCar;
	}

	// Token: 0x06005132 RID: 20786 RVA: 0x001D2B9C File Offset: 0x001D0D9C
	public int IndexOf(global::TrainCar trainCar)
	{
		if (this.disposed)
		{
			return -1;
		}
		return this.trainCars.IndexOf(trainCar);
	}

	// Token: 0x06005133 RID: 20787 RVA: 0x001D2BB4 File Offset: 0x001D0DB4
	public bool TryGetAdjacentTrainCar(global::TrainCar trainCar, bool next, Vector3 forwardDir, out global::TrainCar result)
	{
		int num = this.trainCars.IndexOf(trainCar);
		Vector3 lhs;
		if (this.trainCars[num].IsCoupledBackwards())
		{
			lhs = -trainCar.transform.forward;
		}
		else
		{
			lhs = trainCar.transform.forward;
		}
		if (Vector3.Dot(lhs, forwardDir) < 0f)
		{
			next = !next;
		}
		if (num >= 0)
		{
			if (next)
			{
				num++;
			}
			else
			{
				num--;
			}
			if (num >= 0 && num < this.trainCars.Count)
			{
				result = this.trainCars[num];
				return true;
			}
		}
		result = null;
		return false;
	}

	// Token: 0x06005134 RID: 20788 RVA: 0x001D2C50 File Offset: 0x001D0E50
	private void ParamsTick()
	{
		this.TotalForces = 0f;
		this.TotalMass = 0f;
		int num = 0;
		float num2 = 0f;
		for (int i = 0; i < this.trainCars.Count; i++)
		{
			global::TrainCar trainCar = this.trainCars[i];
			if (trainCar.rigidBody.mass > num2)
			{
				num2 = trainCar.rigidBody.mass;
				num = i;
			}
		}
		bool flag = false;
		for (int j = 0; j < this.trainCars.Count; j++)
		{
			global::TrainCar trainCar2 = this.trainCars[j];
			float forces = trainCar2.GetForces();
			this.TotalForces += (trainCar2.IsCoupledBackwards() ? (-forces) : forces);
			flag |= trainCar2.HasThrottleInput();
			if (j == num)
			{
				this.TotalMass += trainCar2.rigidBody.mass;
			}
			else
			{
				this.TotalMass += trainCar2.rigidBody.mass * 0.4f;
			}
		}
		if (this.isShunting && flag)
		{
			this.EndShunting(global::CoalingTower.ActionAttemptStatus.TrainHasThrottle);
		}
		if (this.trainCars.Count == 1)
		{
			this.frontCollisionTrigger = this.trainCars[0].FrontCollisionTrigger;
			this.rearCollisionTrigger = this.trainCars[0].RearCollisionTrigger;
			return;
		}
		this.frontCollisionTrigger = (this.trainCars[0].coupling.IsRearCoupled ? this.trainCars[0].FrontCollisionTrigger : this.trainCars[0].RearCollisionTrigger);
		this.rearCollisionTrigger = (this.trainCars[this.trainCars.Count - 1].coupling.IsRearCoupled ? this.trainCars[this.trainCars.Count - 1].FrontCollisionTrigger : this.trainCars[this.trainCars.Count - 1].RearCollisionTrigger);
	}

	// Token: 0x06005135 RID: 20789 RVA: 0x001D2E54 File Offset: 0x001D1054
	private void MovementTick(float dt)
	{
		this.prevTrackSpeed = this.trackSpeed;
		if (!this.isShunting)
		{
			this.trackSpeed += this.TotalForces * dt / this.TotalMass;
		}
		else
		{
			bool flag = Vector3.Dot(this.shuntDirection, this.PrimaryTrainCar.transform.forward) >= 0f;
			if (this.PrimaryTrainCar.IsCoupledBackwards())
			{
				flag = !flag;
			}
			if (this.shuntTarget == null || this.shuntTarget.IsDead() || this.shuntTarget.IsDestroyed)
			{
				this.EndShunting(global::CoalingTower.ActionAttemptStatus.NoTrainCar);
			}
			else
			{
				float num = 4f;
				this.shuntTargetPos2D.x = this.shuntTarget.transform.position.x;
				this.shuntTargetPos2D.y = this.shuntTarget.transform.position.z;
				float num2 = this.shuntDistance - Vector3.Distance(this.shuntStartPos2D, this.shuntTargetPos2D);
				if (num2 < 2f)
				{
					float t = Mathf.InverseLerp(0f, 2f, num2);
					num *= Mathf.Lerp(0.1f, 1f, t);
				}
				this.trackSpeed = Mathf.MoveTowards(this.trackSpeed, flag ? num : (-num), dt * 10f);
				if (this.timeSinceShuntStart > 20f || num2 <= 0f)
				{
					this.EndShunting(global::CoalingTower.ActionAttemptStatus.NoError);
					this.trackSpeed = 0f;
				}
			}
		}
		float num3 = this.trainCars[0].rigidBody.drag;
		if (this.IsLinedUpToUnload)
		{
			float num4 = Mathf.Abs(this.trackSpeed);
			if (num4 > 1f)
			{
				global::TrainCarUnloadable trainCarUnloadable = this.trainCars[this.LinedUpToUnload] as global::TrainCarUnloadable;
				if (trainCarUnloadable != null)
				{
					float value = trainCarUnloadable.MinDistToUnloadingArea(this.unloaderPos);
					float num5 = Mathf.InverseLerp(2f, 0f, value);
					if (num4 < 2f)
					{
						float num6 = (num4 - 1f) / 1f;
						num5 *= num6;
					}
					num3 = Mathf.Lerp(num3, 3.5f, num5);
				}
			}
		}
		if (this.trackSpeed > 0f)
		{
			this.trackSpeed -= num3 * 4f * dt;
			if (this.trackSpeed < 0f)
			{
				this.trackSpeed = 0f;
			}
		}
		else if (this.trackSpeed < 0f)
		{
			this.trackSpeed += num3 * 4f * dt;
			if (this.trackSpeed > 0f)
			{
				this.trackSpeed = 0f;
			}
		}
		float num7 = this.trackSpeed;
		this.trackSpeed = this.ApplyCollisionsToTrackSpeed(this.trackSpeed, this.TotalMass, dt);
		if (this.isShunting && this.trackSpeed != num7)
		{
			this.EndShunting(global::CoalingTower.ActionAttemptStatus.GenericError);
		}
		if (this.disposed)
		{
			return;
		}
		this.trackSpeed = Mathf.Clamp(this.trackSpeed, -(global::TrainCar.TRAINCAR_MAX_SPEED - 1f), global::TrainCar.TRAINCAR_MAX_SPEED - 1f);
		if (this.trackSpeed > 0f)
		{
			this.PrimaryTrainCar = this.trainCars[0];
		}
		else if (this.trackSpeed < 0f)
		{
			this.PrimaryTrainCar = this.trainCars[this.trainCars.Count - 1];
		}
		else if (this.TotalForces > 0f)
		{
			this.PrimaryTrainCar = this.trainCars[0];
		}
		else if (this.TotalForces < 0f)
		{
			this.PrimaryTrainCar = this.trainCars[this.trainCars.Count - 1];
		}
		else
		{
			this.PrimaryTrainCar = this.trainCars[0];
		}
		if (this.trackSpeed != 0f || this.TotalForces != 0f)
		{
			this.PrimaryTrainCar.FrontTrainCarTick(this.GetTrackSelection(), dt);
			if (this.trainCars.Count > 1)
			{
				if (this.PrimaryTrainCar == this.trainCars[0])
				{
					for (int i = 1; i < this.trainCars.Count; i++)
					{
						this.MoveOtherTrainCar(this.trainCars[i], this.trainCars[i - 1]);
					}
					return;
				}
				for (int j = this.trainCars.Count - 2; j >= 0; j--)
				{
					this.MoveOtherTrainCar(this.trainCars[j], this.trainCars[j + 1]);
				}
			}
		}
	}

	// Token: 0x06005136 RID: 20790 RVA: 0x001D32FC File Offset: 0x001D14FC
	private void MoveOtherTrainCar(global::TrainCar trainCar, global::TrainCar prevTrainCar)
	{
		global::TrainTrackSpline frontTrackSection = prevTrainCar.FrontTrackSection;
		float frontWheelSplineDist = prevTrainCar.FrontWheelSplineDist;
		float num = 0f;
		global::TrainCoupling coupledTo = trainCar.coupling.frontCoupling.CoupledTo;
		global::TrainCoupling coupledTo2 = trainCar.coupling.rearCoupling.CoupledTo;
		if (coupledTo == prevTrainCar.coupling.frontCoupling)
		{
			num += trainCar.DistFrontWheelToFrontCoupling;
			num += prevTrainCar.DistFrontWheelToFrontCoupling;
		}
		else if (coupledTo2 == prevTrainCar.coupling.rearCoupling)
		{
			num -= trainCar.DistFrontWheelToBackCoupling;
			num -= prevTrainCar.DistFrontWheelToBackCoupling;
		}
		else if (coupledTo == prevTrainCar.coupling.rearCoupling)
		{
			num += trainCar.DistFrontWheelToFrontCoupling;
			num += prevTrainCar.DistFrontWheelToBackCoupling;
		}
		else if (coupledTo2 == prevTrainCar.coupling.frontCoupling)
		{
			num -= trainCar.DistFrontWheelToBackCoupling;
			num -= prevTrainCar.DistFrontWheelToFrontCoupling;
		}
		else
		{
			Debug.LogError(base.GetType().Name + ": Uncoupled!");
		}
		trainCar.OtherTrainCarTick(frontTrackSection, frontWheelSplineDist, -num);
	}

	// Token: 0x06005137 RID: 20791 RVA: 0x001D33F4 File Offset: 0x001D15F4
	public void ResetUpdateTick()
	{
		this.ranUpdateTick = false;
	}

	// Token: 0x06005138 RID: 20792 RVA: 0x001D3400 File Offset: 0x001D1600
	public bool Matches(List<global::TrainCar> listToCompare)
	{
		if (this.disposed)
		{
			return false;
		}
		if (listToCompare.Count != this.trainCars.Count)
		{
			return false;
		}
		for (int i = 0; i < listToCompare.Count; i++)
		{
			if (this.trainCars[i] != listToCompare[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005139 RID: 20793 RVA: 0x001D345C File Offset: 0x001D165C
	public void ReduceSpeedBy(float velChange)
	{
		this.prevTrackSpeed = this.trackSpeed;
		if (this.trackSpeed > 0f)
		{
			this.trackSpeed = Mathf.Max(0f, this.trackSpeed - velChange);
			return;
		}
		if (this.trackSpeed < 0f)
		{
			this.trackSpeed = Mathf.Min(0f, this.trackSpeed + velChange);
		}
	}

	// Token: 0x0600513A RID: 20794 RVA: 0x001D34C0 File Offset: 0x001D16C0
	public bool AnyPlayersOnTrain()
	{
		if (this.disposed)
		{
			return false;
		}
		using (List<global::TrainCar>.Enumerator enumerator = this.trainCars.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.AnyPlayersOnTrainCar())
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600513B RID: 20795 RVA: 0x001D3524 File Offset: 0x001D1724
	private int CheckLinedUpToUnload(out Vector3 unloaderPos)
	{
		if (this.disposed)
		{
			unloaderPos = Vector3.zero;
			return -1;
		}
		for (int i = 0; i < this.trainCars.Count; i++)
		{
			global::TrainCar trainCar = this.trainCars[i];
			bool flag;
			if (global::CoalingTower.IsUnderAnUnloader(trainCar, out flag, out unloaderPos))
			{
				trainCar.SetFlag(global::BaseEntity.Flags.Reserved4, flag, false, true);
				if (flag)
				{
					return i;
				}
			}
		}
		unloaderPos = Vector3.zero;
		return -1;
	}

	// Token: 0x0600513C RID: 20796 RVA: 0x001D3594 File Offset: 0x001D1794
	public bool GetIsCoupledBackwards(global::TrainCar trainCar)
	{
		return !this.disposed && this.GetIsCoupledBackwards(this.trainCars.IndexOf(trainCar));
	}

	// Token: 0x0600513D RID: 20797 RVA: 0x001D35B4 File Offset: 0x001D17B4
	private bool GetIsCoupledBackwards(int trainCarIndex)
	{
		if (this.disposed || this.trainCars.Count == 1 || trainCarIndex < 0 || trainCarIndex > this.trainCars.Count - 1)
		{
			return false;
		}
		global::TrainCar trainCar = this.trainCars[trainCarIndex];
		if (trainCarIndex == 0)
		{
			return trainCar.coupling.IsFrontCoupled;
		}
		global::TrainCoupling coupledTo = trainCar.coupling.frontCoupling.CoupledTo;
		return coupledTo == null || coupledTo.owner != this.trainCars[trainCarIndex - 1];
	}

	// Token: 0x0600513E RID: 20798 RVA: 0x001D3638 File Offset: 0x001D1838
	private bool HasThrottleInput()
	{
		for (int i = 0; i < this.trainCars.Count; i++)
		{
			if (this.trainCars[i].HasThrottleInput())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600513F RID: 20799 RVA: 0x001D3674 File Offset: 0x001D1874
	private global::TrainTrackSpline.TrackSelection GetTrackSelection()
	{
		global::TrainTrackSpline.TrackSelection result = global::TrainTrackSpline.TrackSelection.Default;
		foreach (global::TrainCar trainCar in this.trainCars)
		{
			if (trainCar.localTrackSelection != global::TrainTrackSpline.TrackSelection.Default)
			{
				if (trainCar.IsCoupledBackwards() != this.PrimaryTrainCar.IsCoupledBackwards())
				{
					if (trainCar.localTrackSelection == global::TrainTrackSpline.TrackSelection.Left)
					{
						return global::TrainTrackSpline.TrackSelection.Right;
					}
					if (trainCar.localTrackSelection == global::TrainTrackSpline.TrackSelection.Right)
					{
						return global::TrainTrackSpline.TrackSelection.Left;
					}
				}
				return trainCar.localTrackSelection;
			}
		}
		return result;
	}

	// Token: 0x06005140 RID: 20800 RVA: 0x001D3704 File Offset: 0x001D1904
	public void FreeStaticCollision()
	{
		this.staticCollidingAtFront = global::CompleteTrain.StaticCollisionState.Free;
		this.staticCollidingAtRear = global::CompleteTrain.StaticCollisionState.Free;
	}

	// Token: 0x06005141 RID: 20801 RVA: 0x001D3714 File Offset: 0x001D1914
	private float ApplyCollisionsToTrackSpeed(float trackSpeed, float totalMass, float deltaTime)
	{
		global::TrainCar owner = this.frontCollisionTrigger.owner;
		Vector3 forwardVector = owner.IsCoupledBackwards() ? (-owner.transform.forward) : owner.transform.forward;
		trackSpeed = this.ApplyCollisions(trackSpeed, owner, forwardVector, true, this.frontCollisionTrigger, totalMass, ref this.staticCollidingAtFront, this.staticCollidingAtRear, deltaTime);
		if (this.disposed)
		{
			return trackSpeed;
		}
		owner = this.rearCollisionTrigger.owner;
		forwardVector = (owner.IsCoupledBackwards() ? (-owner.transform.forward) : owner.transform.forward);
		trackSpeed = this.ApplyCollisions(trackSpeed, owner, forwardVector, false, this.rearCollisionTrigger, totalMass, ref this.staticCollidingAtRear, this.staticCollidingAtFront, deltaTime);
		if (this.disposed)
		{
			return trackSpeed;
		}
		Rigidbody rigidbody = null;
		foreach (KeyValuePair<Rigidbody, float> keyValuePair in this.prevTrackSpeeds)
		{
			if (keyValuePair.Key == null || (!this.frontCollisionTrigger.otherRigidbodyContents.Contains(keyValuePair.Key) && !this.rearCollisionTrigger.otherRigidbodyContents.Contains(keyValuePair.Key)))
			{
				rigidbody = keyValuePair.Key;
				break;
			}
		}
		if (rigidbody != null)
		{
			this.prevTrackSpeeds.Remove(rigidbody);
		}
		return trackSpeed;
	}

	// Token: 0x06005142 RID: 20802 RVA: 0x001D3880 File Offset: 0x001D1A80
	private float ApplyCollisions(float trackSpeed, global::TrainCar ourTrainCar, Vector3 forwardVector, bool atOurFront, global::TriggerTrainCollisions trigger, float ourTotalMass, ref global::CompleteTrain.StaticCollisionState wasStaticColliding, global::CompleteTrain.StaticCollisionState otherEndStaticColliding, float deltaTime)
	{
		Vector3 b = forwardVector * trackSpeed;
		bool flag = trigger.HasAnyStaticContents;
		if (atOurFront && ourTrainCar.FrontAtEndOfLine)
		{
			flag = true;
		}
		else if (!atOurFront && ourTrainCar.RearAtEndOfLine)
		{
			flag = true;
		}
		float num = flag ? (b.magnitude * Mathf.Clamp(ourTotalMass, 1f, 13000f)) : 0f;
		trackSpeed = this.HandleStaticCollisions(flag, atOurFront, trackSpeed, ref wasStaticColliding, trigger);
		if (!flag && otherEndStaticColliding == global::CompleteTrain.StaticCollisionState.Free)
		{
			foreach (global::TrainCar trainCar in trigger.trainContents)
			{
				Vector3 a = trainCar.transform.forward * trainCar.GetPrevTrackSpeed();
				trackSpeed = this.HandleTrainCollision(atOurFront, forwardVector, trackSpeed, ourTrainCar.transform, trainCar, deltaTime, ref wasStaticColliding);
				num += Vector3.Magnitude(a - b) * Mathf.Clamp(trainCar.rigidBody.mass, 1f, 13000f);
			}
			foreach (Rigidbody rigidbody in trigger.otherRigidbodyContents)
			{
				trackSpeed = this.HandleRigidbodyCollision(atOurFront, trackSpeed, forwardVector, ourTotalMass, rigidbody, rigidbody.velocity, rigidbody.mass, deltaTime, true);
				num += Vector3.Magnitude(rigidbody.velocity - b) * Mathf.Clamp(rigidbody.mass, 1f, 13000f);
			}
		}
		if (num >= 70000f && this.timeSinceLastChange > 1f && trigger.owner.ApplyCollisionDamage(num) > 5f)
		{
			foreach (Collider collider in trigger.colliderContents)
			{
				Vector3 contactPoint = collider.ClosestPointOnBounds(trigger.owner.transform.position);
				trigger.owner.TryShowCollisionFX(contactPoint, trigger.owner.collisionEffect);
			}
		}
		return trackSpeed;
	}

	// Token: 0x06005143 RID: 20803 RVA: 0x001D3AC8 File Offset: 0x001D1CC8
	private float HandleStaticCollisions(bool staticColliding, bool front, float trackSpeed, ref global::CompleteTrain.StaticCollisionState wasStaticColliding, global::TriggerTrainCollisions trigger = null)
	{
		float num = front ? -5f : 5f;
		if (staticColliding && (front ? (trackSpeed > num) : (trackSpeed < num)))
		{
			trackSpeed = num;
			wasStaticColliding = global::CompleteTrain.StaticCollisionState.StaticColliding;
			HashSet<GameObject> hashSet = front ? this.monitoredStaticContentF : this.monitoredStaticContentR;
			hashSet.Clear();
			if (!(trigger != null))
			{
				return trackSpeed;
			}
			using (HashSet<GameObject>.Enumerator enumerator = trigger.staticContents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GameObject item = enumerator.Current;
					hashSet.Add(item);
				}
				return trackSpeed;
			}
		}
		if (wasStaticColliding == global::CompleteTrain.StaticCollisionState.StaticColliding)
		{
			trackSpeed = 0f;
			wasStaticColliding = global::CompleteTrain.StaticCollisionState.StayingStill;
		}
		else if (wasStaticColliding == global::CompleteTrain.StaticCollisionState.StayingStill)
		{
			bool flag = front ? (trackSpeed > 0.01f) : (trackSpeed < -0.01f);
			bool flag2 = false;
			if (!flag)
			{
				flag2 = (front ? (trackSpeed < -0.01f) : (trackSpeed > 0.01f));
			}
			if (flag)
			{
				HashSet<GameObject> hashSet2 = front ? this.monitoredStaticContentF : this.monitoredStaticContentR;
				if (hashSet2.Count > 0)
				{
					bool flag3 = true;
					using (HashSet<GameObject>.Enumerator enumerator = hashSet2.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current != null)
							{
								flag3 = false;
								break;
							}
						}
					}
					if (flag3)
					{
						flag = false;
					}
				}
			}
			if (flag)
			{
				trackSpeed = 0f;
			}
			else if (flag2)
			{
				wasStaticColliding = global::CompleteTrain.StaticCollisionState.Free;
			}
		}
		else if (front)
		{
			this.monitoredStaticContentF.Clear();
		}
		else
		{
			this.monitoredStaticContentR.Clear();
		}
		return trackSpeed;
	}

	// Token: 0x06005144 RID: 20804 RVA: 0x001D3C68 File Offset: 0x001D1E68
	private float HandleTrainCollision(bool front, Vector3 forwardVector, float trackSpeed, Transform ourTransform, global::TrainCar theirTrain, float deltaTime, ref global::CompleteTrain.StaticCollisionState wasStaticColliding)
	{
		Vector3 vector = front ? forwardVector : (-forwardVector);
		float num = Vector3.Angle(vector, theirTrain.transform.forward);
		float f = Vector3.Dot(vector, (theirTrain.transform.position - ourTransform.position).normalized);
		if ((num > 40f && num < 140f) || Mathf.Abs(f) < 0.95f)
		{
			trackSpeed = (front ? -0.5f : 0.5f);
		}
		else
		{
			List<global::CompleteTrain> list = Facepunch.Pool.Get<List<global::CompleteTrain>>();
			float totalPushingMass = this.GetTotalPushingMass(vector, forwardVector, ref list);
			if (totalPushingMass < 0f)
			{
				trackSpeed = this.HandleStaticCollisions(true, front, trackSpeed, ref wasStaticColliding, null);
			}
			else
			{
				trackSpeed = this.HandleRigidbodyCollision(front, trackSpeed, forwardVector, this.TotalMass, theirTrain.rigidBody, theirTrain.GetLocalVelocityServer(), totalPushingMass, deltaTime, false);
			}
			list.Clear();
			float num3;
			float num2 = this.GetTotalPushingForces(vector, forwardVector, ref list, out num3);
			if (!front)
			{
				num2 *= -1f;
			}
			if ((front && num2 <= 0f) || (!front && num2 >= 0f))
			{
				float max = Mathf.Max(trackSpeed + 2f, num3 + 2f);
				float min = Mathf.Min(trackSpeed - 2f, num3 - 2f);
				trackSpeed += num2 / this.TotalMass * deltaTime;
				trackSpeed = Mathf.Clamp(trackSpeed, min, max);
			}
			Facepunch.Pool.FreeUnmanaged<global::CompleteTrain>(ref list);
		}
		return trackSpeed;
	}

	// Token: 0x06005145 RID: 20805 RVA: 0x001D3DD0 File Offset: 0x001D1FD0
	private float HandleRigidbodyCollision(bool atOurFront, float trackSpeed, Vector3 forwardVector, float ourTotalMass, Rigidbody theirRB, Vector3 theirVelocity, float theirTotalMass, float deltaTime, bool calcSecondaryForces)
	{
		if (theirTotalMass < 500f)
		{
			return trackSpeed;
		}
		float num = Vector3.Dot(forwardVector, theirVelocity);
		float num2 = trackSpeed - num;
		if ((atOurFront && num2 <= 0f) || (!atOurFront && num2 >= 0f))
		{
			return trackSpeed;
		}
		float num3 = num2 / deltaTime * theirTotalMass * 0.75f;
		if (calcSecondaryForces)
		{
			if (this.prevTrackSpeeds.ContainsKey(theirRB))
			{
				float num4 = num2 / deltaTime * ourTotalMass * 0.75f / theirTotalMass * deltaTime;
				float num5 = this.prevTrackSpeeds[theirRB] - num;
				num3 -= Mathf.Clamp((num5 - num4) * ourTotalMass, 0f, 1000000f);
				this.prevTrackSpeeds[theirRB] = num;
			}
			else if (num != 0f)
			{
				this.prevTrackSpeeds.Add(theirRB, num);
			}
		}
		float num6 = num3 / ourTotalMass * deltaTime;
		num6 = Mathf.Clamp(num6, -Mathf.Abs(num - trackSpeed) - 0.5f, Mathf.Abs(num - trackSpeed) + 0.5f);
		trackSpeed -= num6;
		return trackSpeed;
	}

	// Token: 0x06005146 RID: 20806 RVA: 0x001D3EC8 File Offset: 0x001D20C8
	private float GetTotalPushingMass(Vector3 pushDirection, Vector3 ourForward, ref List<global::CompleteTrain> prevTrains)
	{
		float num = 0f;
		if (prevTrains.Count > 0)
		{
			if (prevTrains.Contains(this))
			{
				if (ConVar.Global.developer > 1 || UnityEngine.Application.isEditor)
				{
					Debug.LogWarning("GetTotalPushingMass: Recursive loop detected. Bailing out.");
				}
				return 0f;
			}
			num += this.TotalMass;
		}
		prevTrains.Add(this);
		bool flag = Vector3.Dot(ourForward, pushDirection) >= 0f;
		if ((flag ? this.staticCollidingAtFront : this.staticCollidingAtRear) != global::CompleteTrain.StaticCollisionState.Free)
		{
			return -1f;
		}
		global::TriggerTrainCollisions triggerTrainCollisions = flag ? this.frontCollisionTrigger : this.rearCollisionTrigger;
		foreach (global::TrainCar trainCar in triggerTrainCollisions.trainContents)
		{
			if (trainCar.completeTrain != this)
			{
				Vector3 ourForward2 = trainCar.IsCoupledBackwards() ? (-trainCar.transform.forward) : trainCar.transform.forward;
				float totalPushingMass = trainCar.completeTrain.GetTotalPushingMass(pushDirection, ourForward2, ref prevTrains);
				if (totalPushingMass < 0f)
				{
					return -1f;
				}
				num += totalPushingMass;
			}
		}
		foreach (Rigidbody rigidbody in triggerTrainCollisions.otherRigidbodyContents)
		{
			num += rigidbody.mass;
		}
		return num;
	}

	// Token: 0x06005147 RID: 20807 RVA: 0x001D4044 File Offset: 0x001D2244
	private float GetTotalPushingForces(Vector3 pushDirection, Vector3 ourForward, ref List<global::CompleteTrain> prevTrains, out float nextTrainTrackSpeed)
	{
		float num = 0f;
		nextTrainTrackSpeed = 0f;
		if (prevTrains.Count > 0)
		{
			if (prevTrains.Contains(this))
			{
				if (ConVar.Global.developer > 1 || UnityEngine.Application.isEditor)
				{
					Debug.LogWarning("GetTotalPushingForces: Recursive loop detected. Bailing out.");
				}
				return 0f;
			}
			num += this.TotalForces;
		}
		prevTrains.Add(this);
		bool flag = Vector3.Dot(ourForward, pushDirection) >= 0f;
		global::TriggerTrainCollisions triggerTrainCollisions = flag ? this.frontCollisionTrigger : this.rearCollisionTrigger;
		if (!flag)
		{
			num *= -1f;
		}
		foreach (global::TrainCar trainCar in triggerTrainCollisions.trainContents)
		{
			if (trainCar.completeTrain != this)
			{
				Vector3 ourForward2 = trainCar.IsCoupledBackwards() ? (-trainCar.transform.forward) : trainCar.transform.forward;
				float num2;
				num += trainCar.completeTrain.GetTotalPushingForces(pushDirection, ourForward2, ref prevTrains, out num2);
				if (nextTrainTrackSpeed == 0f)
				{
					nextTrainTrackSpeed = trainCar.completeTrain.trackSpeed;
				}
			}
		}
		return num;
	}

	// Token: 0x04003F30 RID: 16176
	private Vector3 unloaderPos;

	// Token: 0x04003F31 RID: 16177
	public float trackSpeed;

	// Token: 0x04003F32 RID: 16178
	private float prevTrackSpeed;

	// Token: 0x04003F33 RID: 16179
	public List<global::TrainCar> trainCars;

	// Token: 0x04003F34 RID: 16180
	public global::TriggerTrainCollisions frontCollisionTrigger;

	// Token: 0x04003F35 RID: 16181
	public global::TriggerTrainCollisions rearCollisionTrigger;

	// Token: 0x04003F36 RID: 16182
	public bool ranUpdateTick;

	// Token: 0x04003F37 RID: 16183
	public bool disposed;

	// Token: 0x04003F38 RID: 16184
	public const float IMPACT_ENERGY_FRACTION = 0.75f;

	// Token: 0x04003F39 RID: 16185
	public const float MIN_COLLISION_FORCE = 70000f;

	// Token: 0x04003F3A RID: 16186
	public float lastMovingTime = float.MinValue;

	// Token: 0x04003F3B RID: 16187
	public const float SLEEP_SPEED = 0.1f;

	// Token: 0x04003F3C RID: 16188
	public const float SLEEP_DELAY = 10f;

	// Token: 0x04003F3D RID: 16189
	public TimeSince timeSinceLastChange;

	// Token: 0x04003F3E RID: 16190
	private bool isShunting;

	// Token: 0x04003F3F RID: 16191
	private TimeSince timeSinceShuntStart;

	// Token: 0x04003F40 RID: 16192
	private const float MAX_SHUNT_TIME = 20f;

	// Token: 0x04003F41 RID: 16193
	private const float SHUNT_SPEED = 4f;

	// Token: 0x04003F42 RID: 16194
	private const float SHUNT_SPEED_CHANGE_RATE = 10f;

	// Token: 0x04003F43 RID: 16195
	private Action<global::CoalingTower.ActionAttemptStatus> shuntEndCallback;

	// Token: 0x04003F44 RID: 16196
	private float shuntDistance;

	// Token: 0x04003F45 RID: 16197
	private Vector3 shuntDirection;

	// Token: 0x04003F46 RID: 16198
	private Vector2 shuntStartPos2D = Vector2.zero;

	// Token: 0x04003F47 RID: 16199
	private Vector2 shuntTargetPos2D = Vector2.zero;

	// Token: 0x04003F48 RID: 16200
	private global::TrainCar shuntTarget;

	// Token: 0x04003F49 RID: 16201
	public global::CompleteTrain.StaticCollisionState staticCollidingAtFront;

	// Token: 0x04003F4A RID: 16202
	private HashSet<GameObject> monitoredStaticContentF = new HashSet<GameObject>();

	// Token: 0x04003F4B RID: 16203
	public global::CompleteTrain.StaticCollisionState staticCollidingAtRear;

	// Token: 0x04003F4C RID: 16204
	private HashSet<GameObject> monitoredStaticContentR = new HashSet<GameObject>();

	// Token: 0x04003F4D RID: 16205
	public Dictionary<Rigidbody, float> prevTrackSpeeds = new Dictionary<Rigidbody, float>();

	// Token: 0x020009DD RID: 2525
	private enum ShuntState
	{
		// Token: 0x04003F4F RID: 16207
		None,
		// Token: 0x04003F50 RID: 16208
		Forwards,
		// Token: 0x04003F51 RID: 16209
		Backwards
	}

	// Token: 0x020009DE RID: 2526
	public enum StaticCollisionState
	{
		// Token: 0x04003F53 RID: 16211
		Free,
		// Token: 0x04003F54 RID: 16212
		StaticColliding,
		// Token: 0x04003F55 RID: 16213
		StayingStill
	}
}
