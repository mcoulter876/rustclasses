using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020007F1 RID: 2033
[CreateAssetMenu(menuName = "Rust/Wallpaper/Wallpaper Settings")]
public class WallpaperSettings : global::BaseScriptableObject
{
	// Token: 0x17000559 RID: 1369
	// (get) Token: 0x060047D6 RID: 18390 RVA: 0x001A846C File Offset: 0x001A666C
	public static global::ItemDefinition WallpaperItemDef
	{
		get
		{
			if (global::WallpaperSettings._wallpaperItem == null)
			{
				global::WallpaperSettings._wallpaperItem = global::ItemManager.FindItemDefinition("wallpaper.wall");
			}
			return global::WallpaperSettings._wallpaperItem;
		}
	}

	// Token: 0x1700055A RID: 1370
	// (get) Token: 0x060047D7 RID: 18391 RVA: 0x001A8490 File Offset: 0x001A6690
	public static global::ItemDefinition FlooringItemDef
	{
		get
		{
			if (global::WallpaperSettings._flooringItem == null)
			{
				global::WallpaperSettings._flooringItem = global::ItemManager.FindItemDefinition("wallpaper.flooring");
			}
			return global::WallpaperSettings._flooringItem;
		}
	}

	// Token: 0x1700055B RID: 1371
	// (get) Token: 0x060047D8 RID: 18392 RVA: 0x001A84B4 File Offset: 0x001A66B4
	public static global::ItemDefinition CeilingItemDef
	{
		get
		{
			if (global::WallpaperSettings._ceilingItem == null)
			{
				global::WallpaperSettings._ceilingItem = global::ItemManager.FindItemDefinition("wallpaper.ceiling");
			}
			return global::WallpaperSettings._ceilingItem;
		}
	}

	// Token: 0x060047D9 RID: 18393 RVA: 0x001A84D8 File Offset: 0x001A66D8
	[return: TupleElementNames(new string[]
	{
		"setting",
		"category"
	})]
	private ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>? GetMatchingSetting(global::BuildingBlock buildingBlock, int side)
	{
		if (buildingBlock == null)
		{
			return null;
		}
		global::WallpaperSettings.Side side2 = side + global::WallpaperSettings.Side.Soft;
		foreach (global::WallpaperSettings.WallpaperSetting wallpaperSetting in this.Wallpapers)
		{
			if (wallpaperSetting.BuildingBlock != null && wallpaperSetting.BuildingBlock.prefabID == buildingBlock.prefabID && (wallpaperSetting.side & side2) != (global::WallpaperSettings.Side)0)
			{
				return new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>?(new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>(wallpaperSetting, global::WallpaperSettings.Category.Wall));
			}
		}
		foreach (global::WallpaperSettings.WallpaperSetting wallpaperSetting2 in this.Ceilings)
		{
			if (wallpaperSetting2.BuildingBlock != null && wallpaperSetting2.BuildingBlock.prefabID == buildingBlock.prefabID && (wallpaperSetting2.side & side2) != (global::WallpaperSettings.Side)0)
			{
				return new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>?(new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>(wallpaperSetting2, global::WallpaperSettings.Category.Ceiling));
			}
		}
		foreach (global::WallpaperSettings.WallpaperSetting wallpaperSetting3 in this.Floorings)
		{
			if (wallpaperSetting3.BuildingBlock != null && wallpaperSetting3.BuildingBlock.prefabID == buildingBlock.prefabID && (wallpaperSetting3.side & side2) != (global::WallpaperSettings.Side)0)
			{
				return new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>?(new ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>(wallpaperSetting3, global::WallpaperSettings.Category.Floor));
			}
		}
		return null;
	}

	// Token: 0x060047DA RID: 18394 RVA: 0x001A8614 File Offset: 0x001A6814
	public global::WallpaperSettings.Category GetCategory(global::BuildingBlock buildingBlock, int side)
	{
		ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>? matchingSetting = this.GetMatchingSetting(buildingBlock, side);
		if (matchingSetting == null)
		{
			return (global::WallpaperSettings.Category)0;
		}
		return matchingSetting.Value.Item2;
	}

