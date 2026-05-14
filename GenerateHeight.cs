using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000E2B RID: 3627
public class GenerateHeight : global::ProceduralComponent
{
	// Token: 0x0600639F RID: 25503
	[DllImport("RustNative", EntryPoint = "generate_height")]
	public unsafe static extern void Native_GenerateHeight(short* map, int res, Vector3 pos, Vector3 size, uint seed, float lootAngle, float lootTier0, float lootTier1, float lootTier2, float biomeAngle, float biomeArid, float biomeTemperate, float biomeTundra, float biomeArctic);

	// Token: 0x060063A0 RID: 25504 RVA: 0x00237F88 File Offset: 0x00236188
	public unsafe override void Process(uint seed)
	{
		short* unsafePtr = (short*)global::TerrainMeta.HeightMap.dst.GetUnsafePtr<short>();
		int res = global::TerrainMeta.HeightMap.res;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float lootAxisAngle = global::TerrainMeta.LootAxisAngle;
		float biomeAxisAngle = global::TerrainMeta.BiomeAxisAngle;
		global::GenerateHeight.Native_GenerateHeight(unsafePtr, res, position, size, seed, lootAxisAngle, global::World.Config.PercentageTier0, global::World.Config.PercentageTier1, global::World.Config.PercentageTier2, biomeAxisAngle, global::World.Config.PercentageBiomeArid, global::World.Config.PercentageBiomeTemperate, global::World.Config.PercentageBiomeTundra, global::World.Config.PercentageBiomeArctic);
	}
}
