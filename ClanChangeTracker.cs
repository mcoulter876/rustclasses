using System;
using System.Collections.Generic;
using CompanionServer;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Network;
using ProtoBuf;

// Token: 0x02000A56 RID: 2646
public class ClanChangeTracker : IClanChangeSink
{
	// Token: 0x060053CB RID: 21451 RVA: 0x001DF674 File Offset: 0x001DD874
	public ClanChangeTracker(global::ClanManager clanManager)
	{
		this._clanManager = clanManager;
	}

	// Token: 0x060053CC RID: 21452 RVA: 0x001DF6C8 File Offset: 0x001DD8C8
	public void HandleEvents()
	{
		List<global::ClanChangeTracker.ClanChangedEvent> clanChangedEvents = this._clanChangedEvents;
		lock (clanChangedEvents)
		{
			foreach (global::ClanChangeTracker.ClanChangedEvent clanChangedEvent in this._clanChangedEvents)
			{
				this.HandleClanChanged(clanChangedEvent);
			}
			this._clanChangedEvents.Clear();
		}
		List<global::ClanChangeTracker.ClanDisbandedEvent> clanDisbandedEvents = this._clanDisbandedEvents;
		lock (clanDisbandedEvents)
		{
			foreach (global::ClanChangeTracker.ClanDisbandedEvent clanDisbandedEvent in this._clanDisbandedEvents)
			{
				this.HandleClanDisbanded(clanDisbandedEvent);
			}
			this._clanDisbandedEvents.Clear();
		}
		List<global::ClanChangeTracker.InvitationCreatedEvent> invitationCreatedEvents = this._invitationCreatedEvents;
		lock (invitationCreatedEvents)
		{
			foreach (global::ClanChangeTracker.InvitationCreatedEvent invitationCreatedEvent in this._invitationCreatedEvents)
			{
				this.HandleInvitationCreated(invitationCreatedEvent);
			}
			this._invitationCreatedEvents.Clear();
		}
		List<global::ClanChangeTracker.MembershipChangedEvent> membershipChangedEvents = this._membershipChangedEvents;
		lock (membershipChangedEvents)
		{
			foreach (global::ClanChangeTracker.MembershipChangedEvent membershipChangedEvent in this._membershipChangedEvents)
			{
				this.HandleMembershipChanged(membershipChangedEvent);
			}
			this._membershipChangedEvents.Clear();
		}
		List<global::ClanChangeTracker.ChatMessageEvent> chatMessageEvents = this._chatMessageEvents;
		lock (chatMessageEvents)
		{
			foreach (global::ClanChangeTracker.ChatMessageEvent chatMessageEvent in this._chatMessageEvents)
			{
				this.HandleChatMessageEvent(chatMessageEvent);
			}
			this._chatMessageEvents.Clear();
		}
	}

	// Token: 0x060053CD RID: 21453 RVA: 0x001DF940 File Offset: 0x001DDB40
	private void HandleClanChanged(in global::ClanChangeTracker.ClanChangedEvent data)
	{
		IClan clan;
		if (this._clanManager.Backend.TryGet(data.ClanId, out clan))
		{
			this._clanManager.SendClanChanged(clan);
			AppBroadcast appBroadcast = Facepunch.Pool.Get<AppBroadcast>();
			appBroadcast.clanChanged = Facepunch.Pool.Get<AppClanChanged>();
			appBroadcast.clanChanged.clanInfo = clan.ToProto();
			CompanionServer.Server.Broadcast(new CompanionServer.ClanTarget(data.ClanId), appBroadcast);
		}
		if (data.DataSources.HasFlag(ClanDataSource.Members))
		{
			this._clanManager.ClanMemberConnectionsChanged(data.ClanId);
		}
	}

	// Token: 0x060053CE RID: 21454 RVA: 0x001DF9D0 File Offset: 0x001DDBD0
	private void HandleClanDisbanded(in global::ClanChangeTracker.ClanDisbandedEvent data)
	{
	}

	// Token: 0x060053CF RID: 21455 RVA: 0x001DF9D4 File Offset: 0x001DDBD4
	private void HandleInvitationCreated(in global::ClanChangeTracker.InvitationCreatedEvent data)
	{
		this._clanManager.SendClanInvitation(data.SteamId, data.ClanId);
	}

