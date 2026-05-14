using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ConVar;
using Facepunch;
using Facepunch.Nexus;
using ProtoBuf.Nexus;
using Rust;
using UnityEngine;

// Token: 0x02000F52 RID: 3922
public class NexusClanBackend : IClanBackend, IDisposable
{
	// Token: 0x0600673D RID: 26429 RVA: 0x002560D4 File Offset: 0x002542D4
	public NexusClanBackend()
	{
		this._clanWrappers = new Dictionary<long, global::NexusClanWrapper>();
	}

	// Token: 0x0600673E RID: 26430 RVA: 0x002560E8 File Offset: 0x002542E8
	public ValueTask Initialize(IClanChangeSink changeSink)
	{
		if (!global::NexusServer.Started)
		{
			throw new InvalidOperationException("Cannot use the Nexus clan backend when nexus is not enabled on this server!");
		}
		this._clanWrappers.Clear();
		this._changeSink = changeSink;
		this._chatCollector = new global::NexusClanChatCollector(changeSink);
		this._eventHandler = new global::NexusClanEventHandler(this, changeSink);
		this._client = global::NexusServer.ZoneClient;
		this._client.ClanEventListener = this._eventHandler;
		Rust.Global.Runner.StartCoroutine(this.BroadcastClanChatBatches());
		return default(ValueTask);
	}

	// Token: 0x0600673F RID: 26431 RVA: 0x00256168 File Offset: 0x00254368
	public void Dispose()
	{
		this._clanWrappers.Clear();
		this._changeSink = null;
		this._chatCollector = null;
		this._eventHandler = null;
		NexusZoneClient client = this._client;
		if (((client != null) ? client.ClanEventListener : null) != null)
		{
			this._client.ClanEventListener = null;
		}
		this._client = null;
	}

	// Token: 0x06006740 RID: 26432 RVA: 0x002561BC File Offset: 0x002543BC
	public ValueTask<ClanValueResult<IClan>> Get(long clanId)
	{
		global::NexusClanBackend.<Get>d__8 <Get>d__;
		<Get>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<IClan>>.Create();
		<Get>d__.<>4__this = this;
		<Get>d__.clanId = clanId;
		<Get>d__.<>1__state = -1;
		<Get>d__.<>t__builder.Start<global::NexusClanBackend.<Get>d__8>(ref <Get>d__);
		return <Get>d__.<>t__builder.Task;
	}

	// Token: 0x06006741 RID: 26433 RVA: 0x00256208 File Offset: 0x00254408
	public bool TryGet(long clanId, out IClan clan)
	{
		NexusClan clan2;
		if (!this._client.TryGetClan(clanId, out clan2))
		{
			clan = null;
			return false;
		}
		clan = this.Wrap(clan2);
		return true;
	}

	// Token: 0x06006742 RID: 26434 RVA: 0x00256234 File Offset: 0x00254434
	public ValueTask<ClanValueResult<IClan>> GetByMember(ulong steamId)
	{
		global::NexusClanBackend.<GetByMember>d__10 <GetByMember>d__;
		<GetByMember>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<IClan>>.Create();
		<GetByMember>d__.<>4__this = this;
		<GetByMember>d__.steamId = steamId;
		<GetByMember>d__.<>1__state = -1;
		<GetByMember>d__.<>t__builder.Start<global::NexusClanBackend.<GetByMember>d__10>(ref <GetByMember>d__);
		return <GetByMember>d__.<>t__builder.Task;
	}

	// Token: 0x06006743 RID: 26435 RVA: 0x00256280 File Offset: 0x00254480
	public ValueTask<ClanValueResult<IClan>> Create(ulong leaderSteamId, string name)
	{
		global::NexusClanBackend.<Create>d__11 <Create>d__;
		<Create>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<IClan>>.Create();
		<Create>d__.<>4__this = this;
		<Create>d__.leaderSteamId = leaderSteamId;
		<Create>d__.name = name;
		<Create>d__.<>1__state = -1;
		<Create>d__.<>t__builder.Start<global::NexusClanBackend.<Create>d__11>(ref <Create>d__);
		return <Create>d__.<>t__builder.Task;
	}

	// Token: 0x06006744 RID: 26436 RVA: 0x002562D4 File Offset: 0x002544D4
	public ValueTask<ClanValueResult<List<ClanInvitation>>> ListInvitations(ulong steamId)
	{
		global::NexusClanBackend.<ListInvitations>d__12 <ListInvitations>d__;
		<ListInvitations>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<List<ClanInvitation>>>.Create();
		<ListInvitations>d__.<>4__this = this;
		<ListInvitations>d__.steamId = steamId;
		<ListInvitations>d__.<>1__state = -1;
		<ListInvitations>d__.<>t__builder.Start<global::NexusClanBackend.<ListInvitations>d__12>(ref <ListInvitations>d__);
		return <ListInvitations>d__.<>t__builder.Task;
	}

