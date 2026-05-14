using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000E07 RID: 3591
public class GenerateBiome : global::ProceduralComponent
{
	// Token: 0x06006335 RID: 25397
	[DllImport("RustNative", EntryPoint = "generate_biome")]
	public unsafe static extern void Native_GenerateBiome(byte* nativeArrayPtr, int res, Vector3 pos, Vector3 size, uint seed, float lootAngle, float lootTier0, float lootTier1, float lootTier2, float biomeAngle, float biomeArid, float biomeTemperate, float biomeTundra, float biomeArctic, float biomeJungle, short* heightmap, int heightres);

	// Token: 0x06006336 RID: 25398 RVA: 0x0023231C File Offset: 0x0023051C
	public unsafe override void Process(uint seed)
	{
		byte* unsafePtr = (byte*)global::TerrainMeta.BiomeMap.dst.GetUnsafePtr<byte>();
		int res = global::TerrainMeta.BiomeMap.res;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float lootAxisAngle = global::TerrainMeta.LootAxisAngle;
		float biomeAxisAngle = global::TerrainMeta.BiomeAxisAngle;
		short* unsafePtr2 = (short*)global::TerrainMeta.HeightMap.src.GetUnsafePtr<short>();
		int res2 = global::TerrainMeta.HeightMap.res;
		global::GenerateBiome.Native_GenerateBiome(unsafePtr, res, position, size, seed, lootAxisAngle, global::World.Config.PercentageTier0, global::World.Config.PercentageTier1, global::World.Config.PercentageTier2, biomeAxisAngle, global::World.Config.PercentageBiomeArid, global::World.Config.PercentageBiomeTemperate, global::World.Config.PercentageBiomeTundra, global::World.Config.PercentageBiomeArctic, global::World.Config.PercentageBiomeJungle, unsafePtr2, res2);
	}
}
