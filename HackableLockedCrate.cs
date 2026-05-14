using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Token: 0x020001F4 RID: 500
public class HackableLockedCrate : global::LootContainer
{
	// Token: 0x0600225E RID: 8798 RVA: 0x000D5060 File Offset: 0x000D3260
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HackableLockedCrate.OnRpcMessage", 0))
		{
			if (rpc == 888500940U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Hack ");
				}
				using (TimeWarning.New("RPC_Hack", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(888500940U, "RPC_Hack", this, player, 3f))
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
							this.RPC_Hack(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Hack", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600225F RID: 8799 RVA: 0x000D5214 File Offset: 0x000D3414
	public bool IsBeingHacked()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06002260 RID: 8800 RVA: 0x000D5224 File Offset: 0x000D3424
	public bool IsFullyHacked()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x06002261 RID: 8801 RVA: 0x000D5234 File Offset: 0x000D3434
	public override void DestroyShared()
	{
		if (base.isServer && this.mapMarkerInstance)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		base.DestroyShared();
	}

	// Token: 0x06002262 RID: 8802 RVA: 0x000D5260 File Offset: 0x000D3460
	public void CreateMapMarker(float durationMinutes)
	{
		if (!this.mapMarkerEntityPrefab.isValid)
		{
			return;
		}
		if (this.mapMarkerInstance)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.mapMarkerEntityPrefab.resourcePath, base.transform.position, Quaternion.identity, true);
		if (this.shouldParent)
		{
			baseEntity.SetParent(this, false, false);
			baseEntity.transform.localPosition = Vector3.zero;
		}
		baseEntity.Spawn();
		baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.mapMarkerInstance = baseEntity;
	}

	// Token: 0x06002263 RID: 8803 RVA: 0x000D52F0 File Offset: 0x000D34F0
	public void RefreshDecay()
	{
		base.CancelInvoke(new Action(this.DelayedDestroy));
		if (this.shouldDecay)
		{
			base.Invoke(new Action(this.DelayedDestroy), global::HackableLockedCrate.decaySeconds);
		}
	}

	// Token: 0x06002264 RID: 8804 RVA: 0x000D5324 File Offset: 0x000D3524
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002265 RID: 8805 RVA: 0x000D5330 File Offset: 0x000D3530
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer)
		{
			if (global::StringPool.Get(info.HitBone) == "laptopcollision")
			{
				if (Interface.CallHook("OnCrateLaptopAttack", this, info) != null)
				{
					return;
				}
				global::Effect.server.Run(this.shockEffect.resourcePath, this, info.HitBone, info.HitPositionLocal, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
				this.hackSeconds -= 8f * (info.damageTypes.Total() / 50f);
				if (this.hackSeconds < 0f)
				{
					this.hackSeconds = 0f;
				}
			}
			this.RefreshDecay();
		}
		base.OnAttacked(info);
	}

	// Token: 0x06002266 RID: 8806 RVA: 0x000D53E0 File Offset: 0x000D35E0
	public void SetWasDropped()
	{
		this.wasDropped = true;
		Interface.CallHook("OnCrateDropped", this);
	}

	// Token: 0x06002267 RID: 8807 RVA: 0x000D53F8 File Offset: 0x000D35F8
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		if (!Rust.Application.isLoadingSave)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
			if (this.wasDropped)
			{
				base.InvokeRepeating(new Action(this.LandCheck), 0f, 0.015f);
			}
		}
		this.RefreshDecay();
		this.isLootable = this.IsFullyHacked();
		this.CreateMapMarker(120f);
		base.inventory.onItemAddedRemoved = new Action<global::Item, bool>(this.OnItemAddedOrRemoved);
	}

	// Token: 0x06002268 RID: 8808 RVA: 0x000D5490 File Offset: 0x000D3690
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		if (!added && this.mapMarkerInstance != null)
		{
			this.mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		base.OnItemAddedOrRemoved(item, added);
	}

	// Token: 0x06002269 RID: 8809 RVA: 0x000D54B8 File Offset: 0x000D36B8
	public void LandCheck()
	{
		if (this.hasLanded)
		{
			return;
		}
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(new Ray(base.transform.position + Vector3.up * 0.5f, Vector3.down), out raycastHit, 1f, 1084293377))
		{
			global::Effect.server.Run(this.landEffect.resourcePath, raycastHit.point, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
			this.hasLanded = true;
			Interface.CallHook("OnCrateLanded", this);
			base.CancelInvoke(new Action(this.LandCheck));
		}
	}

	// Token: 0x0600226A RID: 8810 RVA: 0x000D5550 File Offset: 0x000D3750
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x0600226B RID: 8811 RVA: 0x000D5568 File Offset: 0x000D3768
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Hack(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsBeingHacked())
		{
			return;
		}
		if (Interface.CallHook("CanHackCrate", msg.player, this) != null)
		{
			return;
		}
		Facepunch.Rust.Analytics.Azure.OnLockedCrateStarted(msg.player, this);
		this.originalHackerPlayerId = msg.player.userID;
		this.originalHackerPlayer = msg.player;
		this.StartHacking();
	}

	// Token: 0x0600226C RID: 8812 RVA: 0x000D55C8 File Offset: 0x000D37C8
	public void StartHacking()
	{
		Interface.CallHook("OnCrateHack", this);
		base.BroadcastEntityMessage("HackingStarted", 20f, 257);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		this.OnStartHacking();
		base.InvokeRepeating(new Action(this.HackProgress), 1f, 1f);
		base.ClientRPC(global::RpcTarget.NetworkGroup("UpdateHackProgress"), 0, (int)global::HackableLockedCrate.requiredHackSeconds);
		this.RefreshDecay();
	}

	// Token: 0x0600226D RID: 8813 RVA: 0x000D5644 File Offset: 0x000D3844
	protected virtual void OnStartHacking()
	{
	}

	// Token: 0x0600226E RID: 8814 RVA: 0x000D5648 File Offset: 0x000D3848
	public void HackProgress()
	{
		this.hackSeconds += 1f;
		if (this.hackSeconds > global::HackableLockedCrate.requiredHackSeconds)
		{
			Interface.CallHook("OnCrateHackEnd", this);
			Facepunch.Rust.Analytics.Azure.OnLockedCrateFinished(this.originalHackerPlayerId, this);
			if (this.originalHackerPlayer != null && this.originalHackerPlayer.serverClan != null)
			{
				this.originalHackerPlayer.AddClanScore(ClanScoreEventType.HackedCrate, 1, null, null, null, null);
			}
			this.RefreshDecay();
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
			this.isLootable = true;
			base.CancelInvoke(new Action(this.HackProgress));
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("UpdateHackProgress"), (int)this.hackSeconds, (int)global::HackableLockedCrate.requiredHackSeconds);
	}

	// Token: 0x0600226F RID: 8815 RVA: 0x000D5704 File Offset: 0x000D3904
	public override bool OnStartBeingLooted(global::BasePlayer player)
	{
		bool flag = base.OnStartBeingLooted(player);
		if (flag && !this.hasBeenOpened)
		{
			this.hasBeenOpened = true;
			player.AddClanScore(ClanScoreEventType.OpenedHackedCrate, 1, null, null, null, null);
		}
		return flag;
	}

	// Token: 0x04001151 RID: 4433
	public const global::BaseEntity.Flags Flag_Hacking = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001152 RID: 4434
	public const global::BaseEntity.Flags Flag_FullyHacked = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001153 RID: 4435
	public Text timerText;

	// Token: 0x04001154 RID: 4436
	[ServerVar(Help = "How many seconds for the crate to unlock")]
	public static float requiredHackSeconds = 900f;

	// Token: 0x04001155 RID: 4437
	[ServerVar(Help = "How many seconds until the crate is destroyed without any hack attempts")]
	public static float decaySeconds = 7200f;

	// Token: 0x04001156 RID: 4438
	public global::SoundPlayer hackProgressBeep;

	// Token: 0x04001157 RID: 4439
	public float hackSeconds;

	// Token: 0x04001158 RID: 4440
	public global::GameObjectRef shockEffect;

	// Token: 0x04001159 RID: 4441
	public global::GameObjectRef mapMarkerEntityPrefab;

	// Token: 0x0400115A RID: 4442
	public global::GameObjectRef landEffect;

	// Token: 0x0400115B RID: 4443
	public bool shouldDecay = true;

	// Token: 0x0400115C RID: 4444
	public bool shouldParent = true;

	// Token: 0x0400115D RID: 4445
	public global::BasePlayer originalHackerPlayer;

	// Token: 0x0400115E RID: 4446
	public ulong originalHackerPlayerId;

	// Token: 0x0400115F RID: 4447
	public bool hasBeenOpened;

	// Token: 0x04001160 RID: 4448
	public global::BaseEntity mapMarkerInstance;

	// Token: 0x04001161 RID: 4449
	public bool hasLanded;

	// Token: 0x04001162 RID: 4450
	public bool wasDropped;
}
