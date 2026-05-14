using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000A9A RID: 2714
public static class EnvironmentVolumeEx
{
	// Token: 0x060054BC RID: 21692 RVA: 0x001E380C File Offset: 0x001E1A0C
	public static bool CheckEnvironmentVolumes(this Transform transform, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType type)
	{
		List<global::EnvironmentVolume> list = Pool.Get<List<global::EnvironmentVolume>>();
		transform.GetComponentsInChildren<global::EnvironmentVolume>(true, list);
		for (int i = 0; i < list.Count; i++)
		{
			global::EnvironmentVolume environmentVolume = list[i];
			OBB obb = new OBB(environmentVolume.transform, new Bounds(environmentVolume.Center, environmentVolume.Size));
			obb.Transform(pos, scale, rot);
			if (global::EnvironmentManager.Check(obb, type))
			{
				Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
				return true;
			}
		}
		Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
		return false;
	}

	// Token: 0x060054BD RID: 21693 RVA: 0x001E3884 File Offset: 0x001E1A84
	public static bool CheckEnvironmentVolumes(this Transform transform, global::EnvironmentType type)
	{
		return transform.CheckEnvironmentVolumes(transform.position, transform.rotation, transform.lossyScale, type);
	}

	// Token: 0x060054BE RID: 21694 RVA: 0x001E38A0 File Offset: 0x001E1AA0
	public static bool CheckEnvironmentVolumesInsideTerrain(this Transform transform, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float padding = 0f)
	{
		if (global::TerrainMeta.HeightMap == null)
		{
			return true;
		}
		List<global::EnvironmentVolume> list = Pool.Get<List<global::EnvironmentVolume>>();
		transform.GetComponentsInChildren<global::EnvironmentVolume>(true, list);
		if (list.Count == 0)
		{
			Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::EnvironmentVolume environmentVolume = list[i];
			if ((environmentVolume.Type & typeRequire) != (global::EnvironmentType)0 && (environmentVolume.Type & typeIgnore) == (global::EnvironmentType)0)
			{
				OBB obb = new OBB(environmentVolume.transform, new Bounds(environmentVolume.Center, environmentVolume.Size));
				obb.Transform(pos, scale, rot);
				Vector3 point = obb.GetPoint(-1f, 0f, -1f);
				Vector3 point2 = obb.GetPoint(1f, 0f, -1f);
				Vector3 point3 = obb.GetPoint(-1f, 0f, 1f);
				Vector3 point4 = obb.GetPoint(1f, 0f, 1f);
				float max = obb.ToBounds().max.y + padding;
				bool fail = false;
				global::TerrainMeta.HeightMap.ForEachParallel(point, point2, point3, point4, delegate(int x, int z)
				{
					if (global::TerrainMeta.HeightMap.GetHeight(x, z) <= max)
					{
						fail = true;
					}
				});
				if (fail)
				{
					Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
					return false;
				}
			}
		}
		Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
		return true;
	}

	// Token: 0x060054BF RID: 21695 RVA: 0x001E3A00 File Offset: 0x001E1C00
	public static bool CheckEnvironmentVolumesInsideTerrain(this Transform transform, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore)
	{
		return transform.CheckEnvironmentVolumesInsideTerrain(transform.position, transform.rotation, transform.lossyScale, typeRequire, typeIgnore, 0f);
	}

	// Token: 0x060054C0 RID: 21696 RVA: 0x001E3A24 File Offset: 0x001E1C24
	public static bool CheckEnvironmentVolumesOutsideTerrain(this Transform transform, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float padding = 0f)
	{
		if (global::TerrainMeta.HeightMap == null)
		{
			return true;
		}
		List<global::EnvironmentVolume> list = Pool.Get<List<global::EnvironmentVolume>>();
		transform.GetComponentsInChildren<global::EnvironmentVolume>(true, list);
		if (list.Count == 0)
		{
			Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::EnvironmentVolume environmentVolume = list[i];
			if ((environmentVolume.Type & typeRequire) != (global::EnvironmentType)0 && (environmentVolume.Type & typeIgnore) == (global::EnvironmentType)0)
			{
				OBB obb = new OBB(environmentVolume.transform, new Bounds(environmentVolume.Center, environmentVolume.Size));
				obb.Transform(pos, scale, rot);
				Vector3 point = obb.GetPoint(-1f, 0f, -1f);
				Vector3 point2 = obb.GetPoint(1f, 0f, -1f);
				Vector3 point3 = obb.GetPoint(-1f, 0f, 1f);
				Vector3 point4 = obb.GetPoint(1f, 0f, 1f);
				float min = obb.ToBounds().min.y - padding;
				bool fail = false;
				global::TerrainMeta.HeightMap.ForEachParallel(point, point2, point3, point4, delegate(int x, int z)
				{
					if (global::TerrainMeta.HeightMap.GetHeight(x, z) >= min)
					{
						fail = true;
					}
				});
				if (fail)
				{
					Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
					return false;
				}
			}
		}
		Pool.FreeUnmanaged<global::EnvironmentVolume>(ref list);
		return true;
	}

