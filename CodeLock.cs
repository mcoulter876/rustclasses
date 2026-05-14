using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001A1 RID: 417
public class CodeLock : global::BaseLock, global::ISprayCallback
{
	// Token: 0x06001DC9 RID: 7625 RVA: 0x000B82AC File Offset: 0x000B64AC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CodeLock.OnRpcMessage", 0))
		{
			if (rpc == 4013784361U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ChangeCode ");
				}
				using (TimeWarning.New("RPC_ChangeCode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4013784361U, "RPC_ChangeCode", this, player, 3f, true))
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
							this.RPC_ChangeCode(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ChangeCode", true);
					}
				}
				return true;
			}
			if (rpc == 2626067433U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TryLock ");
				}
				using (TimeWarning.New("TryLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2626067433U, "TryLock", this, player, 3f, true))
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
							this.TryLock(rpc3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in TryLock", true);
					}
				}
				return true;
			}
			if (rpc == 1718262U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TryUnlock ");
				}
				using (TimeWarning.New("TryUnlock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1718262U, "TryUnlock", this, player, 3f, true))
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
							this.TryUnlock(rpc4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in TryUnlock", true);
					}
				}
				return true;
			}
			if (rpc == 418605506U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UnlockWithCode ");
				}
				using (TimeWarning.New("UnlockWithCode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(418605506U, "UnlockWithCode", this, player, 3f, true))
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
							this.UnlockWithCode(rpc5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in UnlockWithCode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DCA RID: 7626 RVA: 0x000B889C File Offset: 0x000B6A9C
	public bool IsCodeEntryBlocked()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved11);
	}

	// Token: 0x06001DCB RID: 7627 RVA: 0x000B88AC File Offset: 0x000B6AAC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.codeLock != null)
		{
			this.hasCode = info.msg.codeLock.hasCode;
			this.hasGuestCode = info.msg.codeLock.hasGuestCode;
			this.LoadCodelockPrivateData(info.msg.codeLock);
		}
	}

	// Token: 0x06001DCC RID: 7628 RVA: 0x000B890C File Offset: 0x000B6B0C
	public void LoadCodelockPrivateData(ProtoBuf.CodeLock proto)
	{
		if (((proto != null) ? proto.pv : null) == null)
		{
			return;
		}
		this.code = proto.pv.code;
		this.whitelistPlayers = proto.pv.users.ShallowClonePooled<ulong>();
		this.guestCode = proto.pv.guestCode;
		this.guestPlayers = proto.pv.guestUsers.ShallowClonePooled<ulong>();
	}

	// Token: 0x06001DCD RID: 7629 RVA: 0x000B8978 File Offset: 0x000B6B78
	internal void DoEffect(string effect)
	{
		global::Effect.server.Run(effect, this, 0U, Vector3.zero, Vector3.forward, null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06001DCE RID: 7630 RVA: 0x000B899C File Offset: 0x000B6B9C
	public override bool OnTryToOpen(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseLockedEntity", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (!base.IsLocked())
		{
			return true;
		}
		if (this.whitelistPlayers.Contains(player.userID) || this.guestPlayers.Contains(player.userID))
		{
			this.DoEffect(this.effectUnlocked.resourcePath);
			return true;
		}
		this.DoEffect(this.effectDenied.resourcePath);
		return false;
	}

	// Token: 0x06001DCF RID: 7631 RVA: 0x000B8A28 File Offset: 0x000B6C28
	public override bool OnTryToClose(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanUseLockedEntity", player, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (!base.IsLocked())
		{
			return true;
		}
		if (this.whitelistPlayers.Contains(player.userID) || this.guestPlayers.Contains(player.userID))
		{
			this.DoEffect(this.effectUnlocked.resourcePath);
			return true;
		}
		this.DoEffect(this.effectDenied.resourcePath);
		return false;
	}

	// Token: 0x06001DD0 RID: 7632 RVA: 0x000B8AB4 File Offset: 0x000B6CB4
	public override bool CanUseNetworkCache(Connection connection)
	{
		return false;
	}

	// Token: 0x06001DD1 RID: 7633 RVA: 0x000B8AB8 File Offset: 0x000B6CB8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.codeLock = Facepunch.Pool.Get<ProtoBuf.CodeLock>();
		info.msg.codeLock.hasGuestCode = (this.guestCode.Length > 0);
		info.msg.codeLock.hasCode = (this.code.Length > 0);
		if (!info.forDisk && info.forConnection != null)
		{
			info.msg.codeLock.hasAuth = this.whitelistPlayers.Contains(info.forConnection.userid);
			info.msg.codeLock.hasGuestAuth = this.guestPlayers.Contains(info.forConnection.userid);
		}
		if (info.forDisk)
		{
			info.msg.codeLock.pv = Facepunch.Pool.Get<ProtoBuf.CodeLock.Private>();
			info.msg.codeLock.pv.code = this.code;
			info.msg.codeLock.pv.users = this.whitelistPlayers.ShallowClonePooled<ulong>();
			info.msg.codeLock.pv.guestCode = this.guestCode;
			info.msg.codeLock.pv.guestUsers = this.guestPlayers.ShallowClonePooled<ulong>();
		}
	}

	// Token: 0x06001DD2 RID: 7634 RVA: 0x000B8C0C File Offset: 0x000B6E0C
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	[global::BaseEntity.RPC_Server]
	private void RPC_ChangeCode(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		string text = rpc.read.String(256, false);
		bool flag = rpc.read.Bit();
		if (base.IsLocked())
		{
			return;
		}
		if (text.Length != 4)
		{
			return;
		}
		if (!text.IsNumeric())
		{
			return;
		}
		if (!this.hasCode && flag)
		{
			return;
		}
		if (Interface.CallHook("CanChangeCode", rpc.player, this, text, flag) != null)
		{
			return;
		}
		if (!this.hasCode && !flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		}
		Facepunch.Rust.Analytics.Azure.OnCodelockChanged(rpc.player, this, flag ? this.guestCode : this.code, text, flag);
		if (!flag)
		{
			this.code = text;
			this.hasCode = (this.code.Length > 0);
			this.whitelistPlayers.Clear();
			this.whitelistPlayers.Add(rpc.player.userID);
		}
		else
		{
			this.guestCode = text;
			this.hasGuestCode = (this.guestCode.Length > 0);
			this.guestPlayers.Clear();
			this.guestPlayers.Add(rpc.player.userID);
		}
		Interface.CallHook("OnCodeChanged", rpc.player, this, text, flag);
		this.DoEffect(this.effectCodeChanged.resourcePath);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001DD3 RID: 7635 RVA: 0x000B8D78 File Offset: 0x000B6F78
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	private void TryUnlock(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!base.IsLocked())
		{
			return;
		}
		if (Interface.CallHook("CanUnlock", rpc.player, this) != null)
		{
			return;
		}
		if (this.IsCodeEntryBlocked())
		{
			return;
		}
		if (!this.whitelistPlayers.Contains(rpc.player.userID))
		{
			return;
		}
		this.DoEffect(this.effectUnlocked.resourcePath);
		base.SetFlag(global::BaseEntity.Flags.Locked, false, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001DD4 RID: 7636 RVA: 0x000B8DFC File Offset: 0x000B6FFC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	private void TryLock(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (base.IsLocked())
		{
			return;
		}
		if (this.code.Length != 4)
		{
			return;
		}
		if (Interface.CallHook("CanLock", rpc.player, this) != null)
		{
			return;
		}
		if (!this.whitelistPlayers.Contains(rpc.player.userID))
		{
			return;
		}
		this.DoEffect(this.effectLocked.resourcePath);
		base.SetFlag(global::BaseEntity.Flags.Locked, true, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001DD5 RID: 7637 RVA: 0x000B8E88 File Offset: 0x000B7088
	public void ClearCodeEntryBlocked()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved11, false, false, true);
		this.wrongCodes = 0;
	}

	// Token: 0x06001DD6 RID: 7638 RVA: 0x000B8EA0 File Offset: 0x000B70A0
	[global::BaseEntity.RPC_Server.MaxDistance(3f, CheckParent = true)]
	[global::BaseEntity.RPC_Server]
	private void UnlockWithCode(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (!base.IsLocked())
		{
			return;
		}
		if (this.IsCodeEntryBlocked())
		{
			return;
		}
		string text = rpc.read.String(256, false);
		if (Interface.CallHook("OnCodeEntered", this, rpc.player, text) != null)
		{
			return;
		}
		bool flag = text == this.guestCode;
		bool flag2 = text == this.code;
		if (!(text == this.code) && (!this.hasGuestCode || !(text == this.guestCode)))
		{
			if (UnityEngine.Time.realtimeSinceStartup > this.lastWrongTime + 60f)
			{
				this.wrongCodes = 0;
			}
			this.DoEffect(this.effectDenied.resourcePath);
			this.DoEffect(this.effectShock.resourcePath);
			rpc.player.Hurt((float)(this.wrongCodes + 1) * 5f, Rust.DamageType.ElectricShock, this, false);
			this.wrongCodes++;
			if (this.wrongCodes > 5)
			{
				rpc.player.ShowToast(global::GameTip.Styles.Red_Normal, global::CodeLock.blockwarning, false, Array.Empty<string>());
			}
			if ((float)this.wrongCodes >= global::CodeLock.maxFailedAttempts)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved11, true, false, true);
				base.Invoke(new Action(this.ClearCodeEntryBlocked), global::CodeLock.lockoutCooldown);
			}
			this.lastWrongTime = UnityEngine.Time.realtimeSinceStartup;
			return;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		if (flag2)
		{
			if (!this.whitelistPlayers.Contains(rpc.player.userID))
			{
				this.DoEffect(this.effectCodeChanged.resourcePath);
				this.whitelistPlayers.Add(rpc.player.userID);
				this.wrongCodes = 0;
			}
			Facepunch.Rust.Analytics.Azure.OnCodeLockEntered(rpc.player, this, false);
			return;
		}
		if (flag && !this.guestPlayers.Contains(rpc.player.userID))
		{
			this.DoEffect(this.effectCodeChanged.resourcePath);
			this.guestPlayers.Add(rpc.player.userID);
			Facepunch.Rust.Analytics.Azure.OnCodeLockEntered(rpc.player, this, true);
		}
	}

	// Token: 0x06001DD7 RID: 7639 RVA: 0x000B90C4 File Offset: 0x000B72C4
	void global::ISprayCallback.OnReskinned(global::BasePlayer byPlayer)
	{
		this.hasCode = (this.code.Length > 0);
		this.hasGuestCode = (this.guestCode.Length > 0);
	}

	// Token: 0x06001DD8 RID: 7640 RVA: 0x000B90F0 File Offset: 0x000B72F0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved11, false, false, true);
	}

	// Token: 0x04000E53 RID: 3667
	public global::GameObjectRef keyEnterDialog;

	// Token: 0x04000E54 RID: 3668
	public global::GameObjectRef effectUnlocked;

	// Token: 0x04000E55 RID: 3669
	public global::GameObjectRef effectLocked;

	// Token: 0x04000E56 RID: 3670
	public global::GameObjectRef effectDenied;

	// Token: 0x04000E57 RID: 3671
	public global::GameObjectRef effectCodeChanged;

	// Token: 0x04000E58 RID: 3672
	public global::GameObjectRef effectShock;

	// Token: 0x04000E59 RID: 3673
	public bool hasCode;

	// Token: 0x04000E5A RID: 3674
	public const global::BaseEntity.Flags Flag_CodeEntryBlocked = global::BaseEntity.Flags.Reserved11;

	// Token: 0x04000E5B RID: 3675
	public static readonly Translate.Phrase blockwarning = new Translate.Phrase("codelock.blockwarning", "Further failed attempts will block code entry for some time");

	// Token: 0x04000E5C RID: 3676
	[ServerVar]
	public static float maxFailedAttempts = 8f;

	// Token: 0x04000E5D RID: 3677
	[ServerVar]
	public static float lockoutCooldown = 900f;

	// Token: 0x04000E5E RID: 3678
	public bool hasGuestCode;

	// Token: 0x04000E5F RID: 3679
	[NonSerialized]
	public string code = string.Empty;

	// Token: 0x04000E60 RID: 3680
	[NonSerialized]
	public string guestCode = string.Empty;

	// Token: 0x04000E61 RID: 3681
	[NonSerialized]
	public List<ulong> whitelistPlayers = new List<ulong>();

	// Token: 0x04000E62 RID: 3682
	[NonSerialized]
	public List<ulong> guestPlayers = new List<ulong>();

	// Token: 0x04000E63 RID: 3683
	public int wrongCodes;

	// Token: 0x04000E64 RID: 3684
	public float lastWrongTime = float.NegativeInfinity;
}