	// Token: 0x060053D0 RID: 21456 RVA: 0x001DF9F0 File Offset: 0x001DDBF0
	private void HandleMembershipChanged(in global::ClanChangeTracker.MembershipChangedEvent data)
	{
		global::BasePlayer basePlayer = global::BasePlayer.FindByID(data.SteamId);
		if (basePlayer == null)
		{
			basePlayer = global::BasePlayer.FindSleeping(data.SteamId);
		}
		if (basePlayer != null)
		{
			basePlayer.clanId = data.ClanId;
			basePlayer.SendNetworkUpdateImmediate();
			if (basePlayer.IsConnected)
			{
				this._clanManager.ClientRPC(global::RpcTarget.Player("Client_CurrentClanChanged", basePlayer));
			}
			IClan serverClan;
			if (this._clanManager.Backend.TryGet(basePlayer.clanId, out serverClan))
			{
				basePlayer.serverClan = serverClan;
				return;
			}
			basePlayer.LoadClanInfo();
		}
	}

	// Token: 0x060053D1 RID: 21457 RVA: 0x001DFA80 File Offset: 0x001DDC80
	private void HandleChatMessageEvent(in global::ClanChangeTracker.ChatMessageEvent data)
	{
		List<Network.Connection> list;
		if (this._clanManager.TryGetClanMemberConnections(data.ClanId, out list) && list.Count > 0)
		{
			string nameColor = ConVar.Chat.GetNameColor(data.Message.SteamId, null);
			global::ConsoleNetwork.SendClientCommand(list, "chat.add2", new object[]
			{
				5,
				data.Message.SteamId,
				data.Message.Message,
				data.Message.Name,
				nameColor,
				1f
			});
		}
		AppBroadcast appBroadcast = Facepunch.Pool.Get<AppBroadcast>();
		appBroadcast.clanMessage = Facepunch.Pool.Get<AppNewClanMessage>();
		appBroadcast.clanMessage.clanId = data.ClanId;
		appBroadcast.clanMessage.message = Facepunch.Pool.Get<AppClanMessage>();
		appBroadcast.clanMessage.message.steamId = data.Message.SteamId;
		appBroadcast.clanMessage.message.name = data.Message.Name;
		appBroadcast.clanMessage.message.message = data.Message.Message;
		appBroadcast.clanMessage.message.time = data.Message.Time;
		CompanionServer.Server.Broadcast(new CompanionServer.ClanTarget(data.ClanId), appBroadcast);
	}

	// Token: 0x060053D2 RID: 21458 RVA: 0x001DFBC8 File Offset: 0x001DDDC8
	public void ClanChanged(long clanId, ClanDataSource dataSources)
	{
		List<global::ClanChangeTracker.ClanChangedEvent> clanChangedEvents = this._clanChangedEvents;
		lock (clanChangedEvents)
		{
			int num = this._clanChangedEvents.FindIndexWith((global::ClanChangeTracker.ClanChangedEvent e) => e.ClanId, clanId, null);
			if (num < 0)
			{
				this._clanChangedEvents.Add(new global::ClanChangeTracker.ClanChangedEvent
				{
					ClanId = clanId,
					DataSources = dataSources
				});
			}
			else
			{
				global::ClanChangeTracker.ClanChangedEvent value = this._clanChangedEvents[num];
				value.DataSources |= dataSources;
				this._clanChangedEvents[num] = value;
			}
		}
	}

	// Token: 0x060053D3 RID: 21459 RVA: 0x001DFC84 File Offset: 0x001DDE84
	public void ClanDisbanded(long clanId)
	{
		List<global::ClanChangeTracker.ClanDisbandedEvent> clanDisbandedEvents = this._clanDisbandedEvents;
		lock (clanDisbandedEvents)
		{
			this._clanDisbandedEvents.Add(new global::ClanChangeTracker.ClanDisbandedEvent
			{
				ClanId = clanId
			});
		}
	}

	// Token: 0x060053D4 RID: 21460 RVA: 0x001DFCDC File Offset: 0x001DDEDC
	public void InvitationCreated(ulong steamId, long clanId)
	{
		List<global::ClanChangeTracker.InvitationCreatedEvent> invitationCreatedEvents = this._invitationCreatedEvents;
		lock (invitationCreatedEvents)
		{
			this._invitationCreatedEvents.Add(new global::ClanChangeTracker.InvitationCreatedEvent
			{
				SteamId = steamId,
				ClanId = clanId
			});
		}
	}

