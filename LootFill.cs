using System;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x02000897 RID: 2199
public class LootFill : global::BaseMonoBehaviour, IServerComponent
{
	// Token: 0x06004A68 RID: 19048 RVA: 0x001B2164 File Offset: 0x001B0364
	public void FillLoot()
	{
		base.Invoke(new Action(this.DelayFill), 5f);
	}

	// Token: 0x06004A69 RID: 19049 RVA: 0x001B2180 File Offset: 0x001B0380
	private void DelayFill()
	{
		if (this.StorageContainer == null)
		{
			return;
		}
		if (this.LootSpawnSlots.Length != 0)
		{
			foreach (global::LootContainer.LootSpawnSlot lootSpawnSlot in this.LootSpawnSlots)
			{
				if (lootSpawnSlot.eras == null || lootSpawnSlot.eras.Length == 0 || Array.IndexOf<Era>(lootSpawnSlot.eras, ConVar.Server.Era) != -1)
				{
					for (int j = 0; j < lootSpawnSlot.numberToSpawn; j++)
					{
						if (UnityEngine.Random.Range(0f, 1f) <= lootSpawnSlot.probability)
						{
							lootSpawnSlot.definition.SpawnIntoContainer(this.StorageContainer.inventory, default(global::ItemOwnershipShare), null);
						}
					}
				}
			}
			return;
		}
		if (this.LootDefinition != null)
		{
			for (int k = 0; k < this.MaxDefinitionsToSpawn; k++)
			{
				this.LootDefinition.SpawnIntoContainer(this.StorageContainer.inventory, default(global::ItemOwnershipShare), null);
			}
		}
	}

	// Token: 0x040036EC RID: 14060
	[Header("Loot")]
	public global::StorageContainer StorageContainer;

	// Token: 0x040036ED RID: 14061
	public global::LootSpawn LootDefinition;

	// Token: 0x040036EE RID: 14062
	public int MaxDefinitionsToSpawn;

	// Token: 0x040036EF RID: 14063
	public global::LootContainer.LootSpawnSlot[] LootSpawnSlots;
}
