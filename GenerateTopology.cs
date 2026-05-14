using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000E66 RID: 3686
public class GenerateTopology : global::ProceduralComponent
{
	// Token: 0x06006435 RID: 25653
	[DllImport("RustNative", EntryPoint = "generate_topology")]
	public unsafe static extern void Native_GenerateTopology(int* map, int res, Vector3 pos, Vector3 size, uint seed, float lootAngle, float lootTier0, float lootTier1, float lootTier2, float biomeAngle, float biomeArid, float biomeTemperate, float biomeTundra, float biomeArctic, short* heightmap, int heightres, byte* biomemap, int biomeres);

	// Token: 0x06006436 RID: 25654 RVA: 0x0023E91C File Offset: 0x0023CB1C
	public unsafe override void Process(uint seed)
	{
		int* unsafePtr = (int*)global::TerrainMeta.TopologyMap.dst.GetUnsafePtr<int>();
		int res = global::TerrainMeta.TopologyMap.res;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float lootAxisAngle = global::TerrainMeta.LootAxisAngle;
		float biomeAxisAngle = global::TerrainMeta.BiomeAxisAngle;
		short* unsafePtr2 = (short*)global::TerrainMeta.HeightMap.src.GetUnsafePtr<short>();
		int res2 = global::TerrainMeta.HeightMap.res;
		byte* unsafePtr3 = (byte*)global::TerrainMeta.BiomeMap.src.GetUnsafePtr<byte>();
		int res3 = global::TerrainMeta.BiomeMap.res;
		global::GenerateTopology.Native_GenerateTopology(unsafePtr, res, position, size, seed, lootAxisAngle, global::World.Config.PercentageTier0, global::World.Config.PercentageTier1, global::World.Config.PercentageTier2, biomeAxisAngle, global::World.Config.PercentageBiomeArid, global::World.Config.PercentageBiomeTemperate, global::World.Config.PercentageBiomeTundra, global::World.Config.PercentageBiomeArctic, unsafePtr2, res2, unsafePtr3, res3);
	}
}
