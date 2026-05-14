using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using CompanionServer.Handlers;
using ConVar;
using Facepunch;
using Fleck;
using ProtoBuf;
using SilentOrbit.ProtocolBuffers;
using UnityEngine;

namespace CompanionServer
{
	// Token: 0x020013DD RID: 5085
	public class Listener : IDisposable, IBroadcastSender<AppBroadcast>
	{
		// Token: 0x060074CA RID: 29898 RVA: 0x00291770 File Offset: 0x0028F970
		public Listener(IPAddress ipAddress, int port)
		{
			Listener <>4__this = this;
			this.Address = ipAddress;
			this.Port = port;
			this.Limiter = new ConnectionLimiter();
			this._ipTokenBuckets = new TokenBucketList<IPAddress>(50.0, 15.0);
			this._ipBans = new BanList<IPAddress>();
			this._playerTokenBuckets = new TokenBucketList<ulong>(25.0, 3.0);
			this._pairingTokenBuckets = new TokenBucketList<ulong>(5.0, 0.1);
			this._messageQueue = new Queue<Listener.Message>();
			SynchronizationContext syncContext = SynchronizationContext.Current;
			this._server = new WebSocketServer(string.Format("ws://{0}:{1}/", this.Address, this.Port), true);
			this._server.Start(delegate(IWebSocketConnection socket)
			{
				IPAddress address = socket.ConnectionInfo.ClientIpAddress;
				if (!<>4__this.Limiter.TryAdd(address) || <>4__this._ipBans.IsBanned(address))
				{
					socket.Close();
					return;
				}
				long connectionId = Interlocked.Increment(ref <>4__this._nextConnectionId);
				Connection conn = new Connection(connectionId, <>4__this, socket);
				socket.OnClose = delegate()
				{
					<>4__this.Limiter.Remove(address);
					syncContext.Post(delegate(object c)
					{
						((Connection)c).OnClose();
					}, conn);
				};
				socket.OnBinary = new BinaryDataHandler(conn.OnMessage);
				socket.OnError = new Action<Exception>(UnityEngine.Debug.LogError);
			});
			this._stopwatch = new Stopwatch();
			this.PlayerSubscribers = new SubscriberList<CompanionServer.PlayerTarget, AppBroadcast>(this, null);
			this.EntitySubscribers = new SubscriberList<EntityTarget, AppBroadcast>(this, null);
			this.ClanSubscribers = new SubscriberList<ClanTarget, AppBroadcast>(this, null);
			this.CameraSubscribers = new SubscriberList<CameraTarget, AppBroadcast>(this, new double?((double)30));
		}

		// Token: 0x060074CB RID: 29899 RVA: 0x002918C0 File Offset: 0x0028FAC0
		public void Dispose()
		{
			WebSocketServer server = this._server;
			if (server == null)
			{
				return;
			}
			server.Dispose();
		}

