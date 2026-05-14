using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Facepunch.Extend;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using UnityEngine;

// Token: 0x02000F5F RID: 3935
public class NexusClanWrapper : IClan
{
	// Token: 0x17000814 RID: 2068
	// (get) Token: 0x06006783 RID: 26499 RVA: 0x002576AC File Offset: 0x002558AC
	public long ClanId
	{
		get
		{
			return this.Internal.ClanId;
		}
	}

	// Token: 0x17000815 RID: 2069
	// (get) Token: 0x06006784 RID: 26500 RVA: 0x002576BC File Offset: 0x002558BC
	public string Name
	{
		get
		{
			return this.Internal.Name;
		}
	}

	// Token: 0x17000816 RID: 2070
	// (get) Token: 0x06006785 RID: 26501 RVA: 0x002576CC File Offset: 0x002558CC
	public long Created
	{
		get
		{
			return this.Internal.Created;
		}
	}

	// Token: 0x17000817 RID: 2071
	// (get) Token: 0x06006786 RID: 26502 RVA: 0x002576DC File Offset: 0x002558DC
	public ulong Creator
	{
		get
		{
			return global::NexusClanUtil.GetSteamId(this.Internal.Creator);
		}
	}

	// Token: 0x17000818 RID: 2072
	// (get) Token: 0x06006787 RID: 26503 RVA: 0x002576F0 File Offset: 0x002558F0
	// (set) Token: 0x06006788 RID: 26504 RVA: 0x002576F8 File Offset: 0x002558F8
	public string Motd { get; private set; }

	// Token: 0x17000819 RID: 2073
	// (get) Token: 0x06006789 RID: 26505 RVA: 0x00257704 File Offset: 0x00255904
	// (set) Token: 0x0600678A RID: 26506 RVA: 0x0025770C File Offset: 0x0025590C
	public long MotdTimestamp { get; private set; }

	// Token: 0x1700081A RID: 2074
	// (get) Token: 0x0600678B RID: 26507 RVA: 0x00257718 File Offset: 0x00255918
	// (set) Token: 0x0600678C RID: 26508 RVA: 0x00257720 File Offset: 0x00255920
	public ulong MotdAuthor { get; private set; }

	// Token: 0x1700081B RID: 2075
	// (get) Token: 0x0600678D RID: 26509 RVA: 0x0025772C File Offset: 0x0025592C
	// (set) Token: 0x0600678E RID: 26510 RVA: 0x00257734 File Offset: 0x00255934
	public byte[] Logo { get; private set; }

	// Token: 0x1700081C RID: 2076
	// (get) Token: 0x0600678F RID: 26511 RVA: 0x00257740 File Offset: 0x00255940
	// (set) Token: 0x06006790 RID: 26512 RVA: 0x00257748 File Offset: 0x00255948
	public Color32 Color { get; private set; }

	// Token: 0x1700081D RID: 2077
	// (get) Token: 0x06006791 RID: 26513 RVA: 0x00257754 File Offset: 0x00255954
	public long Score
	{
		get
		{
			return this.Internal.Score;
		}
	}

	// Token: 0x1700081E RID: 2078
	// (get) Token: 0x06006792 RID: 26514 RVA: 0x00257764 File Offset: 0x00255964
	public IReadOnlyList<global::ClanRole> Roles
	{
		get
		{
			return this._roles;
		}
	}

	// Token: 0x1700081F RID: 2079
	// (get) Token: 0x06006793 RID: 26515 RVA: 0x0025776C File Offset: 0x0025596C
	public IReadOnlyList<global::ClanMember> Members
	{
		get
		{
			return this._members;
		}
	}

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x06006794 RID: 26516 RVA: 0x00257774 File Offset: 0x00255974
	// (set) Token: 0x06006795 RID: 26517 RVA: 0x0025777C File Offset: 0x0025597C
	public int MaxMemberCount { get; private set; }

	// Token: 0x17000821 RID: 2081
	// (get) Token: 0x06006796 RID: 26518 RVA: 0x00257788 File Offset: 0x00255988
	public IReadOnlyList<global::ClanInvite> Invites
	{
		get
		{
			return this._invites;
		}
	}

