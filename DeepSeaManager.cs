using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Network.Visibility;
using Oxide.Core;
using Prefabs.Misc;
using ProtoBuf;
using Rust;
using Rust.Ai.Gen2;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001B6 RID: 438
public class DeepSeaManager : global::PointEntity<global::DeepSeaManager>
{
	// Token: 0x06001EC4 RID: 7876 RVA: 0x000BF174 File Offset: 0x000BD374
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DeepSeaManager.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000BF1B4 File Offset: 0x000BD3B4
	// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x000BF1BC File Offset: 0x000BD3BC
	[global::Sync(Autosave = true)]
	public float TimeToWipe
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_TimeToWipe;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<float>(this.__sync_TimeToWipe, value))
			{
				return;
			}
			this.__sync_TimeToWipe = value;
			byte nameID = this.__GetWeaverID("TimeToWipe");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x000BF200 File Offset: 0x000BD400
	// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x000BF208 File Offset: 0x000BD408
	[global::Sync(Autosave = true)]
	public float TimeToNextOpening
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_TimeToNextOpening;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<float>(this.__sync_TimeToNextOpening, value))
			{
				return;
			}
			this.__sync_TimeToNextOpening = value;
			byte nameID = this.__GetWeaverID("TimeToNextOpening");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x06001EC9 RID: 7881 RVA: 0x000BF24C File Offset: 0x000BD44C
	public static global::DeepSeaManager Get(bool server)
	{
		if (server)
		{
			return global::PointEntity<global::DeepSeaManager>.ServerInstance;
		}
		return null;
	}

	// Token: 0x06001ECA RID: 7882 RVA: 0x000BF258 File Offset: 0x000BD458
	public static void ClearDeepSeaTerrainData()
	{
		if (global::TerrainMeta.Texturing)
		{
			global::TerrainMeta.Texturing.ClearDeepSeaData();
		}
		if (global::TerrainMeta.HeightMap)
		{
			global::TerrainMeta.HeightMap.ResetDeepSeaToFloor();
		}
	}

	// Token: 0x06001ECB RID: 7883 RVA: 0x000BF288 File Offset: 0x000BD488
	public override void InitShared()
	{
		base.InitShared();
		this.CreateColliders();
		this.CreateSeaFloor();
		this.bounds.center = Vector3.zero;
		this.bounds.size = global::DeepSeaManager.DeepSeaBounds.size;
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x000BF2C4 File Offset: 0x000BD4C4
	private void CreateColliders()
	{
		if (this.sharedCollidersParent != null)
		{
			UnityEngine.Object.Destroy(this.sharedCollidersParent);
			this.sharedCollidersParent = null;
		}
		if (this.sharedCollidersParent == null)
		{
			this.sharedCollidersParent = new GameObject("Colliders").transform;
			this.sharedCollidersParent.SetParent(base.transform, false);
		}
		this.CreateCollider("DeepSea_Left", new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / -2f, 0f, 0f), new Vector3(1f, global::DeepSeaManager.DeepSeaBounds.size.y, global::DeepSeaManager.DeepSeaBounds.size.z), this.sharedCollidersParent, false);
		this.CreateCollider("DeepSea_Right", new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / 2f, 0f, 0f), new Vector3(1f, global::DeepSeaManager.DeepSeaBounds.size.y, global::DeepSeaManager.DeepSeaBounds.size.z), this.sharedCollidersParent, false);
		this.CreateCollider("DeepSea_Back", new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / -2f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, global::DeepSeaManager.DeepSeaBounds.size.y, 1f), this.sharedCollidersParent, false);
		this.CreateCollider("DeepSea_Front", new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / 2f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, global::DeepSeaManager.DeepSeaBounds.size.y, 1f), this.sharedCollidersParent, false);
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x000BF4A4 File Offset: 0x000BD6A4
	private BoxCollider CreateCollider(string colName, Vector3 pos, Vector3 size, Transform parent, bool worldPos = false)
	{
		GameObject gameObject = new GameObject(colName);
		gameObject.transform.SetParent(parent, false);
		BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
		boxCollider.size = size;
		if (worldPos)
		{
			boxCollider.transform.position = pos;
		}
		else
		{
			boxCollider.center = pos;
		}
		return boxCollider;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x000BF4EC File Offset: 0x000BD6EC
	private void CreateSeaFloor()
	{
		Vector3 localPosition = new Vector3(0f, global::DeepSeaManager.SeaFloorDepth, 0f);
		Vector3 localScale = new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, 1f, global::DeepSeaManager.DeepSeaBounds.size.z);
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
		gameObject.name = "DeepSea_Bottom";
		gameObject.transform.SetParent(this.sharedCollidersParent.transform, false);
		gameObject.transform.localPosition = localPosition;
		gameObject.transform.localScale = localScale;
		gameObject.SetLayerRecursive(16);
		MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
		component.sharedMaterial = this.SeaFloorMaterial;
		component.shadowCastingMode = ShadowCastingMode.Off;
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x000BF598 File Offset: 0x000BD798
	public static bool IsInsideDeepSea(Vector3 position)
	{
		return global::DeepSeaManager.DeepSeaBounds.Contains(position);
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x000BF5A8 File Offset: 0x000BD7A8
	public static bool IsInsideDeepSea(Bounds bounds)
	{
		return global::DeepSeaManager.DeepSeaBounds.Intersects(bounds);
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x000BF5B8 File Offset: 0x000BD7B8
	public static bool IsInsideDeepSea(global::BaseNetworkable entity)
	{
		return global::DeepSeaManager.IsInsideDeepSea(entity.transform.position);
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x000BF5CC File Offset: 0x000BD7CC
	public float GetTimeToWipe()
	{
		return this.TimeToWipe;
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x000BF5D4 File Offset: 0x000BD7D4
	public float GetWipeEndProgress()
	{
		if (this.TimeToWipe == 0f || this.TimeToWipe > ConVar.DeepSea.wipeEndPhaseDuration)
		{
			return 0f;
		}
		return 1f - Mathf.Clamp01(this.TimeToWipe / ConVar.DeepSea.wipeEndPhaseDuration);
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x000BF610 File Offset: 0x000BD810
	public float GetWipeRadiationAmount()
	{
		if (!(this.wipeRadiationVolume != null))
		{
			return 0f;
		}
		return this.wipeRadiationVolume.RadiationAmountOverride;
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x000BF634 File Offset: 0x000BD834
	public void SetTimeToWipe(float time)
	{
		this.TimeToWipe = time;
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x000BF640 File Offset: 0x000BD840
	public void SetTimeToNextOpening(float time)
	{
		this.TimeToNextOpening = time;
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x000BF64C File Offset: 0x000BD84C
	public bool HasPaidFoodToll(global::BasePlayer player)
	{
		return !(player == null) && base.isServer && this.foodTollPaid.Contains(player.userID);
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x000BF67C File Offset: 0x000BD87C
	public static Vector3 NormalizePosInDeepSea(Vector3 worldPos)
	{
		worldPos.x = Mathx.RemapValClamped(worldPos.x, global::DeepSeaManager.DeepSeaBounds.min.x, global::DeepSeaManager.DeepSeaBounds.max.x, 0f, 1f);
		worldPos.z = Mathx.RemapValClamped(worldPos.z, global::DeepSeaManager.DeepSeaBounds.min.z, global::DeepSeaManager.DeepSeaBounds.max.z, 0f, 1f);
		worldPos.y = 0f;
		return worldPos;
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x000BF70C File Offset: 0x000BD90C
	public static float NormalizeX(float x)
	{
		return (x - global::DeepSeaManager.DeepSeaBounds.min.x) / global::DeepSeaManager.DeepSeaBounds.size.x;
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x000BF730 File Offset: 0x000BD930
	public static float NormalizeZ(float z)
	{
		return (z - global::DeepSeaManager.DeepSeaBounds.min.z) / global::DeepSeaManager.DeepSeaBounds.size.z;
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x000BF754 File Offset: 0x000BD954
	public bool IsAccessible()
	{
		return base.IsOpen() && !base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001EDC RID: 7900 RVA: 0x000BF770 File Offset: 0x000BD970
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old.HasFlag(global::BaseEntity.Flags.Open))
		{
			bool flag = !old.HasFlag(global::BaseEntity.Flags.Reserved1);
		}
		bool flag2 = next.HasFlag(global::BaseEntity.Flags.Open) && !next.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001EDD RID: 7901 RVA: 0x000BF7E8 File Offset: 0x000BD9E8
	public override bool CanUseNetworkCache(Connection connection)
	{
		return false;
	}

	// Token: 0x06001EDE RID: 7902 RVA: 0x000BF7EC File Offset: 0x000BD9EC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.deepSeaManager = Facepunch.Pool.Get<ProtoBuf.DeepSeaManager>();
		if (info.forDisk)
		{
			info.msg.deepSeaManager.foodPaid = Facepunch.Pool.Get<PooledList<ulong>>();
			info.msg.deepSeaManager.foodPaid.AddRange(this.foodTollPaid);
			return;
		}
		global::BasePlayer basePlayer = info.forConnection.player as global::BasePlayer;
		if (basePlayer != null && this.HasPaidFoodToll(basePlayer))
		{
			info.msg.deepSeaManager.localPlayerPaidFoodToll = true;
		}
	}

	// Token: 0x06001EDF RID: 7903 RVA: 0x000BF880 File Offset: 0x000BDA80
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.deepSeaManager == null)
		{
			return;
		}
		if (base.isServer)
		{
			if (info.fromDisk && base.IsBusy())
			{
				if (this.TimeToWipe <= 0f)
				{
					global::DeepSeaManager.Log("Loaded save with deep sea closing, closing again...");
					this.CloseDeepSea(true);
				}
				else if (this.TimeToNextOpening <= 0f)
				{
					global::DeepSeaManager.Log("Loaded save with deep sea opening, closing and reopening...");
					base.Invoke(new Action(this.CloseAndOpenDeepSea), 5f);
				}
			}
			this.foodTollPaid.Clear();
			if (info.msg.deepSeaManager.foodPaid != null)
			{
				this.foodTollPaid.AddRange(info.msg.deepSeaManager.foodPaid);
			}
		}
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x000BF944 File Offset: 0x000BDB44
	public static float GetPortalLerp(global::BaseNetworkable entity, global::DeepSeaPortal.PortalModeEnum portalMode)
	{
		if (entity == null)
		{
			return 0f;
		}
		if (portalMode == global::DeepSeaPortal.PortalModeEnum.None)
		{
			return 0f;
		}
		if (!global::DeepSeaManager.IsInsidePortal(entity, portalMode))
		{
			return 0f;
		}
		Transform transform = (portalMode == global::DeepSeaPortal.PortalModeEnum.Entrance) ? global::DeepSeaManager.PortalEntranceTransform : global::DeepSeaManager.PortalExitTransform;
		if (transform == null)
		{
			return 0f;
		}
		Vector3 vector = transform.InverseTransformPoint(entity.transform.position);
		return Mathf.Clamp01(Mathf.InverseLerp(-0.5f, 0.5f, vector.z));
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x000BF9C4 File Offset: 0x000BDBC4
	public static bool IsInsidePortal(global::BaseNetworkable entity, global::DeepSeaPortal.PortalModeEnum portalMode)
	{
		return global::DeepSeaManager.IsInsidePortal(entity.transform.position, portalMode);
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x000BF9D8 File Offset: 0x000BDBD8
	public static bool IsInsidePortal(Vector3 position, global::DeepSeaPortal.PortalModeEnum portalMode)
	{
		if (portalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
		{
			return global::DeepSeaManager.PortalEntranceBounds.Contains(position);
		}
		return global::DeepSeaManager.PortalExitBounds.Contains(position);
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x000BF9F8 File Offset: 0x000BDBF8
	public void SpawnPortals()
	{
		if (!this.PortalPrefab.isValid)
		{
			Debug.LogError("DeepSea: No portal prefab assigned");
			return;
		}
		this.GeneratePortalDirections();
		this.KillAllPortals();
		this.SpawnEntrancePortal();
		this.SpawnExitPortal();
		global::DeepSeaManager.Log("Spawned portals");
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x000BFA34 File Offset: 0x000BDC34
	public void KillAllPortals()
	{
		if (global::DeepSeaManager.ServerPortals == null || global::DeepSeaManager.ServerPortals.Count == 0)
		{
			return;
		}
		foreach (global::DeepSeaPortal deepSeaPortal in global::DeepSeaManager.ServerPortals.ToArray())
		{
			if (deepSeaPortal != null)
			{
				deepSeaPortal.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		global::DeepSeaManager.ServerPortals.Clear();
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x000BFA8C File Offset: 0x000BDC8C
	private void SpawnBillboards()
	{
		this.KillAllBillboards();
		this.SpawnDeepSeaBillboards(5);
		this.SpawnMainIslandBillboard();
	}

	// Token: 0x06001EE6 RID: 7910 RVA: 0x000BFAA4 File Offset: 0x000BDCA4
	private void KillAllBillboards()
	{
		if (global::DeepSeaManager.ServerBillboards == null || global::DeepSeaManager.ServerBillboards.Count == 0)
		{
			return;
		}
		foreach (global::IslandBillboard islandBillboard in global::DeepSeaManager.ServerBillboards.ToArray<global::IslandBillboard>())
		{
			if (islandBillboard != null)
			{
				islandBillboard.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		global::DeepSeaManager.ServerBillboards.Clear();
	}

	// Token: 0x06001EE7 RID: 7911 RVA: 0x000BFAFC File Offset: 0x000BDCFC
	private void GeneratePortalDirections()
	{
		this.EntrancePortalDirection = global::DeepSeaManager.GetEntrancePortalDirection();
		this.ExitPortalDirection = this.EntrancePortalDirection.Opposite();
	}

	// Token: 0x06001EE8 RID: 7912 RVA: 0x000BFB1C File Offset: 0x000BDD1C
	public void SpawnEntrancePortal()
	{
		float depth = 300f;
		Bounds entrancePortalBounds = this.GetEntrancePortalBounds(this.EntrancePortalDirection, depth, 300f, 0f);
		Quaternion portalDirection = this.GetPortalDirection(this.EntrancePortalDirection);
		global::DeepSeaPortal deepSeaPortal = global::GameManager.server.CreateEntity(this.PortalPrefab.resourcePath, entrancePortalBounds.center, portalDirection, true) as global::DeepSeaPortal;
		deepSeaPortal.transform.localScale = entrancePortalBounds.size;
		deepSeaPortal.PortalMode = global::DeepSeaPortal.PortalModeEnum.Entrance;
		deepSeaPortal.Spawn();
	}

	// Token: 0x06001EE9 RID: 7913 RVA: 0x000BFB98 File Offset: 0x000BDD98
	public void SpawnDeepSeaBillboards(int count = 5)
	{
		Vector3 position = global::DeepSeaManager.PortalEntranceTransform.position;
		float x = global::DeepSeaManager.PortalEntranceBounds.extents.x;
		Quaternion portalDirection = this.GetPortalDirection(this.ExitPortalDirection);
		Vector3 a = portalDirection * Vector3.back;
		Vector3 a2 = portalDirection * Vector3.right;
		float num = x * 0.3f;
		float num2 = x * 0.2f;
		List<Vector3> list = Facepunch.Pool.Get<List<Vector3>>();
		for (int i = 0; i < count; i++)
		{
			Vector3 vector = Vector3.zero;
			Vector3 lastCandidate = Vector3.zero;
			Func<Vector3, bool> <>9__0;
			for (int j = 0; j < 20; j++)
			{
				float d = UnityEngine.Random.Range(-num, num);
				float d2 = UnityEngine.Random.Range(-num2, num2);
				lastCandidate = position + a * 2000f + a2 * d + portalDirection * Vector3.forward * d2;
				IEnumerable<Vector3> source = list;
				Func<Vector3, bool> predicate;
				if ((predicate = <>9__0) == null)
				{
					predicate = (<>9__0 = ((Vector3 p) => Vector3.Distance(p, lastCandidate) < 250f));
				}
				if (!source.Any(predicate))
				{
					vector = lastCandidate;
					break;
				}
			}
			if (vector == Vector3.zero)
			{
				vector = lastCandidate;
			}
			list.Add(vector);
			(global::GameManager.server.CreateEntity(this.DeepSeaBillboardPrefab.resourcePath, vector, portalDirection, true) as global::IslandBillboard).Spawn();
		}
		Facepunch.Pool.FreeUnmanaged<Vector3>(ref list);
	}

	// Token: 0x06001EEA RID: 7914 RVA: 0x000BFD1C File Offset: 0x000BDF1C
	public void SpawnExitPortal()
	{
		float num = 300f;
		float offset = num / 2f;
		Bounds exitPortalBounds = this.GetExitPortalBounds(this.ExitPortalDirection, num, 300f, offset);
		Quaternion portalDirection = this.GetPortalDirection(this.ExitPortalDirection);
		Vector3 vector = exitPortalBounds.center + base.transform.position;
		global::DeepSeaPortal deepSeaPortal = global::GameManager.server.CreateEntity(this.PortalPrefab.resourcePath, vector, portalDirection, true) as global::DeepSeaPortal;
		deepSeaPortal.transform.localScale = exitPortalBounds.size;
		deepSeaPortal.PortalMode = global::DeepSeaPortal.PortalModeEnum.Exit;
		deepSeaPortal.Spawn();
		Vector3 a = portalDirection * Vector3.back;
		Vector3 pos = vector + a * -2000f;
		(global::GameManager.server.CreateEntity(this.MainIslandBillboardPrefab.resourcePath, pos, portalDirection, true) as global::IslandBillboard).Spawn();
	}

	// Token: 0x06001EEB RID: 7915 RVA: 0x000BFDF4 File Offset: 0x000BDFF4
	public void SpawnMainIslandBillboard()
	{
		Vector3 position = global::DeepSeaManager.PortalExitTransform.position;
		Quaternion portalDirection = this.GetPortalDirection(this.ExitPortalDirection);
		Vector3 a = portalDirection * Vector3.back;
		Vector3 pos = position + a * -2000f;
		(global::GameManager.server.CreateEntity(this.MainIslandBillboardPrefab.resourcePath, pos, portalDirection, true) as global::IslandBillboard).Spawn();
	}

	// Token: 0x06001EEC RID: 7916 RVA: 0x000BFE58 File Offset: 0x000BE058
	public Bounds GetEntrancePortalBounds(global::CardinalDirection direction, float depth, float height = 300f, float offset = 0f)
	{
		float num = 60f;
		Vector3 extents = SingletonComponent<global::ValidBounds>.Instance.worldBounds.extents;
		Vector3 vector = global::TerrainMeta.MarginSize / 2f;
		float num2 = Mathf.Min(Mathf.Min(extents.x, extents.z), Mathf.Min(vector.x, vector.z));
		float num3 = ConVar.vehicle.world_boundary_force_start_distance - ConVar.vehicle.world_boundary_force_offset;
		float b = num2 - num3 - depth / 2f - num;
		float x = num2 * 2f;
		float num4 = Mathf.Min(global::TerrainMeta.Size.x / 2f + ConVar.DeepSea.island_portal_terrain_distance, b);
		num4 += offset;
		Vector3 size = new Vector3(x, height, depth);
		switch (direction)
		{
		case global::CardinalDirection.North:
			return new Bounds(new Vector3(0f, 0f, num4), size);
		case global::CardinalDirection.East:
			return new Bounds(new Vector3(num4, 0f, 0f), size);
		case global::CardinalDirection.South:
			return new Bounds(new Vector3(0f, 0f, -num4), size);
		case global::CardinalDirection.West:
			return new Bounds(new Vector3(-num4, 0f, 0f), size);
		default:
			return default(Bounds);
		}
	}

	// Token: 0x06001EED RID: 7917 RVA: 0x000BFF90 File Offset: 0x000BE190
	public Bounds GetExitPortalBounds(global::CardinalDirection direction, float depth, float height = 300f, float offset = 0f)
	{
		switch (direction)
		{
		case global::CardinalDirection.North:
			return new Bounds(new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / 2f - offset), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, height, depth));
		case global::CardinalDirection.East:
			return new Bounds(new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / 2f - offset, 0f, 0f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.z, height, depth));
		case global::CardinalDirection.South:
			return new Bounds(new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / -2f + offset), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, height, depth));
		case global::CardinalDirection.West:
			return new Bounds(new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / -2f + offset, 0f, 0f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.z, height, depth));
		default:
			return default(Bounds);
		}
	}

	// Token: 0x06001EEE RID: 7918 RVA: 0x000C00D0 File Offset: 0x000BE2D0
	private Quaternion GetPortalDirection(global::CardinalDirection direction)
	{
		return Quaternion.LookRotation(direction.ToVectorDirection(), Vector3.up);
	}

	// Token: 0x06001EEF RID: 7919 RVA: 0x000C00E4 File Offset: 0x000BE2E4
	public Vector3 GetDeepSeaEntrancePosition(global::BaseEntity entity)
	{
		Vector3 vector = this.SetToOceanHeight(global::DeepSeaManager.DeepSeaBounds.center);
		global::DeepSeaPortal inputPortal;
		global::DeepSeaPortal deepSeaPortal;
		if (!this.FindPortals(out inputPortal, out deepSeaPortal))
		{
			Debug.LogWarning("No entrance/exit portals found in deep sea, defaulting to center of deep sea");
			return vector;
		}
		Vector3 normalizedPosition = this.ConvertInputPositionToOutputPosition(inputPortal, deepSeaPortal, entity.transform.position);
		Vector3 result;
		if (this.FindUnoccupiedPortalSpawnLocation(normalizedPosition, deepSeaPortal.WorldSpaceBounds().ToBounds(), vector, entity.bounds, out result, 20f))
		{
			return result;
		}
		return deepSeaPortal.transform.position;
	}

	// Token: 0x06001EF0 RID: 7920 RVA: 0x000C0164 File Offset: 0x000BE364
	public Vector3 GetDeepSeaExitPosition(global::BaseEntity entity)
	{
		Vector3 result = (global::SpawnHandler.GetSpawnPoint() != null) ? global::SpawnHandler.GetSpawnPoint().pos : Vector3.zero;
		global::DeepSeaPortal deepSeaPortal;
		global::DeepSeaPortal inputPortal;
		if (!this.FindPortals(out deepSeaPortal, out inputPortal))
		{
			Debug.LogWarning("No entrance/exit portals found in deep sea, defaulting to spawn beach");
			return result;
		}
		Vector3 normalizedPosition = this.ConvertInputPositionToOutputPosition(inputPortal, deepSeaPortal, entity.transform.position);
		Vector3 centerOfArea = this.SetToOceanHeight(global::TerrainMeta.Center);
		Vector3 result2;
		if (this.FindUnoccupiedPortalSpawnLocation(normalizedPosition, deepSeaPortal.WorldSpaceBounds().ToBounds(), centerOfArea, entity.bounds, out result2, 20f))
		{
			return result2;
		}
		return deepSeaPortal.transform.position;
	}

	// Token: 0x06001EF1 RID: 7921 RVA: 0x000C01F8 File Offset: 0x000BE3F8
	public bool FindPortals(out global::DeepSeaPortal entrancePortal, out global::DeepSeaPortal exitPortal)
	{
		entrancePortal = null;
		exitPortal = null;
		foreach (global::DeepSeaPortal deepSeaPortal in global::DeepSeaManager.ServerPortals)
		{
			if (deepSeaPortal.PortalMode == global::DeepSeaPortal.PortalModeEnum.Entrance)
			{
				entrancePortal = deepSeaPortal;
			}
			else if (deepSeaPortal.PortalMode == global::DeepSeaPortal.PortalModeEnum.Exit)
			{
				exitPortal = deepSeaPortal;
			}
		}
		return entrancePortal != null && exitPortal != null;
	}

	// Token: 0x06001EF2 RID: 7922 RVA: 0x000C0278 File Offset: 0x000BE478
	private Vector3 ConvertInputPositionToOutputPosition(global::DeepSeaPortal inputPortal, global::DeepSeaPortal outputPortal, Vector3 worldPosition)
	{
		Vector3 position = inputPortal.transform.InverseTransformPoint(worldPosition);
		position.x *= -1f;
		Vector3 target = outputPortal.transform.TransformPoint(position);
		return outputPortal.WorldSpaceBounds().ClosestPoint(target);
	}

	// Token: 0x06001EF3 RID: 7923 RVA: 0x000C02C0 File Offset: 0x000BE4C0
	private Vector3 AdjustPortalExitPosition(Vector3 position, Vector3 centerOfArea, float distanceToMove = 250f)
	{
		position = this.SetToOceanHeight(position);
		return Vector3.MoveTowards(position, centerOfArea, distanceToMove);
	}

	// Token: 0x06001EF4 RID: 7924 RVA: 0x000C02D4 File Offset: 0x000BE4D4
	private Vector3 SetToOceanHeight(Vector3 position)
	{
		position.y = 0f;
		return position;
	}

	// Token: 0x06001EF5 RID: 7925 RVA: 0x000C02E4 File Offset: 0x000BE4E4
	private bool FindUnoccupiedPortalSpawnLocation(Vector3 normalizedPosition, Bounds portalWorldBounds, Vector3 centerOfArea, Bounds entityBounds, out Vector3 spawnPos, float distanceToMove = 20f)
	{
		Vector3 vector = this.AdjustPortalExitPosition(normalizedPosition, centerOfArea, distanceToMove);
		Vector3 vector2 = this.AdjustPortalExitPosition(portalWorldBounds.min, centerOfArea, distanceToMove);
		Vector3 vector3 = this.AdjustPortalExitPosition(portalWorldBounds.max, centerOfArea, distanceToMove);
		float duration = 30f;
		if (ConVar.DeepSea.debug_portal_spawnattempts)
		{
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Sphere(vector, duration, Color.yellow, 10f, true, true), Array.Empty<object>());
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Text(vector, duration, Color.yellow, "Start", true, false), Array.Empty<object>());
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Sphere(vector2, duration, Color.yellow, 10f, true, true), Array.Empty<object>());
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Text(vector2, duration, Color.yellow, "Min", true, false), Array.Empty<object>());
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Sphere(vector3, duration, Color.yellow, 10f, true, true), Array.Empty<object>());
			global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Text(vector3, duration, Color.yellow, "Max", true, false), Array.Empty<object>());
		}
		float magnitude = entityBounds.extents.magnitude;
		if (this.TestPortalSpawnLocations(vector, vector2, magnitude, out spawnPos))
		{
			return true;
		}
		if (this.TestPortalSpawnLocations(vector, vector3, magnitude, out spawnPos))
		{
			return true;
		}
		spawnPos = default(Vector3);
		return false;
	}

	// Token: 0x06001EF6 RID: 7926 RVA: 0x000C0418 File Offset: 0x000BE618
	private bool TestPortalSpawnLocations(Vector3 startPos, Vector3 endPos, float radius, out Vector3 spawnPos)
	{
		Vector3 vector = startPos;
		int num = 0;
		while (Vector3.Distance(vector, endPos) > 1f && num++ < 100)
		{
			bool flag = this.IsValidPortalSpawnLocation(vector, radius, null);
			if (ConVar.DeepSea.debug_portal_spawnattempts)
			{
				Color color = flag ? Color.green : Color.red;
				float duration = 30f;
				global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Sphere(vector, duration, color, radius, true, true), Array.Empty<object>());
				global::ConsoleNetwork.BroadcastToAdmins(global::DDrawCommand.Text(vector, duration, color, num.ToString(), true, false), Array.Empty<object>());
			}
			if (flag)
			{
				spawnPos = vector;
				return true;
			}
			vector = Vector3.MoveTowards(vector, endPos, radius);
		}
		spawnPos = default(Vector3);
		return false;
	}

	// Token: 0x06001EF7 RID: 7927 RVA: 0x000C04C0 File Offset: 0x000BE6C0
	public bool IsValidPortalSpawnLocation(Vector3 position, float radius, global::BasePlayer ignorePlayer = null)
	{
		using (PooledList<Collider> pooledList = Facepunch.Pool.Get<PooledList<Collider>>())
		{
			global::GamePhysics.OverlapSphere(position, radius, pooledList, 1218511105, QueryTriggerInteraction.Ignore);
			if (pooledList.Any<Collider>())
			{
				foreach (Collider collider in pooledList)
				{
					if (!(collider == null) && (!collider.gameObject.IsOnLayer(Rust.Layer.World) || !(collider.gameObject.name == "TerrainMargin")) && !(collider.ToBaseEntity(false) is global::DeepSeaPortal))
					{
						if (ConVar.DeepSea.debug_portal_spawnattempts)
						{
							Debug.Log("Invalid portal spawn pos: " + collider.name);
						}
						return false;
					}
				}
			}
		}
		using (PooledList<global::BasePlayer> pooledList2 = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
		{
			global::Vis.Entities<global::BasePlayer>(position, radius, pooledList2, 131072, QueryTriggerInteraction.Ignore);
			using (List<global::BasePlayer>.Enumerator enumerator2 = pooledList2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					if (!(enumerator2.Current == ignorePlayer))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06001EF8 RID: 7928 RVA: 0x000C0614 File Offset: 0x000BE814
	public static global::CardinalDirection GetEntrancePortalDirection()
	{
		if (ConVar.DeepSea.forceEntrancePortalDirection > 0)
		{
			return (global::CardinalDirection)ConVar.DeepSea.forceEntrancePortalDirection;
		}
		return Mathf.RoundToInt(global::TerrainMeta.LootAxisAngle / 90f) + global::CardinalDirection.North;
	}

	// Token: 0x06001EF9 RID: 7929 RVA: 0x000C0638 File Offset: 0x000BE838
	public override void ServerInit()
	{
		base.ServerInit();
		if (!ConVar.DeepSea.enabled || global::WaterSystem.Instance == null)
		{
			base.Invoke(new Action(this.CloseAndDestroyDeepSea), 5f);
			return;
		}
		if (!base.IsInvoking(new Action(this.ServerTick)))
		{
			base.InvokeRepeating(new Action(this.ServerTick), 5f, 1f);
		}
		this.FillVehicleWhitelist();
		this.GeneratePortalDirections();
		this.SpawnPortals();
		if (this.wipeSteps != null && this.wipeSteps.Length != 0)
		{
			Array.Sort<global::DeepSeaManager.WipeStep>(this.wipeSteps, (global::DeepSeaManager.WipeStep a, global::DeepSeaManager.WipeStep b) => b.timeLeft.CompareTo(a.timeLeft));
		}
		if (Rust.Application.isLoadingSave)
		{
			base.StartCoroutine(this.WaitAndRestoreNavMeshes());
		}
	}

	// Token: 0x06001EFA RID: 7930 RVA: 0x000C0708 File Offset: 0x000BE908
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (base.IsOpen() && this.serverVolumesParent == null)
		{
			this.CreateRadVolumes();
		}
	}

	// Token: 0x06001EFB RID: 7931 RVA: 0x000C072C File Offset: 0x000BE92C
	public void ServerTick()
	{
		if (!base.IsOpen() && !base.IsBusy())
		{
			if (this.TimeToNextOpening <= 0f)
			{
				this.OpenDeepSea();
			}
			else
			{
				float num = this.TimeToNextOpening;
				this.TimeToNextOpening = num - 1f;
			}
		}
		if (base.IsOpen() && !base.IsBusy())
		{
			if (this.TimeToWipe <= 0f)
			{
				this.CloseDeepSea(false);
				return;
			}
			float num = this.TimeToWipe;
			this.TimeToWipe = num - 1f;
			this.ProcessWipeSteps();
			float wipeRadiationPhaseDuration = ConVar.DeepSea.wipeRadiationPhaseDuration;
			bool flag = this.TimeToWipe <= wipeRadiationPhaseDuration && this.TimeToWipe > 0f;
			base.SetFlag(global::BaseEntity.Flags.Reserved1, flag, false, true);
			if (this.wipeRadiationVolume != null && wipeRadiationPhaseDuration > 0f)
			{
				if (flag)
				{
					float time = 1f - Mathf.Clamp01(this.TimeToWipe / wipeRadiationPhaseDuration);
					float radiationAmountOverride = Mathf.Lerp(0f, 60f, this.EndWipeRadiationCurve.Evaluate(time));
					this.wipeRadiationVolume.RadiationAmountOverride = radiationAmountOverride;
					if (!this.wipeRadiationVolume.gameObject.activeSelf)
					{
						this.wipeRadiationVolume.SetActive(true);
						return;
					}
				}
				else if (this.TimeToWipe > wipeRadiationPhaseDuration)
				{
					this.wipeRadiationVolume.SetActive(false);
					this.wipeRadiationVolume.RadiationAmountOverride = 0f;
				}
			}
		}
	}

	// Token: 0x06001EFC RID: 7932 RVA: 0x000C0888 File Offset: 0x000BEA88
	private void ResetWipeSteps()
	{
		this.nextWipeStepIndex = 0;
	}

	// Token: 0x06001EFD RID: 7933 RVA: 0x000C0894 File Offset: 0x000BEA94
	private void ProcessWipeSteps()
	{
		if (this.wipeSteps == null || this.wipeSteps.Length == 0)
		{
			return;
		}
		while (this.nextWipeStepIndex < this.wipeSteps.Length && this.TimeToWipe > 0f && this.TimeToWipe <= this.wipeSteps[this.nextWipeStepIndex].timeLeft)
		{
			global::DeepSeaManager.WipeStep step = this.wipeSteps[this.nextWipeStepIndex];
			this.OnWipeStepReached(step);
			this.nextWipeStepIndex++;
		}
	}

	// Token: 0x06001EFE RID: 7934 RVA: 0x000C0918 File Offset: 0x000BEB18
	private void OnWipeStepReached(global::DeepSeaManager.WipeStep step)
	{
		int num = Mathf.CeilToInt(step.timeLeft / 60f);
		if (num < 1)
		{
			num = 1;
		}
		string text = num.ToString();
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (global::DeepSeaManager.IsInsideDeepSea(basePlayer))
			{
				basePlayer.ShowToast(global::GameTip.Styles.Blue_Long, step.message, true, new string[]
				{
					text
				});
			}
		}
		if (step.triggerFloatingCityAlarm)
		{
			foreach (global::DeepSeaFloatingCity deepSeaFloatingCity in global::DeepSeaManager.ServerFloatingCities)
			{
				deepSeaFloatingCity.TriggerWipeAlarm(step.alarmEffect);
			}
		}
	}

	// Token: 0x06001EFF RID: 7935 RVA: 0x000C09F0 File Offset: 0x000BEBF0
	public void MoveToDeepSea(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return;
		}
		if (entity.isClient)
		{
			Debug.LogError("DeepSea: Can't move a clientside entity to the deep sea");
			return;
		}
		if (global::DeepSeaManager.IsInsideDeepSea(entity))
		{
			Debug.LogWarning(string.Format("DeepSea: Trying to move entity {0} into the deep sea but it's already inside", entity));
			return;
		}
		global::DeepSeaManager.PreTeleportEntity(entity);
		Vector3 deepSeaEntrancePosition = this.GetDeepSeaEntrancePosition(entity);
		global::DeepSeaManager.TeleportEntity(entity, deepSeaEntrancePosition);
		global::DeepSeaManager.PostTeleportEntity(entity);
		global::DeepSeaManager.NotifyEntityMovedToDeepSea(entity);
	}

	// Token: 0x06001F00 RID: 7936 RVA: 0x000C0A54 File Offset: 0x000BEC54
	public void MoveToMainIsland(global::BaseEntity entity)
	{
		if (entity == null)
		{
			return;
		}
		if (entity.isClient)
		{
			Debug.LogError("DeepSea: Can't move a clientside entity to the main island");
			return;
		}
		if (!global::DeepSeaManager.IsInsideDeepSea(entity))
		{
			Debug.LogWarning(string.Format("DeepSea: Trying to remove entity {0} from the deep sea but not inside it", entity));
			return;
		}
		Vector3 deepSeaExitPosition = this.GetDeepSeaExitPosition(entity);
		global::DeepSeaManager.PreTeleportEntity(entity);
		global::DeepSeaManager.TeleportEntity(entity, deepSeaExitPosition);
		global::DeepSeaManager.PostTeleportEntity(entity);
		global::DeepSeaManager.NotifyEntityMovedToMainIsland(entity);
	}

	// Token: 0x06001F01 RID: 7937 RVA: 0x000C0AB8 File Offset: 0x000BECB8
	private static void PreTeleportEntity(global::BaseEntity entity)
	{
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null)
		{
			global::DeepSeaManager.PreTeleportPlayer(basePlayer);
			return;
		}
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		global::BaseVehicle.GetPassengersForVehicle(entity, list);
		foreach (global::BasePlayer player in list)
		{
			global::DeepSeaManager.PreTeleportPlayer(player);
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
	}

	// Token: 0x06001F02 RID: 7938 RVA: 0x000C0B28 File Offset: 0x000BED28
	private static void PreTeleportPlayer(global::BasePlayer player)
	{
		if (player.IsNpcPlayer())
		{
			return;
		}
		player.SetPlayerFlag(global::BasePlayer.PlayerFlags.ReceivingSnapshot, true);
		player.ClientRPC(global::RpcTarget.Player("StartLoading", player));
		if (!player.isMounted)
		{
			player.StartSleeping();
		}
	}

	// Token: 0x06001F03 RID: 7939 RVA: 0x000C0B5C File Offset: 0x000BED5C
	private static void TeleportEntity(global::BaseEntity entity, Vector3 position)
	{
		bool arg = global::DeepSeaManager.IsInsideDeepSea(position);
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null && basePlayer.IsNonNpcPlayer())
		{
			if (!basePlayer.isMounted)
			{
				basePlayer.Teleport(position);
			}
			global::PointEntity<global::DeepSeaManager>.ServerInstance.ClientRPC(global::RpcTarget.Player("CLIENT_PlayerEnterOrLeaveDeepSea", basePlayer), arg);
			return;
		}
		entity.transform.position = position;
		entity.ClientRPC(global::RpcTarget.NetworkGroup("SnapPositionTo"), position, entity.transform.eulerAngles);
	}

	// Token: 0x06001F04 RID: 7940 RVA: 0x000C0BD0 File Offset: 0x000BEDD0
	private static void PostTeleportEntity(global::BaseEntity entity)
	{
		List<global::BasePlayer> list = Facepunch.Pool.Get<List<global::BasePlayer>>();
		Dictionary<global::BasePlayer, global::BaseMountable> dictionary = Facepunch.Pool.Get<Dictionary<global::BasePlayer, global::BaseMountable>>();
		global::BaseVehicle.GetPassengersForVehicle(entity, list);
		foreach (global::BasePlayer basePlayer in list)
		{
			global::BaseMountable mounted = basePlayer.GetMounted();
			if (mounted != null)
			{
				dictionary[basePlayer] = mounted;
			}
			basePlayer.EnsureDismounted();
			basePlayer.SendNetworkUpdateImmediate();
		}
		entity.UpdateNetworkGroup();
		foreach (global::BasePlayer basePlayer2 in list)
		{
			basePlayer2.UpdateNetworkGroup();
		}
		entity.SendNetworkUpdateImmediate();
		foreach (global::BasePlayer basePlayer3 in list)
		{
			basePlayer3.SendNetworkUpdateImmediate();
		}
		foreach (KeyValuePair<global::BasePlayer, global::BaseMountable> keyValuePair in dictionary)
		{
			global::BaseMountable value = keyValuePair.Value;
			if (value != null)
			{
				value.MountPlayer(keyValuePair.Key);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer>(ref list);
		Facepunch.Pool.FreeUnmanaged<global::BasePlayer, global::BaseMountable>(ref dictionary);
	}

	// Token: 0x06001F05 RID: 7941 RVA: 0x000C0D38 File Offset: 0x000BEF38
	private static void NotifyEntityMovedToMainIsland(global::BaseEntity entity)
	{
		global::IReceiveDeepSeaNotifications receiveDeepSeaNotifications = entity as global::IReceiveDeepSeaNotifications;
		if (receiveDeepSeaNotifications == null)
		{
			return;
		}
		receiveDeepSeaNotifications.OnExitDeepSea();
	}

	// Token: 0x06001F06 RID: 7942 RVA: 0x000C0D58 File Offset: 0x000BEF58
	private static void NotifyEntityMovedToDeepSea(global::BaseEntity entity)
	{
		global::IReceiveDeepSeaNotifications receiveDeepSeaNotifications = entity as global::IReceiveDeepSeaNotifications;
		if (receiveDeepSeaNotifications == null)
		{
			return;
		}
		receiveDeepSeaNotifications.OnEnterDeepSea();
	}

	// Token: 0x06001F07 RID: 7943 RVA: 0x000C0D78 File Offset: 0x000BEF78
	private void DestroyRadVolumes()
	{
		if (this.serverVolumesParent != null && this.serverVolumesParent.gameObject != null)
		{
			UnityEngine.Object.Destroy(this.serverVolumesParent.gameObject);
			this.serverVolumesParent = null;
		}
	}

	// Token: 0x06001F08 RID: 7944 RVA: 0x000C0DB4 File Offset: 0x000BEFB4
	private void CreateRadVolumes()
	{
		this.DestroyRadVolumes();
		if (this.serverVolumesParent == null)
		{
			this.serverVolumesParent = new GameObject("Volumes").transform;
			this.serverVolumesParent.SetParent(base.transform, false);
		}
		global::CardinalDirection cardinalDirection = global::DeepSeaManager.GetEntrancePortalDirection().Opposite();
		if (cardinalDirection != global::CardinalDirection.West)
		{
			this.CreateRadiationVolume("DeepSea_RadVolume_Left", new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / -2f, 0f, 0f), new Vector3(250f, global::DeepSeaManager.DeepSeaBounds.size.y, global::DeepSeaManager.DeepSeaBounds.size.z));
		}
		if (cardinalDirection != global::CardinalDirection.East)
		{
			this.CreateRadiationVolume("DeepSea_RadVolume_Right", new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x / 2f, 0f, 0f), new Vector3(250f, global::DeepSeaManager.DeepSeaBounds.size.y, global::DeepSeaManager.DeepSeaBounds.size.z));
		}
		if (cardinalDirection != global::CardinalDirection.North)
		{
			this.CreateRadiationVolume("DeepSea_RadVolume_Front", new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / 2f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, global::DeepSeaManager.DeepSeaBounds.size.y, 250f));
		}
		if (cardinalDirection != global::CardinalDirection.South)
		{
			this.CreateRadiationVolume("DeepSea_RadVolume_Back", new Vector3(0f, 0f, global::DeepSeaManager.DeepSeaBounds.size.z / -2f), new Vector3(global::DeepSeaManager.DeepSeaBounds.size.x, global::DeepSeaManager.DeepSeaBounds.size.y, 250f));
		}
		this.wipeRadiationVolume = this.CreateRadiationVolume("DeepSea_RadVolume_Wipe", Vector3.zero, global::DeepSeaManager.DeepSeaBounds.size);
		this.wipeRadiationVolume.SetActive(false);
	}

	// Token: 0x06001F09 RID: 7945 RVA: 0x000C0FA4 File Offset: 0x000BF1A4
	private global::TriggerRadiation CreateRadiationVolume(string name, Vector3 pos, Vector3 size)
	{
		BoxCollider boxCollider = this.CreateCollider(name, pos, size, this.serverVolumesParent, false);
		boxCollider.isTrigger = true;
		boxCollider.gameObject.SetLayerRecursive(18);
		global::TriggerRadiation triggerRadiation = boxCollider.gameObject.AddComponent<global::TriggerRadiation>();
		triggerRadiation.InterestLayers = 131072;
		triggerRadiation.usePerAxisFalloff = true;
		triggerRadiation.BypassArmor = true;
		if (size.x == 250f)
		{
			triggerRadiation.falloffPerAxis.x = 60f;
		}
		if (size.y == 250f)
		{
			triggerRadiation.falloffPerAxis.y = 60f;
		}
		if (size.z == 250f)
		{
			triggerRadiation.falloffPerAxis.z = 60f;
		}
		return triggerRadiation;
	}

	// Token: 0x06001F0A RID: 7946 RVA: 0x000C1058 File Offset: 0x000BF258
	public void OpenDeepSea()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.OpenDeepSeaAsync());
	}

	// Token: 0x06001F0B RID: 7947 RVA: 0x000C1070 File Offset: 0x000BF270
	private IEnumerator OpenDeepSeaAsync()
	{
		Interface.CallHook("OnDeepSeaOpen", this);
		global::DeepSeaManager.Log("Opening...");
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, false);
		this.TimeToWipe = ConVar.DeepSea.wipeDuration;
		this.TimeToNextOpening = 0f;
		yield return this.GenerateContentAsync();
		yield return this.TriggerSpawnGroups();
		yield return this.GenerateIslandNavMeshes();
		if (global::DeepSeaManager.GetEntrancePortalDirection() != this.EntrancePortalDirection)
		{
			this.SpawnPortals();
		}
		this.SpawnBillboards();
		this.NetworkTreesScale();
		this.SpawnGhostShipHackableCrate();
		this.CreateRadVolumes();
		base.SetFlag(global::BaseEntity.Flags.Open, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, false);
		this.ResetWipeSteps();
		Facepunch.Rust.Analytics.Azure.OnDeepSeaToggled(true);
		global::DeepSeaManager.Log("Done!");
		Interface.CallHook("OnDeepSeaOpened", this);
		yield break;
	}

	// Token: 0x06001F0C RID: 7948 RVA: 0x000C1080 File Offset: 0x000BF280
	public void CloseDeepSea(bool forceClose = false)
	{
		if (!forceClose && !base.IsOpen())
		{
			return;
		}
		base.StopAllCoroutines();
		base.StartCoroutine(this.CloseDeepSeaAsync());
	}

	// Token: 0x06001F0D RID: 7949 RVA: 0x000C10A4 File Offset: 0x000BF2A4
	private IEnumerator CloseDeepSeaAsync()
	{
		Interface.CallHook("OnDeepSeaClose", this);
		global::DeepSeaManager.Log("Closing...");
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, false);
		this.TimeToWipe = 0f;
		this.KillAllBillboards();
		this.DestroyRadVolumes();
		int num;
		for (int i = 0; i < 3; i = num + 1)
		{
			yield return this.KillAllEntitiesAsync();
			num = i;
		}
		global::DeepSeaManager.ClearDeepSeaTerrainData();
		global::BoatAICoordination.WipeCoordination();
		this.foodTollPaid.Clear();
		if (this.wipeRadiationVolume != null)
		{
			this.wipeRadiationVolume.gameObject.SetActive(false);
			this.wipeRadiationVolume.RadiationAmountOverride = 0f;
		}
		if (global::BaseGameMode.GetActiveGameMode(true) == null || !global::BaseGameMode.GetActiveGameMode(true).blockMapInDeepSea)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.allPlayerList)
			{
				if (basePlayer != null)
				{
					basePlayer.ServerClearFog(false, true);
				}
			}
		}
		this.TimeToNextOpening = ConVar.DeepSea.wipeCooldown;
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, false);
		global::DeepSeaManager.Log("All cleared!");
		if (!ConVar.DeepSea.enabled)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		Facepunch.Rust.Analytics.Azure.OnDeepSeaToggled(false);
		Interface.CallHook("OnDeepSeaClosed", this);
		yield break;
	}

	// Token: 0x06001F0E RID: 7950 RVA: 0x000C10B4 File Offset: 0x000BF2B4
	public void CloseAndOpenDeepSea()
	{
		base.StopAllCoroutines();
		base.StartCoroutine(this.CloseAndOpenDeepSeaAsync());
	}

	// Token: 0x06001F0F RID: 7951 RVA: 0x000C10CC File Offset: 0x000BF2CC
	public IEnumerator CloseAndOpenDeepSeaAsync()
	{
		yield return this.CloseDeepSeaAsync();
		yield return this.OpenDeepSeaAsync();
		yield break;
	}

	// Token: 0x06001F10 RID: 7952 RVA: 0x000C10DC File Offset: 0x000BF2DC
	public void CloseAndDestroyDeepSea()
	{
		if (base.IsOpen())
		{
			base.Invoke(delegate()
			{
				this.CloseDeepSea(false);
			}, 5f);
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06001F11 RID: 7953 RVA: 0x000C1108 File Offset: 0x000BF308
	private IEnumerator KillAllEntitiesAsync()
	{
		HashSet<global::BaseEntity> entities = Facepunch.Pool.Get<HashSet<global::BaseEntity>>();
		this.GetAllDeepSeaEntities(entities, true);
		foreach (global::BasePlayer basePlayer in entities.OfType<global::BasePlayer>().ToList<global::BasePlayer>())
		{
			if (basePlayer.IsDead() || basePlayer.IsDestroyed)
			{
				entities.Remove(basePlayer);
			}
			else
			{
				if (basePlayer.IsNpc)
				{
					basePlayer.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					basePlayer.Hurt(1000f, Rust.DamageType.Radiation, null, true);
					if (basePlayer.IsAlive())
					{
						global::PointEntity<global::DeepSeaManager>.ServerInstance.ClientRPC(global::RpcTarget.Player("CLIENT_ClearDeepSeaShoreData", basePlayer));
					}
				}
				entities.Remove(basePlayer);
			}
		}
		foreach (global::BaseEntity baseEntity in entities)
		{
			if (!(baseEntity == null) && !baseEntity.IsDestroyed)
			{
				try
				{
					baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				catch (Exception arg)
				{
					Debug.LogError(string.Format("DeepSea: Wipe exception when killing entity {0}\n{1}", baseEntity.PrefabName, arg));
				}
				yield return null;
			}
		}
		HashSet<global::BaseEntity>.Enumerator enumerator2 = default(HashSet<global::BaseEntity>.Enumerator);
		global::DeepSeaManager.ServerIslands.Clear();
		global::DeepSeaManager.ServerGhostShips.Clear();
		global::DeepSeaManager.ServerFloatingCities.Clear();
		global::DeepSeaManager.ServerRHIBS.Clear();
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref entities);
		yield break;
		yield break;
	}

	// Token: 0x06001F12 RID: 7954 RVA: 0x000C1118 File Offset: 0x000BF318
	public void GetAllDeepSeaEntities(HashSet<global::BaseEntity> entities, bool skipParented = true)
	{
		global::DeepSeaManager.<>c__DisplayClass112_0 CS$<>8__locals1;
		CS$<>8__locals1.skipParented = skipParented;
		CS$<>8__locals1.entities = entities;
		global::DeepSeaManager.<GetAllDeepSeaEntities>g__AddAll|112_0(global::DeepSeaManager.ServerIslands, ref CS$<>8__locals1);
		global::DeepSeaManager.<GetAllDeepSeaEntities>g__AddAll|112_0(global::DeepSeaManager.ServerGhostShips, ref CS$<>8__locals1);
		global::DeepSeaManager.<GetAllDeepSeaEntities>g__AddAll|112_0(global::DeepSeaManager.ServerFloatingCities, ref CS$<>8__locals1);
		global::DeepSeaManager.<GetAllDeepSeaEntities>g__AddAll|112_0(global::DeepSeaManager.ServerRHIBS, ref CS$<>8__locals1);
		foreach (Networkable networkable in global::BaseNetworkable.DeepSeaGroup.networkables)
		{
			global::DeepSeaManager.<GetAllDeepSeaEntities>g__TryAddEntity|112_1(global::BaseNetworkable.serverEntities.Find(networkable.ID) as global::BaseEntity, ref CS$<>8__locals1);
		}
		foreach (Networkable networkable2 in global::BaseNetworkable.GlobalNetworkGroup.networkables)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(networkable2.ID) as global::BaseEntity;
			if (baseEntity != null && global::DeepSeaManager.IsInsideDeepSea(baseEntity))
			{
				global::DeepSeaManager.<GetAllDeepSeaEntities>g__TryAddEntity|112_1(baseEntity, ref CS$<>8__locals1);
			}
		}
		foreach (Networkable networkable3 in global::BaseNetworkable.LimboNetworkGroup.networkables)
		{
			global::BaseEntity baseEntity2 = global::BaseNetworkable.serverEntities.Find(networkable3.ID) as global::BaseEntity;
			if (baseEntity2 != null && global::DeepSeaManager.IsInsideDeepSea(baseEntity2))
			{
				global::DeepSeaManager.<GetAllDeepSeaEntities>g__TryAddEntity|112_1(baseEntity2, ref CS$<>8__locals1);
			}
		}
		foreach (KeyValuePair<uint, Group> keyValuePair in Network.Net.sv.visibility.Groups)
		{
			Group value = keyValuePair.Value;
			if (Network.Net.sv.visibility.DeconstructGroupId((int)value.ID).Item3 == 4)
			{
				foreach (Networkable networkable4 in keyValuePair.Value.networkables)
				{
					global::DeepSeaManager.<GetAllDeepSeaEntities>g__TryAddEntity|112_1(global::BaseNetworkable.serverEntities.Find(networkable4.ID) as global::BaseEntity, ref CS$<>8__locals1);
				}
			}
		}
	}

	// Token: 0x06001F13 RID: 7955 RVA: 0x000C1380 File Offset: 0x000BF580
	private void FillVehicleWhitelist()
	{
		foreach (global::BaseEntity baseEntity in this.vehicleWhitelist)
		{
			this.vehiclePrefabWhitelist.Add(baseEntity.prefabID);
		}
	}

	// Token: 0x06001F14 RID: 7956 RVA: 0x000C13E0 File Offset: 0x000BF5E0
	private void NetworkTreesScale()
	{
		HashSet<global::TreeEntity> hashSet = Facepunch.Pool.Get<HashSet<global::TreeEntity>>();
		global::DeepSeaManager.<NetworkTreesScale>g__GetAllDeepSeaTrees|114_0(hashSet);
		foreach (global::TreeEntity treeEntity in hashSet)
		{
			treeEntity.networkEntityScale = true;
			treeEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
		Facepunch.Pool.FreeUnmanaged<global::TreeEntity>(ref hashSet);
	}

	// Token: 0x06001F15 RID: 7957 RVA: 0x000C1448 File Offset: 0x000BF648
	public static ValueTuple<bool, Translate.Phrase> CanTeleportToMainIsland(global::BaseEntity entity)
	{
		return global::DeepSeaManager.IsAllowedInDeepSea(entity, false);
	}

	// Token: 0x06001F16 RID: 7958 RVA: 0x000C1454 File Offset: 0x000BF654
	public static ValueTuple<bool, Translate.Phrase> CanTeleportToDeepSea(global::BaseEntity entity)
	{
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance != null && global::PointEntity<global::DeepSeaManager>.ServerInstance.TimeToWipe <= ConVar.DeepSea.wipeRadiationPhaseDuration)
		{
			return new ValueTuple<bool, Translate.Phrase>(false, global::DeepSeaManager.AboutToClose_Phrase);
		}
		return global::DeepSeaManager.IsAllowedInDeepSea(entity, true);
	}

	// Token: 0x06001F17 RID: 7959 RVA: 0x000C1488 File Offset: 0x000BF688
	private static ValueTuple<bool, Translate.Phrase> IsAllowedInDeepSea(global::BaseEntity entity, bool fromMainLand)
	{
		if (global::PointEntity<global::DeepSeaManager>.ServerInstance == null)
		{
			return new ValueTuple<bool, Translate.Phrase>(false, null);
		}
		if (entity.HasParent())
		{
			return new ValueTuple<bool, Translate.Phrase>(false, null);
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer == null)
		{
			using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
			{
				global::BaseVehicle.GetPassengersForVehicle(entity, pooledList);
				using (List<global::BasePlayer>.Enumerator enumerator = pooledList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsNpcPlayer())
						{
							return new ValueTuple<bool, Translate.Phrase>(false, null);
						}
					}
				}
			}
			global::BaseVehicle baseVehicle = entity as global::BaseVehicle;
			if (baseVehicle == null)
			{
				return new ValueTuple<bool, Translate.Phrase>(false, null);
			}
			if (baseVehicle is global::BaseBoat)
			{
				bool flag = global::PointEntity<global::DeepSeaManager>.ServerInstance.vehiclePrefabWhitelist.Contains(baseVehicle.prefabID);
				if (flag)
				{
					global::PlayerBoat playerBoat = baseVehicle as global::PlayerBoat;
					if (playerBoat != null)
					{
						OBB obb = playerBoat.WorldSpaceBounds();
						float radius = Mathf.Max(new float[]
						{
							obb.extents.x,
							obb.extents.z,
							obb.extents.y
						});
						using (PooledList<global::BaseVehicle> pooledList2 = Facepunch.Pool.Get<PooledList<global::BaseVehicle>>())
						{
							global::Vis.Entities<global::BaseVehicle>(obb.position, radius, pooledList2, 32768, QueryTriggerInteraction.Ignore);
							using (List<global::BaseVehicle>.Enumerator enumerator2 = pooledList2.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									global::BaseVehicle baseVehicle2 = enumerator2.Current;
									if (!baseVehicle2.isClient && (baseVehicle2 is global::PlayerHelicopter || baseVehicle2 is global::BaseBoat || baseVehicle2 is global::BaseSubmarine) && !global::PointEntity<global::DeepSeaManager>.ServerInstance.vehiclePrefabWhitelist.Contains(baseVehicle2.prefabID))
									{
										return new ValueTuple<bool, Translate.Phrase>(false, global::DeepSeaManager.UnauthorizedVehicle_Phrase);
									}
								}
								goto IL_2DA;
							}
						}
					}
					foreach (global::BaseEntity baseEntity in entity.children)
					{
						global::BaseVehicle baseVehicle3 = baseEntity as global::BaseVehicle;
						if (baseVehicle3 != null && (baseEntity is global::PlayerHelicopter || baseEntity is global::BaseBoat || baseEntity is global::BaseSubmarine) && !global::PointEntity<global::DeepSeaManager>.ServerInstance.vehiclePrefabWhitelist.Contains(baseVehicle3.prefabID))
						{
							return new ValueTuple<bool, Translate.Phrase>(false, global::DeepSeaManager.UnauthorizedVehicle_Phrase);
						}
					}
				}
				IL_2DA:
				return new ValueTuple<bool, Translate.Phrase>(flag, fromMainLand ? global::DeepSeaManager.BoatNotStrongEnough_ToDeepSea_Phrase : global::DeepSeaManager.BoatNotStrongEnough_ToMainLand_Phrase);
			}
			return new ValueTuple<bool, Translate.Phrase>(false, fromMainLand ? global::DeepSeaManager.NeedBoat_ToDeepSea_Phrase : global::DeepSeaManager.NeedBoat_ToMainLand_Phrase);
		}
		if (basePlayer.IsNpc)
		{
			return new ValueTuple<bool, Translate.Phrase>(false, null);
		}
		if (basePlayer.isMounted || basePlayer.IsSleeping() || basePlayer.IsReceivingSnapshot)
		{
			return new ValueTuple<bool, Translate.Phrase>(false, null);
		}
		global::BaseEntity baseEntity2 = basePlayer.GetStandingOnEntity(134217728);
		if (baseEntity2 != null)
		{
			global::BoatBuildingBlock boatBuildingBlock = baseEntity2 as global::BoatBuildingBlock;
			if (boatBuildingBlock != null)
			{
				baseEntity2 = boatBuildingBlock.GetParentEntity();
			}
			if (global::PointEntity<global::DeepSeaManager>.ServerInstance.vehiclePrefabWhitelist.Contains(baseEntity2.prefabID))
			{
				return new ValueTuple<bool, Translate.Phrase>(false, null);
			}
		}
		if (basePlayer.IsFlying)
		{
			return new ValueTuple<bool, Translate.Phrase>(true, null);
		}
		return new ValueTuple<bool, Translate.Phrase>(false, fromMainLand ? global::DeepSeaManager.NeedBoat_ToDeepSea_Phrase : global::DeepSeaManager.NeedBoat_ToMainLand_Phrase);
	}

	// Token: 0x06001F18 RID: 7960 RVA: 0x000C17E8 File Offset: 0x000BF9E8
	public void RegisterPaidFoodToll(global::BasePlayer player)
	{
		if (player == null)
		{
			return;
		}
		this.foodTollPaid.Add(player.userID);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001F19 RID: 7961 RVA: 0x000C1814 File Offset: 0x000BFA14
	public static void Log(string message)
	{
		if (ConVar.DeepSea.logs)
		{
			Debug.Log("DeepSea: " + message);
		}
	}

	// Token: 0x06001F1A RID: 7962 RVA: 0x000C1830 File Offset: 0x000BFA30
	private IEnumerator GenerateContentAsync()
	{
		global::DeepSeaManager.placedPoints.Clear();
		float num = Mathf.Min(new float[]
		{
			ConVar.DeepSea.floatingcity_radius,
			ConVar.DeepSea.island_radius,
			ConVar.DeepSea.ghostship_radius,
			ConVar.DeepSea.rhib_radius
		});
		this.cellSize = num / Mathf.Sqrt(2f);
		this.gridSizeX = Mathf.CeilToInt(global::DeepSeaManager.DeepSeaBounds.size.x / this.cellSize);
		this.gridSizeY = Mathf.CeilToInt(global::DeepSeaManager.DeepSeaBounds.size.z / this.cellSize);
		this.grid = new List<int>[this.gridSizeX, this.gridSizeY];
		if (this.floatingCityRefs.Length != 0)
		{
			this.shuffledPrefabs = this.GetShuffledPrefabQueue(this.floatingCityRefs);
			yield return this.ScatterPointsAsync(ConVar.DeepSea.floatingcity_count, ConVar.DeepSea.floatingcity_radius, ConVar.DeepSea.floatingcity_edgeMargin, ConVar.DeepSea.floatingcity_minDist, delegate(Vector2 point)
			{
				global::GameObjectRef nextPrefab = this.GetNextPrefab(ref this.shuffledPrefabs, this.floatingCityRefs);
				Quaternion rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
				global::DeepSeaFloatingCity deepSeaFloatingCity = this.SpawnEntityAt(nextPrefab.resourcePath, new Vector3(point.x, 0f, point.y), rotation) as global::DeepSeaFloatingCity;
				if (deepSeaFloatingCity != null)
				{
					global::DeepSeaManager.ServerFloatingCities.TryAdd(deepSeaFloatingCity);
				}
			});
		}
		global::DeepSeaManager.Log(string.Format("Spawned {0} cities", global::DeepSeaManager.ServerFloatingCities.Count));
		this.shuffledPrefabs = this.GetShuffledPrefabQueue(this.islandRefs);
		yield return this.ScatterPointsAsync(ConVar.DeepSea.island_count, ConVar.DeepSea.island_radius, ConVar.DeepSea.island_edgeMargin, ConVar.DeepSea.island_minDist, delegate(Vector2 point)
		{
			global::GameObjectRef nextPrefab = this.GetNextPrefab(ref this.shuffledPrefabs, this.islandRefs);
			Quaternion rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			global::DeepSeaIsland deepSeaIsland = this.SpawnEntityAt(nextPrefab.resourcePath, new Vector3(point.x, 0f, point.y), rotation) as global::DeepSeaIsland;
			if (deepSeaIsland != null)
			{
				global::DeepSeaManager.ServerIslands.TryAdd(deepSeaIsland);
			}
		});
		global::DeepSeaManager.Log(string.Format("Spawned {0} islands", global::DeepSeaManager.ServerIslands.Count));
		this.shuffledPrefabs = this.GetShuffledPrefabQueue(this.ghostShipRefs);
		yield return this.ScatterPointsAsync(ConVar.DeepSea.ghostship_count, ConVar.DeepSea.ghostship_radius, ConVar.DeepSea.ghostship_edgeMargin, ConVar.DeepSea.ghostship_minDist, delegate(Vector2 point)
		{
			global::GameObjectRef nextPrefab = this.GetNextPrefab(ref this.shuffledPrefabs, this.ghostShipRefs);
			Quaternion rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
			Prefabs.Misc.GhostShip ghostShip = this.SpawnEntityAt(nextPrefab.resourcePath, new Vector3(point.x, 0f, point.y), rotation) as Prefabs.Misc.GhostShip;
			if (ghostShip != null)
			{
				global::DeepSeaManager.ServerGhostShips.TryAdd(ghostShip);
			}
		});
		global::DeepSeaManager.Log(string.Format("Spawned {0} ships", global::DeepSeaManager.ServerGhostShips.Count));
		yield return this.ScatterPointsAsync(ConVar.DeepSea.rhib_count, ConVar.DeepSea.rhib_radius, ConVar.DeepSea.rhib_edgeMargin, ConVar.DeepSea.rhib_minDist, delegate(Vector2 pos)
		{
			Quaternion rot = Quaternion.LookRotation((global::DeepSeaManager.DeepSeaBounds.center - new Vector3(pos.x, 0f, pos.y)).normalized);
			global::BoatAI.SpawnBoatGroup(pos, rot, null, true, true);
		});
		global::DeepSeaManager.Log(string.Format("Spawned {0} rhibs", global::DeepSeaManager.ServerRHIBS.Count));
		yield break;
	}

	// Token: 0x06001F1B RID: 7963 RVA: 0x000C1840 File Offset: 0x000BFA40
	private IEnumerator ScatterPointsAsync(int count, float radius, float margin, float minDist, Action<Vector2> onPlaced)
	{
		int startCount = global::DeepSeaManager.placedPoints.Count;
		int maxAttempts = count * 50;
		int i = 0;
		while (i < maxAttempts && global::DeepSeaManager.placedPoints.Count < startCount + count)
		{
			Vector2 randomPosInBounds = this.GetRandomPosInBounds(margin);
			if (this.IsValidPosition(randomPosInBounds, radius, minDist, startCount))
			{
				int count2 = global::DeepSeaManager.placedPoints.Count;
				global::DeepSeaManager.placedPoints.Add(new global::DeepSeaManager.PlacedPoint(randomPosInBounds, radius));
				this.AddToGrid(randomPosInBounds, count2);
				onPlaced(randomPosInBounds);
				yield return new WaitForSeconds(0.5f);
			}
			int num = i;
			i = num + 1;
		}
		yield break;
	}

	// Token: 0x06001F1C RID: 7964 RVA: 0x000C1874 File Offset: 0x000BFA74
	private bool IsValidPosition(Vector2 candidatePos, float candidateRadius, float minDist, int startCount)
	{
		Vector2Int vector2Int = this.ToCell(candidatePos);
		int num = Mathf.CeilToInt(Mathf.Max(candidateRadius, minDist) / this.cellSize);
		int num2 = Mathf.Max(0, vector2Int.x - num);
		int num3 = Mathf.Min(this.gridSizeX - 1, vector2Int.x + num);
		int num4 = Mathf.Max(0, vector2Int.y - num);
		int num5 = Mathf.Min(this.gridSizeY - 1, vector2Int.y + num);
		for (int i = num4; i <= num5; i++)
		{
			for (int j = num2; j <= num3; j++)
			{
				List<int> list = this.grid[j, i];
				if (list != null)
				{
					foreach (int num6 in list)
					{
						global::DeepSeaManager.PlacedPoint placedPoint = global::DeepSeaManager.placedPoints[num6];
						float num7;
						if (num6 >= startCount && minDist != 0f)
						{
							num7 = Mathf.Max(minDist, Mathf.Max(placedPoint.radius, candidateRadius));
						}
						else
						{
							num7 = Mathf.Max(placedPoint.radius, candidateRadius);
						}
						if ((candidatePos - placedPoint.pos).sqrMagnitude < num7 * num7)
						{
							return false;
						}
					}
				}
			}
		}
		return true;
	}

	// Token: 0x06001F1D RID: 7965 RVA: 0x000C19D4 File Offset: 0x000BFBD4
	private void SpawnGhostShipHackableCrate()
	{
		int num = Mathf.Min(ConVar.DeepSea.hackablecrate_count, global::DeepSeaManager.ServerGhostShips.Count);
		if (num <= 0)
		{
			return;
		}
		List<Prefabs.Misc.GhostShip> list = Facepunch.Pool.GetList<Prefabs.Misc.GhostShip>();
		list.AddRange(global::DeepSeaManager.ServerGhostShips.Values);
		list.Shuffle((uint)UnityEngine.Random.Range(0, 1000));
		for (int i = 0; i < num; i++)
		{
			list[i].SpawnHackableLockedCrate();
		}
		Facepunch.Pool.FreeUnmanaged<Prefabs.Misc.GhostShip>(ref list);
	}

	// Token: 0x06001F1E RID: 7966 RVA: 0x000C1A44 File Offset: 0x000BFC44
	private void AddToGrid(Vector2 point, int index)
	{
		Vector2Int vector2Int = this.ToCell(point);
		if (this.grid[vector2Int.x, vector2Int.y] == null)
		{
			this.grid[vector2Int.x, vector2Int.y] = new List<int>(32);
		}
		this.grid[vector2Int.x, vector2Int.y].Add(index);
	}

	// Token: 0x06001F1F RID: 7967 RVA: 0x000C1AB4 File Offset: 0x000BFCB4
	private Vector2Int ToCell(Vector2 point)
	{
		float f = (point.x - global::DeepSeaManager.DeepSeaBounds.min.x) / this.cellSize;
		float f2 = (point.y - global::DeepSeaManager.DeepSeaBounds.min.z) / this.cellSize;
		return new Vector2Int(Mathf.FloorToInt(f), Mathf.FloorToInt(f2));
	}

	// Token: 0x06001F20 RID: 7968 RVA: 0x000C1B0C File Offset: 0x000BFD0C
	private Vector2 GetRandomPosInBounds(float edgeMargin)
	{
		float x = UnityEngine.Random.Range(global::DeepSeaManager.DeepSeaBounds.min.x + edgeMargin, global::DeepSeaManager.DeepSeaBounds.max.x - edgeMargin);
		float y = UnityEngine.Random.Range(global::DeepSeaManager.DeepSeaBounds.min.z + edgeMargin, global::DeepSeaManager.DeepSeaBounds.max.z - edgeMargin);
		return new Vector2(x, y);
	}

	// Token: 0x06001F21 RID: 7969 RVA: 0x000C1B70 File Offset: 0x000BFD70
	private Queue<global::GameObjectRef> GetShuffledPrefabQueue(global::GameObjectRef[] refs)
	{
		return new Queue<global::GameObjectRef>(from _ in refs
		orderby UnityEngine.Random.value
		select _);
	}

	// Token: 0x06001F22 RID: 7970 RVA: 0x000C1B9C File Offset: 0x000BFD9C
	private global::GameObjectRef GetNextPrefab(ref Queue<global::GameObjectRef> queue, global::GameObjectRef[] source)
	{
		if (queue.Count > 0)
		{
			return queue.Dequeue();
		}
		return source.GetRandom<global::GameObjectRef>();
	}

	// Token: 0x06001F23 RID: 7971 RVA: 0x000C1BB8 File Offset: 0x000BFDB8
	public void RegisterRHIBs(HashSet<global::RHIB> set)
	{
		global::DeepSeaManager.ServerRHIBS.AddRange(set);
	}

	// Token: 0x06001F24 RID: 7972 RVA: 0x000C1BC8 File Offset: 0x000BFDC8
	public global::BaseEntity SpawnEntityAt(string prefabPath, Vector3 position, Quaternion rotation)
	{
		global::DeepSeaManager.Log(string.Format("Spawning {0} at {1}", prefabPath, position));
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(prefabPath, position, rotation, true);
		if (baseEntity == null)
		{
			return null;
		}
		baseEntity.Spawn();
		global::EntityParentSettings entityParentSettings;
		if (baseEntity.TryGetComponent<global::EntityParentSettings>(out entityParentSettings))
		{
			entityParentSettings.TryDetachChildren(baseEntity);
		}
		baseEntity.UpdateNetworkGroup();
		return baseEntity;
	}

	// Token: 0x06001F25 RID: 7973 RVA: 0x000C1C24 File Offset: 0x000BFE24
	private IEnumerator TriggerSpawnGroups()
	{
		global::DeepSeaManager.Log("Populating spawn groups...");
		HashSet<global::BaseEntity> entities = Facepunch.Pool.Get<HashSet<global::BaseEntity>>();
		global::PointEntity<global::DeepSeaManager>.ServerInstance.GetAllDeepSeaEntities(entities, false);
		foreach (global::BaseEntity baseEntity in entities)
		{
			global::IDeepSeaSpawner deepSeaSpawner = baseEntity as global::IDeepSeaSpawner;
			if (deepSeaSpawner != null)
			{
				yield return deepSeaSpawner.TriggerSpawnGroups();
				yield return null;
			}
		}
		HashSet<global::BaseEntity>.Enumerator enumerator = default(HashSet<global::BaseEntity>.Enumerator);
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref entities);
		yield break;
		yield break;
	}

	// Token: 0x06001F26 RID: 7974 RVA: 0x000C1C2C File Offset: 0x000BFE2C
	private IEnumerator GenerateIslandNavMeshes()
	{
		if (ConVar.AI.move)
		{
			global::DeepSeaManager.Log("Generating islands nav meshes...");
			int num;
			for (int i = 0; i < global::DeepSeaManager.ServerIslands.Count; i = num + 1)
			{
				global::DeepSeaManager.ServerIslands[i].GenerateNavMesh();
				yield return new WaitForSeconds(1f);
				num = i;
			}
		}
		else
		{
			global::DeepSeaManager.Log("Skipping island navmesh generation, ai.move is false");
		}
		yield break;
	}

	// Token: 0x06001F27 RID: 7975 RVA: 0x000C1C34 File Offset: 0x000BFE34
	private IEnumerator WaitAndRestoreNavMeshes()
	{
		yield return new WaitUntil(() => !Rust.Application.isLoadingSave);
		global::DeepSeaManager.Log("Dwellings loaded from save");
		yield return this.GenerateIslandNavMeshes();
		yield break;
	}

	// Token: 0x06001F28 RID: 7976 RVA: 0x000C1C44 File Offset: 0x000BFE44
	public float GetWipeWeatherLerp()
	{
		float wipeEndProgress = this.GetWipeEndProgress();
		return this.EndWipeProgressToWeatherLerp.Evaluate(wipeEndProgress);
	}

	// Token: 0x06001F29 RID: 7977 RVA: 0x000C1C64 File Offset: 0x000BFE64
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: TimeToWipe for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<float>(writer, this.__sync_TimeToWipe);
			return true;
		}
		if (id != 1)
		{
			return base.WriteSyncVar(id, writer);
		}
		if (ConVar.Global.developer > 2)
		{
			string str2 = "SyncVar Writing: TimeToNextOpening for ";
			NetworkableId id2 = this.net.ID;
			Debug.Log(str2 + id2.ToString());
		}
		base.SyncVarNetWrite<float>(writer, this.__sync_TimeToNextOpening);
		return true;
	}

	// Token: 0x06001F2A RID: 7978 RVA: 0x000C1D00 File Offset: 0x000BFF00
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				float _sync_TimeToWipe = this.__sync_TimeToWipe;
				float _sync_TimeToWipe2 = reader.Float();
				this.__sync_TimeToWipe = _sync_TimeToWipe2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		if (id != 1)
		{
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
		try
		{
			float _sync_TimeToNextOpening = this.__sync_TimeToNextOpening;
			float _sync_TimeToNextOpening2 = reader.Float();
			this.__sync_TimeToNextOpening = _sync_TimeToNextOpening2;
		}
		catch (Exception exception2)
		{
			Debug.LogException(exception2);
		}
		return true;
	}

	// Token: 0x06001F2B RID: 7979 RVA: 0x000C1D84 File Offset: 0x000BFF84
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "TimeToWipe")
		{
			return 0;
		}
		if (!(propertyName == "TimeToNextOpening"))
		{
			return byte.MaxValue;
		}
		return 1;
	}

	// Token: 0x06001F2C RID: 7980 RVA: 0x000C1DAC File Offset: 0x000BFFAC
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
		this.WriteSyncVar(1, writer);
	}

	// Token: 0x06001F2D RID: 7981 RVA: 0x000C1DC8 File Offset: 0x000BFFC8
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
		this.OnSyncVar(1, reader, true);
	}

	// Token: 0x06001F2E RID: 7982 RVA: 0x000C1DE8 File Offset: 0x000BFFE8
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x06001F2F RID: 7983 RVA: 0x000C1E94 File Offset: 0x000C0094
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x06001F30 RID: 7984 RVA: 0x000C1EFC File Offset: 0x000C00FC
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_TimeToWipe = 0f;
		this.__sync_TimeToNextOpening = 0f;
	}

	// Token: 0x06001F31 RID: 7985 RVA: 0x000C1F1C File Offset: 0x000C011C
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || id == 1 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x06001F35 RID: 7989 RVA: 0x000C2074 File Offset: 0x000C0274
	[CompilerGenerated]
	internal static void <GetAllDeepSeaEntities>g__AddAll|112_0(IEnumerable<global::BaseEntity> list, ref global::DeepSeaManager.<>c__DisplayClass112_0 A_1)
	{
		foreach (global::BaseEntity ent in list)
		{
			global::DeepSeaManager.<GetAllDeepSeaEntities>g__TryAddEntity|112_1(ent, ref A_1);
		}
	}

	// Token: 0x06001F36 RID: 7990 RVA: 0x000C20BC File Offset: 0x000C02BC
	[CompilerGenerated]
	internal static void <GetAllDeepSeaEntities>g__TryAddEntity|112_1(global::BaseEntity ent, ref global::DeepSeaManager.<>c__DisplayClass112_0 A_1)
	{
		if (ent == null || !ent.isServer)
		{
			return;
		}
		if (ent is global::DeepSeaManager || ent is global::DeepSeaPortal)
		{
			return;
		}
		if (A_1.skipParented && ent.parentEntity.IsValid(true))
		{
			return;
		}
		A_1.entities.Add(ent);
	}

	// Token: 0x06001F37 RID: 7991 RVA: 0x000C2110 File Offset: 0x000C0310
	[CompilerGenerated]
	internal static void <NetworkTreesScale>g__GetAllDeepSeaTrees|114_0(HashSet<global::TreeEntity> trees)
	{
		global::DeepSeaManager.<>c__DisplayClass114_0 CS$<>8__locals1;
		CS$<>8__locals1.trees = trees;
		foreach (KeyValuePair<uint, Group> keyValuePair in Network.Net.sv.visibility.Groups)
		{
			Group value = keyValuePair.Value;
			if (Network.Net.sv.visibility.DeconstructGroupId((int)value.ID).Item3 == 4)
			{
				foreach (Networkable networkable in keyValuePair.Value.networkables)
				{
					global::DeepSeaManager.<NetworkTreesScale>g__TryAddTree|114_1(global::BaseNetworkable.serverEntities.Find(networkable.ID) as global::TreeEntity, ref CS$<>8__locals1);
				}
			}
		}
	}

	// Token: 0x06001F38 RID: 7992 RVA: 0x000C21FC File Offset: 0x000C03FC
	[CompilerGenerated]
	internal static void <NetworkTreesScale>g__TryAddTree|114_1(global::TreeEntity tree, ref global::DeepSeaManager.<>c__DisplayClass114_0 A_1)
	{
		if (tree == null || !tree.isServer)
		{
			return;
		}
		A_1.trees.Add(tree);
	}

	// Token: 0x04000EFF RID: 3839
	public static Bounds DeepSeaBounds = new Bounds(new Vector3(-5900f, 0f, 0f), new Vector3(4000f, 4000f, 4000f));

	// Token: 0x04000F00 RID: 3840
	public static float SeaFloorDepth = -50f;

	// Token: 0x04000F01 RID: 3841
	private const float RadVolumeWidth = 250f;

	// Token: 0x04000F02 RID: 3842
	private Transform sharedCollidersParent;

	// Token: 0x04000F03 RID: 3843
	private global::TriggerRadiation wipeRadiationVolume;

	// Token: 0x04000F06 RID: 3846
	public const global::BaseEntity.Flags Flag_AboutToClose = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000F07 RID: 3847
	public global::CardinalDirection EntrancePortalDirection;

	// Token: 0x04000F08 RID: 3848
	public global::CardinalDirection ExitPortalDirection;

	// Token: 0x04000F09 RID: 3849
	public global::GameObjectRef PortalPrefab;

	// Token: 0x04000F0A RID: 3850
	public global::GameObjectRef MainIslandBillboardPrefab;

	// Token: 0x04000F0B RID: 3851
	public global::GameObjectRef DeepSeaBillboardPrefab;

	// Token: 0x04000F0C RID: 3852
	public List<global::BaseEntity> vehicleWhitelist;

	// Token: 0x04000F0D RID: 3853
	public static List<global::DeepSeaPortal> ServerPortals = new List<global::DeepSeaPortal>();

	// Token: 0x04000F0E RID: 3854
	public static List<global::DeepSeaPortal> ClientPortals = new List<global::DeepSeaPortal>();

	// Token: 0x04000F0F RID: 3855
	public static Transform PortalEntranceTransform;

	// Token: 0x04000F10 RID: 3856
	public static Transform PortalExitTransform;

	// Token: 0x04000F11 RID: 3857
	public static OBB PortalEntranceBounds;

	// Token: 0x04000F12 RID: 3858
	public static OBB PortalExitBounds;

	// Token: 0x04000F13 RID: 3859
	[NonSerialized]
	public static ListHashSet<global::IslandBillboard> ServerBillboards = new ListHashSet<global::IslandBillboard>();

	// Token: 0x04000F14 RID: 3860
	private readonly HashSet<uint> vehiclePrefabWhitelist = new HashSet<uint>();

	// Token: 0x04000F15 RID: 3861
	[SerializeField]
	private global::DeepSeaManager.WipeStep[] wipeSteps;

	// Token: 0x04000F16 RID: 3862
	public static Translate.Phrase AboutToClose_Phrase = new Translate.Phrase("deepsea.abouttoclose", "The deep sea is no longer safe to enter");

	// Token: 0x04000F17 RID: 3863
	public static Translate.Phrase BoatNotStrongEnough_ToDeepSea_Phrase = new Translate.Phrase("deepsea.wrongboat-todeepsea", "Your boat cannot survive the journey to the deep sea");

	// Token: 0x04000F18 RID: 3864
	public static Translate.Phrase BoatNotStrongEnough_ToMainLand_Phrase = new Translate.Phrase("deepsea.wrongboat-tomainland", "Your boat cannot survive the journey to the main land");

	// Token: 0x04000F19 RID: 3865
	public static Translate.Phrase NeedBoat_ToDeepSea_Phrase = new Translate.Phrase("deepsea.needboat-todeepsea", "You cannot reach the deep sea without a sturdy boat");

	// Token: 0x04000F1A RID: 3866
	public static Translate.Phrase NeedBoat_ToMainLand_Phrase = new Translate.Phrase("deepsea.needboat-tomainland", "You cannot reach the main land without a sturdy boat");

	// Token: 0x04000F1B RID: 3867
	public static Translate.Phrase UnauthorizedVehicle_Phrase = new Translate.Phrase("deepsea.unauthorizedvehicle", "You cannot reach the deep sea with other vehicles on board");

	// Token: 0x04000F1C RID: 3868
	private Transform serverVolumesParent;

	// Token: 0x04000F1D RID: 3869
	private int nextWipeStepIndex;

	// Token: 0x04000F1E RID: 3870
	private readonly List<ulong> foodTollPaid = new List<ulong>();

	// Token: 0x04000F1F RID: 3871
	public global::GameObjectRef[] islandRefs;

	// Token: 0x04000F20 RID: 3872
	public global::GameObjectRef[] floatingCityRefs;

	// Token: 0x04000F21 RID: 3873
	public global::GameObjectRef[] ghostShipRefs;

	// Token: 0x04000F22 RID: 3874
	public Material SeaFloorMaterial;

	// Token: 0x04000F23 RID: 3875
	[NonSerialized]
	public static ListHashSet<global::DeepSeaIsland> ServerIslands = new ListHashSet<global::DeepSeaIsland>();

	// Token: 0x04000F24 RID: 3876
	[NonSerialized]
	public static ListHashSet<Prefabs.Misc.GhostShip> ServerGhostShips = new ListHashSet<Prefabs.Misc.GhostShip>();

	// Token: 0x04000F25 RID: 3877
	[NonSerialized]
	public static ListHashSet<global::DeepSeaFloatingCity> ServerFloatingCities = new ListHashSet<global::DeepSeaFloatingCity>();

	// Token: 0x04000F26 RID: 3878
	[NonSerialized]
	public static ListHashSet<global::RHIB> ServerRHIBS = new ListHashSet<global::RHIB>();

	// Token: 0x04000F27 RID: 3879
	private static readonly List<global::DeepSeaManager.PlacedPoint> placedPoints = new List<global::DeepSeaManager.PlacedPoint>();

	// Token: 0x04000F28 RID: 3880
	private List<int>[,] grid;

	// Token: 0x04000F29 RID: 3881
	private int gridSizeX;

	// Token: 0x04000F2A RID: 3882
	private int gridSizeY;

	// Token: 0x04000F2B RID: 3883
	private float cellSize;

	// Token: 0x04000F2C RID: 3884
	private Queue<global::GameObjectRef> shuffledPrefabs;

	// Token: 0x04000F2D RID: 3885
	public AnimationCurve EndWipeProgressToWeatherLerp;

	// Token: 0x04000F2E RID: 3886
	public AnimationCurve EndWipeRadiationCurve;

	// Token: 0x04000F2F RID: 3887
	private float __sync_TimeToWipe;

	// Token: 0x04000F30 RID: 3888
	private float __sync_TimeToNextOpening;

	// Token: 0x020001B7 RID: 439
	[Serializable]
	public struct WipeStep
	{
		// Token: 0x04000F31 RID: 3889
		public float timeLeft;

		// Token: 0x04000F32 RID: 3890
		public Translate.Phrase message;

		// Token: 0x04000F33 RID: 3891
		public bool triggerFloatingCityAlarm;

		// Token: 0x04000F34 RID: 3892
		public global::GameObjectRef alarmEffect;
	}

	// Token: 0x020001B8 RID: 440
	private struct PlacedPoint
	{
		// Token: 0x06001F3C RID: 7996 RVA: 0x000C23A0 File Offset: 0x000C05A0
		public PlacedPoint(Vector2 pos, float radius)
		{
			this.pos = pos;
			this.radius = radius;
		}

		// Token: 0x04000F35 RID: 3893
		public Vector2 pos;

		// Token: 0x04000F36 RID: 3894
		public float radius;
	}
}