		// Token: 0x060074CC RID: 29900 RVA: 0x002918D4 File Offset: 0x0028FAD4
		internal void Enqueue(Connection connection, MemoryBuffer data)
		{
			Queue<Listener.Message> messageQueue = this._messageQueue;
			lock (messageQueue)
			{
				if (!ConVar.App.update || this._messageQueue.Count >= ConVar.App.queuelimit)
				{
					data.Dispose();
				}
				else
				{
					Listener.Message item = new Listener.Message(connection, data);
					this._messageQueue.Enqueue(item);
				}
			}
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x00291948 File Offset: 0x0028FB48
		public bool Update()
		{
			if (!ConVar.App.update)
			{
				return false;
			}
			bool result = false;
			using (TimeWarning.New("CompanionServer.MessageQueue", 0))
			{
				Queue<Listener.Message> messageQueue = this._messageQueue;
				lock (messageQueue)
				{
					this._stopwatch.Restart();
					while (this._messageQueue.Count > 0 && this._stopwatch.Elapsed.TotalMilliseconds < 5.0)
					{
						Listener.Message message = this._messageQueue.Dequeue();
						this.Dispatch(message);
						result = true;
					}
				}
			}
			if (this._lastCleanup >= 3f)
			{
				this._lastCleanup = 0f;
				this._ipTokenBuckets.Cleanup();
				this._ipBans.Cleanup();
				this._playerTokenBuckets.Cleanup();
				this._pairingTokenBuckets.Cleanup();
			}
			return result;
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x00291A50 File Offset: 0x0028FC50
		private void Dispatch(Listener.Message message)
		{
			AppRequest appRequest;
			using (message.Buffer)
			{
				try
				{
					Listener.Stream.SetData(message.Buffer.Data, 0, message.Buffer.Length);
					appRequest = Facepunch.Pool.Get<AppRequest>();
					appRequest.ReadFromStream(Listener.Stream, false, 1048576);
				}
				catch
				{
					DebugEx.LogWarning(string.Format("Malformed companion packet from {0}", message.Connection.Address), StackTraceLogType.None);
					message.Connection.Close();
					throw;
				}
			}
			if (!this.Handle<AppEmpty, CompanionServer.Handlers.Info>(appRequest.getInfo, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.Time>(appRequest.getTime, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.Map>(appRequest.getMap, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.TeamInfo>(appRequest.getTeamInfo, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.TeamChat>(appRequest.getTeamChat, message.Connection, appRequest) && !this.Handle<AppSendMessage, CompanionServer.Handlers.SendTeamChat>(appRequest.sendTeamMessage, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.EntityInfo>(appRequest.getEntityInfo, message.Connection, appRequest) && !this.Handle<AppSetEntityValue, CompanionServer.Handlers.SetEntityValue>(appRequest.setEntityValue, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.CheckSubscription>(appRequest.checkSubscription, message.Connection, appRequest) && !this.Handle<AppFlag, CompanionServer.Handlers.SetSubscription>(appRequest.setSubscription, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.MapMarkers>(appRequest.getMapMarkers, message.Connection, appRequest) && !this.Handle<AppPromoteToLeader, CompanionServer.Handlers.PromoteToLeader>(appRequest.promoteToLeader, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.ClanInfo>(appRequest.getClanInfo, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.ClanChat>(appRequest.getClanChat, message.Connection, appRequest) && !this.Handle<AppSendMessage, CompanionServer.Handlers.SetClanMotd>(appRequest.setClanMotd, message.Connection, appRequest) && !this.Handle<AppSendMessage, CompanionServer.Handlers.SendClanChat>(appRequest.sendClanMessage, message.Connection, appRequest) && !this.Handle<AppGetNexusAuth, CompanionServer.Handlers.NexusAuth>(appRequest.getNexusAuth, message.Connection, appRequest) && !this.Handle<AppCameraSubscribe, CompanionServer.Handlers.CameraSubscribe>(appRequest.cameraSubscribe, message.Connection, appRequest) && !this.Handle<AppEmpty, CompanionServer.Handlers.CameraUnsubscribe>(appRequest.cameraUnsubscribe, message.Connection, appRequest) && !this.Handle<AppCameraInput, CompanionServer.Handlers.CameraInput>(appRequest.cameraInput, message.Connection, appRequest))
			{
				AppResponse appResponse = Facepunch.Pool.Get<AppResponse>();
				appResponse.seq = appRequest.seq;
				appResponse.error = Facepunch.Pool.Get<AppError>();
				appResponse.error.error = "unhandled";
				message.Connection.Send(appResponse);
				appRequest.Dispose();
			}
		}

		// Token: 0x060074CF RID: 29903 RVA: 0x00291D04 File Offset: 0x0028FF04
		private bool Handle<TProto, THandler>(TProto protocol, Connection connection, AppRequest request) where TProto : class, IProto where THandler : CompanionServer.Handlers.BaseHandler<TProto>, new()
		{
			if (protocol == null)
			{
				return false;
			}
			THandler thandler = Facepunch.Pool.Get<THandler>();
			thandler.Initialize(this._playerTokenBuckets, connection, request, protocol);
			try
			{
				CompanionServer.Handlers.ValidationResult validationResult = thandler.Validate();
				if (validationResult == CompanionServer.Handlers.ValidationResult.Rejected)
				{
					connection.Close();
				}
				else if (validationResult != CompanionServer.Handlers.ValidationResult.Success)
				{
					thandler.SendError(validationResult.ToErrorCode());
				}
				else
				{
					thandler.Execute();
				}
			}
			catch (Exception arg)
			{
				UnityEngine.Debug.LogError(string.Format("AppRequest threw an exception: {0}", arg));
				thandler.SendError("server_error");
			}
			Facepunch.Pool.Free<THandler>(ref thandler);
			return true;
		}

		// Token: 0x060074D0 RID: 29904 RVA: 0x00291DAC File Offset: 0x0028FFAC
		public void BroadcastTo(List<Connection> targets, AppBroadcast broadcast)
		{
			MemoryBuffer broadcastBuffer = Listener.GetBroadcastBuffer(broadcast);
			foreach (Connection connection in targets)
			{
				connection.SendRaw(broadcastBuffer.DontDispose());
			}
			broadcastBuffer.Dispose();
		}

		// Token: 0x060074D1 RID: 29905 RVA: 0x00291E0C File Offset: 0x0029000C
		private static MemoryBuffer GetBroadcastBuffer(AppBroadcast broadcast)
		{
			MemoryBuffer memoryBuffer = new MemoryBuffer(65536);
			Listener.Stream.SetData(memoryBuffer.Data, 0, memoryBuffer.Length);
			AppMessage appMessage = Facepunch.Pool.Get<AppMessage>();
			appMessage.broadcast = broadcast;
			appMessage.WriteToStream(Listener.Stream, false, 2097152);
			if (appMessage.ShouldPool)
			{
				appMessage.Dispose();
			}
			return memoryBuffer.Slice((int)Listener.Stream.Position);
		}

		// Token: 0x060074D2 RID: 29906 RVA: 0x00291E7C File Offset: 0x0029007C
		public bool CanSendPairingNotification(ulong playerId)
		{
			return this._pairingTokenBuckets.Get(playerId).TryTake(1.0);
		}

		// Token: 0x04006E0F RID: 28175
		private static readonly ByteArrayStream Stream = new ByteArrayStream();

		// Token: 0x04006E10 RID: 28176
		private readonly TokenBucketList<IPAddress> _ipTokenBuckets;

		// Token: 0x04006E11 RID: 28177
		private readonly BanList<IPAddress> _ipBans;

		// Token: 0x04006E12 RID: 28178
		private readonly TokenBucketList<ulong> _playerTokenBuckets;

		// Token: 0x04006E13 RID: 28179
		private readonly TokenBucketList<ulong> _pairingTokenBuckets;

		// Token: 0x04006E14 RID: 28180
		private readonly Queue<Listener.Message> _messageQueue;

		// Token: 0x04006E15 RID: 28181
		private readonly WebSocketServer _server;

		// Token: 0x04006E16 RID: 28182
		private readonly Stopwatch _stopwatch;

		// Token: 0x04006E17 RID: 28183
		private RealTimeSince _lastCleanup;

		// Token: 0x04006E18 RID: 28184
		private long _nextConnectionId;

		// Token: 0x04006E19 RID: 28185
		public readonly IPAddress Address;

		// Token: 0x04006E1A RID: 28186
		public readonly int Port;

		// Token: 0x04006E1B RID: 28187
		public readonly ConnectionLimiter Limiter;

		// Token: 0x04006E1C RID: 28188
		public readonly SubscriberList<CompanionServer.PlayerTarget, AppBroadcast> PlayerSubscribers;

		// Token: 0x04006E1D RID: 28189
		public readonly SubscriberList<EntityTarget, AppBroadcast> EntitySubscribers;

		// Token: 0x04006E1E RID: 28190
		public readonly SubscriberList<ClanTarget, AppBroadcast> ClanSubscribers;

		// Token: 0x04006E1F RID: 28191
		public readonly SubscriberList<CameraTarget, AppBroadcast> CameraSubscribers;

		// Token: 0x020013DE RID: 5086
		private struct Message
		{
			// Token: 0x060074D4 RID: 29908 RVA: 0x00291EA4 File Offset: 0x002900A4
			public Message(Connection connection, MemoryBuffer buffer)
			{
				this.Connection = connection;
				this.Buffer = buffer;
			}

			// Token: 0x04006E20 RID: 28192
			public readonly Connection Connection;

			// Token: 0x04006E21 RID: 28193
			public readonly MemoryBuffer Buffer;
		}
	}
}
