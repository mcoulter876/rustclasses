using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000AA7 RID: 2727
[ExecuteAlways]
public class FoliageGrid : SingletonComponent<global::FoliageGrid>, IClientComponent
{
	// Token: 0x060054F6 RID: 21750 RVA: 0x001E44E4 File Offset: 0x001E26E4
	public void OnGlobalTextureMipmapLimitChange()
	{
	}

	// Token: 0x040042A5 RID: 17061
	private const int GRID_POOL_SIZE = 48;

	// Token: 0x040042A6 RID: 17062
	private const float FOLIAGE_CULL_RADIUS = 2f;

	// Token: 0x040042A7 RID: 17063
	private const int COMPUTE_CELL_DIM = 8;

	// Token: 0x040042A8 RID: 17064
	private const int COMPUTE_TILE_DIM = 5;

	// Token: 0x040042A9 RID: 17065
	private const int COMPUTE_TILE_HALF = 2;

	// Token: 0x040042AA RID: 17066
	private const int COMPUTE_CELL_COUNT = 64;

	// Token: 0x040042AB RID: 17067
	private const int GRID_OFFSET = 65536;

	// Token: 0x040042AC RID: 17068
	public static bool Paused;

	// Token: 0x040042AD RID: 17069
	public static bool RefreshDisabled;

	// Token: 0x040042AE RID: 17070
	public global::GameObjectRef BatchPrefab;

	// Token: 0x040042AF RID: 17071
	public float CellSize = 50f;

	// Token: 0x040042B0 RID: 17072
	private const int InstanceCellSize = 16;

	// Token: 0x040042B1 RID: 17073
	[SerializeField]
	private ComputeShader foliageCompute;

	// Token: 0x040042B2 RID: 17074
	public global::LayerSelect FoliageLayer = 0;

	// Token: 0x040042B3 RID: 17075
	public ShadowCastingMode FoliageShadows;
}
