using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x02000E63 RID: 3683
public class GenerateSplat : global::ProceduralComponent
{
	// Token: 0x0600642C RID: 25644
	[DllImport("RustNative", EntryPoint = "generate_splat")]
	public unsafe static extern void Native_GenerateSplat(byte* map, int res, Vector3 pos, Vector3 size, uint seed, float lootAngle, float biomeAngle, short* heightmap, int heightres, byte* biomemap, int biomeres, int* topologymap, int topologyres);

	// Token: 0x0600642D RID: 25645 RVA: 0x0023E77C File Offset: 0x0023C97C
	public unsafe override void Process(uint seed)
	{
		byte* unsafePtr = (byte*)global::TerrainMeta.SplatMap.dst.GetUnsafePtr<byte>();
		int res = global::TerrainMeta.SplatMap.res;
		Vector3 position = global::TerrainMeta.Position;
		Vector3 size = global::TerrainMeta.Size;
		float lootAxisAngle = global::TerrainMeta.LootAxisAngle;
		float biomeAxisAngle = global::TerrainMeta.BiomeAxisAngle;
		short* unsafePtr2 = (short*)global::TerrainMeta.HeightMap.src.GetUnsafePtr<short>();
		int res2 = global::TerrainMeta.HeightMap.res;
		byte* unsafePtr3 = (byte*)global::TerrainMeta.BiomeMap.src.GetUnsafePtr<byte>();
		int res3 = global::TerrainMeta.BiomeMap.res;
		int* unsafePtr4 = (int*)global::TerrainMeta.TopologyMap.src.GetUnsafePtr<int>();
		int res4 = global::TerrainMeta.TopologyMap.res;
		global::GenerateSplat.Native_GenerateSplat(unsafePtr, res, position, size, seed, lootAxisAngle, biomeAxisAngle, unsafePtr2, res2, unsafePtr3, res3, unsafePtr4, res4);
	}
}
