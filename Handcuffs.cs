using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001F5 RID: 501
public class Handcuffs : global::BaseMelee
{
	// Token: 0x06002272 RID: 8818 RVA: 0x000D575C File Offset: 0x000D395C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Handcuffs.OnRpcMessage", 0))
		{
			if (rpc == 695796023U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqCancelUnlockMiniGame ");
				}
				using (TimeWarning.New("RPC_ReqCancelUnlockMiniGame", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(695796023U, "RPC_ReqCancelUnlockMiniGame", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(695796023U, "RPC_ReqCancelUnlockMiniGame", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqCancelUnlockMiniGame(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ReqCancelUnlockMiniGame", true);
					}
				}
				return true;
			}
			if (rpc == 3883360127U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqCompleteUnlockMiniGame ");
				}
				using (TimeWarning.New("RPC_ReqCompleteUnlockMiniGame", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3883360127U, "RPC_ReqCompleteUnlockMiniGame", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3883360127U, "RPC_ReqCompleteUnlockMiniGame", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqCompleteUnlockMiniGame(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_ReqCompleteUnlockMiniGame", true);
					}
				}
				return true;
			}
			if (rpc == 1571851761U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqLock ");
				}
				using (TimeWarning.New("RPC_ReqLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1571851761U, "RPC_ReqLock", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1571851761U, "RPC_ReqLock", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqLock(rpc4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_ReqLock", true);
					}
				}
				return true;
			}
			if (rpc == 3248381320U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ReqStartUnlockMiniGame ");
				}
				using (TimeWarning.New("RPC_ReqStartUnlockMiniGame", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3248381320U, "RPC_ReqStartUnlockMiniGame", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3248381320U, "RPC_ReqStartUnlockMiniGame", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_ReqStartUnlockMiniGame(rpc5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_ReqStartUnlockMiniGame", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06002273 RID: 8819 RVA: 0x000D5DA8 File Offset: 0x000D3FA8
	public bool Locked
	{
		get
		{
			return this.GetItem() != null && this.GetItem().IsOn();
		}
	}

	// Token: 0x06002274 RID: 8820 RVA: 0x000D5DC0 File Offset: 0x000D3FC0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		global::Item item = this.GetItem();
		if (base.isServer && item != null)
		{
			this.SetLocked(this.Locked, null, null);
		}
		this.SetWMLocked(this.Locked);
	}

	// Token: 0x06002275 RID: 8821 RVA: 0x000D5E00 File Offset: 0x000D4000
	private void SetWMLocked(bool flag)
	{
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000D5E04 File Offset: 0x000D4004
	private void StartUnlockMiniGame()
	{
		this.InterruptUnlockMiniGame(false);
		this.unlockStartTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x000D5E18 File Offset: 0x000D4018
	public void HeldWhenOwnerDied(global::BasePlayer player)
	{
		if (this.Locked)
		{
			this.SetLocked(false, player, null);
		}
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x000D5E2C File Offset: 0x000D402C
	public void SetLocked(bool flag, global::BasePlayer player = null, global::Item handcuffsItem = null)
	{
		if (base.isClient)
		{
			return;
		}
		if (handcuffsItem == null)
		{
			handcuffsItem = base.GetOwnerItem();
		}
		if (handcuffsItem != null)
		{
			handcuffsItem.SetFlag(global::Item.Flag.IsOn, flag);
		}
		if (player == null)
		{
			player = base.GetOwnerPlayer();
		}
		if (player == null)
		{
			return;
		}
		player.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsRestrained, flag);
		if (handcuffsItem != null)
		{
			player.restraintItemId = (flag ? new ItemId?(handcuffsItem.uid) : null);
		}
		else
		{
			player.restraintItemId = null;
		}
		if (this.BlockInventory)
		{
			player.inventory.SetLockedByRestraint(flag);
		}
		base.ClientRPC(global::RpcTarget.Player("CL_SetLocked", player), this.Locked);
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x000D5EDC File Offset: 0x000D40DC
	[ServerVar]
	public static void togglecuffslocked(ConsoleSystem.Arg args)
	{
		global::BasePlayer basePlayer = args.Player();
		global::HeldEntity heldEntity = basePlayer.GetHeldEntity();
		if (heldEntity == null)
		{
			return;
		}
		global::Handcuffs handcuffs = heldEntity as global::Handcuffs;
		if (handcuffs == null)
		{
			return;
		}
		handcuffs.SetLocked(!handcuffs.Locked, basePlayer, null);
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x000D5F24 File Offset: 0x000D4124
	private void ModifyConditionForElapsedTime(float elapsed)
	{
		if (this.unlockStartTime <= 0f)
		{
			return;
		}
		if (elapsed <= 0f)
		{
			return;
		}
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		float num = elapsed * this.ConditionLossPerSecond;
		if (num + 1f >= ownerItem.condition)
		{
			num = ownerItem.condition;
		}
		if (num > 1f || num >= ownerItem.condition)
		{
			ownerItem.condition -= num;
			if (ownerItem.condition <= 0f)
			{
				global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
				if (ownerPlayer != null)
				{
					ownerPlayer.ApplyWoundedStartTime();
				}
				this.SetLocked(false, null, null);
				ownerItem.UseItem(1);
			}
		}
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x000D5FC4 File Offset: 0x000D41C4
	public void RepairOnPush()
	{
		if (base.isServer)
		{
			global::Item ownerItem = base.GetOwnerItem();
			if (ownerItem == null)
			{
				return;
			}
			ownerItem.DoRepair(global::Handcuffs.maxConditionRepairLossOnPush);
		}
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x000D5FF0 File Offset: 0x000D41F0
	public void InterruptUnlockMiniGame(bool wasPushedOrDamaged = false)
	{
		if (base.isServer && this.unlockStartTime > 0f && !wasPushedOrDamaged)
		{
			this.ModifyConditionForElapsedTime(UnityEngine.Time.realtimeSinceStartup - this.unlockStartTime);
		}
		this.unlockStartTime = 0f;
		if (base.isServer)
		{
			global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
			if (ownerPlayer == null)
			{
				return;
			}
			base.ClientRPC(global::RpcTarget.Player("CL_CancelUnlockMiniGame", ownerPlayer), wasPushedOrDamaged ? 2f : 0f);
		}
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x000D606C File Offset: 0x000D426C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void RPC_ReqStartUnlockMiniGame(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		this.SV_StartUnlockMiniGame(player);
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x000D6094 File Offset: 0x000D4294
	private void SV_StartUnlockMiniGame(global::BasePlayer player)
	{
		if (player.IsDead() || player.IsWounded())
		{
			return;
		}
		this.StartUnlockMiniGame();
		base.ClientRPC(global::RpcTarget.Player("CL_StartUnlockMiniGame", player));
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x000D60C0 File Offset: 0x000D42C0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	private void RPC_ReqCancelUnlockMiniGame(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		this.SV_CancelUnlockMiniGame(player);
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x000D60E8 File Offset: 0x000D42E8
	private void SV_CancelUnlockMiniGame(global::BasePlayer player)
	{
		this.InterruptUnlockMiniGame(false);
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x000D60F4 File Offset: 0x000D42F4
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void RPC_ReqCompleteUnlockMiniGame(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		this.SV_ReqCompleteUnlockMiniGame(player);
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x000D611C File Offset: 0x000D431C
	private void SV_ReqCompleteUnlockMiniGame(global::BasePlayer player)
	{
		this.InterruptUnlockMiniGame(false);
		global::Effect.server.Run(this.escapeEffect.resourcePath, player, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x000D6154 File Offset: 0x000D4354
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void RPC_ReqLock(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		NetworkableId uid = rpc.read.EntityID();
		global::BasePlayer basePlayer = global::BaseNetworkable.serverEntities.Find(uid) as global::BasePlayer;
		if (basePlayer == null)
		{
			return;
		}
		this.SV_HandcuffVictim(basePlayer, player);
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x000D61A4 File Offset: 0x000D43A4
	private void SV_HandcuffVictim(global::BasePlayer victim, global::BasePlayer handcuffer)
	{
		if (victim == null || handcuffer == null)
		{
			return;
		}
		if (victim.IsRestrained)
		{
			return;
		}
		if (!victim.CurrentGestureIsSurrendering && !victim.IsWounded())
		{
			return;
		}
		if (Vector3.Distance(victim.transform.position, handcuffer.transform.position) > this.UseDistance)
		{
			return;
		}
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		if (Interface.CallHook("OnPlayerHandcuff", victim, handcuffer) != null)
		{
			return;
		}
		victim.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsRestrained, true);
		victim.SendNetworkUpdateImmediate();
		ownerItem.SetFlag(global::Item.Flag.IsOn, true);
		bool flag = true;
		if (!ownerItem.MoveToContainer(victim.inventory.containerBelt, -1, true, false, null, true))
		{
			global::Item slot = victim.inventory.containerBelt.GetSlot(0);
			if (slot != null)
			{
				if (!slot.MoveToContainer(victim.inventory.containerMain, -1, true, false, null, true))
				{
					if (slot.contents != null)
					{
						slot.contents.SetLocked(false, true);
					}
					slot.DropAndTossUpwards(victim.transform.position, 2f);
				}
				if (!ownerItem.MoveToContainer(victim.inventory.containerBelt, -1, true, false, null, true))
				{
					flag = false;
				}
			}
		}
		if (!flag)
		{
			ownerItem.SetFlag(global::Item.Flag.IsOn, false);
			victim.SetPlayerFlag(global::BasePlayer.PlayerFlags.IsRestrained, false);
		}
		ownerItem.MarkDirty();
		if (!flag)
		{
			return;
		}
		victim.Server_CancelGesture();
		if (victim.IsBot)
		{
			ConVar.Inventory.EquipItemInSlot(victim, 0);
		}
		victim.ClientRPC(global::RpcTarget.Player("SetActiveBeltSlot", victim), ownerItem.position, ownerItem.uid);
		this.SetLocked(true, victim, ownerItem);
		global::Effect.server.Run(this.lockEffect.resourcePath, victim, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		Interface.CallHook("OnPlayerHandcuffed", victim, handcuffer);
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x000D6350 File Offset: 0x000D4550
	public void UnlockAndReturnToPlayer(global::BasePlayer returnToPlayer)
	{
		this.SetLocked(false, null, null);
		if (returnToPlayer == null)
		{
			return;
		}
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		returnToPlayer.GiveItem(ownerItem, global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions.None);
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x000D6384 File Offset: 0x000D4584
	public override bool CanHit(global::HitTest info)
	{
		global::BasePlayer basePlayer = info.HitEntity as global::BasePlayer;
		return basePlayer != null && (basePlayer.CurrentGestureIsSurrendering || basePlayer.IsSleeping() || basePlayer.IsWounded());
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x000D63BC File Offset: 0x000D45BC
	public override void DoAttackShared(global::HitInfo info)
	{
		if (base.isServer)
		{
			global::BasePlayer basePlayer = info.HitEntity as global::BasePlayer;
			if (basePlayer != null)
			{
				global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
				if (ownerPlayer != null && basePlayer != null)
				{
					this.SV_HandcuffVictim(basePlayer, ownerPlayer);
				}
			}
		}
	}

	// Token: 0x04001163 RID: 4451
	public static int PrisonerHoodItemID = -892718768;

	// Token: 0x04001164 RID: 4452
	[ServerVar]
	public static float restrainedPushDamage = 5f;

	// Token: 0x04001165 RID: 4453
	[ServerVar]
	public static float maxConditionRepairLossOnPush = 0.4f;

	// Token: 0x04001166 RID: 4454
	[Header("Handcuffs")]
	public AnimatorOverrideController CaptiveHoldAnimationOverride;

	// Token: 0x04001167 RID: 4455
	public global::GameObjectRef lockEffect;

	// Token: 0x04001168 RID: 4456
	public global::GameObjectRef escapeEffect;

	// Token: 0x04001169 RID: 4457
	[Header("Handcuff Behaviour")]
	public bool BlockInventory = true;

	// Token: 0x0400116A RID: 4458
	public bool BlockSuicide = true;

	// Token: 0x0400116B RID: 4459
	public bool BlockUse = true;

	// Token: 0x0400116C RID: 4460
	public bool BlockCrafting = true;

	// Token: 0x0400116D RID: 4461
	public float UnlockMiniGameDuration = 60f;

	// Token: 0x0400116E RID: 4462
	public float UseDistance = 1.8f;

	// Token: 0x0400116F RID: 4463
	public float ConditionLossPerSecond = 1f;

	// Token: 0x04001170 RID: 4464
	private float unlockStartTime;

	// Token: 0x04001171 RID: 4465
	private float startCondition;
}
