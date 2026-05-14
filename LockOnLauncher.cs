using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020007C1 RID: 1985
public class LockOnLauncher : global::BaseLauncher
{
	// Token: 0x17000539 RID: 1337
	// (get) Token: 0x0600463A RID: 17978 RVA: 0x0019F7BC File Offset: 0x0019D9BC
	private bool HasProjectile
	{
		get
		{
			return this.projectile != null;
		}
	}

	// Token: 0x0600463B RID: 17979 RVA: 0x0019F7CC File Offset: 0x0019D9CC
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		this.currentLockTarget = null;
		this.currentLockTime = 0f;
		if (base.IsDisabled())
		{
			base.CancelInvoke(new Action(this.UpdateLockedEntity));
			base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
			this.LetExistingProjectileGo();
			return;
		}
		base.InvokeRepeating(new Action(this.UpdateLockedEntity), 0f, this.lockTickRate);
	}

	// Token: 0x0600463C RID: 17980 RVA: 0x0019F84C File Offset: 0x0019DA4C
	public virtual bool CanLock()
	{
		return base.GetOwnerPlayer() && (this.HasProjectile || (this.CanAttack() && this.primaryMagazine.contents > 0));
	}

	// Token: 0x0600463D RID: 17981 RVA: 0x0019F880 File Offset: 0x0019DA80
	public void UpdateLockedEntity()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null && (ownerPlayer.IsSleeping() || ownerPlayer.IsDead()))
		{
			base.CancelInvoke(new Action(this.UpdateLockedEntity));
			base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
			return;
		}
		if (ownerPlayer == null || ownerPlayer.IsSleeping() || ownerPlayer.IsDead() || ownerPlayer.IsWounded())
		{
			return;
		}
		global::SeekerTarget seekerTarget = null;
		if (this.CanLock())
		{
			seekerTarget = global::SeekerTarget.GetBestForPoint(ownerPlayer.eyes.position, ownerPlayer.eyes.BodyForward(), this.lockConeDot, this.lockRange, global::SeekerTarget.SeekerStrength.LOW);
		}
		else
		{
			this.currentLockTime = 0f;
		}
		if (seekerTarget == null)
		{
			float num = this.timeToLock / this.timeToLoseLock;
			this.currentLockTime -= this.lockTickRate * num;
			if (this.currentLockTime == 0f)
			{
				this.currentLockTarget = null;
			}
		}
		if (seekerTarget != null && this.currentLockTarget != null && seekerTarget != this.currentLockTarget)
		{
			this.currentLockTime = 0f;
		}
		this.currentLockTarget = seekerTarget;
		if (this.currentLockTarget != null)
		{
			this.currentLockTime += this.lockTickRate;
			this.currentLockTarget.SendOwnerMessage(this, "RadarWarning");
		}
		this.currentLockTime = Mathf.Clamp(this.currentLockTime, 0f, this.timeToLock);
		if (this.currentLockTime != this.lastSentLockTime)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved9, this.currentLockTarget != null, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, this.currentLockTime >= this.timeToLock, false, true);
		if (this.HasProjectile)
		{
			this.projectile.lockedTarget = ((this.currentLockTarget != null && this.HasLock()) ? this.currentLockTarget : null);
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, this.HasProjectile, false, true);
	}

	// Token: 0x0600463E RID: 17982 RVA: 0x0019FA70 File Offset: 0x0019DC70
	public bool HasTarget()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved9);
	}

	// Token: 0x0600463F RID: 17983 RVA: 0x0019FA80 File Offset: 0x0019DC80
	protected override void OnReloadStarted()
	{
		this.LetExistingProjectileGo();
	}

	// Token: 0x06004640 RID: 17984 RVA: 0x0019FA88 File Offset: 0x0019DC88
	public override void ProjectileLaunched_Server(global::ServerProjectile justLaunched)
	{
		base.ProjectileLaunched_Server(justLaunched);
		global::SeekingServerProjectile component = justLaunched.GetComponent<global::SeekingServerProjectile>();
		component.lockedTarget = this.currentLockTarget;
		this.LetExistingProjectileGo();
		this.projectile = component;
	}

	// Token: 0x06004641 RID: 17985 RVA: 0x0019FABC File Offset: 0x0019DCBC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
			info.msg.ioEntity.genericFloat1 = this.currentLockTime;
			this.lastSentLockTime = this.currentLockTime;
		}
	}

	// Token: 0x06004642 RID: 17986 RVA: 0x0019FB0C File Offset: 0x0019DD0C
	private void LetExistingProjectileGo()
	{
		if (!this.HasProjectile)
		{
			return;
		}
		this.projectile.NotifyOrphaned();
		this.projectile = null;
	}

	// Token: 0x06004643 RID: 17987 RVA: 0x0019FB2C File Offset: 0x0019DD2C
	public bool HasLock()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved10);
	}

	// Token: 0x0400334D RID: 13133
	[SerializeField]
	public float lockRange = 250f;

	// Token: 0x0400334E RID: 13134
	[SerializeField]
	public float lockConeDot = 0.8f;

	// Token: 0x0400334F RID: 13135
	[SerializeField]
	public float timeToLock = 2f;

	// Token: 0x04003350 RID: 13136
	[SerializeField]
	private float currentLockTime;

	// Token: 0x04003351 RID: 13137
	[SerializeField]
	public float timeToLoseLock = 1f;

	// Token: 0x04003352 RID: 13138
	[SerializeField]
	private global::GameObjectRef camUIDialogPrefab;

	// Token: 0x04003353 RID: 13139
	private global::SeekerTarget currentLockTarget;

	// Token: 0x04003354 RID: 13140
	private global::SeekingServerProjectile projectile;

	// Token: 0x04003355 RID: 13141
	private float lockTickRate = 0.1f;

	// Token: 0x04003356 RID: 13142
	private float lastSentLockTime;
}
