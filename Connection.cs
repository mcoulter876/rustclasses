using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using ConVar;
using Facepunch;
using Fleck;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer
{
	// Token: 0x020013D8 RID: 5080
	public class Connection : IConnection
	{
		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06007498 RID: 29848 RVA: 0x00290CF0 File Offset: 0x0028EEF0
		// (set) Token: 0x06007499 RID: 29849 RVA: 0x00290CF8 File Offset: 0x0028EEF8
		public long ConnectionId { get; private set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x0600749A RID: 29850 RVA: 0x00290D04 File Offset: 0x0028EF04
		public IPAddress Address
		{
			get
			{
				return this._connection.ConnectionInfo.ClientIpAddress;
			}
		}

		// Token: 0x0600749B RID: 29851 RVA: 0x00290D18 File Offset: 0x0028EF18
		public Connection(long connectionId, Listener listener, IWebSocketConnection connection)
		{
			this.ConnectionId = connectionId;
			this._listener = listener;
			this._connection = connection;
			this._subscribedEntities = new HashSet<EntityTarget>();
			this._subscribedClans = new HashSet<ClanTarget>();
		}

		// Token: 0x0600749C RID: 29852 RVA: 0x00290D4C File Offset: 0x0028EF4C
		public void OnClose()
		{
			if (this._subscribedPlayer != null)
			{
				this._listener.PlayerSubscribers.Remove(this._subscribedPlayer.Value, this);
				this._subscribedPlayer = null;
			}
			foreach (EntityTarget key in this._subscribedEntities)
			{
				this._listener.EntitySubscribers.Remove(key, this);
			}
			this._subscribedEntities.Clear();
			foreach (ClanTarget key2 in this._subscribedClans)
			{
				this._listener.ClanSubscribers.Remove(key2, this);
			}
			this._subscribedClans.Clear();
			global::IRemoteControllable currentCamera = this._currentCamera;
			if (currentCamera != null)
			{
				currentCamera.StopControl(new global::CameraViewerId(this._cameraViewerSteamId, this.ConnectionId));
			}
			CameraTarget key3;
			if (Connection.TryGetCameraTarget(this._currentCamera, out key3))
			{
				this._listener.CameraSubscribers.Remove(key3, this);
			}
			this._currentCamera = null;
			this._cameraViewerSteamId = 0UL;
			this._isControllingCamera = false;
		}

		// Token: 0x0600749D RID: 29853 RVA: 0x00290EA0 File Offset: 0x0028F0A0
		public void OnMessage(Span<byte> data)
		{
			if (!ConVar.App.update || ConVar.App.queuelimit <= 0 || data.Length > ConVar.App.maxmessagesize)
			{
				return;
			}
			MemoryBuffer buffer = new MemoryBuffer(data.Length);
			data.CopyTo(buffer);
			this._listener.Enqueue(this, buffer.Slice(data.Length));
		}

		// Token: 0x0600749E RID: 29854 RVA: 0x00290F00 File Offset: 0x0028F100
		public void Close()
		{
			IWebSocketConnection connection = this._connection;
			if (connection == null)
			{
				return;
			}
			connection.Close();
		}

		// Token: 0x0600749F RID: 29855 RVA: 0x00290F14 File Offset: 0x0028F114
		public void Send(AppResponse response)
		{
			AppMessage appMessage = Facepunch.Pool.Get<AppMessage>();
			appMessage.response = response;
			Connection.MessageStream.Position = 0L;
			appMessage.WriteToStream(Connection.MessageStream, false, 2097152);
			int num = (int)Connection.MessageStream.Position;
			Connection.MessageStream.Position = 0L;
			MemoryBuffer memoryBuffer = new MemoryBuffer(num);
			Connection.MessageStream.Read(memoryBuffer.Data, 0, num);
			if (appMessage.ShouldPool)
			{
				appMessage.Dispose();
			}
			this.SendRaw(memoryBuffer.Slice(num));
		}

		// Token: 0x060074A0 RID: 29856 RVA: 0x00290F9C File Offset: 0x0028F19C
		public void Subscribe(CompanionServer.PlayerTarget target)
		{
			CompanionServer.PlayerTarget? subscribedPlayer = this._subscribedPlayer;
			if (subscribedPlayer != null && (subscribedPlayer == null || subscribedPlayer.GetValueOrDefault() == target))
			{
				return;
			}
			this.EndViewing();
			if (this._subscribedPlayer != null)
			{
				this._listener.PlayerSubscribers.Remove(this._subscribedPlayer.Value, this);
				this._subscribedPlayer = null;
			}
			this._listener.PlayerSubscribers.Add(target, this);
			this._subscribedPlayer = new CompanionServer.PlayerTarget?(target);
		}

		// Token: 0x060074A1 RID: 29857 RVA: 0x00291034 File Offset: 0x0028F234
		public void Subscribe(EntityTarget target)
		{
			if (this._subscribedEntities.Add(target))
			{
				this._listener.EntitySubscribers.Add(target, this);
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060074A2 RID: 29858 RVA: 0x00291058 File Offset: 0x0028F258
		public global::IRemoteControllable CurrentCamera
		{
			get
			{
				return this._currentCamera;
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060074A3 RID: 29859 RVA: 0x00291060 File Offset: 0x0028F260
		public bool IsControllingCamera
		{
			get
			{
				return this._isControllingCamera;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060074A4 RID: 29860 RVA: 0x00291068 File Offset: 0x0028F268
		public ulong ControllingSteamId
		{
			get
			{
				return this._cameraViewerSteamId;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060074A5 RID: 29861 RVA: 0x00291070 File Offset: 0x0028F270
		// (set) Token: 0x060074A6 RID: 29862 RVA: 0x00291078 File Offset: 0x0028F278
		public global::InputState InputState { get; set; }

		// Token: 0x060074A7 RID: 29863 RVA: 0x00291084 File Offset: 0x0028F284
		public bool BeginViewing(global::IRemoteControllable camera)
		{
			if (this._subscribedPlayer == null)
			{
				return false;
			}
			CameraTarget key;
			if (!Connection.TryGetCameraTarget(camera, out key))
			{
				if (this._currentCamera == camera)
				{
					global::IRemoteControllable currentCamera = this._currentCamera;
					if (currentCamera != null)
					{
						currentCamera.StopControl(new global::CameraViewerId(this._cameraViewerSteamId, this.ConnectionId));
					}
					this._currentCamera = null;
					this._isControllingCamera = false;
					this._cameraViewerSteamId = 0UL;
				}
				return false;
			}
			if (this._currentCamera == camera)
			{
				this._listener.CameraSubscribers.Add(key, this);
				return true;
			}
			CameraTarget key2;
			if (Connection.TryGetCameraTarget(this._currentCamera, out key2))
			{
				this._listener.CameraSubscribers.Remove(key2, this);
				this._currentCamera.StopControl(new global::CameraViewerId(this._cameraViewerSteamId, this.ConnectionId));
				this._currentCamera = null;
				this._isControllingCamera = false;
				this._cameraViewerSteamId = 0UL;
			}
			ulong steamId = this._subscribedPlayer.Value.SteamId;
			if (!camera.CanControl(steamId))
			{
				return false;
			}
			this._listener.CameraSubscribers.Add(key, this);
			this._currentCamera = camera;
			this._isControllingCamera = this._currentCamera.InitializeControl(new global::CameraViewerId(steamId, this.ConnectionId));
			this._cameraViewerSteamId = steamId;
			global::InputState inputState = this.InputState;
			if (inputState != null)
			{
				inputState.Clear();
			}
			return true;
		}

		// Token: 0x060074A8 RID: 29864 RVA: 0x002911CC File Offset: 0x0028F3CC
		public void EndViewing()
		{
			CameraTarget key;
			if (Connection.TryGetCameraTarget(this._currentCamera, out key))
			{
				this._listener.CameraSubscribers.Remove(key, this);
			}
			global::IRemoteControllable currentCamera = this._currentCamera;
			if (currentCamera != null)
			{
				currentCamera.StopControl(new global::CameraViewerId(this._cameraViewerSteamId, this.ConnectionId));
			}
			this._currentCamera = null;
			this._isControllingCamera = false;
			this._cameraViewerSteamId = 0UL;
		}

		// Token: 0x060074A9 RID: 29865 RVA: 0x00291234 File Offset: 0x0028F434
		public void Subscribe(ClanTarget target)
		{
			if (this._subscribedClans.Contains(target))
			{
				return;
			}
			foreach (ClanTarget key in this._subscribedClans)
			{
				this._listener.ClanSubscribers.Remove(key, this);
			}
			this._subscribedClans.Clear();
			if (this._subscribedClans.Add(target))
			{
				this._listener.ClanSubscribers.Add(target, this);
			}
		}

		// Token: 0x060074AA RID: 29866 RVA: 0x002912CC File Offset: 0x0028F4CC
		public void Unsubscribe(ClanTarget target)
		{
			if (this._subscribedClans.Remove(target))
			{
				this._listener.ClanSubscribers.Remove(target, this);
			}
		}

		// Token: 0x060074AB RID: 29867 RVA: 0x002912F0 File Offset: 0x0028F4F0
		public void SendRaw(MemoryBuffer data)
		{
			if (data.Length == 0)
			{
				return;
			}
			if (this._connection == null || !this._connection.IsAvailable)
			{
				DebugEx.LogWarning(string.Format("Ignoring Rust+ message send to disconnected client (connectionID={0} steamID={1})", this.ConnectionId, (this._subscribedPlayer != null) ? new ulong?(this._subscribedPlayer.GetValueOrDefault().SteamId) : null), StackTraceLogType.None);
				data.Dispose();
				return;
			}
			try
			{
				this._connection.Send(data);
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Failed to send message to app client {0}: {1}", this._connection.ConnectionInfo.ClientIpAddress, arg));
			}
		}

		// Token: 0x060074AC RID: 29868 RVA: 0x002913B4 File Offset: 0x0028F5B4
		private static bool TryGetCameraTarget(global::IRemoteControllable camera, out CameraTarget target)
		{
			global::BaseEntity baseEntity = (camera != null) ? camera.GetEnt() : null;
			if (camera.IsUnityNull<global::IRemoteControllable>() || baseEntity == null || !baseEntity.IsValid())
			{
				target = default(CameraTarget);
				return false;
			}
			target = new CameraTarget(baseEntity.net.ID);
			return true;
		}

		// Token: 0x04006DFE RID: 28158
		private static readonly MemoryStream MessageStream = new MemoryStream(1048576);

		// Token: 0x04006DFF RID: 28159
		private readonly Listener _listener;

		// Token: 0x04006E00 RID: 28160
		private readonly IWebSocketConnection _connection;

		// Token: 0x04006E01 RID: 28161
		private CompanionServer.PlayerTarget? _subscribedPlayer;

		// Token: 0x04006E02 RID: 28162
		private readonly HashSet<EntityTarget> _subscribedEntities;

		// Token: 0x04006E03 RID: 28163
		private readonly HashSet<ClanTarget> _subscribedClans;

		// Token: 0x04006E04 RID: 28164
		private global::IRemoteControllable _currentCamera;

		// Token: 0x04006E05 RID: 28165
		private ulong _cameraViewerSteamId;

		// Token: 0x04006E06 RID: 28166
		private bool _isControllingCamera;
	}
}