	// Token: 0x06006797 RID: 26519 RVA: 0x00257790 File Offset: 0x00255990
	public NexusClanWrapper(NexusClan clan, global::NexusClanChatCollector chatCollector)
	{
		if (clan == null)
		{
			throw new ArgumentNullException("clan");
		}
		this.Internal = clan;
		if (chatCollector == null)
		{
			throw new ArgumentNullException("chatCollector");
		}
		this._chatCollector = chatCollector;
		this._roles = new List<global::ClanRole>();
		this._members = new List<global::ClanMember>();
		this._invites = new List<global::ClanInvite>();
		this._chatHistory = new List<ClanChatEntry>(20);
		this._sinceLastRefresh = 0f;
		this.UpdateValuesInternal();
	}

	// Token: 0x06006798 RID: 26520 RVA: 0x00257814 File Offset: 0x00255A14
	public void UpdateValuesInternal()
	{
		string motd;
		long motdTimestamp;
		ulong motdAuthor;
		this.Internal.GetMotd(out motd, out motdTimestamp, out motdAuthor);
		this.Motd = motd;
		this.MotdTimestamp = motdTimestamp;
		this.MotdAuthor = motdAuthor;
		byte[] logo;
		Color32 color;
		this.Internal.GetBanner(out logo, out color);
		this.Logo = logo;
		this.Color = color;
		this._roles.Resize(this.Internal.Roles.Count);
		for (int i = 0; i < this._roles.Count; i++)
		{
			this._roles[i] = this.Internal.Roles[i].ToClanRole();
		}
		this._members.Resize(this.Internal.Members.Count);
		for (int j = 0; j < this._members.Count; j++)
		{
			this._members[j] = this.Internal.Members[j].ToClanMember();
		}
		this.MaxMemberCount = this.Internal.MaxMemberCount;
		this._invites.Resize(this.Internal.Invites.Count);
		for (int k = 0; k < this._invites.Count; k++)
		{
			this._invites[k] = this.Internal.Invites[k].ToClanInvite();
		}
	}

	// Token: 0x06006799 RID: 26521 RVA: 0x00257984 File Offset: 0x00255B84
	public ValueTask RefreshIfStale()
	{
		global::NexusClanWrapper.<RefreshIfStale>d__50 <RefreshIfStale>d__;
		<RefreshIfStale>d__.<>t__builder = AsyncValueTaskMethodBuilder.Create();
		<RefreshIfStale>d__.<>4__this = this;
		<RefreshIfStale>d__.<>1__state = -1;
		<RefreshIfStale>d__.<>t__builder.Start<global::NexusClanWrapper.<RefreshIfStale>d__50>(ref <RefreshIfStale>d__);
		return <RefreshIfStale>d__.<>t__builder.Task;
	}

	// Token: 0x0600679A RID: 26522 RVA: 0x002579C8 File Offset: 0x00255BC8
	public ValueTask<ClanValueResult<ClanLogs>> GetLogs(int limit, ulong bySteamId)
	{
		global::NexusClanWrapper.<GetLogs>d__51 <GetLogs>d__;
		<GetLogs>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<ClanLogs>>.Create();
		<GetLogs>d__.<>4__this = this;
		<GetLogs>d__.limit = limit;
		<GetLogs>d__.bySteamId = bySteamId;
		<GetLogs>d__.<>1__state = -1;
		<GetLogs>d__.<>t__builder.Start<global::NexusClanWrapper.<GetLogs>d__51>(ref <GetLogs>d__);
		return <GetLogs>d__.<>t__builder.Task;
	}

	// Token: 0x0600679B RID: 26523 RVA: 0x00257A1C File Offset: 0x00255C1C
	public ValueTask<ClanResult> UpdateLastSeen(ulong steamId)
	{
		global::NexusClanWrapper.<UpdateLastSeen>d__52 <UpdateLastSeen>d__;
		<UpdateLastSeen>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<UpdateLastSeen>d__.<>4__this = this;
		<UpdateLastSeen>d__.steamId = steamId;
		<UpdateLastSeen>d__.<>1__state = -1;
		<UpdateLastSeen>d__.<>t__builder.Start<global::NexusClanWrapper.<UpdateLastSeen>d__52>(ref <UpdateLastSeen>d__);
		return <UpdateLastSeen>d__.<>t__builder.Task;
	}

