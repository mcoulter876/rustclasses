using System;
using System.Collections.Generic;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x0200046D RID: 1133
[CreateAssetMenu(menuName = "Rust/DiggableLoot Spawn")]
public class DiggableEntityLoot : ScriptableObject
{
	// Token: 0x06003908 RID: 14600 RVA: 0x00164158 File Offset: 0x00162358
	public IList<global::DiggableEntityLoot.ItemEntry> GetItems()
	{
		if (this.cachedEra != ConVar.Server.Era)
		{
			this.allowedItems = null;
			this.cachedEra = ConVar.Server.Era;
		}
		if (this.allowedItems == null)
		{
			this.allowedItems = new List<global::DiggableEntityLoot.ItemEntry>();
			foreach (global::DiggableEntityLoot.ItemEntry itemEntry in this.Items)
			{
				if (itemEntry.Item.IsAllowed(EraRestriction.MetalDetector))
				{
					this.allowedItems.Add(itemEntry);
				}
			}
		}
		return this.allowedItems;
	}

	// Token: 0x06003909 RID: 14601 RVA: 0x001641F8 File Offset: 0x001623F8
	public bool VerifyLootListForWorldPosition(Vector3 worldPos)
	{
		bool flag = (global::TerrainMeta.BiomeMap ? global::TerrainMeta.BiomeMap.GetBiomeMaxType(worldPos, -1) : 2) != 0;
		int num = global::TerrainMeta.TopologyMap ? global::TerrainMeta.TopologyMap.GetTopology(worldPos) : 1;
		return ((flag ? TerrainBiome.Enum.Arid : ((TerrainBiome.Enum)0)) & this.Biomes) != (TerrainBiome.Enum)0 && (num & (int)this.Topology) != 0;
	}

	// Token: 0x040024D8 RID: 9432
	public List<global::DiggableEntityLoot.ItemEntry> Items = new List<global::DiggableEntityLoot.ItemEntry>();

	// Token: 0x040024D9 RID: 9433
	private List<global::DiggableEntityLoot.ItemEntry> allowedItems;

	// Token: 0x040024DA RID: 9434
	private Era cachedEra;

	// Token: 0x040024DB RID: 9435
	[InspectorFlags]
	public TerrainBiome.Enum Biomes = (TerrainBiome.Enum)(-1);

	// Token: 0x040024DC RID: 9436
	[InspectorFlags]
	public TerrainTopology.Enum Topology = (TerrainTopology.Enum)(-1);

	// Token: 0x0200046E RID: 1134
	[Serializable]
	public struct ItemEntry
	{
		// Token: 0x040024DD RID: 9437
		public global::ItemDefinition Item;

		// Token: 0x040024DE RID: 9438
		public int Weight;

		// Token: 0x040024DF RID: 9439
		public int Min;

		// Token: 0x040024E0 RID: 9440
		public int Max;

		// Token: 0x040024E1 RID: 9441
		public ulong Skin;

		// Token: 0x040024E2 RID: 9442
		public float? Condition;

		// Token: 0x040024E3 RID: 9443
		public global::ItemOwnershipShare? Owner;

		// Token: 0x040024E4 RID: 9444
		public ulong? UID;
	}
}