	// Token: 0x06006745 RID: 26437 RVA: 0x00256320 File Offset: 0x00254520
	public ValueTask<ClanValueResult<List<ClanLeaderboardEntry>>> GetLeaderboard(int limit = 100)
	{
		global::NexusClanBackend.<GetLeaderboard>d__13 <GetLeaderboard>d__;
		<GetLeaderboard>d__.<>t__builder = AsyncValueTaskMethodBuilder<ClanValueResult<List<ClanLeaderboardEntry>>>.Create();
		<GetLeaderboard>d__.<>4__this = this;
		<GetLeaderboard>d__.limit = limit;
		<GetLeaderboard>d__.<>1__state = -1;
		<GetLeaderboard>d__.<>t__builder.Start<global::NexusClanBackend.<GetLeaderboard>d__13>(ref <GetLeaderboard>d__);
		return <GetLeaderboard>d__.<>t__builder.Task;
	}

	// Token: 0x06006746 RID: 26438 RVA: 0x0025636C File Offset: 0x0025456C
	public void HandleClanChatBatch(ClanChatBatchRequest request)
	{
		if (this._changeSink == null)
		{
			return;
		}
		foreach (ClanChatBatchRequest.Message message in request.messages)
		{
			this._changeSink.ClanChatMessage(message.clanId, new ClanChatEntry
			{
				SteamId = message.userId,
				Message = message.text,
				Name = message.name,
				Time = message.timestamp
			});
		}
	}

	// Token: 0x06006747 RID: 26439 RVA: 0x00256410 File Offset: 0x00254610
	private IEnumerator BroadcastClanChatBatches()
	{
		while (this._chatCollector != null && global::NexusServer.Started)
		{
			List<ClanChatBatchRequest.Message> list = Facepunch.Pool.Get<List<ClanChatBatchRequest.Message>>();
			this._chatCollector.TakeMessages(list);
			if (list.Count > 0)
			{
				global::NexusClanBackend.<BroadcastClanChatBatches>g__SendClanChatBatch|15_0(list);
			}
			else
			{
				Facepunch.Pool.Free<ClanChatBatchRequest.Message>(ref list, false);
			}
			yield return UnityEngine.CoroutineEx.waitForSecondsRealtime(ConVar.Nexus.clanClatBatchDuration);
		}
		yield break;
	}

	// Token: 0x06006748 RID: 26440 RVA: 0x00256420 File Offset: 0x00254620
	public void UpdateWrapper(long clanId)
	{
		Dictionary<long, global::NexusClanWrapper> clanWrappers = this._clanWrappers;
		global::NexusClanWrapper nexusClanWrapper;
		lock (clanWrappers)
		{
			if (!this._clanWrappers.TryGetValue(clanId, out nexusClanWrapper))
			{
				return;
			}
		}
		nexusClanWrapper.UpdateValuesInternal();
	}

	// Token: 0x06006749 RID: 26441 RVA: 0x00256474 File Offset: 0x00254674
	public void RemoveWrapper(long clanId)
	{
		Dictionary<long, global::NexusClanWrapper> clanWrappers = this._clanWrappers;
		lock (clanWrappers)
		{
			this._clanWrappers.Remove(clanId);
		}
	}

	// Token: 0x0600674A RID: 26442 RVA: 0x002564BC File Offset: 0x002546BC
	private global::NexusClanWrapper Wrap(NexusClan clan)
	{
		Dictionary<long, global::NexusClanWrapper> clanWrappers = this._clanWrappers;
		global::NexusClanWrapper result;
		lock (clanWrappers)
		{
			global::NexusClanWrapper nexusClanWrapper;
			if (this._clanWrappers.TryGetValue(clan.ClanId, out nexusClanWrapper) && nexusClanWrapper.Internal == clan)
			{
				result = nexusClanWrapper;
			}
			else
			{
				nexusClanWrapper = new global::NexusClanWrapper(clan, this._chatCollector);
				this._clanWrappers[clan.ClanId] = nexusClanWrapper;
				result = nexusClanWrapper;
			}
		}
		return result;
	}

	// Token: 0x0600674B RID: 26443 RVA: 0x0025653C File Offset: 0x0025473C
	[CompilerGenerated]
	internal static void <BroadcastClanChatBatches>g__SendClanChatBatch|15_0(List<ClanChatBatchRequest.Message> messages)
	{
		global::NexusClanBackend.<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d <<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d;
		<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
		<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d.messages = messages;
		<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d.<>1__state = -1;
		<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d.<>t__builder.Start<global::NexusClanBackend.<<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d>(ref <<BroadcastClanChatBatches>g__SendClanChatBatch|15_0>d);
	}

	// Token: 0x04005755 RID: 22357
	private readonly Dictionary<long, global::NexusClanWrapper> _clanWrappers;

	// Token: 0x04005756 RID: 22358
	private IClanChangeSink _changeSink;

	// Token: 0x04005757 RID: 22359
	private global::NexusClanChatCollector _chatCollector;

	// Token: 0x04005758 RID: 22360
	private global::NexusClanEventHandler _eventHandler;

	// Token: 0x04005759 RID: 22361
	private NexusZoneClient _client;
}
