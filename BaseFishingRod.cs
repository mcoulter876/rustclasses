using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000D6 RID: 214
public class BaseFishingRod : global::HeldEntity
{
	// Token: 0x060012CB RID: 4811 RVA: 0x00065348 File Offset: 0x00063548
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseFishingRod.OnRpcMessage", 0))
		{
			if (rpc == 4237324865U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Cancel ");
				}
				using (TimeWarning.New("Server_Cancel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4237324865U, "Server_Cancel", this, player))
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
							this.Server_Cancel(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_Cancel", true);
					}
				}
				return true;
			}
			if (rpc == 4238539495U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestCast ");
				}
				using (TimeWarning.New("Server_RequestCast", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Position = position;
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(4238539495U, "Server_RequestCast", this, player))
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
							this.Server_RequestCast(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_RequestCast", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x060012CC RID: 4812 RVA: 0x0006568C File Offset: 0x0006388C
	// (set) Token: 0x060012CD RID: 4813 RVA: 0x00065694 File Offset: 0x00063894
	public global::BaseFishingRod.CatchState CurrentState { get; private set; }

	// Token: 0x060012CE RID: 4814 RVA: 0x000656A0 File Offset: 0x000638A0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk)
		{
			return;
		}
		if (info.msg.simpleUID != null)
		{
			this.currentBobber.uid = info.msg.simpleUID.uid;
		}
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x000656F0 File Offset: 0x000638F0
	public override bool BlocksGestures()
	{
		return this.CurrentState > global::BaseFishingRod.CatchState.None;
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x000656FC File Offset: 0x000638FC
	private bool AllowPullInDirection(Vector3 worldDirection, Vector3 bobberPosition)
	{
		Vector3 position = base.transform.position;
		Vector3 a = bobberPosition.WithY(position.y);
		return Vector3.Dot(worldDirection, (a - position).normalized) < 0f;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x00065740 File Offset: 0x00063940
	private bool EvaluateFishingPosition(ref Vector3 pos, global::BasePlayer ply, out global::BaseFishingRod.FailReason reason, out global::WaterBody waterBody)
	{
		RaycastHit hit;
		bool flag = global::GamePhysics.Trace(new Ray(pos + Vector3.up, Vector3.down), 0f, out hit, 1.5f, 16, QueryTriggerInteraction.UseGlobal, null);
		if (flag)
		{
			waterBody = hit.GetWaterBody();
			pos.y = hit.point.y;
		}
		else
		{
			waterBody = null;
		}
		if (!flag)
		{
			reason = global::BaseFishingRod.FailReason.NoWaterFound;
			return false;
		}
		if (Vector3.Distance(ply.transform.position.WithY(pos.y), pos) < 5f)
		{
			reason = global::BaseFishingRod.FailReason.TooClose;
			return false;
		}
		if (!global::GamePhysics.LineOfSight(ply.eyes.position, pos, 1218652417, null))
		{
			reason = global::BaseFishingRod.FailReason.Obstructed;
			return false;
		}
		Vector3 p = pos + Vector3.up * 2f;
		if (!global::GamePhysics.LineOfSight(ply.eyes.position, p, 1218652417, null))
		{
			reason = global::BaseFishingRod.FailReason.Obstructed;
			return false;
		}
		Vector3 position = ply.transform.position;
		position.y = pos.y;
		float num = Vector3.Distance(pos, position);
		Vector3 p2 = pos + (position - pos).normalized * (num - this.FishCatchDistance);
		if (!global::GamePhysics.LineOfSight(pos, p2, 1218652417, null))
		{
			reason = global::BaseFishingRod.FailReason.Obstructed;
			return false;
		}
		if (global::WaterLevel.GetOverallWaterDepth(Vector3.Lerp(pos, ply.transform.position.WithY(pos.y), 0.95f), true, true, null) < 0.1f && ply.eyes.position.y > 0f)
		{
			reason = global::BaseFishingRod.FailReason.TooShallow;
			return false;
		}
		if (global::WaterLevel.GetOverallWaterDepth(pos, true, true, null) < 0.3f && ply.eyes.position.y > 0f)
		{
			reason = global::BaseFishingRod.FailReason.TooShallow;
			return false;
		}
		Vector3 p3 = Vector3.MoveTowards(ply.transform.position.WithY(pos.y), pos, 1f);
		if (!global::GamePhysics.LineOfSight(ply.eyes.position, p3, 1218652417, null))
		{
			reason = global::BaseFishingRod.FailReason.Obstructed;
			return false;
		}
		if (global::GamePhysics.CheckSphere(pos, 0.25f, 153092352, QueryTriggerInteraction.UseGlobal))
		{
			reason = global::BaseFishingRod.FailReason.Obstructed;
			return false;
		}
		reason = global::BaseFishingRod.FailReason.Success;
		return true;
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0006598C File Offset: 0x00063B8C
	private global::Item GetCurrentLure()
	{
		if (this.GetItem() == null)
		{
			return null;
		}
		if (this.GetItem().contents == null)
		{
			return null;
		}
		return this.GetItem().contents.GetSlot(0);
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x000659B8 File Offset: 0x00063BB8
	private bool HasReelInInput(global::InputState state)
	{
		return state.IsDown(global::BUTTON.BACKWARD) || state.IsDown(global::BUTTON.FIRE_PRIMARY);
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x000659D0 File Offset: 0x00063BD0
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3)
	})]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void Server_RequestCast(global::BaseEntity.RPCMessage msg)
	{
		Vector3 vector = msg.read.Vector3();
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		global::Item currentLure = this.GetCurrentLure();
		if (currentLure == null)
		{
			this.FailedCast(global::BaseFishingRod.FailReason.NoLure);
			return;
		}
		global::BaseFishingRod.FailReason reason;
		if (!this.EvaluateFishingPosition(ref vector, ownerPlayer, out reason, out this.surfaceBody))
		{
			this.FailedCast(reason);
			return;
		}
		global::ItemModCompostable itemModCompostable = Interface.CallHook("CanCastFishingRod", ownerPlayer, this, currentLure, vector);
		if (itemModCompostable is bool && !(bool)itemModCompostable)
		{
			return;
		}
		global::FishingBobber component = base.gameManager.CreateEntity(this.FishingBobberRef.resourcePath, base.transform.position + Vector3.up * 2.8f + ownerPlayer.eyes.BodyForward() * 1.8f, base.GetOwnerPlayer().ServerRotation, true).GetComponent<global::FishingBobber>();
		component.transform.forward = base.GetOwnerPlayer().eyes.BodyForward();
		component.Spawn();
		component.InitialiseBobber(ownerPlayer, this.surfaceBody, vector, 150f);
		int amountToConsume = 0;
		if (global::FishLookup.Instance != null)
		{
			this.currentFishTarget = global::FishLookup.Instance.GetFish(component.transform.position, this.surfaceBody, currentLure, out this.fishableModifier, this.lastFish, out amountToConsume, 0f);
		}
		this.lureUsed = currentLure.info;
		currentLure.UseItem(amountToConsume);
		this.lastFish = this.fishableModifier;
		this.currentBobber.Set(component);
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ReceiveCastPoint"), component.net.ID);
		ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Attack, null);
		this.catchTime = (global::BaseFishingRod.ImmediateHook ? 0f : UnityEngine.Random.Range(10f, 20f));
		this.catchTime *= this.fishableModifier.CatchWaitTimeMultiplier;
		float num = this.lureUsed.TryGetComponent<global::ItemModCompostable>(out itemModCompostable) ? itemModCompostable.BaitValue : 0f;
		num = Mathx.RemapValClamped(num, 0f, 20f, 1f, 10f);
		this.catchTime = Mathf.Clamp(this.catchTime - num, 3f, 20f);
		this.playerStartPosition = ownerPlayer.transform.position;
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		this.CurrentState = global::BaseFishingRod.CatchState.Waiting;
		base.InvokeRepeating(new Action(this.CatchProcess), 0f, 0f);
		this.inQueue = false;
		global::BasePlayer ownerPlayer2 = base.GetOwnerPlayer();
		if (ownerPlayer2 != null)
		{
			Facepunch.Rust.Analytics.Azure.OnStartFish(ownerPlayer2, currentLure, vector);
		}
		Interface.CallHook("OnFishingRodCast", this, ownerPlayer, currentLure);
	}

	// Token: 0x060012D5 RID: 4821 RVA: 0x00065C98 File Offset: 0x00063E98
	private void FailedCast(global::BaseFishingRod.FailReason reason)
	{
		this.CurrentState = global::BaseFishingRod.CatchState.None;
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ResetLine"), (int)reason);
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x00065CB4 File Offset: 0x00063EB4
	private void CatchProcess()
	{
		if (!this.inQueue)
		{
			this.inQueue = true;
			global::BaseFishingRod.updateFishingRodQueue.Add(this);
		}
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00065CD0 File Offset: 0x00063ED0
	private void CatchProcessBudgeted()
	{
		this.inQueue = false;
		global::FishingBobber fishingBobber = this.currentBobber.Get(true);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null || ownerPlayer.IsSleeping() || ownerPlayer.IsWounded() || ownerPlayer.IsDead() || fishingBobber == null)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.UserRequested);
			return;
		}
		Vector3 position = ownerPlayer.transform.position;
		float num = Vector3.Angle((fishingBobber.transform.position.WithY(0f) - position.WithY(0f)).normalized, ownerPlayer.eyes.HeadForward().WithY(0f));
		float num2 = Vector3.Distance(position, fishingBobber.transform.position.WithY(position.y));
		if (num > ((num2 > 1.2f) ? 60f : 180f))
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.BadAngle);
			return;
		}
		if (num2 > 1.2f && this.lastSightCheck > 0.4f)
		{
			if (!global::GamePhysics.LineOfSight(ownerPlayer.eyes.position, fishingBobber.transform.position, 1084293377, null))
			{
				this.Server_Cancel(global::BaseFishingRod.FailReason.Obstructed);
				return;
			}
			this.lastSightCheck = 0f;
		}
		if (Vector3.Distance(position, fishingBobber.transform.position) > this.MaxCastDistance * 2f)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.TooFarAway);
			return;
		}
		if (Vector3.Distance(this.playerStartPosition, position) > 1f)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.PlayerMoved);
			return;
		}
		if (this.CurrentState == global::BaseFishingRod.CatchState.Waiting)
		{
			if (this.catchTime < 0f)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_HookedSomething"));
				this.CurrentState = global::BaseFishingRod.CatchState.Catching;
				fishingBobber.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
				this.nextFishStateChange = 0f;
				this.fishCatchDuration = 0f;
				this.strainTimer = 0f;
			}
			return;
		}
		global::BaseFishingRod.FishState fishState = this.currentFishState;
		if (this.nextFishStateChange < 0f)
		{
			float num3 = Mathx.RemapValClamped(fishingBobber.TireAmount, 0f, 20f, 0f, 1f);
			if (this.currentFishState != (global::BaseFishingRod.FishState)0)
			{
				this.currentFishState = (global::BaseFishingRod.FishState)0;
				this.nextFishStateChange = UnityEngine.Random.Range(2f, 4f) * (num3 + 1f);
			}
			else
			{
				this.nextFishStateChange = UnityEngine.Random.Range(3f, 7f) * (1f - num3);
				if (UnityEngine.Random.Range(0, 100) < 50)
				{
					this.currentFishState = global::BaseFishingRod.FishState.PullingLeft;
				}
				else
				{
					this.currentFishState = global::BaseFishingRod.FishState.PullingRight;
				}
				if (UnityEngine.Random.Range(0, 100) > 60 && Vector3.Distance(fishingBobber.transform.position, ownerPlayer.transform.position) < this.MaxCastDistance - 2f)
				{
					this.currentFishState |= global::BaseFishingRod.FishState.PullingBack;
				}
			}
		}
		if (this.fishCatchDuration > 120f)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.TimeOut);
			return;
		}
		bool flag = ownerPlayer.serverInput.IsDown(global::BUTTON.RIGHT);
		bool flag2 = ownerPlayer.serverInput.IsDown(global::BUTTON.LEFT);
		bool flag3 = this.HasReelInInput(ownerPlayer.serverInput);
		if (flag2 && flag)
		{
			flag = (flag2 = false);
		}
		this.UpdateFlags(flag2, flag, flag3);
		if (this.CurrentState == global::BaseFishingRod.CatchState.Waiting)
		{
			flag2 = (flag = (flag3 = false));
		}
		if (flag2 && !this.AllowPullInDirection(-ownerPlayer.eyes.HeadRight(), fishingBobber.transform.position))
		{
			flag2 = false;
		}
		if (flag && !this.AllowPullInDirection(ownerPlayer.eyes.HeadRight(), fishingBobber.transform.position))
		{
			flag = false;
		}
		float value = ownerPlayer.modifiers.GetValue(global::Modifier.ModifierType.FishingBoost, 1f);
		fishingBobber.ServerMovementUpdate(flag2, flag, flag3, ref this.currentFishState, position, this.fishableModifier, value);
		bool flag4 = false;
		float num4 = 0f;
		if (flag3 || flag2 || flag)
		{
			flag4 = true;
			num4 = 0.5f;
		}
		if (this.currentFishState != (global::BaseFishingRod.FishState)0 && flag4)
		{
			if (this.currentFishState.Contains(global::BaseFishingRod.FishState.PullingBack) && flag3)
			{
				num4 = 1.5f;
			}
			else if ((this.currentFishState.Contains(global::BaseFishingRod.FishState.PullingLeft) || this.currentFishState.Contains(global::BaseFishingRod.FishState.PullingRight)) && flag3)
			{
				num4 = 1.2f;
			}
			else if (this.currentFishState.Contains(global::BaseFishingRod.FishState.PullingLeft) && flag)
			{
				num4 = 0.8f;
			}
			else if (this.currentFishState.Contains(global::BaseFishingRod.FishState.PullingRight) && flag2)
			{
				num4 = 0.8f;
			}
		}
		if (flag3 && this.currentFishState != (global::BaseFishingRod.FishState)0)
		{
			num4 += 1f;
		}
		num4 *= this.fishableModifier.StrainModifier * this.GlobalStrainSpeedMultiplier;
		num4 -= ownerPlayer.modifiers.GetValue(global::Modifier.ModifierType.FishingBoost, 1f) - 1f;
		if (flag4)
		{
			this.strainTimer += UnityEngine.Time.deltaTime * num4;
		}
		else
		{
			this.strainTimer = Mathf.MoveTowards(this.strainTimer, 0f, UnityEngine.Time.deltaTime * 1.5f);
		}
		float num5 = this.strainTimer / 6f;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, flag4 && num5 > 0.25f, false, true);
		if (this.lastStrainUpdate > 0.4f || fishState != this.currentFishState)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("Client_UpdateFishState"), (int)this.currentFishState, num5);
			this.lastStrainUpdate = 0f;
		}
		if (this.strainTimer > 7f || global::BaseFishingRod.ForceFail)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.TensionBreak);
			return;
		}
		if (num2 <= this.FishCatchDistance || global::BaseFishingRod.ForceSuccess)
		{
			this.CurrentState = global::BaseFishingRod.CatchState.Caught;
			if (this.currentFishTarget != null)
			{
				global::Item item = global::ItemManager.Create(this.currentFishTarget, 1, 0UL, true);
				item.SetItemOwnership(ownerPlayer, global::ItemOwnershipPhrases.Fishing);
				object obj = Interface.CallHook("CanCatchFish", ownerPlayer, this, item);
				if (obj is bool && !(bool)obj)
				{
					return;
				}
				object obj2 = Interface.CallHook("OnFishCatch", item, this, ownerPlayer);
				if (obj2 is global::Item && obj2 as global::Item != item)
				{
					item.Remove(0f);
					item = (global::Item)obj2;
				}
				ownerPlayer.GiveItem(item, global::BaseEntity.GiveItemReason.Crafted, global::GiveItemOptions.None);
				if (this.currentFishTarget.shortname == "skull.human")
				{
					item.name = RandomUsernames.Get(UnityEngine.Random.Range(0, 1000));
				}
				if (GameInfo.HasAchievements && !string.IsNullOrEmpty(this.fishableModifier.SteamStatName))
				{
					ownerPlayer.stats.Add(this.fishableModifier.SteamStatName, 1, global::Stats.Steam);
					ownerPlayer.stats.Save(true);
					global::FishLookup.Instance.CheckCatchAllAchievement(ownerPlayer);
				}
				Facepunch.Rust.Analytics.Azure.OnCaughtFish(ownerPlayer, item);
			}
			base.ClientRPC(global::RpcTarget.NetworkGroup("Client_OnCaughtFish"), this.currentFishTarget.itemid);
			ownerPlayer.SignalBroadcast(global::BaseEntity.Signal.Alt_Attack, null);
			base.Invoke(new Action(this.ResetLine), 6f);
			fishingBobber.Kill(global::BaseNetworkable.DestroyMode.None);
			this.currentBobber.Set(null);
			base.CancelInvoke(new Action(this.CatchProcess));
			Interface.CallHook("OnFishCaught", this.currentFishTarget, this, ownerPlayer);
			return;
		}
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x00066400 File Offset: 0x00064600
	private void ResetLine()
	{
		this.Server_Cancel(global::BaseFishingRod.FailReason.Success);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x0006640C File Offset: 0x0006460C
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void Server_Cancel(global::BaseEntity.RPCMessage msg)
	{
		if (this.CurrentState == global::BaseFishingRod.CatchState.Caught)
		{
			return;
		}
		this.Server_Cancel(global::BaseFishingRod.FailReason.UserRequested);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x00066420 File Offset: 0x00064620
	private void Server_Cancel(global::BaseFishingRod.FailReason reason)
	{
		if (this.GetItem() != null)
		{
			this.GetItem().LoseCondition((reason == global::BaseFishingRod.FailReason.Success) ? this.ConditionLossOnSuccess : this.ConditionLossOnFail);
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		this.UpdateFlags(false, false, false);
		base.CancelInvoke(new Action(this.CatchProcess));
		this.CurrentState = global::BaseFishingRod.CatchState.None;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		global::FishingBobber fishingBobber = this.currentBobber.Get(true);
		if (fishingBobber != null)
		{
			fishingBobber.Kill(global::BaseNetworkable.DestroyMode.None);
			this.currentBobber.Set(null);
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_ResetLine"), (int)reason);
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer != null)
		{
			Facepunch.Rust.Analytics.Azure.OnFailedFish(ownerPlayer, reason);
		}
		Interface.CallHook("OnFishingStopped", this, reason);
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x000664F4 File Offset: 0x000646F4
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (this.CurrentState != global::BaseFishingRod.CatchState.None)
		{
			this.Server_Cancel(global::BaseFishingRod.FailReason.Unequipped);
		}
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x0006650C File Offset: 0x0006470C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.currentBobber.IsSet && info.msg.simpleUID == null)
		{
			info.msg.simpleUID = Facepunch.Pool.Get<SimpleUID>();
			info.msg.simpleUID.uid = this.currentBobber.uid;
		}
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x00066568 File Offset: 0x00064768
	private void UpdateFlags(bool inputLeft = false, bool inputRight = false, bool back = false)
	{
		base.SetFlag(global::BaseFishingRod.PullingLeftFlag, this.CurrentState == global::BaseFishingRod.CatchState.Catching && inputLeft, false, true);
		base.SetFlag(global::BaseFishingRod.PullingRightFlag, this.CurrentState == global::BaseFishingRod.CatchState.Catching && inputRight, false, true);
		base.SetFlag(global::BaseFishingRod.ReelingInFlag, this.CurrentState == global::BaseFishingRod.CatchState.Catching && back, false, true);
	}

	// Token: 0x04000548 RID: 1352
	public global::GameObjectRef FishingBobberRef;

	// Token: 0x04000549 RID: 1353
	public float FishCatchDistance = 0.5f;

	// Token: 0x0400054A RID: 1354
	public LineRenderer ReelLineRenderer;

	// Token: 0x0400054B RID: 1355
	public Transform LineRendererWorldStartPos;

	// Token: 0x0400054D RID: 1357
	private global::BaseFishingRod.FishState currentFishState;

	// Token: 0x0400054E RID: 1358
	private global::EntityRef<global::FishingBobber> currentBobber;

	// Token: 0x0400054F RID: 1359
	public float ConditionLossOnSuccess = 0.02f;

	// Token: 0x04000550 RID: 1360
	public float ConditionLossOnFail = 0.04f;

	// Token: 0x04000551 RID: 1361
	public float GlobalStrainSpeedMultiplier = 1f;

	// Token: 0x04000552 RID: 1362
	public float MaxCastDistance = 10f;

	// Token: 0x04000553 RID: 1363
	public const global::BaseEntity.Flags Straining = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000554 RID: 1364
	public global::ItemModFishable ForceFish;

	// Token: 0x04000555 RID: 1365
	public static global::BaseEntity.Flags PullingLeftFlag = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000556 RID: 1366
	public static global::BaseEntity.Flags PullingRightFlag = global::BaseEntity.Flags.Reserved7;

	// Token: 0x04000557 RID: 1367
	public static global::BaseEntity.Flags ReelingInFlag = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04000558 RID: 1368
	public global::GameObjectRef BobberPreview;

	// Token: 0x04000559 RID: 1369
	public global::SoundDefinition onLineSoundDef;

	// Token: 0x0400055A RID: 1370
	public global::SoundDefinition strainSoundDef;

	// Token: 0x0400055B RID: 1371
	public AnimationCurve strainGainCurve;

	// Token: 0x0400055C RID: 1372
	public global::SoundDefinition tensionBreakSoundDef;

	// Token: 0x0400055D RID: 1373
	public static global::BaseFishingRod.UpdateFishingRod updateFishingRodQueue = new global::BaseFishingRod.UpdateFishingRod();

	// Token: 0x0400055E RID: 1374
	private TimeUntil nextFishStateChange;

	// Token: 0x0400055F RID: 1375
	private TimeSince fishCatchDuration;

	// Token: 0x04000560 RID: 1376
	private float strainTimer;

	// Token: 0x04000561 RID: 1377
	private const float strainMax = 6f;

	// Token: 0x04000562 RID: 1378
	private TimeSince lastStrainUpdate;

	// Token: 0x04000563 RID: 1379
	private TimeUntil catchTime;

	// Token: 0x04000564 RID: 1380
	private TimeSince lastSightCheck;

	// Token: 0x04000565 RID: 1381
	private Vector3 playerStartPosition;

	// Token: 0x04000566 RID: 1382
	private global::WaterBody surfaceBody;

	// Token: 0x04000567 RID: 1383
	private global::ItemDefinition lureUsed;

	// Token: 0x04000568 RID: 1384
	private global::ItemDefinition currentFishTarget;

	// Token: 0x04000569 RID: 1385
	private global::ItemModFishable fishableModifier;

	// Token: 0x0400056A RID: 1386
	private global::ItemModFishable lastFish;

	// Token: 0x0400056B RID: 1387
	private bool inQueue;

	// Token: 0x0400056C RID: 1388
	[ServerVar]
	public static bool ForceSuccess = false;

	// Token: 0x0400056D RID: 1389
	[ServerVar]
	public static bool ForceFail = false;

	// Token: 0x0400056E RID: 1390
	[ServerVar]
	public static bool ImmediateHook = false;

	// Token: 0x020000D7 RID: 215
	public enum CatchState
	{
		// Token: 0x04000570 RID: 1392
		None,
		// Token: 0x04000571 RID: 1393
		Aiming,
		// Token: 0x04000572 RID: 1394
		Waiting,
		// Token: 0x04000573 RID: 1395
		Catching,
		// Token: 0x04000574 RID: 1396
		Caught
	}

	// Token: 0x020000D8 RID: 216
	[Flags]
	public enum FishState
	{
		// Token: 0x04000576 RID: 1398
		PullingLeft = 1,
		// Token: 0x04000577 RID: 1399
		PullingRight = 2,
		// Token: 0x04000578 RID: 1400
		PullingBack = 4
	}

	// Token: 0x020000D9 RID: 217
	public enum FailReason
	{
		// Token: 0x0400057A RID: 1402
		UserRequested,
		// Token: 0x0400057B RID: 1403
		BadAngle,
		// Token: 0x0400057C RID: 1404
		TensionBreak,
		// Token: 0x0400057D RID: 1405
		Unequipped,
		// Token: 0x0400057E RID: 1406
		TimeOut,
		// Token: 0x0400057F RID: 1407
		Success,
		// Token: 0x04000580 RID: 1408
		NoWaterFound,
		// Token: 0x04000581 RID: 1409
		Obstructed,
		// Token: 0x04000582 RID: 1410
		NoLure,
		// Token: 0x04000583 RID: 1411
		TooShallow,
		// Token: 0x04000584 RID: 1412
		TooClose,
		// Token: 0x04000585 RID: 1413
		TooFarAway,
		// Token: 0x04000586 RID: 1414
		PlayerMoved
	}

	// Token: 0x020000DA RID: 218
	public class UpdateFishingRod : ObjectWorkQueue<global::BaseFishingRod>
	{
		// Token: 0x060012E0 RID: 4832 RVA: 0x0006663C File Offset: 0x0006483C
		protected override void RunJob(global::BaseFishingRod entity)
		{
			if (!this.ShouldAdd(entity))
			{
				return;
			}
			entity.CatchProcessBudgeted();
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x00066650 File Offset: 0x00064850
		protected override bool ShouldAdd(global::BaseFishingRod entity)
		{
			return base.ShouldAdd(entity) && entity.IsValid();
		}
	}
}