	// Token: 0x0600679C RID: 26524 RVA: 0x00257A68 File Offset: 0x00255C68
	public ValueTask<ClanResult> SetMotd(string newMotd, ulong bySteamId)
	{
		global::NexusClanWrapper.<SetMotd>d__53 <SetMotd>d__;
		<SetMotd>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SetMotd>d__.<>4__this = this;
		<SetMotd>d__.newMotd = newMotd;
		<SetMotd>d__.bySteamId = bySteamId;
		<SetMotd>d__.<>1__state = -1;
		<SetMotd>d__.<>t__builder.Start<global::NexusClanWrapper.<SetMotd>d__53>(ref <SetMotd>d__);
		return <SetMotd>d__.<>t__builder.Task;
	}

	// Token: 0x0600679D RID: 26525 RVA: 0x00257ABC File Offset: 0x00255CBC
	public ValueTask<ClanResult> SetLogo(byte[] newLogo, ulong bySteamId)
	{
		global::NexusClanWrapper.<SetLogo>d__54 <SetLogo>d__;
		<SetLogo>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SetLogo>d__.<>4__this = this;
		<SetLogo>d__.newLogo = newLogo;
		<SetLogo>d__.bySteamId = bySteamId;
		<SetLogo>d__.<>1__state = -1;
		<SetLogo>d__.<>t__builder.Start<global::NexusClanWrapper.<SetLogo>d__54>(ref <SetLogo>d__);
		return <SetLogo>d__.<>t__builder.Task;
	}

	// Token: 0x0600679E RID: 26526 RVA: 0x00257B10 File Offset: 0x00255D10
	public ValueTask<ClanResult> SetColor(Color32 newColor, ulong bySteamId)
	{
		global::NexusClanWrapper.<SetColor>d__55 <SetColor>d__;
		<SetColor>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SetColor>d__.<>4__this = this;
		<SetColor>d__.newColor = newColor;
		<SetColor>d__.bySteamId = bySteamId;
		<SetColor>d__.<>1__state = -1;
		<SetColor>d__.<>t__builder.Start<global::NexusClanWrapper.<SetColor>d__55>(ref <SetColor>d__);
		return <SetColor>d__.<>t__builder.Task;
	}

	// Token: 0x0600679F RID: 26527 RVA: 0x00257B64 File Offset: 0x00255D64
	public ValueTask<ClanResult> Invite(ulong steamId, ulong bySteamId)
	{
		global::NexusClanWrapper.<Invite>d__56 <Invite>d__;
		<Invite>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<Invite>d__.<>4__this = this;
		<Invite>d__.steamId = steamId;
		<Invite>d__.bySteamId = bySteamId;
		<Invite>d__.<>1__state = -1;
		<Invite>d__.<>t__builder.Start<global::NexusClanWrapper.<Invite>d__56>(ref <Invite>d__);
		return <Invite>d__.<>t__builder.Task;
	}

	// Token: 0x060067A0 RID: 26528 RVA: 0x00257BB8 File Offset: 0x00255DB8
	public ValueTask<ClanResult> CancelInvite(ulong steamId, ulong bySteamId)
	{
		global::NexusClanWrapper.<CancelInvite>d__57 <CancelInvite>d__;
		<CancelInvite>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<CancelInvite>d__.<>4__this = this;
		<CancelInvite>d__.steamId = steamId;
		<CancelInvite>d__.bySteamId = bySteamId;
		<CancelInvite>d__.<>1__state = -1;
		<CancelInvite>d__.<>t__builder.Start<global::NexusClanWrapper.<CancelInvite>d__57>(ref <CancelInvite>d__);
		return <CancelInvite>d__.<>t__builder.Task;
	}