	// Token: 0x060054C1 RID: 21697 RVA: 0x001E3B84 File Offset: 0x001E1D84
	public static bool CheckEnvironmentVolumesOutsideTerrain(this Transform transform, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore)
	{
		return transform.CheckEnvironmentVolumesOutsideTerrain(transform.position, transform.rotation, transform.lossyScale, typeRequire, typeIgnore, 0f);
	}

	// Token: 0x060054C2 RID: 21698 RVA: 0x001E3BA8 File Offset: 0x001E1DA8
	public static bool CheckEnvironmentVolumesAboveAltitude(this Transform transform, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float altitude = 0f)
	{
		List<global::EnvironmentVolume> list = Pool.GetList<global::EnvironmentVolume>();
		transform.GetComponentsInChildren<global::EnvironmentVolume>(true, list);
		if (list.Count == 0)
		{
			Pool.FreeList<global::EnvironmentVolume>(ref list);
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::EnvironmentVolume environmentVolume = list[i];
			if ((environmentVolume.Type & typeRequire) != (global::EnvironmentType)0 && (environmentVolume.Type & typeIgnore) == (global::EnvironmentType)0)
			{
				OBB obb = new OBB(environmentVolume.transform, new Bounds(environmentVolume.Center, environmentVolume.Size));
				obb.Transform(pos, scale, rot);
				if (obb.ToBounds().min.y <= altitude)
				{
					Pool.FreeList<global::EnvironmentVolume>(ref list);
					return false;
				}
			}
		}
		Pool.FreeList<global::EnvironmentVolume>(ref list);
		return true;
	}

	// Token: 0x060054C3 RID: 21699 RVA: 0x001E3C58 File Offset: 0x001E1E58
	public static bool CheckEnvironmentVolumesAboveAltitude(this Transform transform, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore)
	{
		return transform.CheckEnvironmentVolumesAboveAltitude(transform.position, transform.rotation, transform.lossyScale, typeRequire, typeIgnore, 0f);
	}

	// Token: 0x060054C4 RID: 21700 RVA: 0x001E3C7C File Offset: 0x001E1E7C
	public static bool CheckEnvironmentVolumesBelowAltitude(this Transform transform, Vector3 pos, Quaternion rot, Vector3 scale, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore, float altitude = 0f)
	{
		List<global::EnvironmentVolume> list = Pool.GetList<global::EnvironmentVolume>();
		transform.GetComponentsInChildren<global::EnvironmentVolume>(true, list);
		if (list.Count == 0)
		{
			Pool.FreeList<global::EnvironmentVolume>(ref list);
			return true;
		}
		for (int i = 0; i < list.Count; i++)
		{
			global::EnvironmentVolume environmentVolume = list[i];
			if ((environmentVolume.Type & typeRequire) != (global::EnvironmentType)0 && (environmentVolume.Type & typeIgnore) == (global::EnvironmentType)0)
			{
				OBB obb = new OBB(environmentVolume.transform, new Bounds(environmentVolume.Center, environmentVolume.Size));
				obb.Transform(pos, scale, rot);
				if (obb.ToBounds().max.y >= altitude)
				{
					Pool.FreeList<global::EnvironmentVolume>(ref list);
					return false;
				}
			}
		}
		Pool.FreeList<global::EnvironmentVolume>(ref list);
		return true;
	}

	// Token: 0x060054C5 RID: 21701 RVA: 0x001E3D2C File Offset: 0x001E1F2C
	public static bool CheckEnvironmentVolumesBelowAltitude(this Transform transform, global::EnvironmentType typeRequire, global::EnvironmentType typeIgnore)
	{
		return transform.CheckEnvironmentVolumesBelowAltitude(transform.position, transform.rotation, transform.lossyScale, typeRequire, typeIgnore, 0f);
	}
}
