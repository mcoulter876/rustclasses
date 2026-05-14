using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002BF RID: 703
public class SpinUpWeapon : global::BaseProjectile, global::ITurretNotify
{
	// Token: 0x06002E08 RID: 11784 RVA: 0x00123EE0 File Offset: 0x001220E0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SpinUpWeapon.OnRpcMessage", 0))
		{
			if (rpc == 2014484270U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetSpinButton ");
				}
				using (TimeWarning.New("Server_SetSpinButton", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2014484270U, "Server_SetSpinButton", this, player, 8UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(2014484270U, "Server_SetSpinButton", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_SetSpinButton(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_SetSpinButton", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06002E09 RID: 11785 RVA: 0x001240A8 File Offset: 0x001222A8
	public override global::ItemModWearable WearableWhileEquipped
	{
		get
		{
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (ownerPlayer != null && ownerPlayer.inventory.HasBackpackItem())
			{
				return null;
			}
			return this.BackpackWearable;
		}
	}

	// Token: 0x06002E0A RID: 11786 RVA: 0x001240DC File Offset: 0x001222DC
	public override float GetOverrideProjectileThickness(global::Projectile projectile)
	{
		return this.projectileThicknessOverride;
	}

	// Token: 0x06002E0B RID: 11787 RVA: 0x001240E4 File Offset: 0x001222E4
	public bool IsSpinning()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved11);
	}

	// Token: 0x06002E0C RID: 11788 RVA: 0x001240F4 File Offset: 0x001222F4
	public bool IsFullySpun()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved10);
	}

	// Token: 0x06002E0D RID: 11789 RVA: 0x00124104 File Offset: 0x00122304
	public override void ServerReload()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.ServerReload();
	}

