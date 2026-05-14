using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200022D RID: 557
public class LiquidWeapon : global::BaseLiquidVessel
{
	// Token: 0x060024CE RID: 9422 RVA: 0x000E4F88 File Offset: 0x000E3188
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("LiquidWeapon.OnRpcMessage", 0))
		{
			if (rpc == 1600824953U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - PumpWater ");
				}
				using (TimeWarning.New("PumpWater", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1600824953U, "PumpWater", this, player))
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
							this.PumpWater(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in PumpWater", true);
					}
				}
				return true;
			}
			if (rpc == 3724096303U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StartFiring ");
				}
				using (TimeWarning.New("StartFiring", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3724096303U, "StartFiring", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.StartFiring(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in StartFiring", true);
					}
				}
				return true;
			}
			if (rpc == 789289044U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StopFiring ");
				}
				using (TimeWarning.New("StopFiring", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(789289044U, "StopFiring", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							this.StopFiring();
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in StopFiring", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060024CF RID: 9423 RVA: 0x000E53C8 File Offset: 0x000E35C8
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void StartFiring(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.OnCooldown())
		{
			return;
		}
		if (!this.RequiresPumping)
		{
			this.pressure = this.MaxPressure;
		}
		if (!this.CanFire(player))
		{
			return;
		}
		base.CancelInvoke(new Action(this.FireTick));
		base.InvokeRepeating(new Action(this.FireTick), 0f, this.FireRate);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.StartCooldown(this.FireRate);
		if (base.isServer)
		{
			base.SendNetworkUpdateImmediate();
		}
		Interface.CallHook("OnLiquidWeaponFired", this, player);
	}

	// Token: 0x060024D0 RID: 9424 RVA: 0x000E5464 File Offset: 0x000E3664
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void StopFiring()
	{
		base.CancelInvoke(new Action(this.FireTick));
		if (!this.RequiresPumping)
		{
			this.pressure = this.MaxPressure;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		if (base.isServer)
		{
			base.SendNetworkUpdateImmediate();
		}
		Interface.CallHook("OnLiquidWeaponFiringStopped", this);
	}

	// Token: 0x060024D1 RID: 9425 RVA: 0x000E54BC File Offset: 0x000E36BC
	private bool CanFire(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanFireLiquidWeapon", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (this.RequiresPumping && this.pressure < this.PressureLossPerTick)
		{
			return false;
		}
		if (player == null)
		{
			return false;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Open))
		{
			return false;
		}
		if (base.AmountHeld() <= 0)
		{
			return false;
		}
		if (!player.CanInteract())
		{
			return false;
		}
		if (!player.CanAttack() || player.IsRunning())
		{
			return false;
		}
		global::Item item = this.GetItem();
		return item != null && item.contents != null;
	}

	// Token: 0x060024D2 RID: 9426 RVA: 0x000E5550 File Offset: 0x000E3750
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	public void PumpWater(global::BaseEntity.RPCMessage msg)
	{
		this.PumpWater();
	}

	// Token: 0x060024D3 RID: 9427 RVA: 0x000E5558 File Offset: 0x000E3758
	private void PumpWater()
	{
		if (base.GetOwnerPlayer() == null)
		{
			return;
		}
		if (this.OnCooldown())
		{
			return;
		}
		if (this.Firing())
		{
			return;
		}
		this.pressure += this.PressureGainedPerPump;
		this.pressure = Mathf.Min(this.pressure, this.MaxPressure);
		this.StartCooldown(this.PumpingBlockDuration);
		base.GetOwnerPlayer().SignalBroadcast(global::BaseEntity.Signal.Reload, null);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x060024D4 RID: 9428 RVA: 0x000E55D0 File Offset: 0x000E37D0
	private void FireTick()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!this.CanFire(ownerPlayer))
		{
			this.StopFiring();
			return;
		}
		int num = Mathf.Min(this.FireAmountML, base.AmountHeld());
		if (num == 0)
		{
			this.StopFiring();
			return;
		}
		float currentRange = this.CurrentRange;
		this.pressure -= this.PressureLossPerTick;
		if (this.pressure <= 0)
		{
			this.StopFiring();
		}
		Ray ray = ownerPlayer.eyes.BodyRay();
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(ray, out raycastHit, currentRange, 1218652417))
		{
			this.DoSplash(ownerPlayer, raycastHit.point, ray.direction, num);
		}
		base.LoseWater(num);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060024D5 RID: 9429 RVA: 0x000E567C File Offset: 0x000E387C
	private void DoSplash(global::BasePlayer attacker, Vector3 position, Vector3 direction, int amount)
	{
		global::Item contents = base.GetContents();
		if (contents == null || contents.amount <= 0)
		{
			return;
		}
		if (contents.info == null)
		{
			return;
		}
		global::WaterBall.DoSplash(position, this.SplashRadius, contents.info, amount, true);
		global::DamageUtil.RadiusDamage(attacker, base.LookupPrefab(), position, this.MinDmgRadius, this.MaxDmgRadius, this.Damage, 131072, true, false, false, false, null, false, true);
	}

	// Token: 0x060024D6 RID: 9430 RVA: 0x000E56F0 File Offset: 0x000E38F0
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		this.StopFiring();
	}

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x060024D7 RID: 9431 RVA: 0x000E5700 File Offset: 0x000E3900
	public float PressureFraction
	{
		get
		{
			return (float)this.pressure / (float)this.MaxPressure;
		}
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x060024D8 RID: 9432 RVA: 0x000E5714 File Offset: 0x000E3914
	public float MinimumPressureFraction
	{
		get
		{
			return (float)this.PressureGainedPerPump / (float)this.MaxPressure;
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x060024D9 RID: 9433 RVA: 0x000E5728 File Offset: 0x000E3928
	public float CurrentRange
	{
		get
		{
			if (!this.UseFalloffCurve)
			{
				return this.MaxRange;
			}
			return this.MaxRange * this.FalloffCurve.Evaluate((float)(this.MaxPressure - this.pressure) / (float)this.MaxPressure);
		}
	}

	// Token: 0x060024DA RID: 9434 RVA: 0x000E5764 File Offset: 0x000E3964
	private void StartCooldown(float duration)
	{
		if (UnityEngine.Time.realtimeSinceStartup + duration > this.cooldownTime)
		{
			this.cooldownTime = UnityEngine.Time.realtimeSinceStartup + duration;
		}
	}

	// Token: 0x060024DB RID: 9435 RVA: 0x000E5784 File Offset: 0x000E3984
	private bool OnCooldown()
	{
		return UnityEngine.Time.realtimeSinceStartup < this.cooldownTime;
	}

	// Token: 0x060024DC RID: 9436 RVA: 0x000E5794 File Offset: 0x000E3994
	private bool Firing()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x060024DD RID: 9437 RVA: 0x000E57A0 File Offset: 0x000E39A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseProjectile = Facepunch.Pool.Get<ProtoBuf.BaseProjectile>();
		info.msg.baseProjectile.primaryMagazine = Facepunch.Pool.Get<Magazine>();
		info.msg.baseProjectile.primaryMagazine.contents = this.pressure;
	}

	// Token: 0x060024DE RID: 9438 RVA: 0x000E57F4 File Offset: 0x000E39F4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseProjectile != null && info.msg.baseProjectile.primaryMagazine != null)
		{
			this.pressure = info.msg.baseProjectile.primaryMagazine.contents;
		}
	}

	// Token: 0x04001327 RID: 4903
	[Header("Liquid Weapon")]
	public float FireRate = 0.2f;

	// Token: 0x04001328 RID: 4904
	public float MaxRange = 10f;

	// Token: 0x04001329 RID: 4905
	public int FireAmountML = 100;

	// Token: 0x0400132A RID: 4906
	public int MaxPressure = 100;

	// Token: 0x0400132B RID: 4907
	public int PressureLossPerTick = 5;

	// Token: 0x0400132C RID: 4908
	public int PressureGainedPerPump = 25;

	// Token: 0x0400132D RID: 4909
	public float MinDmgRadius = 0.15f;

	// Token: 0x0400132E RID: 4910
	public float MaxDmgRadius = 0.15f;

	// Token: 0x0400132F RID: 4911
	public float SplashRadius = 2f;

	// Token: 0x04001330 RID: 4912
	public global::GameObjectRef ImpactSplashEffect;

	// Token: 0x04001331 RID: 4913
	public AnimationCurve PowerCurve;

	// Token: 0x04001332 RID: 4914
	public List<Rust.DamageTypeEntry> Damage;

	// Token: 0x04001333 RID: 4915
	public global::LiquidWeaponEffects EntityWeaponEffects;

	// Token: 0x04001334 RID: 4916
	public bool RequiresPumping;

	// Token: 0x04001335 RID: 4917
	public bool AutoPump;

	// Token: 0x04001336 RID: 4918
	public bool WaitForFillAnim;

	// Token: 0x04001337 RID: 4919
	public bool UseFalloffCurve;

	// Token: 0x04001338 RID: 4920
	public AnimationCurve FalloffCurve;

	// Token: 0x04001339 RID: 4921
	public float PumpingBlockDuration = 0.5f;

	// Token: 0x0400133A RID: 4922
	public float StartFillingBlockDuration = 2f;

	// Token: 0x0400133B RID: 4923
	public float StopFillingBlockDuration = 1f;

	// Token: 0x0400133C RID: 4924
	public float cooldownTime;

	// Token: 0x0400133D RID: 4925
	public bool HoldFireInput;

	// Token: 0x0400133E RID: 4926
	public int pressure;

	// Token: 0x0400133F RID: 4927
	public const string RadiationFightAchievement = "SUMMER_RADICAL";

	// Token: 0x04001340 RID: 4928
	public const string SoakedAchievement = "SUMMER_SOAKED";

	// Token: 0x04001341 RID: 4929
	public const string LiquidatorAchievement = "SUMMER_LIQUIDATOR";

	// Token: 0x04001342 RID: 4930
	public const string NoPressureAchievement = "SUMMER_NO_PRESSURE";
}
