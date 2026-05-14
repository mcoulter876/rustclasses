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
using UnityEngine.Serialization;

// Token: 0x020001E4 RID: 484
public class FlameThrower : global::AttackEntity
{
	// Token: 0x0600214C RID: 8524 RVA: 0x000CECC0 File Offset: 0x000CCEC0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FlameThrower.OnRpcMessage", 0))
		{
			if (rpc == 3381353917U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoReload ");
				}
				using (TimeWarning.New("DoReload", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3381353917U, "DoReload", this, player))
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
							this.DoReload(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoReload", true);
					}
				}
				return true;
			}
			if (rpc == 3749570935U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetFiring ");
				}
				using (TimeWarning.New("SetFiring", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3749570935U, "SetFiring", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage firing = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetFiring(firing);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SetFiring", true);
					}
				}
				return true;
			}
			if (rpc == 1057268396U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TogglePilotLight ");
				}
				using (TimeWarning.New("TogglePilotLight", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1057268396U, "TogglePilotLight", this, player))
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
							this.TogglePilotLight(msg3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in TogglePilotLight", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600214D RID: 8525 RVA: 0x000CF134 File Offset: 0x000CD334
	private bool IsWeaponBusy()
	{
		return UnityEngine.Time.realtimeSinceStartup < this.nextReadyTime;
	}

	// Token: 0x0600214E RID: 8526 RVA: 0x000CF144 File Offset: 0x000CD344
	private void SetBusyFor(float dur)
	{
		this.nextReadyTime = UnityEngine.Time.realtimeSinceStartup + dur;
	}

	// Token: 0x0600214F RID: 8527 RVA: 0x000CF154 File Offset: 0x000CD354
	private void ClearBusy()
	{
		this.nextReadyTime = UnityEngine.Time.realtimeSinceStartup - 1f;
	}

	// Token: 0x06002150 RID: 8528 RVA: 0x000CF168 File Offset: 0x000CD368
	public void ReduceAmmo(float firingTime)
	{
		if (base.UsingInfiniteAmmoCheat)
		{
			return;
		}
		this.ammoRemainder += this.fuelPerSec * firingTime;
		if (this.ammoRemainder >= 1f)
		{
			int num = Mathf.FloorToInt(this.ammoRemainder);
			this.ammoRemainder -= (float)num;
			if (this.ammoRemainder >= 1f)
			{
				num++;
				this.ammoRemainder -= 1f;
			}
			this.ammo -= num;
			if (this.ammo <= 0)
			{
				this.ammo = 0;
			}
			this.OnFuelAmountChanged();
		}
	}

	// Token: 0x06002151 RID: 8529 RVA: 0x000CF204 File Offset: 0x000CD404
	private void OnFuelAmountChanged()
	{
		global::Item item = this.GetItem();
		if (item != null)
		{
			item.MarkDirty();
		}
	}

	// Token: 0x06002152 RID: 8530 RVA: 0x000CF224 File Offset: 0x000CD424
	public void PilotLightToggle_Shared()
	{
		base.SetFlag(global::BaseEntity.Flags.On, !base.HasFlag(global::BaseEntity.Flags.On), false, true);
		if (base.isServer)
		{
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06002153 RID: 8531 RVA: 0x000CF248 File Offset: 0x000CD448
	public bool IsPilotOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06002154 RID: 8532 RVA: 0x000CF254 File Offset: 0x000CD454
	public bool IsFlameOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.OnFire);
	}

	// Token: 0x06002155 RID: 8533 RVA: 0x000CF260 File Offset: 0x000CD460
	public bool HasAmmo()
	{
		return this.GetAmmo() != null;
	}

	// Token: 0x06002156 RID: 8534 RVA: 0x000CF26C File Offset: 0x000CD46C
	public global::Item GetAmmo()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return null;
		}
		object obj = Interface.CallHook("OnInventoryAmmoItemFind", ownerPlayer.inventory, this.fuelType);
		if (obj is global::Item)
		{
			return (global::Item)obj;
		}
		return ownerPlayer.inventory.FindItemByItemName(this.fuelType.shortname);
	}

	// Token: 0x06002157 RID: 8535 RVA: 0x000CF2C8 File Offset: 0x000CD4C8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseProjectile != null && info.msg.baseProjectile.primaryMagazine != null)
		{
			this.ammo = info.msg.baseProjectile.primaryMagazine.contents;
		}
	}

	// Token: 0x06002158 RID: 8536 RVA: 0x000CF318 File Offset: 0x000CD518
	public override void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
		this.ServerCommand(item, "unload_ammo", crafter);
	}

	// Token: 0x06002159 RID: 8537 RVA: 0x000CF328 File Offset: 0x000CD528
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseProjectile = Facepunch.Pool.Get<ProtoBuf.BaseProjectile>();
		info.msg.baseProjectile.primaryMagazine = Facepunch.Pool.Get<Magazine>();
		info.msg.baseProjectile.primaryMagazine.contents = this.ammo;
	}

	// Token: 0x0600215A RID: 8538 RVA: 0x000CF37C File Offset: 0x000CD57C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	public void SetFiring(global::BaseEntity.RPCMessage msg)
	{
		bool flameState = msg.read.Bit();
		this.SetFlameState(flameState);
	}

	// Token: 0x0600215B RID: 8539 RVA: 0x000CF39C File Offset: 0x000CD59C
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		if (base.IsOnFire())
		{
			return;
		}
		if (this.ServerIsReloading())
		{
			return;
		}
		if (!this.IsFlameOn())
		{
			this.SetFlameState(true);
		}
		base.Invoke(new Action(this.StopFlameState), 1.25f);
		base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
	}

	// Token: 0x0600215C RID: 8540 RVA: 0x000CF3EC File Offset: 0x000CD5EC
	public override void TopUpAmmo()
	{
		this.ammo = this.maxAmmo;
	}

	// Token: 0x0600215D RID: 8541 RVA: 0x000CF3FC File Offset: 0x000CD5FC
	public override float AmmoFraction()
	{
		return (float)this.ammo / (float)this.maxAmmo;
	}

	// Token: 0x0600215E RID: 8542 RVA: 0x000CF410 File Offset: 0x000CD610
	public override bool ServerIsReloading()
	{
		return UnityEngine.Time.time < this.lastReloadTime + this.reloadDuration;
	}

	// Token: 0x0600215F RID: 8543 RVA: 0x000CF428 File Offset: 0x000CD628
	public override bool CanReload()
	{
		return this.ammo < this.maxAmmo;
	}

	// Token: 0x06002160 RID: 8544 RVA: 0x000CF438 File Offset: 0x000CD638
	public override void ServerReload()
	{
		if (this.ServerIsReloading())
		{
			return;
		}
		this.SetFlameState(false);
		this.lastReloadTime = UnityEngine.Time.time;
		base.StartAttackCooldown(this.reloadDuration);
		base.GetOwnerPlayer().SignalBroadcast(global::BaseEntity.Signal.Reload, null);
		this.ammo = this.maxAmmo;
	}

	// Token: 0x06002161 RID: 8545 RVA: 0x000CF488 File Offset: 0x000CD688
	public void StopFlameState()
	{
		this.SetFlameState(false);
	}

	// Token: 0x06002162 RID: 8546 RVA: 0x000CF494 File Offset: 0x000CD694
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	public void DoReload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		global::Item item;
		while (this.ammo < this.maxAmmo && (item = this.GetAmmo()) != null && item.amount > 0)
		{
			int num = Mathf.Min(this.maxAmmo - this.ammo, item.amount);
			this.ammo += num;
			item.UseItem(num);
		}
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		this.OnFuelAmountChanged();
		ownerPlayer.inventory.ServerUpdate(0f);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x000CF528 File Offset: 0x000CD728
	public void SetFlameState(bool wantsOn)
	{
		if (wantsOn)
		{
			if (!base.UsingInfiniteAmmoCheat)
			{
				this.ammo--;
			}
			if (this.ammo < 0)
			{
				this.ammo = 0;
			}
		}
		if (wantsOn && this.ammo <= 0)
		{
			wantsOn = false;
		}
		base.SetFlag(global::BaseEntity.Flags.OnFire, wantsOn, false, true);
		if (this.IsFlameOn())
		{
			float num = 1f;
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (ownerPlayer != null && ownerPlayer.IsNpc)
			{
				num = 0.4f;
			}
			this.nextFlameTime = UnityEngine.Time.realtimeSinceStartup + num;
			this.lastFlameTick = UnityEngine.Time.realtimeSinceStartup;
			base.InvokeRepeating(new Action(this.FlameTick), this.tickRate, this.tickRate);
			return;
		}
		base.CancelInvoke(new Action(this.FlameTick));
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x000CF5F0 File Offset: 0x000CD7F0
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	public void TogglePilotLight(global::BaseEntity.RPCMessage msg)
	{
		this.PilotLightToggle_Shared();
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x000CF5F8 File Offset: 0x000CD7F8
	public override void OnHeldChanged()
	{
		this.SetFlameState(false);
		base.OnHeldChanged();
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x000CF608 File Offset: 0x000CD808
	public void FlameTick()
	{
		float num = UnityEngine.Time.realtimeSinceStartup - this.lastFlameTick;
		this.lastFlameTick = UnityEngine.Time.realtimeSinceStartup;
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (!ownerPlayer)
		{
			return;
		}
		SingletonComponent<global::NpcFireManager>.Instance.Move(this);
		this.ReduceAmmo(num);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Ray ray = ownerPlayer.eyes.BodyRay();
		Vector3 origin = ray.origin;
		RaycastHit raycastHit;
		bool flag = UnityEngine.Physics.SphereCast(ray, 0.3f, out raycastHit, this.flameRange, 1218652417);
		if (!flag)
		{
			raycastHit.point = origin + ray.direction * this.flameRange;
		}
		float num2 = ownerPlayer.IsNpc ? this.npcDamageScale : 1f;
		float amount = this.damagePerSec[0].amount;
		this.damagePerSec[0].amount = amount * num * num2;
		int num3 = 2146305;
		int layers = 133376;
		if (!ownerPlayer.IsNpc)
		{
			num3 |= 2048;
		}
		global::DamageUtil.RadiusDamage(ownerPlayer, base.LookupPrefab(), raycastHit.point - ray.direction * 0.1f, this.flameRadius * 0.5f, this.flameRadius, this.damagePerSec, num3, true, false, true, true, null, false, true);
		this.damagePerSec[0].amount = this.damagePerSec[0].amount * this.playerDamageMultiplier;
		global::DamageUtil.RadiusDamage(ownerPlayer, base.LookupPrefab(), raycastHit.point - ray.direction * 0.1f, this.flameRadius * 0.5f, this.flameRadius, this.damagePerSec, layers, true, false, true, true, null, false, true);
		this.damagePerSec[0].amount = amount;
		if (flag && UnityEngine.Time.realtimeSinceStartup >= this.nextFlameTime && raycastHit.distance > 1.1f)
		{
			this.nextFlameTime = UnityEngine.Time.realtimeSinceStartup + (ownerPlayer.IsNpc ? 0.25f : 0.45f);
			Vector3 vector = raycastHit.point - ray.direction * 0.25f;
			Vector3 vector2 = vector + new Vector3(0f, 0.2f, 0f);
			bool flag2 = !global::GamePhysics.CheckSphere(vector, 0.1f, 1084293377, QueryTriggerInteraction.UseGlobal);
			if (!flag2 && global::GamePhysics.LineOfSight(vector, vector2, 1084293377, null))
			{
				vector = vector2;
				flag2 = !global::GamePhysics.CheckSphere(vector, 0.1f, 1084293377, QueryTriggerInteraction.UseGlobal);
			}
			if (flag2)
			{
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.fireballPrefab.resourcePath, vector, default(Quaternion), true);
				if (baseEntity)
				{
					Interface.CallHook("OnFlameThrowerBurn", this, baseEntity);
					baseEntity.creatorEntity = ownerPlayer;
					global::FireBall fireBall = baseEntity as global::FireBall;
					if (fireBall != null && ownerPlayer.IsNpc)
					{
						fireBall.ignoreNPC = true;
					}
					baseEntity.Spawn();
				}
			}
		}
		if (this.ammo == 0)
		{
			this.SetFlameState(false);
		}
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem != null && !base.UsingInfiniteAmmoCheat && !ownerPlayer.IsNpc)
		{
			ownerItem.LoseCondition(num);
		}
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x000CF948 File Offset: 0x000CDB48
	public override void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
		if (item == null)
		{
			return;
		}
		if (command == "unload_ammo")
		{
			int num = this.ammo;
			if (num > 0)
			{
				this.ammo = 0;
				item.MarkDirty();
				base.SendNetworkUpdateImmediate();
				global::Item item2 = global::ItemManager.Create(this.fuelType, num, 0UL, true);
				if (!item2.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true))
				{
					item2.Drop(player.eyes.position, player.eyes.BodyForward() * 2f, default(Quaternion));
				}
			}
		}
	}

	// Token: 0x040010CD RID: 4301
	[Header("Flame Thrower")]
	public int maxAmmo = 100;

	// Token: 0x040010CE RID: 4302
	public int ammo = 100;

	// Token: 0x040010CF RID: 4303
	public global::ItemDefinition fuelType;

	// Token: 0x040010D0 RID: 4304
	public float timeSinceLastAttack;

	// Token: 0x040010D1 RID: 4305
	[FormerlySerializedAs("nextAttackTime")]
	public float nextReadyTime;

	// Token: 0x040010D2 RID: 4306
	public float flameRange = 10f;

	// Token: 0x040010D3 RID: 4307
	public float flameRadius = 2.5f;

	// Token: 0x040010D4 RID: 4308
	public ParticleSystem[] flameEffects;

	// Token: 0x040010D5 RID: 4309
	public global::FlameJet jet;

	// Token: 0x040010D6 RID: 4310
	public global::GameObjectRef fireballPrefab;

	// Token: 0x040010D7 RID: 4311
	public List<Rust.DamageTypeEntry> damagePerSec;

	// Token: 0x040010D8 RID: 4312
	public float playerDamageMultiplier = 4f;

	// Token: 0x040010D9 RID: 4313
	public global::SoundDefinition flameStart3P;

	// Token: 0x040010DA RID: 4314
	public global::SoundDefinition flameLoop3P;

	// Token: 0x040010DB RID: 4315
	public global::SoundDefinition flameStop3P;

	// Token: 0x040010DC RID: 4316
	public global::SoundDefinition pilotLoopSoundDef;

	// Token: 0x040010DD RID: 4317
	private float tickRate = 0.15f;

	// Token: 0x040010DE RID: 4318
	private float lastFlameTick;

	// Token: 0x040010DF RID: 4319
	public float fuelPerSec;

	// Token: 0x040010E0 RID: 4320
	private float ammoRemainder;

	// Token: 0x040010E1 RID: 4321
	public float reloadDuration = 3.5f;

	// Token: 0x040010E2 RID: 4322
	private float lastReloadTime = -10f;

	// Token: 0x040010E3 RID: 4323
	private float nextFlameTime;
}
