using System;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;

// Token: 0x02000F5C RID: 3932
public class NexusClanEventHandler : INexusClanEventListener
{
	// Token: 0x06006765 RID: 26469 RVA: 0x00256EEC File Offset: 0x002550EC
	public NexusClanEventHandler(global::NexusClanBackend backend, IClanChangeSink changeSink)
	{
		if (backend == null)
		{
			throw new ArgumentNullException("backend");
		}
		this._backend = backend;
		if (changeSink == null)
		{
			throw new ArgumentNullException("changeSink");
		}
		this._changeSink = changeSink;
	}

	// Token: 0x06006766 RID: 26470 RVA: 0x00256F20 File Offset: 0x00255120
	public void OnDisbanded(in ClanDisbandedEvent args)
	{
		IClanChangeSink changeSink = this._changeSink;
		ClanDisbandedEvent clanDisbandedEvent = args;
		changeSink.ClanDisbanded(clanDisbandedEvent.ClanId);
		clanDisbandedEvent = args;
		foreach (string playerId in clanDisbandedEvent.Members)
		{
			ulong steamId = global::NexusClanUtil.GetSteamId(playerId);
			this._changeSink.MembershipChanged(steamId, null);
		}
	}

	// Token: 0x06006767 RID: 26471 RVA: 0x00256FA8 File Offset: 0x002551A8
	public void OnInvitation(in ClanInvitedEvent args)
	{
		ClanInvitedEvent clanInvitedEvent = args;
		ulong steamId = global::NexusClanUtil.GetSteamId(clanInvitedEvent.PlayerId);
		IClanChangeSink changeSink = this._changeSink;
		ulong steamId2 = steamId;
		clanInvitedEvent = args;
		changeSink.InvitationCreated(steamId2, clanInvitedEvent.ClanId);
	}

	// Token: 0x06006768 RID: 26472 RVA: 0x00256FE4 File Offset: 0x002551E4
	public void OnJoined(in ClanJoinedEvent args)
	{
		ClanJoinedEvent clanJoinedEvent = args;
		ulong steamId = global::NexusClanUtil.GetSteamId(clanJoinedEvent.PlayerId);
		IClanChangeSink changeSink = this._changeSink;
		ulong steamId2 = steamId;
		clanJoinedEvent = args;
		changeSink.MembershipChanged(steamId2, new long?(clanJoinedEvent.ClanId));
	}

	// Token: 0x06006769 RID: 26473 RVA: 0x00257024 File Offset: 0x00255224
	public void OnKicked(in ClanKickedEvent args)
	{
		ClanKickedEvent clanKickedEvent = args;
		ulong steamId = global::NexusClanUtil.GetSteamId(clanKickedEvent.PlayerId);
		this._changeSink.MembershipChanged(steamId, null);
	}

	// Token: 0x0600676A RID: 26474 RVA: 0x0025705C File Offset: 0x0025525C
	public void OnChanged(in ClanChangedEvent args)
	{
		global::NexusClanBackend backend = this._backend;
		ClanChangedEvent clanChangedEvent = args;
		backend.UpdateWrapper(clanChangedEvent.ClanId);
		IClanChangeSink changeSink = this._changeSink;
		clanChangedEvent = args;
		changeSink.ClanChanged(clanChangedEvent.ClanId, ClanDataSource.All);
	}

	// Token: 0x0600676B RID: 26475 RVA: 0x0025709C File Offset: 0x0025529C
	public void OnUnload(in long clanId)
	{
		this._backend.RemoveWrapper(clanId);
	}

	// Token: 0x0600676C RID: 26476 RVA: 0x002570AC File Offset: 0x002552AC
	void INexusClanEventListener.OnDisbanded(in ClanDisbandedEvent args)
	{
		this.OnDisbanded(args);
	}

	// Token: 0x0600676D RID: 26477 RVA: 0x002570B8 File Offset: 0x002552B8
	void INexusClanEventListener.OnInvitation(in ClanInvitedEvent args)
	{
		this.OnInvitation(args);
	}

	// Token: 0x0600676E RID: 26478 RVA: 0x002570C4 File Offset: 0x002552C4
	void INexusClanEventListener.OnJoined(in ClanJoinedEvent args)
	{
		this.OnJoined(args);
	}

	// Token: 0x0600676F RID: 26479 RVA: 0x002570D0 File Offset: 0x002552D0
	void INexusClanEventListener.OnKicked(in ClanKickedEvent args)
	{
		this.OnKicked(args);
	}

	// Token: 0x06006770 RID: 26480 RVA: 0x002570DC File Offset: 0x002552DC
	void INexusClanEventListener.OnChanged(in ClanChangedEvent args)
	{
		this.OnChanged(args);
	}

	// Token: 0x06006771 RID: 26481 RVA: 0x002570E8 File Offset: 0x002552E8
	void INexusClanEventListener.OnUnload(in long clanId)
	{
		this.OnUnload(clanId);
	}

	// Token: 0x04005780 RID: 22400
	private readonly global::NexusClanBackend _backend;

	// Token: 0x04005781 RID: 22401
	private readonly IClanChangeSink _changeSink;
}