	// Token: 0x060047DB RID: 18395 RVA: 0x001A8644 File Offset: 0x001A6844
	public global::GameObjectRef GetWallpaperPrefab(global::BuildingBlock buildingBlock, int side)
	{
		ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>? matchingSetting = this.GetMatchingSetting(buildingBlock, side);
		if (matchingSetting == null)
		{
			return null;
		}
		return matchingSetting.Value.Item1.WallpaperPrefab;
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x001A8678 File Offset: 0x001A6878
	public global::Construction GetConstruction(global::BuildingBlock buildingBlock, int side)
	{
		global::GameObjectRef wallpaperPrefab = this.GetWallpaperPrefab(buildingBlock, side);
		if (wallpaperPrefab == null)
		{
			return null;
		}
		if (buildingBlock.isServer)
		{
			return global::PrefabAttribute.server.Find<global::Construction>(wallpaperPrefab.resourceID);
		}
		return null;
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x001A86B0 File Offset: 0x001A68B0
	public global::Deployable GetDeployable(global::BuildingBlock buildingBlock)
	{
		global::GameObjectRef wallpaperPrefab = this.GetWallpaperPrefab(buildingBlock, 0);
		if (wallpaperPrefab == null)
		{
			return null;
		}
		if (buildingBlock.isServer)
		{
			return global::PrefabAttribute.server.Find<global::Deployable>(wallpaperPrefab.resourceID);
		}
		return null;
	}

	// Token: 0x060047DE RID: 18398 RVA: 0x001A86E8 File Offset: 0x001A68E8
	public bool CanUseWallpaper(global::BuildingBlock buildingBlock)
	{
		return this.GetWallpaperPrefab(buildingBlock, 0) != null || this.GetWallpaperPrefab(buildingBlock, 1) != null;
	}

	// Token: 0x060047DF RID: 18399 RVA: 0x001A8704 File Offset: 0x001A6904
	public static global::ItemDefinition GetItemDefForCategory(global::WallpaperSettings.Category category)
	{
		switch (category)
		{
		case global::WallpaperSettings.Category.Wall:
			return global::WallpaperSettings.WallpaperItemDef;
		case global::WallpaperSettings.Category.Floor:
			return global::WallpaperSettings.FlooringItemDef;
		case global::WallpaperSettings.Category.Ceiling:
			return global::WallpaperSettings.CeilingItemDef;
		default:
			return null;
		}
	}

	// Token: 0x060047E0 RID: 18400 RVA: 0x001A8730 File Offset: 0x001A6930
	public global::ItemDefinition GetWallpaperItem(global::BuildingBlock buildingBlock, int side)
	{
		ValueTuple<global::WallpaperSettings.WallpaperSetting, global::WallpaperSettings.Category>? matchingSetting = this.GetMatchingSetting(buildingBlock, side);
		if (matchingSetting == null)
		{
			return null;
		}
		return global::WallpaperSettings.GetItemDefForCategory(matchingSetting.Value.Item2);
	}

	// Token: 0x060047E1 RID: 18401 RVA: 0x001A8764 File Offset: 0x001A6964
	public int GetSideThatMustBeInside(global::BuildingBlock buildingBlock)
	{
		string prefabName = buildingBlock.PrefabName;
		if (prefabName.Contains("floor"))
		{
			return 1;
		}
		if (prefabName.Contains("wall"))
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x0400344D RID: 13389
	public global::WallpaperSettings.WallpaperSetting[] Wallpapers;

	// Token: 0x0400344E RID: 13390
	public global::WallpaperSettings.WallpaperSetting[] Floorings;

	// Token: 0x0400344F RID: 13391
	public global::WallpaperSettings.WallpaperSetting[] Ceilings;

	// Token: 0x04003450 RID: 13392
	public global::ItemAmount PlacementPrice;

	// Token: 0x04003451 RID: 13393
	private static global::ItemDefinition _wallpaperItem;

	// Token: 0x04003452 RID: 13394
	private static global::ItemDefinition _flooringItem;

	// Token: 0x04003453 RID: 13395
	private static global::ItemDefinition _ceilingItem;

	// Token: 0x020007F2 RID: 2034
	public enum Category
	{
		// Token: 0x04003455 RID: 13397
		Wall = 1,
		// Token: 0x04003456 RID: 13398
		Floor,
		// Token: 0x04003457 RID: 13399
		Ceiling,
		// Token: 0x04003458 RID: 13400
		Last = 3
	}

	// Token: 0x020007F3 RID: 2035
	[Flags]
	public enum Side
	{
		// Token: 0x0400345A RID: 13402
		Soft = 1,
		// Token: 0x0400345B RID: 13403
		Hard = 2
	}

	// Token: 0x020007F4 RID: 2036
	[Serializable]
	public struct WallpaperSetting
	{
		// Token: 0x0400345C RID: 13404
		public global::GameObjectRef WallpaperPrefab;

		// Token: 0x0400345D RID: 13405
		public global::BuildingBlock BuildingBlock;

		// Token: 0x0400345E RID: 13406
		public global::WallpaperSettings.Side side;
	}
}