	// Token: 0x060067A1 RID: 26529 RVA: 0x00257C0C File Offset: 0x00255E0C
	public ValueTask<ClanResult> AcceptInvite(ulong steamId)
	{
		global::NexusClanWrapper.<AcceptInvite>d__58 <AcceptInvite>d__;
		<AcceptInvite>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<AcceptInvite>d__.<>4__this = this;
		<AcceptInvite>d__.steamId = steamId;
		<AcceptInvite>d__.<>1__state = -1;
		<AcceptInvite>d__.<>t__builder.Start<global::NexusClanWrapper.<AcceptInvite>d__58>(ref <AcceptInvite>d__);
		return <AcceptInvite>d__.<>t__builder.Task;
	}

	// Token: 0x060067A2 RID: 26530 RVA: 0x00257C58 File Offset: 0x00255E58
	public ValueTask<ClanResult> Kick(ulong steamId, ulong bySteamId)
	{
		global::NexusClanWrapper.<Kick>d__59 <Kick>d__;
		<Kick>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<Kick>d__.<>4__this = this;
		<Kick>d__.steamId = steamId;
		<Kick>d__.bySteamId = bySteamId;
		<Kick>d__.<>1__state = -1;
		<Kick>d__.<>t__builder.Start<global::NexusClanWrapper.<Kick>d__59>(ref <Kick>d__);
		return <Kick>d__.<>t__builder.Task;
	}

	// Token: 0x060067A3 RID: 26531 RVA: 0x00257CAC File Offset: 0x00255EAC
	public ValueTask<ClanResult> SetPlayerRole(ulong steamId, int newRoleId, ulong bySteamId)
	{
		global::NexusClanWrapper.<SetPlayerRole>d__60 <SetPlayerRole>d__;
		<SetPlayerRole>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SetPlayerRole>d__.<>4__this = this;
		<SetPlayerRole>d__.steamId = steamId;
		<SetPlayerRole>d__.newRoleId = newRoleId;
		<SetPlayerRole>d__.bySteamId = bySteamId;
		<SetPlayerRole>d__.<>1__state = -1;
		<SetPlayerRole>d__.<>t__builder.Start<global::NexusClanWrapper.<SetPlayerRole>d__60>(ref <SetPlayerRole>d__);
		return <SetPlayerRole>d__.<>t__builder.Task;
	}

	// Token: 0x060067A4 RID: 26532 RVA: 0x00257D08 File Offset: 0x00255F08
	public ValueTask<ClanResult> SetPlayerNotes(ulong steamId, string notes, ulong bySteamId)
	{
		global::NexusClanWrapper.<SetPlayerNotes>d__61 <SetPlayerNotes>d__;
		<SetPlayerNotes>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SetPlayerNotes>d__.<>4__this = this;
		<SetPlayerNotes>d__.steamId = steamId;
		<SetPlayerNotes>d__.notes = notes;
		<SetPlayerNotes>d__.bySteamId = bySteamId;
		<SetPlayerNotes>d__.<>1__state = -1;
		<SetPlayerNotes>d__.<>t__builder.Start<global::NexusClanWrapper.<SetPlayerNotes>d__61>(ref <SetPlayerNotes>d__);
		return <SetPlayerNotes>d__.<>t__builder.Task;
	}

	// Token: 0x060067A5 RID: 26533 RVA: 0x00257D64 File Offset: 0x00255F64
	public ValueTask<ClanResult> CreateRole(global::ClanRole role, ulong bySteamId)
	{
		global::NexusClanWrapper.<CreateRole>d__62 <CreateRole>d__;
		<CreateRole>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<CreateRole>d__.<>4__this = this;
		<CreateRole>d__.role = role;
		<CreateRole>d__.bySteamId = bySteamId;
		<CreateRole>d__.<>1__state = -1;
		<CreateRole>d__.<>t__builder.Start<global::NexusClanWrapper.<CreateRole>d__62>(ref <CreateRole>d__);
		return <CreateRole>d__.<>t__builder.Task;
	}

