using System;
using UnityEngine;

// Token: 0x02000F1E RID: 3870
[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class SpatialBiomeFog : SingletonComponent<global::SpatialBiomeFog>
{
	// Token: 0x170007F0 RID: 2032
	// (get) Token: 0x06006635 RID: 26165 RVA: 0x0024C124 File Offset: 0x0024A324
	// (set) Token: 0x06006636 RID: 26166 RVA: 0x0024C12C File Offset: 0x0024A32C
	public float EnvBiomeFogDensity { get; set; } = 1f;

	// Token: 0x170007F1 RID: 2033
	// (get) Token: 0x06006637 RID: 26167 RVA: 0x0024C138 File Offset: 0x0024A338
	// (set) Token: 0x06006638 RID: 26168 RVA: 0x0024C140 File Offset: 0x0024A340
	public float UndergroundFogDensity { get; set; }

	// Token: 0x040055AF RID: 21935
	public ComputeShader FogMarchShader;

	// Token: 0x040055B0 RID: 21936
	public ComputeShader AverageAmbientShader;

	// Token: 0x040055B1 RID: 21937
	public ComputeShader FarFieldAtmosphereShader;

	// Token: 0x040055B2 RID: 21938
	public ComputeShader VoxelBlurShader;

	// Token: 0x040055B3 RID: 21939
	public ComputeShader StencilShader;

	// Token: 0x040055B4 RID: 21940
	public Vector3i Resolution = new Vector3i(128, 128, 32);

	// Token: 0x040055B5 RID: 21941
	public Vector2i FarFieldResolution = new Vector2i(128, 128);

	// Token: 0x040055B6 RID: 21942
	public Texture NoiseTexture;

	// Token: 0x040055B7 RID: 21943
	public float BiomeFogDensityScale = 1f;

	// Token: 0x040055B8 RID: 21944
	public bool DoVoxelBlur = true;

	// Token: 0x040055BB RID: 21947
	public int BlurPasses = 1;

	// Token: 0x040055BC RID: 21948
	public float BlurRadius = 1f;

	// Token: 0x040055BD RID: 21949
	public int NumDownsamples = 4;
}
