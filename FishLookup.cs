using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000465 RID: 1125
[CreateAssetMenu(menuName = "Rust/Fishing Lookup")]
public class FishLookup : global::BaseScriptableObject
{
	// Token: 0x17000407 RID: 1031
	// (get) Token: 0x060038D6 RID: 14550 RVA: 0x00163248 File Offset: 0x00161448
	public static global::FishLookup Instance
	{
		get
		{
			if (global::FishLookup._instance == null)
			{
				global::FishLookup._instance = FileSystem.Load<global::FishLookup>("assets/prefabs/tools/fishing rod/fishlookup.asset", true);
			}
			return global::FishLookup._instance;
		}
	}

	// Token: 0x060038D7 RID: 14551 RVA: 0x0016326C File Offset: 0x0016146C
	public static void LoadFish()
	{
		if (global::FishLookup.AvailableFish != null)
		{
			if (global::FishLookup.lastShuffle > 5f)
			{
				global::FishLookup.AvailableFish.Shuffle((uint)UnityEngine.Random.Range(0, 10000));
			}
			return;
		}
		List<global::ItemModFishable> list = Pool.Get<List<global::ItemModFishable>>();
		List<global::ItemDefinition> list2 = Pool.Get<List<global::ItemDefinition>>();
		foreach (global::ItemDefinition itemDefinition in global::ItemManager.itemList)
		{
			global::ItemModFishable item;
			if (itemDefinition.TryGetComponent<global::ItemModFishable>(out item))
			{
				list.Add(item);
			}
			global::ItemModCompostable itemModCompostable;
			if (itemDefinition.TryGetComponent<global::ItemModCompostable>(out itemModCompostable) && itemModCompostable.BaitValue > 0f)
			{
				list2.Add(itemDefinition);
			}
		}
		global::FishLookup.AvailableFish = list.ToArray();
		global::FishLookup.BaitItems = list2.ToArray();
		Pool.FreeUnmanaged<global::ItemModFishable>(ref list);
		Pool.FreeUnmanaged<global::ItemDefinition>(ref list2);
	}

	// Token: 0x060038D8 RID: 14552 RVA: 0x00163348 File Offset: 0x00161548
	public global::ItemDefinition GetFish(Vector3 worldPos, global::WaterBody bodyType, global::Item lure, out global::ItemModFishable fishable, global::ItemModFishable ignoreFish, out int usedLureAmount, float overrideDepth = 0f)
	{
		global::FishLookup.LoadFish();
		usedLureAmount = 1;
		global::ItemModCompostable itemModCompostable;
		float num = lure.info.TryGetComponent<global::ItemModCompostable>(out itemModCompostable) ? itemModCompostable.BaitValue : 0f;
		if (itemModCompostable != null && itemModCompostable.MaxBaitStack > 0)
		{
			usedLureAmount = Mathf.Min(lure.amount, itemModCompostable.MaxBaitStack);
			num *= (float)usedLureAmount;
		}
		global::WaterBody.FishingTag fishingTag = (bodyType != null) ? bodyType.FishingType : global::WaterBody.FishingTag.Ocean;
		if (global::WaterResource.IsFreshWater(worldPos))
		{
			fishingTag |= global::WaterBody.FishingTag.River;
		}
		float num2 = global::WaterLevel.GetOverallWaterDepth(worldPos, true, false, null);
		if (worldPos.y < -10f)
		{
			num2 = 10f;
		}
		if (overrideDepth != 0f)
		{
			num2 = overrideDepth;
		}
		int num3 = UnityEngine.Random.Range(0, global::FishLookup.AvailableFish.Length);
		for (int i = 0; i < global::FishLookup.AvailableFish.Length; i++)
		{
			num3++;
			if (num3 >= global::FishLookup.AvailableFish.Length)
			{
				num3 = 0;
			}
			global::ItemModFishable itemModFishable = global::FishLookup.AvailableFish[num3];
			if (itemModFishable.CanBeFished && itemModFishable.MinimumBaitLevel <= num && (itemModFishable.MaximumBaitLevel <= 0f || num <= itemModFishable.MaximumBaitLevel) && !(itemModFishable == ignoreFish) && (itemModFishable.RequiredTag == (global::WaterBody.FishingTag)(-1) || (itemModFishable.RequiredTag & fishingTag) != (global::WaterBody.FishingTag)0) && ((fishingTag & global::WaterBody.FishingTag.Ocean) != global::WaterBody.FishingTag.Ocean || ((itemModFishable.MinimumWaterDepth <= 0f || num2 >= itemModFishable.MinimumWaterDepth) && (itemModFishable.MaximumWaterDepth <= 0f || num2 <= itemModFishable.MaximumWaterDepth))) && UnityEngine.Random.Range(0f, 1f) - num * 3f * 0.01f <= itemModFishable.Chance)
			{
				fishable = itemModFishable;
				return itemModFishable.GetComponent<global::ItemDefinition>();
			}
		}
		fishable = this.FallbackFish;
		return this.FallbackFish.GetComponent<global::ItemDefinition>();
	}

	// Token: 0x060038D9 RID: 14553 RVA: 0x0016350C File Offset: 0x0016170C
	public void CheckCatchAllAchievement(global::BasePlayer player)
	{
		global::FishLookup.LoadFish();
		int num = 0;
		foreach (global::ItemModFishable itemModFishable in global::FishLookup.AvailableFish)
		{
			if (!string.IsNullOrEmpty(itemModFishable.SteamStatName) && player.stats.steam.Get(itemModFishable.SteamStatName) > 0)
			{
				num++;
			}
		}
		if (num == 9)
		{
			player.GiveAchievement("PRO_ANGLER", false);
		}
	}

	// Token: 0x040024B7 RID: 9399
	public global::ItemModFishable FallbackFish;

	// Token: 0x040024B8 RID: 9400
	private static global::FishLookup _instance;

	// Token: 0x040024B9 RID: 9401
	private static global::ItemModFishable[] AvailableFish;

	// Token: 0x040024BA RID: 9402
	public static global::ItemDefinition[] BaitItems;

	// Token: 0x040024BB RID: 9403
	private static TimeSince lastShuffle;

	// Token: 0x040024BC RID: 9404
	public const int ALL_FISH_COUNT = 9;

	// Token: 0x040024BD RID: 9405
	public const string ALL_FISH_ACHIEVEMENT_NAME = "PRO_ANGLER";
}