	// Token: 0x060053D5 RID: 21461 RVA: 0x001DFD3C File Offset: 0x001DDF3C
	public void MembershipChanged(ulong steamId, long? clanId)
	{
		List<global::ClanChangeTracker.MembershipChangedEvent> membershipChangedEvents = this._membershipChangedEvents;
		lock (membershipChangedEvents)
		{
			this._membershipChangedEvents.Add(new global::ClanChangeTracker.MembershipChangedEvent
			{
				SteamId = steamId,
				ClanId = clanId.GetValueOrDefault()
			});
		}
	}

	// Token: 0x060053D6 RID: 21462 RVA: 0x001DFDA0 File Offset: 0x001DDFA0
	public void ClanChatMessage(long clanId, ClanChatEntry entry)
	{
		List<global::ClanChangeTracker.ChatMessageEvent> chatMessageEvents = this._chatMessageEvents;
		lock (chatMessageEvents)
		{
			global::ClanChangeTracker.ChatMessageEvent item = new global::ClanChangeTracker.ChatMessageEvent
			{
				ClanId = clanId,
				Message = entry
			};
			int num = this._chatMessageEvents.BinarySearch(item, global::ClanChangeTracker.ChatMessageEventComparer.Instance);
			this._chatMessageEvents.Insert((num >= 0) ? num : (~num), item);
		}
	}

	// Token: 0x04004173 RID: 16755
	private readonly global::ClanManager _clanManager;

	// Token: 0x04004174 RID: 16756
	private readonly List<global::ClanChangeTracker.ClanChangedEvent> _clanChangedEvents = new List<global::ClanChangeTracker.ClanChangedEvent>();

	// Token: 0x04004175 RID: 16757
	private readonly List<global::ClanChangeTracker.ClanDisbandedEvent> _clanDisbandedEvents = new List<global::ClanChangeTracker.ClanDisbandedEvent>();

	// Token: 0x04004176 RID: 16758
	private readonly List<global::ClanChangeTracker.InvitationCreatedEvent> _invitationCreatedEvents = new List<global::ClanChangeTracker.InvitationCreatedEvent>();

	// Token: 0x04004177 RID: 16759
	private readonly List<global::ClanChangeTracker.MembershipChangedEvent> _membershipChangedEvents = new List<global::ClanChangeTracker.MembershipChangedEvent>();

	// Token: 0x04004178 RID: 16760
	private readonly List<global::ClanChangeTracker.ChatMessageEvent> _chatMessageEvents = new List<global::ClanChangeTracker.ChatMessageEvent>();

	// Token: 0x02000A57 RID: 2647
	private struct ClanChangedEvent
	{
		// Token: 0x04004179 RID: 16761
		public long ClanId;

		// Token: 0x0400417A RID: 16762
		public ClanDataSource DataSources;
	}

	// Token: 0x02000A58 RID: 2648
	private struct ClanDisbandedEvent
	{
		// Token: 0x0400417B RID: 16763
		public long ClanId;
	}

	// Token: 0x02000A59 RID: 2649
	private struct InvitationCreatedEvent
	{
		// Token: 0x0400417C RID: 16764
		public ulong SteamId;

		// Token: 0x0400417D RID: 16765
		public long ClanId;
	}

	// Token: 0x02000A5A RID: 2650
	private struct MembershipChangedEvent
	{
		// Token: 0x0400417E RID: 16766
		public ulong SteamId;

		// Token: 0x0400417F RID: 16767
		public long ClanId;
	}

	// Token: 0x02000A5B RID: 2651
	private struct ChatMessageEvent
	{
		// Token: 0x04004180 RID: 16768
		public long ClanId;

		// Token: 0x04004181 RID: 16769
		public ClanChatEntry Message;
	}

	// Token: 0x02000A5C RID: 2652
	private class ChatMessageEventComparer : IComparer<global::ClanChangeTracker.ChatMessageEvent>
	{
		// Token: 0x060053D7 RID: 21463 RVA: 0x001DFE1C File Offset: 0x001DE01C
		public int Compare(global::ClanChangeTracker.ChatMessageEvent x, global::ClanChangeTracker.ChatMessageEvent y)
		{
			return x.Message.Time.CompareTo(y.Message.Time);
		}

		// Token: 0x04004182 RID: 16770
		public static readonly global::ClanChangeTracker.ChatMessageEventComparer Instance = new global::ClanChangeTracker.ChatMessageEventComparer();
	}
}
