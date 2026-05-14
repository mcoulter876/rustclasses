using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Facepunch;
using Network;

namespace CompanionServer
{
	// Token: 0x020013E4 RID: 5092
	public class NotificationList
	{
		// Token: 0x060074DC RID: 29916 RVA: 0x0029200C File Offset: 0x0029020C
		public bool AddSubscription(ulong steamId)
		{
			return steamId != 0UL && this._subscriptions.Count < 50 && this._subscriptions.Add(steamId);
		}

		// Token: 0x060074DD RID: 29917 RVA: 0x00292030 File Offset: 0x00290230
		public bool RemoveSubscription(ulong steamId)
		{
			return this._subscriptions.Remove(steamId);
		}

		// Token: 0x060074DE RID: 29918 RVA: 0x00292040 File Offset: 0x00290240
		public bool HasSubscription(ulong steamId)
		{
			return this._subscriptions.Contains(steamId);
		}

		// Token: 0x060074DF RID: 29919 RVA: 0x00292050 File Offset: 0x00290250
		public List<ulong> ToList()
		{
			List<ulong> list = Pool.Get<List<ulong>>();
			foreach (ulong item in this._subscriptions)
			{
				list.Add(item);
			}
			return list;
		}

		// Token: 0x060074E0 RID: 29920 RVA: 0x002920AC File Offset: 0x002902AC
		public void LoadFrom(List<ulong> steamIds)
		{
			this._subscriptions.Clear();
			if (steamIds == null)
			{
				return;
			}
			foreach (ulong item in steamIds)
			{
				this._subscriptions.Add(item);
			}
		}

		// Token: 0x060074E1 RID: 29921 RVA: 0x00292110 File Offset: 0x00290310
		public void IntersectWith(HashSet<ulong> players)
		{
			List<ulong> list = Pool.Get<List<ulong>>();
			foreach (ulong item in players)
			{
				list.Add(item);
			}
			this._subscriptions.IntersectWith(list);
			Pool.FreeUnmanaged<ulong>(ref list);
		}

		// Token: 0x060074E2 RID: 29922 RVA: 0x00292178 File Offset: 0x00290378
		public Task<NotificationSendResult> SendNotification(NotificationChannel channel, string title, string body, string type)
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			if (realtimeSinceStartup - this._lastSend < 15.0)
			{
				return Task.FromResult<NotificationSendResult>(NotificationSendResult.RateLimited);
			}
			Dictionary<string, string> dictionary = Util.TryGetServerPairingData();
			if (dictionary == null)
			{
				return Task.FromResult<NotificationSendResult>(NotificationSendResult.Failed);
			}
			if (!string.IsNullOrWhiteSpace(type))
			{
				dictionary["type"] = type;
			}
			this._lastSend = realtimeSinceStartup;
			return NotificationList.SendNotificationImpl(this._subscriptions, channel, title, body, dictionary);
		}

		// Token: 0x060074E3 RID: 29923 RVA: 0x002921E4 File Offset: 0x002903E4
		public static Task<NotificationSendResult> SendNotificationTo(ICollection<ulong> steamIds, NotificationChannel channel, string title, string body, Dictionary<string, string> data)
		{
			NotificationList.<SendNotificationTo>d__11 <SendNotificationTo>d__;
			<SendNotificationTo>d__.<>t__builder = AsyncTaskMethodBuilder<NotificationSendResult>.Create();
			<SendNotificationTo>d__.steamIds = steamIds;
			<SendNotificationTo>d__.channel = channel;
			<SendNotificationTo>d__.title = title;
			<SendNotificationTo>d__.body = body;
			<SendNotificationTo>d__.data = data;
			<SendNotificationTo>d__.<>1__state = -1;
			<SendNotificationTo>d__.<>t__builder.Start<NotificationList.<SendNotificationTo>d__11>(ref <SendNotificationTo>d__);
			return <SendNotificationTo>d__.<>t__builder.Task;
		}

		// Token: 0x060074E4 RID: 29924 RVA: 0x00292248 File Offset: 0x00290448
		public static Task<NotificationSendResult> SendNotificationTo(ulong steamId, NotificationChannel channel, string title, string body, Dictionary<string, string> data)
		{
			NotificationList.<SendNotificationTo>d__12 <SendNotificationTo>d__;
			<SendNotificationTo>d__.<>t__builder = AsyncTaskMethodBuilder<NotificationSendResult>.Create();
			<SendNotificationTo>d__.steamId = steamId;
			<SendNotificationTo>d__.channel = channel;
			<SendNotificationTo>d__.title = title;
			<SendNotificationTo>d__.body = body;
			<SendNotificationTo>d__.data = data;
			<SendNotificationTo>d__.<>1__state = -1;
			<SendNotificationTo>d__.<>t__builder.Start<NotificationList.<SendNotificationTo>d__12>(ref <SendNotificationTo>d__);
			return <SendNotificationTo>d__.<>t__builder.Task;
		}

		// Token: 0x060074E5 RID: 29925 RVA: 0x002922AC File Offset: 0x002904AC
		private static Task<NotificationSendResult> SendNotificationImpl(ICollection<ulong> steamIds, NotificationChannel channel, string title, string body, Dictionary<string, string> data)
		{
			NotificationList.<SendNotificationImpl>d__13 <SendNotificationImpl>d__;
			<SendNotificationImpl>d__.<>t__builder = AsyncTaskMethodBuilder<NotificationSendResult>.Create();
			<SendNotificationImpl>d__.steamIds = steamIds;
			<SendNotificationImpl>d__.channel = channel;
			<SendNotificationImpl>d__.title = title;
			<SendNotificationImpl>d__.body = body;
			<SendNotificationImpl>d__.data = data;
			<SendNotificationImpl>d__.<>1__state = -1;
			<SendNotificationImpl>d__.<>t__builder.Start<NotificationList.<SendNotificationImpl>d__13>(ref <SendNotificationImpl>d__);
			return <SendNotificationImpl>d__.<>t__builder.Task;
		}

		// Token: 0x060074E6 RID: 29926 RVA: 0x00292310 File Offset: 0x00290510
		private static Task<NotificationSendResult> SendNotificationBatchImpl(IEnumerable<ulong> steamIds, NotificationChannel channel, string title, string body, Dictionary<string, string> data)
		{
			NotificationList.<SendNotificationBatchImpl>d__14 <SendNotificationBatchImpl>d__;
			<SendNotificationBatchImpl>d__.<>t__builder = AsyncTaskMethodBuilder<NotificationSendResult>.Create();
			<SendNotificationBatchImpl>d__.steamIds = steamIds;
			<SendNotificationBatchImpl>d__.channel = channel;
			<SendNotificationBatchImpl>d__.title = title;
			<SendNotificationBatchImpl>d__.body = body;
			<SendNotificationBatchImpl>d__.data = data;
			<SendNotificationBatchImpl>d__.<>1__state = -1;
			<SendNotificationBatchImpl>d__.<>t__builder.Start<NotificationList.<SendNotificationBatchImpl>d__14>(ref <SendNotificationBatchImpl>d__);
			return <SendNotificationBatchImpl>d__.<>t__builder.Task;
		}

		// Token: 0x04006E38 RID: 28216
		private const string ApiEndpoint = "https://companion-rust.facepunch.com/api/push/send";

		// Token: 0x04006E39 RID: 28217
		private static readonly HttpClient Http = new HttpClient();

		// Token: 0x04006E3A RID: 28218
		private readonly HashSet<ulong> _subscriptions = new HashSet<ulong>();

		// Token: 0x04006E3B RID: 28219
		private double _lastSend;
	}
}