	// Token: 0x060067A6 RID: 26534 RVA: 0x00257DB8 File Offset: 0x00255FB8
	public ValueTask<ClanResult> UpdateRole(global::ClanRole role, ulong bySteamId)
	{
		global::NexusClanWrapper.<UpdateRole>d__63 <UpdateRole>d__;
		<UpdateRole>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<UpdateRole>d__.<>4__this = this;
		<UpdateRole>d__.role = role;
		<UpdateRole>d__.bySteamId = bySteamId;
		<UpdateRole>d__.<>1__state = -1;
		<UpdateRole>d__.<>t__builder.Start<global::NexusClanWrapper.<UpdateRole>d__63>(ref <UpdateRole>d__);
		return <UpdateRole>d__.<>t__builder.Task;
	}

	// Token: 0x060067A7 RID: 26535 RVA: 0x00257E0C File Offset: 0x0025600C
	public ValueTask<ClanResult> SwapRoleRanks(int roleIdA, int roleIdB, ulong bySteamId)
	{
		global::NexusClanWrapper.<SwapRoleRanks>d__64 <SwapRoleRanks>d__;
		<SwapRoleRanks>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<SwapRoleRanks>d__.<>4__this = this;
		<SwapRoleRanks>d__.roleIdA = roleIdA;
		<SwapRoleRanks>d__.roleIdB = roleIdB;
		<SwapRoleRanks>d__.bySteamId = bySteamId;
		<SwapRoleRanks>d__.<>1__state = -1;
		<SwapRoleRanks>d__.<>t__builder.Start<global::NexusClanWrapper.<SwapRoleRanks>d__64>(ref <SwapRoleRanks>d__);
		return <SwapRoleRanks>d__.<>t__builder.Task;
	}

	// Token: 0x060067A8 RID: 26536 RVA: 0x00257E68 File Offset: 0x00256068
	public ValueTask<ClanResult> DeleteRole(int roleId, ulong bySteamId)
	{
		global::NexusClanWrapper.<DeleteRole>d__65 <DeleteRole>d__;
		<DeleteRole>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<DeleteRole>d__.<>4__this = this;
		<DeleteRole>d__.roleId = roleId;
		<DeleteRole>d__.bySteamId = bySteamId;
		<DeleteRole>d__.<>1__state = -1;
		<DeleteRole>d__.<>t__builder.Start<global::NexusClanWrapper.<DeleteRole>d__65>(ref <DeleteRole>d__);
		return <DeleteRole>d__.<>t__builder.Task;
	}

	// Token: 0x060067A9 RID: 26537 RVA: 0x00257EBC File Offset: 0x002560BC
	public ValueTask<ClanResult> Disband(ulong bySteamId)
	{
		global::NexusClanWrapper.<Disband>d__66 <Disband>d__;
		<Disband>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanResult>.Create();
		<Disband>d__.<>4__this = this;
		<Disband>d__.bySteamId = bySteamId;
		<Disband>d__.<>1__state = -1;
		<Disband>d__.<>t__builder.Start<global::NexusClanWrapper.<Disband>d__66>(ref <Disband>d__);
		return <Disband>d__.<>t__builder.Task;
	}

	// Token: 0x060067AA RID: 26538 RVA: 0x00257F08 File Offset: 0x00256108
	public ValueTask<ClanValueResult<ClanScoreEvents>> GetScoreEvents(int limit, ulong bySteamId)
	{
		global::NexusClanWrapper.<GetScoreEvents>d__67 <GetScoreEvents>d__;
		<GetScoreEvents>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<ClanScoreEvents>>.Create();
		<GetScoreEvents>d__.<>4__this = this;
		<GetScoreEvents>d__.limit = limit;
		<GetScoreEvents>d__.bySteamId = bySteamId;
		<GetScoreEvents>d__.<>1__state = -1;
		<GetScoreEvents>d__.<>t__builder.Start<global::NexusClanWrapper.<GetScoreEvents>d__67>(ref <GetScoreEvents>d__);
		return <GetScoreEvents>d__.<>t__builder.Task;
	}

