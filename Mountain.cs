using System;
using UnityEngine;

// Token: 0x02000EB0 RID: 3760
public class Mountain : global::TerrainPlacement
{
	// Token: 0x060064DC RID: 25820 RVA: 0x002466FC File Offset: 0x002448FC
	protected void OnDrawGizmosSelected()
	{
		Vector3 b = Vector3.up * (0.5f * this.Fade);
		Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		Gizmos.DrawCube(base.transform.position + b, new Vector3(this.size.x, this.Fade, this.size.z));
		Gizmos.DrawWireCube(base.transform.position + b, new Vector3(this.size.x, this.Fade, this.size.z));
	}

	// Token: 0x060064DD RID: 25821 RVA: 0x002467AC File Offset: 0x002449AC
	protected override void ApplyHeight(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		Vector3 position = localToWorld.MultiplyPoint3x4(Vector3.zero);
		global::TextureData heightdata = new global::TextureData(this.heightmap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, -this.extents.z));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, -this.extents.z));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, this.extents.z));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, this.extents.z));
		global::TerrainMeta.HeightMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.HeightMap.Coordinate(z);
			float normX = global::TerrainMeta.HeightMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float num = position.y + this.offset.y + heightdata.GetInterpolatedHalf((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z) * this.size.y;
			float num2 = Mathf.InverseLerp(position.y, position.y + this.Fade, num);
			if (num2 == 0f)
			{
				return;
			}
			float num3 = global::TerrainMeta.NormalizeY(num);
			num3 = Mathx.SmoothMax(global::TerrainMeta.HeightMap.GetHeight01(x, z), num3, 0.1f);
			global::TerrainMeta.HeightMap.SetHeight(x, z, num3, num2);
		});
	}

	// Token: 0x060064DE RID: 25822 RVA: 0x002468E4 File Offset: 0x00244AE4
	protected override void ApplySplat(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		bool should0 = base.ShouldSplat(1);
		bool should1 = base.ShouldSplat(2);
		bool should2 = base.ShouldSplat(4);
		bool should3 = base.ShouldSplat(8);
		bool should4 = base.ShouldSplat(16);
		bool should5 = base.ShouldSplat(32);
		bool should6 = base.ShouldSplat(64);
		bool should7 = base.ShouldSplat(128);
		if (!should0 && !should1 && !should2 && !should3 && !should4 && !should5 && !should6 && !should7)
		{
			return;
		}
		Vector3 position = localToWorld.MultiplyPoint3x4(Vector3.zero);
		global::TextureData heightdata = new global::TextureData(this.heightmap.Get());
		global::TextureData splat0data = new global::TextureData(this.splatmap0.Get());
		global::TextureData splat1data = new global::TextureData(this.splatmap1.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, -this.extents.z));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, -this.extents.z));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, this.extents.z));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, this.extents.z));
		global::TerrainMeta.SplatMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			if (this.AutoCliffSplat)
			{
				global::GenerateCliffSplat.Process(x, z);
			}
			float normZ = global::TerrainMeta.SplatMap.Coordinate(z);
			float normX = global::TerrainMeta.SplatMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float value = position.y + this.offset.y + heightdata.GetInterpolatedHalf((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z) * this.size.y;
			float num = Mathf.InverseLerp(position.y, position.y + this.Fade, value);
			if (num == 0f)
			{
				return;
			}
			Vector4 interpolatedVector = splat0data.GetInterpolatedVector((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z);
			Vector4 interpolatedVector2 = splat1data.GetInterpolatedVector((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z);
			if (!should0)
			{
				interpolatedVector.x = 0f;
			}
			if (!should1)
			{
				interpolatedVector.y = 0f;
			}
			if (!should2)
			{
				interpolatedVector.z = 0f;
			}
			if (!should3)
			{
				interpolatedVector.w = 0f;
			}
			if (!should4)
			{
				interpolatedVector2.x = 0f;
			}
			if (!should5)
			{
				interpolatedVector2.y = 0f;
			}
			if (!should6)
			{
				interpolatedVector2.z = 0f;
			}
			if (!should7)
			{
				interpolatedVector2.w = 0f;
			}
			global::TerrainMeta.SplatMap.SetSplatRaw(x, z, interpolatedVector, interpolatedVector2, num);
		});
	}

	// Token: 0x060064DF RID: 25823 RVA: 0x00246AF8 File Offset: 0x00244CF8
	protected override void ApplyAlpha(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
	}

	// Token: 0x060064E0 RID: 25824 RVA: 0x00246AFC File Offset: 0x00244CFC
	protected override void ApplyBiome(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		bool should0 = base.ShouldBiome(1);
		bool should1 = base.ShouldBiome(2);
		bool should2 = base.ShouldBiome(4);
		bool should3 = base.ShouldBiome(8);
		bool should4 = base.ShouldBiome(16);
		if (!should0 && !should1 && !should2 && !should3 && !should4)
		{
			return;
		}
		Vector3 position = localToWorld.MultiplyPoint3x4(Vector3.zero);
		global::TextureData heightdata = new global::TextureData(this.heightmap.Get());
		global::TextureData biomedata = new global::TextureData(this.biomemap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, -this.extents.z));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, -this.extents.z));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, this.extents.z));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, this.extents.z));
		global::TerrainMeta.BiomeMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.BiomeMap.Coordinate(z);
			float normX = global::TerrainMeta.BiomeMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float value = position.y + this.offset.y + heightdata.GetInterpolatedHalf((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z) * this.size.y;
			float num = Mathf.InverseLerp(position.y, position.y + this.Fade, value);
			if (num == 0f)
			{
				return;
			}
			Vector4 interpolatedVector = biomedata.GetInterpolatedVector((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z);
			float num2 = interpolatedVector.x;
			float num3 = interpolatedVector.y;
			float num4 = interpolatedVector.z;
			float num5 = interpolatedVector.w;
			float biome = 1f - num2 - num3 - num4 - num5;
			if (!should0)
			{
				num2 = 0f;
			}
			if (!should1)
			{
				num3 = 0f;
			}
			if (!should2)
			{
				num4 = 0f;
			}
			if (!should3)
			{
				num5 = 0f;
			}
			if (!should4)
			{
				biome = 0f;
			}
			global::TerrainMeta.BiomeMap.SetBiomeRaw(x, z, num2, num3, num4, num5, biome, num);
		});
	}

	// Token: 0x060064E1 RID: 25825 RVA: 0x00246CB4 File Offset: 0x00244EB4
	protected override void ApplyTopology(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		global::TextureData topologydata = new global::TextureData(this.topologymap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, -this.extents.z));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, -this.extents.z));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.extents.x, 0f, this.extents.z));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.extents.x, 0f, this.extents.z));
		global::TerrainMeta.TopologyMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			if (this.AutoCliffTopology)
			{
				global::GenerateCliffTopology.Process(x, z);
			}
			float normZ = global::TerrainMeta.TopologyMap.Coordinate(z);
			float normX = global::TerrainMeta.TopologyMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			int interpolatedInt = topologydata.GetInterpolatedInt((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z);
			if (this.ShouldTopology(interpolatedInt))
			{
				global::TerrainMeta.TopologyMap.AddTopology(x, z, interpolatedInt & (int)this.TopologyMask);
			}
		});
	}

	// Token: 0x060064E2 RID: 25826 RVA: 0x00246DD8 File Offset: 0x00244FD8
	protected override void ApplyWater(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
	}

	// Token: 0x0400540E RID: 21518
	public float Fade = 10f;

	// Token: 0x0400540F RID: 21519
	public bool AutoCliffSplat;

	// Token: 0x04005410 RID: 21520
	public bool AutoCliffTopology = true;
}
