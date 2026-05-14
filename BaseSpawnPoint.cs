using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B4C RID: 2892
public abstract class BaseSpawnPoint : MonoBehaviour, IServerComponent
{
	// Token: 0x0600571D RID: 22301
	public abstract void GetLocation(out Vector3 pos, out Quaternion rot);

	// Token: 0x0600571E RID: 22302
	public abstract void ObjectSpawned(global::SpawnPointInstance instance);

	// Token: 0x0600571F RID: 22303
	public abstract void ObjectRetired(global::SpawnPointInstance instance);

	// Token: 0x06005720 RID: 22304 RVA: 0x001EEA78 File Offset: 0x001ECC78
	protected void OnEnable()
	{
		this.spawningActive = true;
		if (this.spawnPointType != global::BaseSpawnPoint.SpawnPointType.Normal)
		{
			List<global::BaseSpawnPoint> list;
			if (global::BaseSpawnPoint.spawnPoints.TryGetValue(this.spawnPointType, out list))
			{
				list.Add(this);
				return;
			}
			global::BaseSpawnPoint.spawnPoints[this.spawnPointType] = new List<global::BaseSpawnPoint>
			{
				this
			};
		}
	}

	// Token: 0x06005721 RID: 22305 RVA: 0x001EEACC File Offset: 0x001ECCCC
	protected void OnDisable()
	{
		this.spawningActive = false;
		List<global::BaseSpawnPoint> list;
		if (this.spawnPointType != global::BaseSpawnPoint.SpawnPointType.Normal && global::BaseSpawnPoint.spawnPoints.TryGetValue(this.spawnPointType, out list))
		{
			list.Remove(this);
		}
	}

	// Token: 0x06005722 RID: 22306 RVA: 0x001EEB04 File Offset: 0x001ECD04
	protected void SetSpawningActive(bool newState)
	{
		this.spawningActive = newState;
		base.gameObject.SetActive(newState);
	}

	// Token: 0x06005723 RID: 22307 RVA: 0x001EEB1C File Offset: 0x001ECD1C
	public virtual bool IsAvailableTo(GameObject prefab)
	{
		return this.spawningActive;
	}

	// Token: 0x06005724 RID: 22308 RVA: 0x001EEB24 File Offset: 0x001ECD24
	public virtual bool HasPlayersIntersecting()
	{
		return global::BaseNetworkable.HasCloseConnections(base.transform.position, this.playerCheckMargin);
	}

	// Token: 0x06005725 RID: 22309 RVA: 0x001EEB3C File Offset: 0x001ECD3C
	protected void DropToGround(ref Vector3 pos, ref Quaternion rot)
	{
		if (global::TerrainMeta.HeightMap && global::TerrainMeta.Collision && !global::TerrainMeta.Collision.GetIgnore(pos, 0.01f))
		{
			float height = global::TerrainMeta.HeightMap.GetHeight(pos);
			pos.y = Mathf.Max(pos.y, height);
		}
		RaycastHit raycastHit;
		if (global::TransformUtil.GetGroundInfo(pos, out raycastHit, 20f, 1235288065, null))
		{
			pos = raycastHit.point;
			rot = Quaternion.LookRotation(rot * Vector3.forward, raycastHit.normal);
		}
	}

	// Token: 0x0400453C RID: 17724
	public global::BaseSpawnPoint.SpawnPointType spawnPointType;

	// Token: 0x0400453D RID: 17725
	[Range(1f, 25f)]
	[SerializeField]
	[Tooltip("Min distance between the spawn area and any human players")]
	protected float playerCheckMargin = 2f;

	// Token: 0x0400453E RID: 17726
	public static Dictionary<global::BaseSpawnPoint.SpawnPointType, List<global::BaseSpawnPoint>> spawnPoints = new Dictionary<global::BaseSpawnPoint.SpawnPointType, List<global::BaseSpawnPoint>>();

	// Token: 0x0400453F RID: 17727
	private bool spawningActive;

	// Token: 0x02000B4D RID: 2893
	public enum SpawnPointType
	{
		// Token: 0x04004541 RID: 17729
		Normal,
		// Token: 0x04004542 RID: 17730
		Tugboat,
		// Token: 0x04004543 RID: 17731
		Motorbike,
		// Token: 0x04004544 RID: 17732
		Bicycle
	}
}
