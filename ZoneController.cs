using System;
using System.Runtime.CompilerServices;
using Facepunch.Nexus;
using UnityEngine;

// Token: 0x02000F8E RID: 3982
public abstract class ZoneController
{
	// Token: 0x17000833 RID: 2099
	// (get) Token: 0x06006880 RID: 26752 RVA: 0x0025E350 File Offset: 0x0025C550
	// (set) Token: 0x06006881 RID: 26753 RVA: 0x0025E358 File Offset: 0x0025C558
	public static global::ZoneController Instance { get; set; }

	// Token: 0x06006882 RID: 26754 RVA: 0x0025E360 File Offset: 0x0025C560
	protected ZoneController(NexusZoneClient zoneClient)
	{
		if (zoneClient == null)
		{
			throw new ArgumentNullException("zoneClient");
		}
		this.ZoneClient = zoneClient;
	}

	// Token: 0x06006883 RID: 26755
	public abstract string ChooseSpawnZone(ulong steamId, bool isAlreadyAssignedToThisZone);

	// Token: 0x06006884 RID: 26756 RVA: 0x0025E380 File Offset: 0x0025C580
	[return: TupleElementNames(new string[]
	{
		"Position",
		"Rotation",
		"PreserveY"
	})]
	public virtual ValueTuple<Vector3, Quaternion, bool> ChooseTransferDestination(string sourceZone, string method, string from, string to, Vector3 position, Quaternion rotation)
	{
		if (method == "console")
		{
			return this.ChooseConsoleTransferDestination(sourceZone);
		}
		if (method == "ferry")
		{
			return this.ChooseFerryTransferDestination(sourceZone);
		}
		if (method == "ocean")
		{
			return this.ChooseOceanTransferDestination(sourceZone);
		}
		Debug.LogError("Unhandled transfer method '" + method + "', using default destination");
		return this.ChooseTransferFallbackDestination(sourceZone);
	}

	// Token: 0x06006885 RID: 26757 RVA: 0x0025E3E8 File Offset: 0x0025C5E8
	protected virtual ValueTuple<Vector3, Quaternion, bool> ChooseConsoleTransferDestination(string sourceZone)
	{
		global::BasePlayer.SpawnPoint spawnPoint = global::ServerMgr.FindSpawnPoint(null, 0UL);
		return new ValueTuple<Vector3, Quaternion, bool>(spawnPoint.pos, spawnPoint.rot, false);
	}

	// Token: 0x06006886 RID: 26758 RVA: 0x0025E410 File Offset: 0x0025C610
	protected virtual ValueTuple<Vector3, Quaternion, bool> ChooseFerryTransferDestination(string sourceZone)
	{
		global::NexusIsland nexusIsland;
		if (!global::NexusServer.TryGetIsland(sourceZone, out nexusIsland))
		{
			return this.ChooseTransferFallbackDestination(sourceZone);
		}
		Vector3 item;
		if (!nexusIsland.TryFindPosition(out item, 10f))
		{
			Debug.LogWarning("Couldn't find a destination position for source zone '" + sourceZone + "'");
			return this.ChooseTransferFallbackDestination(sourceZone);
		}
		return new ValueTuple<Vector3, Quaternion, bool>(item, nexusIsland.transform.rotation, true);
	}

	// Token: 0x06006887 RID: 26759 RVA: 0x0025E470 File Offset: 0x0025C670
	protected virtual ValueTuple<Vector3, Quaternion, bool> ChooseOceanTransferDestination(string sourceZone)
	{
		global::NexusIsland nexusIsland;
		if (!global::NexusServer.TryGetIsland(sourceZone, out nexusIsland))
		{
			Debug.LogWarning("Couldn't find nexus island for source zone '" + sourceZone + "'");
			return this.ChooseTransferFallbackDestination(sourceZone);
		}
		Vector3 item;
		if (!nexusIsland.TryFindPosition(out item, 10f))
		{
			Debug.LogWarning("Couldn't find a destination position for source zone '" + sourceZone + "'");
			return this.ChooseTransferFallbackDestination(sourceZone);
		}
		return new ValueTuple<Vector3, Quaternion, bool>(item, nexusIsland.transform.rotation, true);
	}

	// Token: 0x06006888 RID: 26760 RVA: 0x0025E4E4 File Offset: 0x0025C6E4
	protected virtual ValueTuple<Vector3, Quaternion, bool> ChooseTransferFallbackDestination(string sourceZone)
	{
		Bounds worldBounds = global::NexusServer.GetWorldBounds();
		float d = Mathf.Max(worldBounds.extents.x, worldBounds.extents.z);
		Vector3 a;
		Vector3 vector = global::NexusServer.TryGetIslandPosition(sourceZone, out a) ? (a + new Vector3((float)UnityEngine.Random.Range(-1, 1), 0f, (float)UnityEngine.Random.Range(-1, 1)) * 100f) : (UnityEngine.Random.insideUnitCircle.XZ3D() * d * 0.75f);
		Vector3 vector2 = vector.WithY(global::WaterLevel.GetWaterSurface(vector, false, false, null));
		Quaternion item = Quaternion.LookRotation((global::TerrainMeta.Center.WithY(vector2.y) - vector2).normalized, Vector3.up);
		return new ValueTuple<Vector3, Quaternion, bool>(vector2, item, true);
	}

	// Token: 0x06006889 RID: 26761 RVA: 0x0025E5A8 File Offset: 0x0025C7A8
	public virtual bool CanRespawnAcrossZones(global::BasePlayer player)
	{
		return true;
	}

	// Token: 0x0400589C RID: 22684
	protected readonly NexusZoneClient ZoneClient;
}
