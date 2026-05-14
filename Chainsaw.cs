using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200017F RID: 383
public class Chainsaw : global::BaseMelee
{
	// Token: 0x06001D01 RID: 7425 RVA: 0x000AFC40 File Offset: 0x000ADE40
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Chainsaw.OnRpcMessage", 0))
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
			if (rpc == 706698034U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetAttacking ");
				}
				using (TimeWarning.New("Server_SetAttacking", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(706698034U, "Server_SetAttacking", this, player))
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
							this.Server_SetAttacking(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_SetAttacking", true);
					}
				}
				return true;
			}
			if (rpc == 3881794867U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StartEngine ");
				}
				using (TimeWarning.New("Server_StartEngine", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(3881794867U, "Server_StartEngine", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_StartEngine(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in Server_StartEngine", true);
					}
				}
				return true;
			}
			if (rpc == 841093980U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StopEngine ");
				}
				using (TimeWarning.New("Server_StopEngine", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(841093980U, "Server_StopEngine", this, player))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_StopEngine(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in Server_StopEngine", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001D02 RID: 7426 RVA: 0x000B0218 File Offset: 0x000AE418
	public bool EngineOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06001D03 RID: 7427 RVA: 0x000B0224 File Offset: 0x000AE424
	public bool IsAttacking()
	{
		return base.HasFlag(global::BaseEntity.Flags.Busy);
	}

	// Token: 0x06001D04 RID: 7428 RVA: 0x000B0234 File Offset: 0x000AE434
	public bool Flags_IsHittingSomething()
	{
		return base.HasAny(global::BaseEntity.Flags.Reserved6 | global::BaseEntity.Flags.Reserved7 | global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x06001D05 RID: 7429 RVA: 0x000B0244 File Offset: 0x000AE444
	protected override void OnReceivedSignalServer(global::BaseEntity.Signal signal, string arg)
	{
		base.OnReceivedSignalServer(signal, arg);
		if (signal == global::BaseEntity.Signal.Reload && base.isServer)
		{
			this.lastReloadSignalFromClient = 0f;
		}
	}

	// Token: 0x06001D06 RID: 7430 RVA: 0x000B026C File Offset: 0x000AE46C
	public void ServerNPCStart()
	{
		if (base.HasFlag(global::BaseEntity.Flags.On))
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null && ownerPlayer.IsNpc)
		{
			this.DoReload(default(global::BaseEntity.RPCMessage));
			this.SetEngineStatus(true);
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001D07 RID: 7431 RVA: 0x000B02B8 File Offset: 0x000AE4B8
	public override void ServerUse(float damageModifier = 1f, float speedModifier = 1f, Matrix4x4? originOverride = null, bool useBulletThickness = true)
	{
		base.ServerUse(damageModifier, speedModifier, originOverride, useBulletThickness);
		this.SetAttackStatus(true);
		base.Invoke(new Action(this.DelayedStopAttack), this.attackSpacing + 0.5f);
	}

	// Token: 0x06001D08 RID: 7432 RVA: 0x000B02EC File Offset: 0x000AE4EC
	public override void ServerUse_OnHit(global::HitInfo info)
	{
		this.EnableHitEffect(info.HitMaterial);
	}

	// Token: 0x06001D09 RID: 7433 RVA: 0x000B02FC File Offset: 0x000AE4FC
	private void DelayedStopAttack()
	{
		this.SetAttackStatus(false);
	}

	// Token: 0x06001D0A RID: 7434 RVA: 0x000B0308 File Offset: 0x000AE508
	protected override bool VerifyClientAttack(global::BasePlayer player)
	{
		return this.EngineOn() && this.IsAttacking() && base.VerifyClientAttack(player);
	}

	// Token: 0x06001D0B RID: 7435 RVA: 0x000B0324 File Offset: 0x000AE524
	public override void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
		this.ServerCommand(item, "unload_ammo", crafter);
	}

	// Token: 0x06001D0C RID: 7436 RVA: 0x000B0334 File Offset: 0x000AE534
	public override void SetHeld(bool bHeld)
	{
		if (!bHeld)
		{
			this.SetEngineStatus(false);
		}
		base.SetHeld(bHeld);
	}

	// Token: 0x06001D0D RID: 7437 RVA: 0x000B0348 File Offset: 0x000AE548
	public void ReduceAmmo(float firingTime)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null && ownerPlayer.IsNpc)
		{
			return;
		}
		this.ammoRemainder += firingTime;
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
		}
		if ((float)this.ammo <= 0f)
		{
			this.SetEngineStatus(false);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.MarkChainsawItemDirty();
	}

	// Token: 0x06001D0E RID: 7438 RVA: 0x000B0408 File Offset: 0x000AE608
	private void MarkChainsawItemDirty()
	{
		global::Item item = this.GetItem();
		if (item != null)
		{
			item.MarkDirty();
		}
	}

	// Token: 0x06001D0F RID: 7439 RVA: 0x000B0428 File Offset: 0x000AE628
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	public void DoReload(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		if (this.IsAttacking())
		{
			return;
		}
		if (!ownerPlayer.IsNpc && (this.lastReloadSignalFromClient < this.reloadDuration * 0.25f || this.lastReloadSignalFromClient > this.reloadDuration * 2f))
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
		this.MarkChainsawItemDirty();
		base.SendNetworkUpdateImmediate();
		global::ItemManager.DoRemoves(false);
		ownerPlayer.inventory.ServerUpdate(0f);
	}

	// Token: 0x06001D10 RID: 7440 RVA: 0x000B04FC File Offset: 0x000AE6FC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.baseProjectile = Facepunch.Pool.Get<ProtoBuf.BaseProjectile>();
		info.msg.baseProjectile.primaryMagazine = Facepunch.Pool.Get<Magazine>();
		info.msg.baseProjectile.primaryMagazine.contents = this.ammo;
	}

	// Token: 0x06001D11 RID: 7441 RVA: 0x000B0550 File Offset: 0x000AE750
	public void SetEngineStatus(bool status)
	{
		base.SetFlag(global::BaseEntity.Flags.On, status, false, true);
		if (!status)
		{
			this.SetAttackStatus(false);
		}
		base.CancelInvoke(new Action(this.EngineTick));
		if (status)
		{
			base.InvokeRepeating(new Action(this.EngineTick), 0f, 1f);
		}
	}

	// Token: 0x06001D12 RID: 7442 RVA: 0x000B05A4 File Offset: 0x000AE7A4
	public void SetAttackStatus(bool status)
	{
		if (!this.EngineOn())
		{
			status = false;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, status, false, true);
		base.CancelInvoke(new Action(this.AttackTick));
		if (status)
		{
			base.InvokeRepeating(new Action(this.AttackTick), 0f, 1f);
		}
	}

	// Token: 0x06001D13 RID: 7443 RVA: 0x000B05FC File Offset: 0x000AE7FC
	public void EngineTick()
	{
		this.ReduceAmmo(0.05f);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null && ownerPlayer.IsSleeping())
		{
			this.SetEngineStatus(false);
			this.SetAttackStatus(false);
		}
	}

	// Token: 0x06001D14 RID: 7444 RVA: 0x000B063C File Offset: 0x000AE83C
	public void AttackTick()
	{
		this.ReduceAmmo(this.fuelPerSec);
	}

	// Token: 0x06001D15 RID: 7445 RVA: 0x000B064C File Offset: 0x000AE84C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	public void Server_StartEngine(global::BaseEntity.RPCMessage msg)
	{
		if (this.ammo <= 0 || this.EngineOn())
		{
			return;
		}
		this.ReduceAmmo(0.25f);
		bool flag = UnityEngine.Random.Range(0f, 1f) <= this.engineStartChance;
		if (!flag)
		{
			this.failedAttempts++;
		}
		if (flag || this.failedAttempts >= 3)
		{
			this.failedAttempts = 0;
			this.SetEngineStatus(true);
			base.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001D16 RID: 7446 RVA: 0x000B06C0 File Offset: 0x000AE8C0
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	public void Server_StopEngine(global::BaseEntity.RPCMessage msg)
	{
		this.SetEngineStatus(false);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06001D17 RID: 7447 RVA: 0x000B06D0 File Offset: 0x000AE8D0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	public void Server_SetAttacking(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (this.IsAttacking() == flag)
		{
			return;
		}
		if (!this.EngineOn())
		{
			return;
		}
		this.SetAttackStatus(flag);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06001D18 RID: 7448 RVA: 0x000B070C File Offset: 0x000AE90C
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
					item2.Drop(player.GetDropPosition(), player.GetDropVelocity(), default(Quaternion));
				}
				this.MarkChainsawItemDirty();
			}
		}
	}

	// Token: 0x06001D19 RID: 7449 RVA: 0x000B0794 File Offset: 0x000AE994
	public void DisableHitEffects()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06001D1A RID: 7450 RVA: 0x000B07C8 File Offset: 0x000AE9C8
	public void EnableHitEffect(uint hitMaterial)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		if (hitMaterial == global::StringPool.Get("Flesh"))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
		}
		else if (hitMaterial == global::StringPool.Get("Wood"))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved7, true, false, true);
		}
		else
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		}
		base.SendNetworkUpdateImmediate();
		base.CancelInvoke(new Action(this.DisableHitEffects));
		base.Invoke(new Action(this.DisableHitEffects), 0.5f);
	}

	// Token: 0x06001D1B RID: 7451 RVA: 0x000B0878 File Offset: 0x000AEA78
	public override void DoAttackShared(global::HitInfo info)
	{
		base.DoAttackShared(info);
		if (base.isServer)
		{
			this.EnableHitEffect(info.HitMaterial);
		}
	}

	// Token: 0x06001D1C RID: 7452 RVA: 0x000B0898 File Offset: 0x000AEA98
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseProjectile != null && info.msg.baseProjectile.primaryMagazine != null)
		{
			this.ammo = info.msg.baseProjectile.primaryMagazine.contents;
		}
	}

	// Token: 0x06001D1D RID: 7453 RVA: 0x000B08E8 File Offset: 0x000AEAE8
	public bool HasAmmo()
	{
		return this.GetAmmo() != null;
	}

	// Token: 0x06001D1E RID: 7454 RVA: 0x000B08F4 File Offset: 0x000AEAF4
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

	// Token: 0x04000D3C RID: 3388
	public float attackFadeInTime = 0.1f;

	// Token: 0x04000D3D RID: 3389
	public float attackFadeInDelay = 0.1f;

	// Token: 0x04000D3E RID: 3390
	public float attackFadeOutTime = 0.1f;

	// Token: 0x04000D3F RID: 3391
	public float idleFadeInTimeFromOff = 0.1f;

	// Token: 0x04000D40 RID: 3392
	public float idleFadeInTimeFromAttack = 0.3f;

	// Token: 0x04000D41 RID: 3393
	public float idleFadeInDelay = 0.1f;

	// Token: 0x04000D42 RID: 3394
	public float idleFadeOutTime = 0.1f;

	// Token: 0x04000D43 RID: 3395
	public global::ChainsawAudioAdvanced chainsawAudioAdvanced;

	// Token: 0x04000D44 RID: 3396
	public static readonly Translate.Phrase UnloadAmmoTitle = new Translate.Phrase("unload_ammo", "Unload Ammo");

	// Token: 0x04000D45 RID: 3397
	public static readonly Translate.Phrase UnloadAmmoDesc = new Translate.Phrase("unload_ammo_desc", "Unload the ammunition in this weapon and place it in your inventory.");

	// Token: 0x04000D46 RID: 3398
	[Header("Chainsaw")]
	public float fuelPerSec = 1f;

	// Token: 0x04000D47 RID: 3399
	public int maxAmmo = 100;

	// Token: 0x04000D48 RID: 3400
	public int ammo = 100;

	// Token: 0x04000D49 RID: 3401
	public global::ItemDefinition fuelType;

	// Token: 0x04000D4A RID: 3402
	public float reloadDuration = 2.5f;

	// Token: 0x04000D4B RID: 3403
	public float engineStartChance = 0.33f;

	// Token: 0x04000D4C RID: 3404
	public Renderer[] chainRenderers;

	// Token: 0x04000D4D RID: 3405
	[global::InspectorName("Use Material Scrolling UVs")]
	public bool useMaterialScrollingUVs;

	// Token: 0x04000D4E RID: 3406
	[Header("Sounds")]
	public global::SoundPlayer idleLoop;

	// Token: 0x04000D4F RID: 3407
	public global::SoundPlayer attackLoopAir;

	// Token: 0x04000D50 RID: 3408
	public global::SoundPlayer revUp;

	// Token: 0x04000D51 RID: 3409
	public global::SoundPlayer revDown;

	// Token: 0x04000D52 RID: 3410
	public global::SoundPlayer offSound;

	// Token: 0x04000D53 RID: 3411
	private int failedAttempts;

	// Token: 0x04000D54 RID: 3412
	private TimeSince lastReloadSignalFromClient;

	// Token: 0x04000D55 RID: 3413
	private float ammoRemainder;
}
