using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200004C RID: 76
public class NexusIsland : global::BaseEntity, global::INexusTransferTriggerController
{
	// Token: 0x06000140 RID: 320 RVA: 0x00007CE4 File Offset: 0x00005EE4
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer && !global::NexusIsland.All.Contains(this))
		{
			global::NexusIsland.All.Add(this);
		}
	}

	// Token: 0x06000141 RID: 321 RVA: 0x00007D0C File Offset: 0x00005F0C
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::NexusIsland.All.Remove(this);
		}
	}

	// Token: 0x06000142 RID: 322 RVA: 0x00007D28 File Offset: 0x00005F28
	public bool CanTransfer(global::BaseEntity entity)
	{
		return entity is global::BaseBoat || entity is global::BaseSubmarine || entity is global::WaterInflatable || entity is global::PlayerHelicopter || entity is global::HotAirBalloon || entity is global::BasePlayer;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x00007D60 File Offset: 0x00005F60
	[return: TupleElementNames(new string[]
	{
		"Zone",
		"Method"
	})]
	public ValueTuple<string, string> GetTransferDestination()
	{
		return new ValueTuple<string, string>(this.ZoneKey, "ocean");
	}

	// Token: 0x06000144 RID: 324 RVA: 0x00007D74 File Offset: 0x00005F74
	public bool TryFindPosition(out Vector3 position, float radius = 10f)
	{
		if (this.SpawnZone == null)
		{
			Debug.LogError("SpawnZone is null, cannot find a spawn position", this);
			position = Vector3.zero;
			return false;
		}
		Transform transform = this.SpawnZone.transform;
		Vector3 size = this.SpawnZone.size;
		for (int i = 0; i < 10; i++)
		{
			Vector3 position2 = size.Scale(UnityEngine.Random.value - 0.5f, 0f, UnityEngine.Random.value - 0.5f);
			Vector3 vector = transform.TransformPoint(position2);
			if (global::NexusIsland.<TryFindPosition>g__IsValidPosition|16_0(vector, radius))
			{
				float waterSurface = global::WaterLevel.GetWaterSurface(vector, false, false, null);
				RaycastHit raycastHit;
				if (!Physics.SphereCast(vector.WithY(waterSurface + this.TraceHeight), radius, Vector3.down, out raycastHit, this.TraceHeight + radius, this.TraceLayerMask, QueryTriggerInteraction.Ignore) || raycastHit.point.y < waterSurface)
				{
					position = vector.WithY(waterSurface);
					return true;
				}
			}
		}
		position = Vector3.zero;
		return false;
	}

	// Token: 0x06000145 RID: 325 RVA: 0x00007E74 File Offset: 0x00006074
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.nexusIsland != null)
		{
			this.ZoneKey = info.msg.nexusIsland.zoneKey;
		}
	}

	// Token: 0x06000146 RID: 326 RVA: 0x00007EA0 File Offset: 0x000060A0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.nexusIsland = Pool.Get<ProtoBuf.NexusIsland>();
		info.msg.nexusIsland.zoneKey = this.ZoneKey;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00007ED0 File Offset: 0x000060D0
	public override void ServerInit()
	{
		base.ServerInit();
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.MapMarkerPrefab.resourcePath, this.MapMarkerLocation.position, this.MapMarkerLocation.rotation, true);
		baseEntity.Spawn();
		baseEntity.SetParent(this, true, false);
	}

	// Token: 0x0600014A RID: 330 RVA: 0x00007F50 File Offset: 0x00006150
	[CompilerGenerated]
	internal static bool <TryFindPosition>g__IsValidPosition|16_0(Vector3 center, float extent)
	{
		return global::ValidBounds.TestInnerBounds(center) && global::ValidBounds.TestInnerBounds(center + new Vector3(-extent, 0f, -extent)) && global::ValidBounds.TestInnerBounds(center + new Vector3(-extent, 0f, extent)) && global::ValidBounds.TestInnerBounds(center + new Vector3(extent, 0f, -extent)) && global::ValidBounds.TestInnerBounds(center + new Vector3(extent, 0f, extent));
	}

	// Token: 0x0400013C RID: 316
	public const global::BaseEntity.Flags ServerFullFlag = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400013D RID: 317
	[Header("Nexus Island")]
	public Transform BillboardRoot;

	// Token: 0x0400013E RID: 318
	public Transform Billboard;

	// Token: 0x0400013F RID: 319
	public BoxCollider TransferZone;

	// Token: 0x04000140 RID: 320
	public BoxCollider SpawnZone;

	// Token: 0x04000141 RID: 321
	public float TraceHeight = 100f;

	// Token: 0x04000142 RID: 322
	public LayerMask TraceLayerMask = 1503731969;

	// Token: 0x04000143 RID: 323
	public Transform FerryWaypoint;

	// Token: 0x04000144 RID: 324
	public global::GameObjectRef MapMarkerPrefab;

	// Token: 0x04000145 RID: 325
	public Transform MapMarkerLocation;

	// Token: 0x04000146 RID: 326
	[NonSerialized]
	public string ZoneKey;

	// Token: 0x04000147 RID: 327
	public static readonly List<global::NexusIsland> All = new List<global::NexusIsland>();
}
