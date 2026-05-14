using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Assertions;

namespace Rust.Rendering.IndirectInstancing
{
	// Token: 0x02001806 RID: 6150
	internal struct TerrainRef
	{
		// Token: 0x06008EC0 RID: 36544 RVA: 0x0032B368 File Offset: 0x00329568
		public static TerrainRef FromCurrent()
		{
			Assert.IsNotNull<global::TerrainHeightMap>(global::TerrainMeta.HeightMap, "Cannot create TerrainRef because there is no terrain!");
			return new TerrainRef
			{
				data = global::TerrainMeta.HeightMap.src.AsReadOnly(),
				alpha = global::TerrainMeta.AlphaMap.src.AsReadOnly(),
				pos = global::TerrainMeta.Position,
				size = global::TerrainMeta.Size,
				one_over_size = global::TerrainMeta.OneOverSize,
				res = global::TerrainMeta.HeightMap.res,
				alpha_res = global::TerrainMeta.AlphaMap.res
			};
		}

		// Token: 0x0400885E RID: 34910
		public NativeArray<short>.ReadOnly data;

		// Token: 0x0400885F RID: 34911
		public NativeArray<byte>.ReadOnly alpha;

		// Token: 0x04008860 RID: 34912
		public Vector3 pos;

		// Token: 0x04008861 RID: 34913
		public Vector3 size;

		// Token: 0x04008862 RID: 34914
		public Vector3 one_over_size;

		// Token: 0x04008863 RID: 34915
		public int res;

		// Token: 0x04008864 RID: 34916
		public int alpha_res;
	}
}
