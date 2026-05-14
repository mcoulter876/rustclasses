using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020009F8 RID: 2552
[CreateAssetMenu(menuName = "Scriptable Object/Vehicles/Train Wagon Loot Data", fileName = "Train Wagon Loot Data")]
public class TrainWagonLootData : ScriptableObject
{
	// Token: 0x17000647 RID: 1607
	// (get) Token: 0x060051AB RID: 20907 RVA: 0x001D5E00 File Offset: 0x001D4000
	public static global::TrainWagonLootData instance
	{
		get
		{
			if (global::TrainWagonLootData._instance == null)
			{
				global::TrainWagonLootData._instance = Resources.Load<global::TrainWagonLootData>("Train Wagon Loot Data");
			}
			return global::TrainWagonLootData._instance;
		}
	}

	// Token: 0x060051AC RID: 20908 RVA: 0x001D5E24 File Offset: 0x001D4024
	public global::TrainWagonLootData.LootOption GetLootOption(global::TrainCarUnloadable.WagonType wagonType, out int index)
	{
		if (wagonType == global::TrainCarUnloadable.WagonType.Lootboxes)
		{
			index = 1000;
			return this.lootWagonContent;
		}
		if (wagonType != global::TrainCarUnloadable.WagonType.Fuel)
		{
			float num = 0f;
			foreach (global::TrainWagonLootData.LootOption lootOption in this.oreOptions)
			{
				num += lootOption.spawnWeighting;
			}
			float num2 = UnityEngine.Random.value * num;
			for (index = 0; index < this.oreOptions.Length; index++)
			{
				if ((num2 -= this.oreOptions[index].spawnWeighting) < 0f)
				{
					return this.oreOptions[index];
				}
			}
			return this.oreOptions[index];
		}
		index = 1001;
		return this.fuelWagonContent;
	}

	// Token: 0x060051AD RID: 20909 RVA: 0x001D5ECC File Offset: 0x001D40CC
	public bool TryGetLootFromIndex(int index, out global::TrainWagonLootData.LootOption lootOption)
	{
		if (index == 1000)
		{
			lootOption = this.lootWagonContent;
			return true;
		}
		if (index != 1001)
		{
			index = Mathf.Clamp(index, 0, this.oreOptions.Length - 1);
			lootOption = this.oreOptions[index];
			return true;
		}
		lootOption = this.fuelWagonContent;
		return true;
	}

	// Token: 0x060051AE RID: 20910 RVA: 0x001D5F20 File Offset: 0x001D4120
	public bool TryGetIndexFromLoot(global::TrainWagonLootData.LootOption lootOption, out int index)
	{
		if (lootOption == this.lootWagonContent)
		{
			index = 1000;
			return true;
		}
		if (lootOption == this.fuelWagonContent)
		{
			index = 1001;
			return true;
		}
		for (index = 0; index < this.oreOptions.Length; index++)
		{
			if (this.oreOptions[index] == lootOption)
			{
				return true;
			}
		}
		index = -1;
		return false;
	}

	// Token: 0x060051AF RID: 20911 RVA: 0x001D5F7C File Offset: 0x001D417C
	public static float GetOrePercent(int lootTypeIndex, global::StorageContainer sc)
	{
		global::TrainWagonLootData.LootOption lootOption;
		if (global::TrainWagonLootData.instance.TryGetLootFromIndex(lootTypeIndex, out lootOption))
		{
			return global::TrainWagonLootData.GetOrePercent(lootOption, sc);
		}
		return 0f;
	}

	// Token: 0x060051B0 RID: 20912 RVA: 0x001D5FA8 File Offset: 0x001D41A8
	public static void SetOrePercent(int lootTypeIndex, global::StorageContainer sc, float percent)
	{
		global::TrainWagonLootData.LootOption lootOption;
		if (global::TrainWagonLootData.instance.TryGetLootFromIndex(lootTypeIndex, out lootOption))
		{
			global::TrainWagonLootData.SetOrePercent(lootOption, sc, percent);
		}
	}

	// Token: 0x060051B1 RID: 20913 RVA: 0x001D5FCC File Offset: 0x001D41CC
	public static float GetOrePercent(global::TrainWagonLootData.LootOption lootOption, global::StorageContainer sc)
	{
		float result = 0f;
		if (sc.IsValid())
		{
			int maxLootAmount = lootOption.maxLootAmount;
			if ((float)maxLootAmount == 0f)
			{
				result = 0f;
			}
			else
			{
				result = Mathf.Clamp01((float)sc.inventory.GetAmount(lootOption.lootItem.itemid, false) / (float)maxLootAmount);
			}
		}
		return result;
	}

	// Token: 0x060051B2 RID: 20914 RVA: 0x001D6024 File Offset: 0x001D4224
	public static void SetOrePercent(global::TrainWagonLootData.LootOption lootOption, global::StorageContainer sc, float percent)
	{
		if (sc.IsValid())
		{
			int maxLootAmount = lootOption.maxLootAmount;
			if ((float)maxLootAmount > 0f)
			{
				global::Item item = sc.inventory.FindItemByItemID(lootOption.lootItem.itemid);
				if (item != null)
				{
					item.amount = Mathf.Max(Mathf.RoundToInt((float)maxLootAmount * percent), 1);
				}
			}
		}
	}

	// Token: 0x04003FF1 RID: 16369
	[SerializeField]
	private global::TrainWagonLootData.LootOption[] oreOptions;

	// Token: 0x04003FF2 RID: 16370
	[SerializeField]
	[ReadOnly]
	private global::TrainWagonLootData.LootOption lootWagonContent;

	// Token: 0x04003FF3 RID: 16371
	[SerializeField]
	private global::TrainWagonLootData.LootOption fuelWagonContent;

	// Token: 0x04003FF4 RID: 16372
	private static global::TrainWagonLootData _instance;

	// Token: 0x04003FF5 RID: 16373
	private const int LOOT_WAGON_INDEX = 1000;

	// Token: 0x04003FF6 RID: 16374
	private const int FUEL_WAGON_INDEX = 1001;

	// Token: 0x020009F9 RID: 2553
	[Serializable]
	public class LootOption
	{
		// Token: 0x04003FF7 RID: 16375
		public bool showsFX = true;

		// Token: 0x04003FF8 RID: 16376
		public global::ItemDefinition lootItem;

		// Token: 0x04003FF9 RID: 16377
		[FormerlySerializedAs("lootAmount")]
		public int maxLootAmount;

		// Token: 0x04003FFA RID: 16378
		public int minLootAmount;

		// Token: 0x04003FFB RID: 16379
		public Material lootMaterial;

		// Token: 0x04003FFC RID: 16380
		public float spawnWeighting = 1f;

		// Token: 0x04003FFD RID: 16381
		public Color fxTint;

		// Token: 0x04003FFE RID: 16382
		[FormerlySerializedAs("indoorFXTint")]
		public Color particleFXTint;
	}
}