	// Token: 0x06002E0E RID: 11790 RVA: 0x0012411C File Offset: 0x0012231C
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (!this.ServerIsReloading())
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
			base.Invoke(new Action(this.StopMainTrigger), this.repeatDelay * 1.1f);
		}
		base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
	}

	// Token: 0x06002E0F RID: 11791 RVA: 0x00124168 File Offset: 0x00122368
	public override void SetGenericVisible(bool visible)
	{
		base.SetGenericVisible(visible);
		base.SetFlag(global::BaseEntity.Flags.Reserved11, visible, false, true);
	}

	// Token: 0x06002E10 RID: 11792 RVA: 0x00124180 File Offset: 0x00122380
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null && ownerPlayer.IsNpc)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved11, !base.IsDisabled(), false, true);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved11, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
			this.lastSpinToggleTime = float.NegativeInfinity;
		}
		if (base.IsDisabled())
		{
			base.CancelInvoke(new Action(this.UpdateConditionLoss));
			base.CancelInvoke(new Action(this.SetFullySpun));
			return;
		}
		base.InvokeRepeating(new Action(this.UpdateConditionLoss), 0f, 1f);
	}

	// Token: 0x06002E11 RID: 11793 RVA: 0x00124234 File Offset: 0x00122434
	public void UpdateConditionLoss()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null || ownerPlayer.IsNpc)
		{
			return;
		}
		if (this.IsSpinning())
		{
			global::Item ownerItem = base.GetOwnerItem();
			if (ownerItem == null)
			{
				return;
			}
			ownerItem.LoseCondition(this.conditionLossPerSecondSpinning);
		}
	}

	// Token: 0x06002E12 RID: 11794 RVA: 0x0012427C File Offset: 0x0012247C
	public void FireFakeBulletServer(float aimconeToUse)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		bool flag = ownerPlayer != null;
		Vector3 vector = flag ? ownerPlayer.eyes.BodyForward() : this.MuzzlePoint.forward;
		Vector3 a = flag ? ownerPlayer.eyes.position : this.MuzzlePoint.position;
		Vector3 vector2 = vector;
		vector2 = global::AimConeUtil.GetModifiedAimConeDirection(aimconeToUse, vector2, true);
		List<Connection> list = Facepunch.Pool.Get<List<Connection>>();
		foreach (Connection connection in this.net.group.subscribers)
		{
			global::BasePlayer basePlayer = connection.player as global::BasePlayer;
			if (!(basePlayer == null) && !this.ShouldNetworkTo(basePlayer))
			{
				list.Add(connection);
			}
		}
		if (list.Count > 0)
		{
			base.CreateProjectileEffectClientside(this.bulletEffect.resourcePath, a + vector2 * 2f, vector2 * 375f, 0, flag ? ownerPlayer.net.connection : null, base.IsSilenced(), true, list, 0f);
		}
		Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
	}

	// Token: 0x06002E13 RID: 11795 RVA: 0x001243B4 File Offset: 0x001225B4
	public void StopMainTrigger()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
	}

	// Token: 0x06002E14 RID: 11796 RVA: 0x001243C4 File Offset: 0x001225C4
	public override void DidAttackServerside()
	{
		base.DidAttackServerside();
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		base.Invoke(new Action(this.StopMainTrigger), this.repeatDelay * 1.1f);
		if (global::ServerOcclusion.OcclusionEnabled)
		{
			this.DoFakeBullets();
		}
	}

	// Token: 0x06002E15 RID: 11797 RVA: 0x00124410 File Offset: 0x00122610
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.CallsPerSecond(8UL)]
	[global::BaseEntity.RPC_Server]
	private void Server_SetSpinButton(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (UnityEngine.Time.realtimeSinceStartup < this.lastSpinToggleTime + 1f)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved11, flag, false, true);
		base.CancelInvoke(new Action(this.SetFullySpun));
		if (flag)
		{
			base.Invoke(new Action(this.SetFullySpun), this.spinUpTime);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		}
		this.lastSpinToggleTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002E16 RID: 11798 RVA: 0x00124494 File Offset: 0x00122694
	public void SetFullySpun()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
	}

	// Token: 0x06002E17 RID: 11799 RVA: 0x001244A4 File Offset: 0x001226A4
	public void WarmupTick(bool wantsShoot)
	{
		if (wantsShoot)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved11, true, false, true);
			if (!base.IsInvoking(new Action(this.SetFullySpun)))
			{
				base.Invoke(new Action(this.SetFullySpun), this.spinUpTime);
			}
			this.lastSpinToggleTime = UnityEngine.Time.realtimeSinceStartup;
			return;
		}
		if (UnityEngine.Time.realtimeSinceStartup > this.lastSpinToggleTime + 10f)
		{
			base.CancelInvoke(new Action(this.SetFullySpun));
			base.SetFlag(global::BaseEntity.Flags.Reserved11, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		}
	}

	// Token: 0x06002E18 RID: 11800 RVA: 0x0012453C File Offset: 0x0012273C
	public bool CanShoot()
	{
		return this.IsFullySpun();
	}

	// Token: 0x06002E19 RID: 11801 RVA: 0x00124544 File Offset: 0x00122744
	public void OnAddedRemovedToTurret(bool added)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved11, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		if (added)
		{
			this.lastSpinToggleTime = float.NegativeInfinity;
			return;
		}
		base.CancelInvoke(new Action(this.UpdateConditionLoss));
		base.CancelInvoke(new Action(this.SetFullySpun));
	}

	// Token: 0x06002E1A RID: 11802 RVA: 0x001245A0 File Offset: 0x001227A0
	private void DoFakeBullets()
	{
		float num = this.repeatDelay / 4f;
		if (!base.IsInvoking(new Action(this.FakeBullet1)))
		{
			base.Invoke(new Action(this.FakeBullet1), num);
		}
		if (!base.IsInvoking(new Action(this.FakeBullet2)))
		{
			base.Invoke(new Action(this.FakeBullet2), num * 2f);
		}
		if (!base.IsInvoking(new Action(this.FakeBullet3)))
		{
			base.Invoke(new Action(this.FakeBullet3), num * 3f);
		}
	}

	// Token: 0x06002E1B RID: 11803 RVA: 0x0012463C File Offset: 0x0012283C
	private void FakeBullet()
	{
		if (base.isServer)
		{
			this.FireFakeBulletServer(this.aimCone * 3f);
		}
	}

	// Token: 0x06002E1C RID: 11804 RVA: 0x00124658 File Offset: 0x00122858
	private void FakeBullet1()
	{
		this.FakeBullet();
	}

	// Token: 0x06002E1D RID: 11805 RVA: 0x00124660 File Offset: 0x00122860
	private void FakeBullet2()
	{
		this.FakeBullet();
	}

	// Token: 0x06002E1E RID: 11806 RVA: 0x00124668 File Offset: 0x00122868
	private void FakeBullet3()
	{
		this.FakeBullet();
	}

	// Token: 0x06002E1F RID: 11807 RVA: 0x00124670 File Offset: 0x00122870
	private void CancelFakeBullets()
	{
		base.CancelInvoke(new Action(this.FakeBullet1));
		base.CancelInvoke(new Action(this.FakeBullet2));
		base.CancelInvoke(new Action(this.FakeBullet3));
	}

	// Token: 0x040019CC RID: 6604
	public float timeBetweenSpinToggle = 1f;

	// Token: 0x040019CD RID: 6605
	public float spinUpTime = 1f;

	// Token: 0x040019CE RID: 6606
	public global::GameObjectRef bulletEffect;

	// Token: 0x040019CF RID: 6607
	public float projectileThicknessOverride = 0.5f;

	// Token: 0x040019D0 RID: 6608
	public bool showSpinProgress = true;

	// Token: 0x040019D1 RID: 6609
	public float spinningMoveSpeedScale = 0.7f;

	// Token: 0x040019D2 RID: 6610
	public float conditionLossPerSecondSpinning = 1f;

	// Token: 0x040019D3 RID: 6611
	public global::ItemModWearable BackpackWearable;

	// Token: 0x040019D4 RID: 6612
	public const global::BaseEntity.Flags FullySpunFlag = global::BaseEntity.Flags.Reserved10;

	// Token: 0x040019D5 RID: 6613
	public const global::BaseEntity.Flags SpinningFlag = global::BaseEntity.Flags.Reserved11;

	// Token: 0x040019D6 RID: 6614
	public const global::BaseEntity.Flags ShootingFlag = global::BaseEntity.Flags.Reserved12;

	// Token: 0x040019D7 RID: 6615
	private const float bulletSpeed = 375f;

	// Token: 0x040019D8 RID: 6616
	private float lastSpinToggleTime = float.NegativeInfinity;
}
