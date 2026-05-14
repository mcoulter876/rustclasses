using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer.Cameras
{
	// Token: 0x0200141F RID: 5151
	public class CameraRenderer : Pool.IPooled
	{
		// Token: 0x060075B8 RID: 30136 RVA: 0x00296D18 File Offset: 0x00294F18
		public CameraRenderer()
		{
			this.Reset();
		}

		// Token: 0x060075B9 RID: 30137 RVA: 0x00296D3C File Offset: 0x00294F3C
		public void EnterPool()
		{
			this.Reset();
		}

		// Token: 0x060075BA RID: 30138 RVA: 0x00296D44 File Offset: 0x00294F44
		public void LeavePool()
		{
		}

		// Token: 0x060075BB RID: 30139 RVA: 0x00296D48 File Offset: 0x00294F48
		public void Reset()
		{
			this._knownColliders.Clear();
			this._colliderToEntity.Clear();
			this._lastRenderTimestamp = 0.0;
			this._fieldOfView = 0f;
			this._sampleOffset = 0;
			this._nextSampleOffset = 0;
			this._sampleCount = 0;
			if (this._task != null)
			{
				CameraRendererManager instance = SingletonComponent<CameraRendererManager>.Instance;
				if (instance != null)
				{
					instance.ReturnTask(ref this._task);
				}
			}
			this._cachedViewerSteamId = null;
			this._cachedViewer = null;
			this.state = CameraRendererState.Invalid;
			this.rc = null;
			this.entity = null;
		}

		// Token: 0x060075BC RID: 30140 RVA: 0x00296DE8 File Offset: 0x00294FE8
		public void Init(global::IRemoteControllable remoteControllable)
		{
			if (remoteControllable == null)
			{
				throw new ArgumentNullException("remoteControllable");
			}
			this.rc = remoteControllable;
			this.entity = remoteControllable.GetEnt();
			if (this.entity == null || !this.entity.IsValid())
			{
				throw new ArgumentException("RemoteControllable's entity is null or invalid", "rc");
			}
			this.state = CameraRendererState.WaitingToRender;
		}

		// Token: 0x060075BD RID: 30141 RVA: 0x00296E48 File Offset: 0x00295048
		public bool CanRender()
		{
			return this.state == CameraRendererState.WaitingToRender && TimeEx.realtimeSinceStartup - this._lastRenderTimestamp >= (double)CameraRenderer.renderInterval;
		}

		// Token: 0x060075BE RID: 30142 RVA: 0x00296E6C File Offset: 0x0029506C
		public void Render(int maxSampleCount)
		{
			CameraRendererManager instance = SingletonComponent<CameraRendererManager>.Instance;
			if (instance == null)
			{
				this.state = CameraRendererState.Invalid;
				return;
			}
			if (this.state != CameraRendererState.WaitingToRender)
			{
				throw new InvalidOperationException(string.Format("CameraRenderer cannot render in state {0}", this.state));
			}
			if (this.rc.IsUnityNull<global::IRemoteControllable>() || !this.entity.IsValid())
			{
				this.state = CameraRendererState.Invalid;
				return;
			}
			Transform eyes = this.rc.GetEyes();
			if (eyes == null)
			{
				this.state = CameraRendererState.Invalid;
				return;
			}
			if (this._task != null)
			{
				Debug.LogError("CameraRenderer: Trying to render but a task is already allocated?", this.entity);
				instance.ReturnTask(ref this._task);
			}
			this._fieldOfView = CameraRenderer.verticalFov / Mathf.Clamp(this.rc.GetFovScale(), 1f, 8f);
			this._sampleCount = Mathf.Clamp(CameraRenderer.samplesPerRender, 1, Mathf.Min(CameraRenderer.width * CameraRenderer.height, maxSampleCount));
			this._task = instance.BorrowTask();
			this._nextSampleOffset = this._task.Start(CameraRenderer.width, CameraRenderer.height, this._fieldOfView, CameraRenderer.nearPlane, CameraRenderer.farPlane, CameraRenderer.layerMask, eyes, this._sampleCount, this._sampleOffset, this._knownColliders);
			this.state = CameraRendererState.Rendering;
		}

		// Token: 0x060075BF RID: 30143 RVA: 0x00296FB8 File Offset: 0x002951B8
		public void CompleteRender()
		{
			CameraRendererManager instance = SingletonComponent<CameraRendererManager>.Instance;
			if (instance == null)
			{
				this.state = CameraRendererState.Invalid;
				return;
			}
			if (this.state != CameraRendererState.Rendering)
			{
				throw new InvalidOperationException(string.Format("CameraRenderer cannot complete render in state {0}", this.state));
			}
			if (this._task == null)
			{
				Debug.LogError("CameraRenderer: Trying to complete render but no task is allocated?", this.entity);
				this.state = CameraRendererState.Invalid;
				return;
			}
			if (this._task.keepWaiting)
			{
				return;
			}
			if (this.rc.IsUnityNull<global::IRemoteControllable>() || !this.entity.IsValid())
			{
				instance.ReturnTask(ref this._task);
				this.state = CameraRendererState.Invalid;
				return;
			}
			Transform eyes = this.rc.GetEyes();
			if (eyes == null)
			{
				instance.ReturnTask(ref this._task);
				this.state = CameraRendererState.Invalid;
				return;
			}
			int minSize = this._sampleCount * 4;
			byte[] array = BufferStream.Shared.ArrayPool.Rent(minSize);
			List<int> hitColliderIds = Pool.Get<List<int>>();
			List<int> foundColliderIds = Pool.Get<List<int>>();
			int count = this._task.ExtractRayData(array, hitColliderIds, foundColliderIds);
			instance.ReturnTask(ref this._task);
			this.UpdateCollidersMap(foundColliderIds);
			Pool.FreeUnmanaged<int>(ref hitColliderIds);
			Pool.FreeUnmanaged<int>(ref foundColliderIds);
			global::CameraViewerId? cameraViewerId;
			ulong num = (this.rc.ControllingViewerId != null) ? cameraViewerId.GetValueOrDefault().SteamId : 0UL;
			if (num == 0UL)
			{
				this._cachedViewerSteamId = null;
				this._cachedViewer = null;
			}
			else
			{
				ulong num2 = num;
				ulong? cachedViewerSteamId = this._cachedViewerSteamId;
				if (!(num2 == cachedViewerSteamId.GetValueOrDefault() & cachedViewerSteamId != null))
				{
					this._cachedViewerSteamId = new ulong?(num);
					this._cachedViewer = (global::BasePlayer.FindByID(num) ?? global::BasePlayer.FindSleeping(num));
				}
			}
			float distance = this._cachedViewer.IsValid() ? Mathf.Clamp01(Vector3.Distance(this._cachedViewer.transform.position, this.entity.transform.position) / this.rc.MaxRange) : 0f;
			Vector3 position = eyes.position;
			Quaternion rotation = eyes.rotation;
			Matrix4x4 worldToLocalMatrix = eyes.worldToLocalMatrix;
			NetworkableId id = this.entity.net.ID;
			CameraRenderer._entityIdMap.Clear();
			AppBroadcast appBroadcast = Pool.Get<AppBroadcast>();
			appBroadcast.cameraRays = Pool.Get<AppCameraRays>();
			appBroadcast.cameraRays.verticalFov = this._fieldOfView;
			appBroadcast.cameraRays.sampleOffset = this._sampleOffset;
			appBroadcast.cameraRays.rayData = new ArraySegment<byte>(array, 0, count);
			appBroadcast.cameraRays.distance = distance;
			appBroadcast.cameraRays.entities = Pool.Get<List<AppCameraRays.Entity>>();
			appBroadcast.cameraRays.timeOfDay = ((TOD_Sky.Instance != null) ? TOD_Sky.Instance.LerpValue : 1f);
			foreach (global::BaseEntity baseEntity in this._colliderToEntity.Values)
			{
				if (baseEntity.IsValid())
				{
					Vector3 position2 = baseEntity.transform.position;
					float num3 = Vector3.Distance(position2, position);
					if (num3 <= (float)CameraRenderer.entityMaxDistance)
					{
						string name = null;
						global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
						if (basePlayer != null)
						{
							if (num3 > (float)CameraRenderer.playerMaxDistance)
							{
								continue;
							}
							if (num3 <= (float)CameraRenderer.playerNameMaxDistance)
							{
								name = basePlayer.displayName;
							}
						}
						AppCameraRays.Entity entity = Pool.Get<AppCameraRays.Entity>();
						entity.entityId = CameraRenderer.RandomizeEntityId(baseEntity.net.ID);
						entity.type = ((baseEntity is global::TreeEntity) ? AppCameraRays.EntityType.Tree : AppCameraRays.EntityType.Player);
						entity.position = worldToLocalMatrix.MultiplyPoint3x4(position2);
						entity.rotation = (Quaternion.Inverse(baseEntity.transform.rotation) * rotation).eulerAngles * 0.017453292f;
						entity.size = Vector3.Scale(baseEntity.bounds.size, baseEntity.transform.localScale);
						entity.name = name;
						appBroadcast.cameraRays.entities.Add(entity);
					}
				}
			}
			appBroadcast.cameraRays.entities.Sort((AppCameraRays.Entity x, AppCameraRays.Entity y) => x.entityId.Value.CompareTo(y.entityId.Value));
			Server.Broadcast(new CameraTarget(id), appBroadcast);
			this._sampleOffset = this._nextSampleOffset;
			if (!Server.HasAnySubscribers(new CameraTarget(id)))
			{
				this.state = CameraRendererState.Invalid;
				return;
			}
			this._lastRenderTimestamp = TimeEx.realtimeSinceStartup;
			this.state = CameraRendererState.WaitingToRender;
		}

		// Token: 0x060075C0 RID: 30144 RVA: 0x00297458 File Offset: 0x00295658
		private void UpdateCollidersMap(List<int> foundColliderIds)
		{
			List<int> list = Pool.Get<List<int>>();
			foreach (int item in this._knownColliders.Keys)
			{
				list.Add(item);
			}
			List<int> list2 = Pool.Get<List<int>>();
			foreach (int num in list)
			{
				ValueTuple<byte, int> valueTuple;
				if (this._knownColliders.TryGetValue(num, out valueTuple))
				{
					if (valueTuple.Item2 > CameraRenderer.entityMaxAge)
					{
						list2.Add(num);
					}
					else
					{
						this._knownColliders[num] = new ValueTuple<byte, int>(valueTuple.Item1, valueTuple.Item2 + 1);
					}
				}
			}
			Pool.FreeUnmanaged<int>(ref list);
			foreach (int key in list2)
			{
				this._knownColliders.Remove(key);
				this._colliderToEntity.Remove(key);
			}
			Pool.FreeUnmanaged<int>(ref list2);
			foreach (int num2 in foundColliderIds)
			{
				if (this._knownColliders.Count >= 512)
				{
					break;
				}
				Collider collider = CameraBurstUtil.GetCollider(num2);
				if (!(collider == null))
				{
					byte item2;
					if (collider is TerrainCollider)
					{
						item2 = 1;
					}
					else
					{
						global::BaseEntity baseEntity = collider.ToBaseEntity(false);
						item2 = CameraRenderer.GetMaterialIndex(collider.sharedMaterial, baseEntity);
						if (baseEntity is global::TreeEntity || baseEntity is global::BasePlayer)
						{
							this._colliderToEntity[num2] = baseEntity;
						}
					}
					this._knownColliders[num2] = new ValueTuple<byte, int>(item2, 0);
				}
			}
		}

		// Token: 0x060075C1 RID: 30145 RVA: 0x00297668 File Offset: 0x00295868
		private static NetworkableId RandomizeEntityId(NetworkableId realId)
		{
			NetworkableId result;
			if (CameraRenderer._entityIdMap.TryGetValue(realId, out result))
			{
				return result;
			}
			NetworkableId networkableId;
			do
			{
				networkableId = new NetworkableId((ulong)((long)UnityEngine.Random.Range(0, 2500)));
			}
			while (CameraRenderer._entityIdMap.ContainsKey(networkableId));
			CameraRenderer._entityIdMap.Add(realId, networkableId);
			return networkableId;
		}

		// Token: 0x060075C2 RID: 30146 RVA: 0x002976B4 File Offset: 0x002958B4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static byte GetMaterialIndex(PhysicMaterial material, global::BaseEntity entity)
		{
			string name = material.GetName();
			if (name == "Water")
			{
				return 2;
			}
			if (name == "Rock")
			{
				return 3;
			}
			if (name == "Stones")
			{
				return 4;
			}
			if (name == "Wood")
			{
				return 5;
			}
			if (name == "Metal")
			{
				return 6;
			}
			if (entity != null && entity is global::BasePlayer)
			{
				return 7;
			}
			return 0;
		}

		// Token: 0x04006EE2 RID: 28386
		[ServerVar]
		public static bool enabled = true;

		// Token: 0x04006EE3 RID: 28387
		[ServerVar]
		public static float completionFrameBudgetMs = 5f;

		// Token: 0x04006EE4 RID: 28388
		[ServerVar]
		public static int maxRendersPerFrame = 25;

		// Token: 0x04006EE5 RID: 28389
		[ServerVar]
		public static int maxRaysPerFrame = 100000;

		// Token: 0x04006EE6 RID: 28390
		[ServerVar]
		public static int width = 160;

		// Token: 0x04006EE7 RID: 28391
		[ServerVar]
		public static int height = 90;

		// Token: 0x04006EE8 RID: 28392
		[ServerVar]
		public static float verticalFov = 65f;

		// Token: 0x04006EE9 RID: 28393
		[ServerVar]
		public static float nearPlane = 0f;

		// Token: 0x04006EEA RID: 28394
		[ServerVar]
		public static float farPlane = 250f;

		// Token: 0x04006EEB RID: 28395
		[ServerVar]
		public static int layerMask = 1218656529;

		// Token: 0x04006EEC RID: 28396
		[ServerVar]
		public static float renderInterval = 0.05f;

		// Token: 0x04006EED RID: 28397
		[ServerVar]
		public static int samplesPerRender = 3000;

		// Token: 0x04006EEE RID: 28398
		[ServerVar]
		public static int entityMaxAge = 5;

		// Token: 0x04006EEF RID: 28399
		[ServerVar]
		public static int entityMaxDistance = 100;

		// Token: 0x04006EF0 RID: 28400
		[ServerVar]
		public static int playerMaxDistance = 30;

		// Token: 0x04006EF1 RID: 28401
		[ServerVar]
		public static int playerNameMaxDistance = 10;

		// Token: 0x04006EF2 RID: 28402
		private static readonly Dictionary<NetworkableId, NetworkableId> _entityIdMap = new Dictionary<NetworkableId, NetworkableId>();

		// Token: 0x04006EF3 RID: 28403
		[TupleElementNames(new string[]
		{
			"MaterialIndex",
			"Age"
		})]
		private readonly Dictionary<int, ValueTuple<byte, int>> _knownColliders = new Dictionary<int, ValueTuple<byte, int>>();

		// Token: 0x04006EF4 RID: 28404
		private readonly Dictionary<int, global::BaseEntity> _colliderToEntity = new Dictionary<int, global::BaseEntity>();

		// Token: 0x04006EF5 RID: 28405
		private double _lastRenderTimestamp;

		// Token: 0x04006EF6 RID: 28406
		private float _fieldOfView;

		// Token: 0x04006EF7 RID: 28407
		private int _sampleOffset;

		// Token: 0x04006EF8 RID: 28408
		private int _nextSampleOffset;

		// Token: 0x04006EF9 RID: 28409
		private int _sampleCount;

		// Token: 0x04006EFA RID: 28410
		private CameraRenderTask _task;

		// Token: 0x04006EFB RID: 28411
		private ulong? _cachedViewerSteamId;

		// Token: 0x04006EFC RID: 28412
		private global::BasePlayer _cachedViewer;

		// Token: 0x04006EFD RID: 28413
		public CameraRendererState state;

		// Token: 0x04006EFE RID: 28414
		public global::IRemoteControllable rc;

		// Token: 0x04006EFF RID: 28415
		public global::BaseEntity entity;
	}
}
