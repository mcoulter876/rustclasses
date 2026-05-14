using System;
using UnityEngine;

// Token: 0x02000EB5 RID: 3765
public abstract class TerrainPlacement : global::PrefabAttribute
{
	// Token: 0x060064EC RID: 25836 RVA: 0x00247504 File Offset: 0x00245704
	public void Apply(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.ShouldHeight())
		{
			this.ApplyHeight(localToWorld, worldToLocal);
		}
		if (this.ShouldSplat(-1))
		{
			this.ApplySplat(localToWorld, worldToLocal);
		}
		if (this.ShouldAlpha())
		{
			this.ApplyAlpha(localToWorld, worldToLocal);
		}
		if (this.ShouldBiome(-1))
		{
			this.ApplyBiome(localToWorld, worldToLocal);
		}
		if (this.ShouldTopology(-1))
		{
			this.ApplyTopology(localToWorld, worldToLocal);
		}
		if (this.ShouldWater())
		{
			this.ApplyWater(localToWorld, worldToLocal);
		}
	}

	// Token: 0x060064ED RID: 25837 RVA: 0x00247574 File Offset: 0x00245774
	protected bool ShouldHeight()
	{
		return this.heightmap.isValid && this.HeightMap;
	}

	// Token: 0x060064EE RID: 25838 RVA: 0x0024758C File Offset: 0x0024578C
	protected bool ShouldSplat(int id = -1)
	{
		return this.splatmap0.isValid && this.splatmap1.isValid && (this.SplatMask & (TerrainSplat.Enum)id) > (TerrainSplat.Enum)0;
	}

	// Token: 0x060064EF RID: 25839 RVA: 0x002475B8 File Offset: 0x002457B8
	protected bool ShouldAlpha()
	{
		return this.alphamap.isValid && this.AlphaMap;
	}

	// Token: 0x060064F0 RID: 25840 RVA: 0x002475D0 File Offset: 0x002457D0
	protected bool ShouldBiome(int id = -1)
	{
		return this.biomemap.isValid && (this.BiomeMask & (TerrainBiome.Enum)id) > (TerrainBiome.Enum)0;
	}

	// Token: 0x060064F1 RID: 25841 RVA: 0x002475EC File Offset: 0x002457EC
	protected bool ShouldTopology(int id = -1)
	{
		return this.topologymap.isValid && (this.TopologyMask & (TerrainTopology.Enum)id) > (TerrainTopology.Enum)0;
	}

	// Token: 0x060064F2 RID: 25842 RVA: 0x00247608 File Offset: 0x00245808
	protected bool ShouldWater()
	{
		return this.watermap.isValid && this.WaterMap;
	}

	// Token: 0x060064F3 RID: 25843
	protected abstract void ApplyHeight(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F4 RID: 25844
	protected abstract void ApplySplat(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F5 RID: 25845
	protected abstract void ApplyAlpha(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F6 RID: 25846
	protected abstract void ApplyBiome(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F7 RID: 25847
	protected abstract void ApplyTopology(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F8 RID: 25848
	protected abstract void ApplyWater(Matrix4x4 localToWorld, Matrix4x4 worldToLocal);

	// Token: 0x060064F9 RID: 25849 RVA: 0x00247620 File Offset: 0x00245820
	protected override Type GetIndexedType()
	{
		return typeof(global::TerrainPlacement);
	}

	// Token: 0x04005430 RID: 21552
	[ReadOnly]
	public Vector3 size = Vector3.zero;

	// Token: 0x04005431 RID: 21553
	[ReadOnly]
	public Vector3 extents = Vector3.zero;

	// Token: 0x04005432 RID: 21554
	[ReadOnly]
	public Vector3 offset = Vector3.zero;

	// Token: 0x04005433 RID: 21555
	public bool HeightMap = true;

	// Token: 0x04005434 RID: 21556
	public bool AlphaMap = true;

	// Token: 0x04005435 RID: 21557
	public bool WaterMap;

	// Token: 0x04005436 RID: 21558
	[InspectorFlags]
	public TerrainSplat.Enum SplatMask;

	// Token: 0x04005437 RID: 21559
	[InspectorFlags]
	public TerrainBiome.Enum BiomeMask;

	// Token: 0x04005438 RID: 21560
	[InspectorFlags]
	public TerrainTopology.Enum TopologyMask;

	// Token: 0x04005439 RID: 21561
	[HideInInspector]
	public global::Texture2DRef heightmap;

	// Token: 0x0400543A RID: 21562
	[HideInInspector]
	public global::Texture2DRef splatmap0;

	// Token: 0x0400543B RID: 21563
	[HideInInspector]
	public global::Texture2DRef splatmap1;

	// Token: 0x0400543C RID: 21564
	[HideInInspector]
	public global::Texture2DRef alphamap;

	// Token: 0x0400543D RID: 21565
	[HideInInspector]
	public global::Texture2DRef biomemap;

	// Token: 0x0400543E RID: 21566
	[HideInInspector]
	public global::Texture2DRef topologymap;

	// Token: 0x0400543F RID: 21567
	[HideInInspector]
	public global::Texture2DRef watermap;

	// Token: 0x04005440 RID: 21568
	[HideInInspector]
	public global::Texture2DRef blendmap;
}
