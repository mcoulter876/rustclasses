using System;
using System.Collections.Generic;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020007A4 RID: 1956
public class PhoneController : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x17000521 RID: 1313
	// (get) Token: 0x0600458C RID: 17804 RVA: 0x0019CBE0 File Offset: 0x0019ADE0
	public int MaxVoicemailSlots
	{
		get
		{
			if (!(this.cachedCassette != null))
			{
				return 0;
			}
			return this.cachedCassette.MaximumVoicemailSlots;
		}
	}

	// Token: 0x17000522 RID: 1314
	// (get) Token: 0x0600458D RID: 17805 RVA: 0x0019CC00 File Offset: 0x0019AE00
	// (set) Token: 0x0600458E RID: 17806 RVA: 0x0019CC30 File Offset: 0x0019AE30
	public global::BasePlayer currentPlayer
	{
		get
		{
			if (this.currentPlayerRef.IsValid(this.isServer))
			{
				return this.currentPlayerRef.Get(this.isServer).ToPlayer();
			}
			return null;
		}
		set
		{
			this.currentPlayerRef.Set(value);
		}
	}

	// Token: 0x17000523 RID: 1315
	// (get) Token: 0x0600458F RID: 17807 RVA: 0x0019CC40 File Offset: 0x0019AE40
	private bool isServer
	{
		get
		{
			return base.baseEntity != null && base.baseEntity.isServer;
		}
	}

	// Token: 0x17000524 RID: 1316
	// (get) Token: 0x06004590 RID: 17808 RVA: 0x0019CC60 File Offset: 0x0019AE60
	// (set) Token: 0x06004591 RID: 17809 RVA: 0x0019CC68 File Offset: 0x0019AE68
	public int lastDialedNumber { get; set; }

	// Token: 0x17000525 RID: 1317
	// (get) Token: 0x06004592 RID: 17810 RVA: 0x0019CC74 File Offset: 0x0019AE74
	// (set) Token: 0x06004593 RID: 17811 RVA: 0x0019CC7C File Offset: 0x0019AE7C
	public PhoneDirectory savedNumbers { get; set; }

	// Token: 0x17000526 RID: 1318
	// (get) Token: 0x06004594 RID: 17812 RVA: 0x0019CC88 File Offset: 0x0019AE88
	public global::BaseEntity ParentEntity
	{
		get
		{
			return base.baseEntity;
		}
	}

	// Token: 0x17000527 RID: 1319
	// (get) Token: 0x06004595 RID: 17813 RVA: 0x0019CC90 File Offset: 0x0019AE90
	private global::Cassette cachedCassette
	{
		get
		{
			if (base.baseEntity != null)
			{
				global::Telephone telephone = base.baseEntity as global::Telephone;
				if (telephone != null)
				{
					return telephone.cachedCassette;
				}
			}
			return null;
		}
	}

	// Token: 0x06004596 RID: 17814 RVA: 0x0019CCC4 File Offset: 0x0019AEC4
	public override void DestroyShared()
	{
		this.DestroyServer();
	}

	// Token: 0x06004597 RID: 17815 RVA: 0x0019CCCC File Offset: 0x0019AECC
	private bool IsPowered()
	{
		if (base.baseEntity != null)
		{
			global::IOEntity ioentity = base.baseEntity as global::IOEntity;
			if (ioentity != null)
			{
				return ioentity.IsPowered();
			}
		}
		return false;
	}

	// Token: 0x06004598 RID: 17816 RVA: 0x0019CD00 File Offset: 0x0019AF00
	public bool IsSavedContactValid(string contactName, int contactNumber)
	{
		return contactName.Length > 0 && contactName.Length <= 30 && contactNumber >= 10000000 && contactNumber < 100000000;
	}

	// Token: 0x06004599 RID: 17817 RVA: 0x0019CD2C File Offset: 0x0019AF2C
	public void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
	}

	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x0600459A RID: 17818 RVA: 0x0019CD30 File Offset: 0x0019AF30
	// (set) Token: 0x0600459B RID: 17819 RVA: 0x0019CD38 File Offset: 0x0019AF38
	public global::Telephone.CallState serverState { get; set; }

	// Token: 0x17000529 RID: 1321
	// (get) Token: 0x0600459C RID: 17820 RVA: 0x0019CD44 File Offset: 0x0019AF44
	public uint AnsweringMessageId
	{
		get
		{
			global::Telephone telephone = base.baseEntity as global::Telephone;
			if (telephone == null)
			{
				return 0U;
			}
			return telephone.AnsweringMessageId;
		}
	}

	// Token: 0x0600459D RID: 17821 RVA: 0x0019CD68 File Offset: 0x0019AF68
	public void ServerInit()
	{
		if (this.PhoneNumber == 0 && !Rust.Application.isLoadingSave)
		{
			this.PhoneNumber = global::TelephoneManager.GetUnusedTelephoneNumber();
			if (this.AppendGridToName & !string.IsNullOrEmpty(this.PhoneName))
			{
				this.PhoneName = this.PhoneName + " [" + global::MapHelper.PositionToString(base.transform.position) + "]";
			}
			global::TelephoneManager.RegisterTelephone(this, false);
		}
	}

	// Token: 0x0600459E RID: 17822 RVA: 0x0019CDD8 File Offset: 0x0019AFD8
	public void PostServerLoad()
	{
		this.currentPlayer = null;
		base.baseEntity.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		global::TelephoneManager.RegisterTelephone(this, false);
	}

	// Token: 0x0600459F RID: 17823 RVA: 0x0019CDFC File Offset: 0x0019AFFC
	public void DoServerDestroy()
	{
		global::TelephoneManager.DeregisterTelephone(this);
	}

	// Token: 0x060045A0 RID: 17824 RVA: 0x0019CE04 File Offset: 0x0019B004
	public void ClearCurrentUser(global::BaseEntity.RPCMessage msg)
	{
		this.ClearCurrentUser();
	}

	// Token: 0x060045A1 RID: 17825 RVA: 0x0019CE0C File Offset: 0x0019B00C
	public void ClearCurrentUser()
	{
		if (this.currentPlayer != null)
		{
			this.currentPlayer.SetActiveTelephone(null);
			this.currentPlayer = null;
		}
		base.baseEntity.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x0019CE44 File Offset: 0x0019B044
	public void SetCurrentUser(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.currentPlayer == player)
		{
			return;
		}
		this.UpdateServerPlayer(player);
		if (this.serverState == global::Telephone.CallState.Dialing || this.serverState == global::Telephone.CallState.Ringing || this.serverState == global::Telephone.CallState.InProcess)
		{
			this.ServerHangUp(default(global::BaseEntity.RPCMessage));
		}
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x0019CE98 File Offset: 0x0019B098
	private void UpdateServerPlayer(global::BasePlayer newPlayer)
	{
		if (this.currentPlayer == newPlayer)
		{
			return;
		}
		if (this.currentPlayer != null)
		{
			this.currentPlayer.SetActiveTelephone(null);
		}
		this.currentPlayer = newPlayer;
		base.baseEntity.SetFlag(global::BaseEntity.Flags.Busy, this.currentPlayer != null, false, true);
		if (this.currentPlayer != null)
		{
			this.currentPlayer.SetActiveTelephone(this);
		}
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x0019CF10 File Offset: 0x0019B110
	public void InitiateCall(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		int number = msg.read.Int32();
		this.CallPhone(number);
	}

	// Token: 0x060045A5 RID: 17829 RVA: 0x0019CF44 File Offset: 0x0019B144
	public void CallPhone(int number)
	{
		if (number == this.PhoneNumber)
		{
			this.OnDialFailed(global::Telephone.DialFailReason.CallSelf);
			return;
		}
		if (global::TelephoneManager.GetCurrentActiveCalls() + 1 > global::TelephoneManager.MaxConcurrentCalls)
		{
			this.OnDialFailed(global::Telephone.DialFailReason.NetworkBusy);
			return;
		}
		global::PhoneController telephone = global::TelephoneManager.GetTelephone(number);
		if (!(telephone != null))
		{
			this.OnDialFailed(global::Telephone.DialFailReason.WrongNumber);
			return;
		}
		if (Interface.CallHook("OnPhoneDial", this, telephone, this.currentPlayer) != null)
		{
			return;
		}
		if (telephone.serverState == global::Telephone.CallState.Idle && telephone.CanReceiveCall())
		{
			this.SetPhoneState(global::Telephone.CallState.Dialing);
			this.lastDialedNumber = number;
			this.activeCallTo = telephone;
			this.activeCallTo.ReceiveCallFrom(this);
			return;
		}
		this.OnDialFailed(global::Telephone.DialFailReason.Engaged);
		telephone.OnIncomingCallWhileBusy();
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x0019CFE8 File Offset: 0x0019B1E8
	private bool CanReceiveCall()
	{
		object obj = Interface.CallHook("CanReceiveCall", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return (!this.RequirePower || this.IsPowered()) && (!this.RequireParent || base.baseEntity.HasParent());
	}

	// Token: 0x060045A7 RID: 17831 RVA: 0x0019D03C File Offset: 0x0019B23C
	public void AnswerPhone(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsInvoking(new Action(this.TimeOutDialing)))
		{
			base.CancelInvoke(new Action(this.TimeOutDialing));
		}
		if (this.activeCallTo == null)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (Interface.CallHook("OnPhoneAnswer", this, this.activeCallTo) != null)
		{
			return;
		}
		this.UpdateServerPlayer(player);
		this.BeginCall();
		this.activeCallTo.BeginCall();
		Interface.CallHook("OnPhoneAnswered", this, this.activeCallTo);
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x0019D0C4 File Offset: 0x0019B2C4
	public void ReceiveCallFrom(global::PhoneController t)
	{
		this.activeCallTo = t;
		this.SetPhoneState(global::Telephone.CallState.Ringing);
		base.Invoke(new Action(this.TimeOutDialing), 24f);
	}

	// Token: 0x060045A9 RID: 17833 RVA: 0x0019D0EC File Offset: 0x0019B2EC
	private void TimeOutDialing()
	{
		if (Interface.CallHook("OnPhoneDialTimeout", this.activeCallTo, this, this.activeCallTo.currentPlayer) != null)
		{
			return;
		}
		if (this.activeCallTo != null)
		{
			this.activeCallTo.ServerPlayAnsweringMessage(this);
		}
		this.SetPhoneState(global::Telephone.CallState.Idle);
		Interface.CallHook("OnPhoneDialTimedOut", this.activeCallTo, this, this.activeCallTo.currentPlayer);
	}

	// Token: 0x060045AA RID: 17834 RVA: 0x0019D158 File Offset: 0x0019B358
	public void OnDialFailed(global::Telephone.DialFailReason reason)
	{
		if (Interface.CallHook("OnPhoneDialFail", this, reason, this.currentPlayer) != null)
		{
			return;
		}
		this.SetPhoneState(global::Telephone.CallState.Idle);
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ClientOnDialFailed"), (int)reason);
		this.activeCallTo = null;
		if (base.IsInvoking(new Action(this.TimeOutCall)))
		{
			base.CancelInvoke(new Action(this.TimeOutCall));
		}
		if (base.IsInvoking(new Action(this.TriggerTimeOut)))
		{
			base.CancelInvoke(new Action(this.TriggerTimeOut));
		}
		if (base.IsInvoking(new Action(this.TimeOutDialing)))
		{
			base.CancelInvoke(new Action(this.TimeOutDialing));
		}
		Interface.CallHook("OnPhoneDialFailed", this, reason, this.currentPlayer);
	}

	// Token: 0x060045AB RID: 17835 RVA: 0x0019D230 File Offset: 0x0019B430
	public void ServerPlayAnsweringMessage(global::PhoneController fromPhone)
	{
		NetworkableId arg = default(NetworkableId);
		uint num = 0U;
		uint arg2 = 0U;
		if (this.activeCallTo != null && this.activeCallTo.cachedCassette != null)
		{
			arg = this.activeCallTo.cachedCassette.net.ID;
			num = this.activeCallTo.cachedCassette.AudioId;
			if (num == 0U)
			{
				arg2 = this.activeCallTo.cachedCassette.PreloadContent.GetSoundContentId(this.activeCallTo.cachedCassette.PreloadedAudio);
			}
		}
		if (arg.IsValid)
		{
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ClientPlayAnsweringMessage"), arg, num, arg2, fromPhone.HasVoicemailSlot() ? 1 : 0, this.activeCallTo.PhoneNumber);
			base.Invoke(new Action(this.TriggerTimeOut), this.activeCallTo.cachedCassette.MaxCassetteLength);
			return;
		}
		this.OnDialFailed(global::Telephone.DialFailReason.TimedOut);
	}

	// Token: 0x060045AC RID: 17836 RVA: 0x0019D31C File Offset: 0x0019B51C
	private void TriggerTimeOut()
	{
		this.OnDialFailed(global::Telephone.DialFailReason.TimedOut);
	}

	// Token: 0x060045AD RID: 17837 RVA: 0x0019D328 File Offset: 0x0019B528
	public void SetPhoneStateWithPlayer(global::Telephone.CallState state)
	{
		this.serverState = state;
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("SetClientState"), (int)this.serverState, (this.activeCallTo != null) ? this.activeCallTo.PhoneNumber : 0);
		global::MobilePhone mobilePhone = base.baseEntity as global::MobilePhone;
		if (mobilePhone != null)
		{
			mobilePhone.ToggleRinging(state == global::Telephone.CallState.Ringing);
		}
	}

	// Token: 0x060045AE RID: 17838 RVA: 0x0019D38C File Offset: 0x0019B58C
	private void SetPhoneState(global::Telephone.CallState state)
	{
		if (state == global::Telephone.CallState.Idle && this.currentPlayer == null)
		{
			base.baseEntity.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		}
		this.serverState = state;
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("SetClientState"), (int)this.serverState, (this.activeCallTo != null) ? this.activeCallTo.PhoneNumber : 0);
		global::Telephone telephone = base.baseEntity as global::Telephone;
		if (telephone != null)
		{
			telephone.MarkDirtyForceUpdateOutputs();
		}
		global::MobilePhone mobilePhone = base.baseEntity as global::MobilePhone;
		if (mobilePhone != null)
		{
			mobilePhone.ToggleRinging(state == global::Telephone.CallState.Ringing);
		}
	}

	// Token: 0x060045AF RID: 17839 RVA: 0x0019D42C File Offset: 0x0019B62C
	public void BeginCall()
	{
		if (Interface.CallHook("OnPhoneCallStart", this, this.activeCallTo, this.currentPlayer) != null)
		{
			return;
		}
		if (this.IsMobile && this.activeCallTo != null && !this.activeCallTo.RequirePower)
		{
			this.currentPlayer != null;
		}
		this.SetPhoneStateWithPlayer(global::Telephone.CallState.InProcess);
		base.Invoke(new Action(this.TimeOutCall), (float)global::TelephoneManager.MaxCallLength);
		Interface.CallHook("OnPhoneCallStarted", this, this.activeCallTo, this.currentPlayer);
	}

	// Token: 0x060045B0 RID: 17840 RVA: 0x0019D4BC File Offset: 0x0019B6BC
	public void ServerHangUp(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		this.ServerHangUp();
	}

	// Token: 0x060045B1 RID: 17841 RVA: 0x0019D4D8 File Offset: 0x0019B6D8
	public void ServerHangUp()
	{
		if (this.activeCallTo != null)
		{
			this.activeCallTo.RemoteHangUp();
		}
		this.SelfHangUp();
	}

	// Token: 0x060045B2 RID: 17842 RVA: 0x0019D4FC File Offset: 0x0019B6FC
	private void SelfHangUp()
	{
		this.OnDialFailed(global::Telephone.DialFailReason.SelfHangUp);
	}

	// Token: 0x060045B3 RID: 17843 RVA: 0x0019D508 File Offset: 0x0019B708
	private void RemoteHangUp()
	{
		this.OnDialFailed(global::Telephone.DialFailReason.RemoteHangUp);
	}

	// Token: 0x060045B4 RID: 17844 RVA: 0x0019D514 File Offset: 0x0019B714
	private void TimeOutCall()
	{
		this.OnDialFailed(global::Telephone.DialFailReason.TimeOutDuringCall);
	}

	// Token: 0x060045B5 RID: 17845 RVA: 0x0019D520 File Offset: 0x0019B720
	public void OnReceivedVoiceFromUser(byte[] data)
	{
		if (this.activeCallTo != null)
		{
			this.activeCallTo.OnReceivedDataFromConnectedPhone(data);
		}
	}

	// Token: 0x060045B6 RID: 17846 RVA: 0x0019D53C File Offset: 0x0019B73C
	public void OnReceivedDataFromConnectedPhone(byte[] data)
	{
		base.baseEntity.ClientRPC(global::RpcTarget.SendInfo("OnReceivedVoice", new SendInfo(global::BaseNetworkable.GetConnectionsWithin(base.transform.position, 15f, false, true, false))
		{
			priority = Priority.Immediate
		}), data.Length, data);
	}

	// Token: 0x060045B7 RID: 17847 RVA: 0x0019D58C File Offset: 0x0019B78C
	public void OnIncomingCallWhileBusy()
	{
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("OnIncomingCallDuringCall"));
	}

	// Token: 0x060045B8 RID: 17848 RVA: 0x0019D5A4 File Offset: 0x0019B7A4
	private void DestroyServer()
	{
		if (this.isServer && this.serverState != global::Telephone.CallState.Idle && this.activeCallTo != null)
		{
			this.activeCallTo.RemoteHangUp();
		}
	}

	// Token: 0x060045B9 RID: 17849 RVA: 0x0019D5D0 File Offset: 0x0019B7D0
	public void UpdatePhoneName(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		string text = msg.read.String(256, false);
		if (text.Length > 30)
		{
			text = text.Substring(0, 30);
		}
		if (Interface.CallHook("OnPhoneNameUpdate", this, text, msg.player) != null)
		{
			return;
		}
		this.PhoneName = text;
		base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnPhoneNameUpdated", this, this.PhoneName, msg.player);
	}

	// Token: 0x060045BA RID: 17850 RVA: 0x0019D658 File Offset: 0x0019B858
	public void Server_RequestPhoneDirectory(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		int page = msg.read.Int32();
		using (PhoneDirectory phoneDirectory = Pool.Get<PhoneDirectory>())
		{
			global::TelephoneManager.GetPhoneDirectory(this.PhoneNumber, page, 12, phoneDirectory);
			base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ReceivePhoneDirectory"), phoneDirectory);
		}
	}

	// Token: 0x060045BB RID: 17851 RVA: 0x0019D6CC File Offset: 0x0019B8CC
	public void Server_AddSavedNumber(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		if (this.savedNumbers == null)
		{
			this.savedNumbers = Pool.Get<PhoneDirectory>();
		}
		if (this.savedNumbers.entries == null)
		{
			this.savedNumbers.entries = Pool.Get<List<PhoneDirectory.DirectoryEntry>>();
		}
		int num = msg.read.Int32();
		string text = msg.read.String(256, false);
		if (!this.IsSavedContactValid(text, num))
		{
			return;
		}
		if (this.savedNumbers.entries.Count >= 10)
		{
			return;
		}
		PhoneDirectory.DirectoryEntry directoryEntry = Pool.Get<PhoneDirectory.DirectoryEntry>();
		directoryEntry.phoneName = text;
		directoryEntry.phoneNumber = num;
		directoryEntry.ShouldPool = false;
		this.savedNumbers.ShouldPool = false;
		this.savedNumbers.entries.Add(directoryEntry);
		base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060045BC RID: 17852 RVA: 0x0019D7A0 File Offset: 0x0019B9A0
	public void Server_RemoveSavedNumber(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.currentPlayer)
		{
			return;
		}
		uint number = msg.read.UInt32();
		if (this.savedNumbers.entries.RemoveAll((PhoneDirectory.DirectoryEntry p) => (long)p.phoneNumber == (long)((ulong)number)) > 0)
		{
			base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060045BD RID: 17853 RVA: 0x0019D804 File Offset: 0x0019BA04
	public string GetDirectoryName()
	{
		return this.PhoneName;
	}

	// Token: 0x060045BE RID: 17854 RVA: 0x0019D80C File Offset: 0x0019BA0C
	public void WatchForDisconnects()
	{
		bool flag = false;
		if (this.currentPlayer != null)
		{
			if (this.currentPlayer.IsSleeping())
			{
				flag = true;
			}
			if (this.currentPlayer.IsDead())
			{
				flag = true;
			}
			if (Vector3.Distance(base.transform.position, this.currentPlayer.transform.position) > 5f)
			{
				flag = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			this.ServerHangUp();
			this.ClearCurrentUser();
		}
	}

	// Token: 0x060045BF RID: 17855 RVA: 0x0019D884 File Offset: 0x0019BA84
	public void OnParentChanged(global::BaseEntity newParent)
	{
		if (newParent != null && newParent is global::BasePlayer)
		{
			global::TelephoneManager.RegisterTelephone(this, true);
			return;
		}
		global::TelephoneManager.DeregisterTelephone(this);
	}

	// Token: 0x060045C0 RID: 17856 RVA: 0x0019D8AC File Offset: 0x0019BAAC
	private bool HasVoicemailSlot()
	{
		return this.MaxVoicemailSlots > 0;
	}

	// Token: 0x060045C1 RID: 17857 RVA: 0x0019D8B8 File Offset: 0x0019BAB8
	public void ServerSendVoicemail(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		byte[] data = msg.read.BytesWithSize(10485760U, false);
		global::PhoneController telephone = global::TelephoneManager.GetTelephone(msg.read.Int32());
		if (telephone == null)
		{
			return;
		}
		if (!global::Cassette.IsOggValid(data, telephone.cachedCassette))
		{
			return;
		}
		telephone.SaveVoicemail(data, msg.player.displayName);
	}

	// Token: 0x060045C2 RID: 17858 RVA: 0x0019D924 File Offset: 0x0019BB24
	public void SaveVoicemail(byte[] data, string playerName)
	{
		uint audioId = global::FileStorage.server.Store(data, global::FileStorage.Type.ogg, base.baseEntity.net.ID, 0U);
		if (this.savedVoicemail == null)
		{
			this.savedVoicemail = Pool.Get<List<ProtoBuf.VoicemailEntry>>();
		}
		ProtoBuf.VoicemailEntry voicemailEntry = Pool.Get<ProtoBuf.VoicemailEntry>();
		voicemailEntry.audioId = audioId;
		voicemailEntry.timestamp = DateTime.Now.ToBinary();
		voicemailEntry.userName = playerName;
		voicemailEntry.ShouldPool = false;
		this.savedVoicemail.Add(voicemailEntry);
		while (this.savedVoicemail.Count > this.MaxVoicemailSlots)
		{
			global::FileStorage.server.Remove(this.savedVoicemail[0].audioId, global::FileStorage.Type.ogg, base.baseEntity.net.ID);
			this.savedVoicemail.RemoveAt(0);
		}
		base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060045C3 RID: 17859 RVA: 0x0019D9F8 File Offset: 0x0019BBF8
	public void ServerPlayVoicemail(global::BaseEntity.RPCMessage msg)
	{
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ClientToggleVoicemail"), 1, msg.read.UInt32());
	}

	// Token: 0x060045C4 RID: 17860 RVA: 0x0019DA1C File Offset: 0x0019BC1C
	public void ServerStopVoicemail(global::BaseEntity.RPCMessage msg)
	{
		base.baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ClientToggleVoicemail"), 0, 0);
	}

	// Token: 0x060045C5 RID: 17861 RVA: 0x0019DA38 File Offset: 0x0019BC38
	public void ServerDeleteVoicemail(global::BaseEntity.RPCMessage msg)
	{
		uint num = msg.read.UInt32();
		for (int i = 0; i < this.savedVoicemail.Count; i++)
		{
			if (this.savedVoicemail[i].audioId == num)
			{
				ProtoBuf.VoicemailEntry voicemailEntry = this.savedVoicemail[i];
				global::FileStorage.server.Remove(voicemailEntry.audioId, global::FileStorage.Type.ogg, base.baseEntity.net.ID);
				voicemailEntry.ShouldPool = true;
				Pool.Free<ProtoBuf.VoicemailEntry>(ref voicemailEntry);
				this.savedVoicemail.RemoveAt(i);
				base.baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				return;
			}
		}
	}

	// Token: 0x060045C6 RID: 17862 RVA: 0x0019DAD0 File Offset: 0x0019BCD0
	public void DeleteAllVoicemail()
	{
		if (this.savedVoicemail == null)
		{
			return;
		}
		foreach (ProtoBuf.VoicemailEntry voicemailEntry in this.savedVoicemail)
		{
			voicemailEntry.ShouldPool = true;
			global::FileStorage.server.Remove(voicemailEntry.audioId, global::FileStorage.Type.ogg, base.baseEntity.net.ID);
		}
		Pool.Free<ProtoBuf.VoicemailEntry>(ref this.savedVoicemail, false);
	}

	// Token: 0x040032B5 RID: 12981
	public int PhoneNumber;

	// Token: 0x040032B6 RID: 12982
	public string PhoneName;

	// Token: 0x040032B7 RID: 12983
	public bool CanModifyPhoneName = true;

	// Token: 0x040032B8 RID: 12984
	public bool CanSaveNumbers = true;

	// Token: 0x040032B9 RID: 12985
	public bool RequirePower = true;

	// Token: 0x040032BA RID: 12986
	public bool RequireParent;

	// Token: 0x040032BB RID: 12987
	public const float CallWaitingTime = 24f;

	// Token: 0x040032BC RID: 12988
	public bool AppendGridToName;

	// Token: 0x040032BD RID: 12989
	public bool IsMobile;

	// Token: 0x040032BE RID: 12990
	public bool CanSaveVoicemail;

	// Token: 0x040032BF RID: 12991
	public global::GameObjectRef PhoneDialog;

	// Token: 0x040032C0 RID: 12992
	public global::VoiceProcessor VProcessor;

	// Token: 0x040032C1 RID: 12993
	public global::PreloadedCassetteContent PreloadedContent;

	// Token: 0x040032C2 RID: 12994
	public global::SoundDefinition DialToneSfx;

	// Token: 0x040032C3 RID: 12995
	public global::SoundDefinition RingingSfx;

	// Token: 0x040032C4 RID: 12996
	public global::SoundDefinition ErrorSfx;

	// Token: 0x040032C5 RID: 12997
	public global::SoundDefinition CallIncomingWhileBusySfx;

	// Token: 0x040032C6 RID: 12998
	public global::SoundDefinition PickupHandsetSfx;

	// Token: 0x040032C7 RID: 12999
	public global::SoundDefinition PutDownHandsetSfx;

	// Token: 0x040032C8 RID: 13000
	public global::SoundDefinition FailedWrongNumber;

	// Token: 0x040032C9 RID: 13001
	public global::SoundDefinition FailedNoAnswer;

	// Token: 0x040032CA RID: 13002
	public global::SoundDefinition FailedNetworkBusy;

	// Token: 0x040032CB RID: 13003
	public global::SoundDefinition FailedEngaged;

	// Token: 0x040032CC RID: 13004
	public global::SoundDefinition FailedRemoteHangUp;

	// Token: 0x040032CD RID: 13005
	public global::SoundDefinition FailedSelfHangUp;

	// Token: 0x040032CE RID: 13006
	public Light RingingLight;

	// Token: 0x040032CF RID: 13007
	public float RingingLightFrequency = 0.4f;

	// Token: 0x040032D0 RID: 13008
	public AudioSource answeringMachineSound;

	// Token: 0x040032D1 RID: 13009
	public global::EntityRef currentPlayerRef;

	// Token: 0x040032D4 RID: 13012
	public List<ProtoBuf.VoicemailEntry> savedVoicemail;

	// Token: 0x040032D6 RID: 13014
	public global::PhoneController activeCallTo;
}