	// Token: 0x060067AB RID: 26539 RVA: 0x00257F5C File Offset: 0x0025615C
	public ValueTask<ClanResult> AddScoreEvent(ClanScoreEvent scoreEvent)
	{
		this.Internal.AddScoreEvent(new NewClanScoreEventEntry
		{
			Type = (int)scoreEvent.Type,
			Score = scoreEvent.Score,
			Multiplier = scoreEvent.Multiplier,
			PlayerId = global::NexusClanUtil.GetPlayerId(scoreEvent.SteamId),
			OtherPlayerId = global::NexusClanUtil.GetPlayerId(scoreEvent.OtherSteamId),
			OtherClanId = scoreEvent.OtherClanId,
			Arg1 = scoreEvent.Arg1,
			Arg2 = scoreEvent.Arg2
		});
		return new ValueTask<ClanResult>(ClanResult.Success);
	}

	// Token: 0x060067AC RID: 26540 RVA: 0x00257FF8 File Offset: 0x002561F8
	public ValueTask<ClanValueResult<ClanChatScrollback>> GetChatScrollback()
	{
		List<ClanChatEntry> chatHistory = this._chatHistory;
		ValueTask<ClanValueResult<ClanChatScrollback>> result;
		lock (chatHistory)
		{
			result = new ValueTask<ClanValueResult<ClanChatScrollback>>(new ClanChatScrollback
			{
				ClanId = this.ClanId,
				Entries = this._chatHistory.ToList<ClanChatEntry>()
			});
		}
		return result;
	}

	// Token: 0x060067AD RID: 26541 RVA: 0x00258068 File Offset: 0x00256268
	public ValueTask<ClanResult> SendChatMessage(string name, string message, ulong bySteamId)
	{
		if (this._members.TryFindWith((global::ClanMember m) => m.SteamId, bySteamId, null) == null)
		{
			return new ValueTask<ClanResult>(ClanResult.Fail);
		}
		string message2;
		if (!ClanValidator.ValidateChatMessage(message, out message2))
		{
			return new ValueTask<ClanResult>(ClanResult.InvalidText);
		}
		ClanChatEntry entry = new ClanChatEntry
		{
			SteamId = bySteamId,
			Name = name,
			Message = message2,
			Time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
		};
		this.AddScrollback(entry);
		this._chatCollector.OnClanChatMessage(this.ClanId, entry);
		return new ValueTask<ClanResult>(ClanResult.Success);
	}

	// Token: 0x060067AE RID: 26542 RVA: 0x0025811C File Offset: 0x0025631C
	public void AddScrollback(in ClanChatEntry entry)
	{
		List<ClanChatEntry> chatHistory = this._chatHistory;
		lock (chatHistory)
		{
			if (this._chatHistory.Count >= 20)
			{
				this._chatHistory.RemoveAt(0);
			}
			this._chatHistory.Add(entry);
		}
	}

	// Token: 0x060067AF RID: 26543 RVA: 0x00258184 File Offset: 0x00256384
	private bool CheckRole(ulong steamId, Func<global::ClanRole, bool> roleTest)
	{
		global::ClanMember? clanMember = this._members.TryFindWith((global::ClanMember m) => m.SteamId, steamId, null);
		if (clanMember == null)
		{
			return false;
		}
		global::ClanRole? clanRole = this._roles.TryFindWith((global::ClanRole r) => r.RoleId, clanMember.Value.RoleId, null);
		return clanRole != null && (clanRole.Value.Rank == 1 || roleTest(clanRole.Value));
	}

	// Token: 0x0400578D RID: 22413
	private const int MaxChatScrollback = 20;

	// Token: 0x04005794 RID: 22420
	public readonly NexusClan Internal;

	// Token: 0x04005795 RID: 22421
	private readonly global::NexusClanChatCollector _chatCollector;

	// Token: 0x04005796 RID: 22422
	private readonly List<global::ClanRole> _roles;

	// Token: 0x04005797 RID: 22423
	private readonly List<global::ClanMember> _members;

	// Token: 0x04005798 RID: 22424
	private readonly List<global::ClanInvite> _invites;

	// Token: 0x04005799 RID: 22425
	private readonly List<ClanChatEntry> _chatHistory;

	// Token: 0x0400579A RID: 22426
	private RealTimeSince _sinceLastRefresh;
}
