using System;
using Development.Attributes;
using Spatial;
using UnityEngine;

// Token: 0x02000892 RID: 2194
[Development.Attributes.ResetStaticFields]
public static class SplashableStaticGrid
{
	// Token: 0x06004A4E RID: 19022 RVA: 0x001B1834 File Offset: 0x001AFA34
	public static void UpdateMobileSplashables()
	{
		if (global::SplashableStaticGrid.lastMobileUpdate < 1f)
		{
			return;
		}
		using (TimeWarning.New("UpdateMobileSplashables", 0))
		{
			global::SplashableStaticGrid.lastMobileUpdate = 0f;
			float num = 1f;
			for (int i = 0; i < global::SplashableStaticGrid.mobilePositions.Keys.Count; i++)
			{
				global::BaseEntity baseEntity = global::SplashableStaticGrid.mobilePositions.Keys[i];
				Vector3 position = baseEntity.transform.position;
				Vector3 v = global::SplashableStaticGrid.mobilePositions.Values[i];
				if ((position - v.WithY(position.y)).sqrMagnitude > num)
				{
					global::SplashableStaticGrid.grid.Remove(baseEntity);
					global::SplashableStaticGrid.grid.Add(baseEntity, position.x, position.z);
				}
			}
		}
	}

	// Token: 0x06004A4F RID: 19023 RVA: 0x001B1924 File Offset: 0x001AFB24
	public static void RegisterSplashable(global::BaseEntity entity)
	{
		Vector3 position = entity.transform.position;
		global::SplashableStaticGrid.grid.Add(entity, position.x, position.z);
		bool flag = false;
		global::BaseEntity rootParentEntity = entity.GetRootParentEntity();
		if (rootParentEntity != null && rootParentEntity.syncPosition)
		{
			flag = true;
		}
		if (flag)
		{
			global::SplashableStaticGrid.mobilePositions.Add(entity, position);
		}
	}

	// Token: 0x06004A50 RID: 19024 RVA: 0x001B1980 File Offset: 0x001AFB80
	public static void DeregisterSplashable(global::BaseEntity entity)
	{
		global::SplashableStaticGrid.grid.Remove(entity);
		global::SplashableStaticGrid.mobilePositions.Remove(entity);
	}

	// Token: 0x17000597 RID: 1431
	// (get) Token: 0x06004A51 RID: 19025 RVA: 0x001B199C File Offset: 0x001AFB9C
	public static Grid<global::BaseEntity> Grid
	{
		get
		{
			return global::SplashableStaticGrid.grid;
		}
	}

	// Token: 0x040036CA RID: 14026
	private static Grid<global::BaseEntity> grid = new Grid<global::BaseEntity>(32, 8096f);

	// Token: 0x040036CB RID: 14027
	private static ListDictionary<global::BaseEntity, Vector3> mobilePositions = new ListDictionary<global::BaseEntity, Vector3>();

	// Token: 0x040036CC RID: 14028
	private static TimeSince lastMobileUpdate;
}
