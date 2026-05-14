using System;
using UnityEngine;

// Token: 0x02000EAA RID: 3754
public class Monument : global::TerrainPlacement
{
	// Token: 0x060064CA RID: 25802 RVA: 0x0024574C File Offset: 0x0024394C
	protected void OnDrawGizmosSelected()
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
		Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		global::GizmosUtil.DrawWireCircleY(base.transform.position, this.Radius);
		global::GizmosUtil.DrawWireCircleY(base.transform.position, this.Radius - this.Fade);
	}

	// Token: 0x060064CB RID: 25803 RVA: 0x002457C8 File Offset: 0x002439C8
	protected override void ApplyHeight(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
		bool useBlendMap = this.blendmap.isValid;
		Vector3 position = localToWorld.MultiplyPoint3x4(Vector3.zero);
		global::TextureData heightdata = new global::TextureData(this.heightmap.Get());
		global::TextureData blenddata = new global::TextureData(useBlendMap ? this.blendmap.Get() : null);
		float num = useBlendMap ? this.extents.x : this.Radius;
		float num2 = useBlendMap ? this.extents.z : this.Radius;
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-num, 0f, -num2));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(num, 0f, -num2));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-num, 0f, num2));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(num, 0f, num2));
		global::TerrainMeta.HeightMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.HeightMap.Coordinate(z);
			float normX = global::TerrainMeta.HeightMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float num3;
			if (useBlendMap)
			{
				num3 = blenddata.GetInterpolatedVector((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z).w;
			}
			else
			{
				num3 = Mathf.InverseLerp(this.Radius, this.Radius - this.Fade, vector.Magnitude2D());
			}
			if (num3 == 0f)
			{
				return;
			}
			int num4 = Mathx.Min(x, z, global::TerrainMeta.HeightMap.res - 1 - x, global::TerrainMeta.HeightMap.res - 1 - z);
			if (num4 < 10)
			{
				num3 *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 10f, (float)num4));
			}
			if (num3 == 0f)
			{
				return;
			}
			float num5 = global::TerrainMeta.NormalizeY(position.y + this.offset.y + heightdata.GetInterpolatedHalf((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z) * this.size.y);
			num5 = Mathf.SmoothStep(global::TerrainMeta.HeightMap.GetHeight01(x, z), num5, num3);
			global::TerrainMeta.HeightMap.SetHeight(x, z, num5);
		});
	}

	// Token: 0x060064CC RID: 25804 RVA: 0x0024593C File Offset: 0x00243B3C
	protected override void ApplySplat(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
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
		global::TextureData splat0data = new global::TextureData(this.splatmap0.Get());
		global::TextureData splat1data = new global::TextureData(this.splatmap1.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, -this.Radius));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, -this.Radius));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, this.Radius));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, this.Radius));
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
			float num = Mathf.InverseLerp(this.Radius, this.Radius - this.Fade, vector.Magnitude2D());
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

	// Token: 0x060064CD RID: 25805 RVA: 0x00245B1C File Offset: 0x00243D1C
	protected override void ApplyAlpha(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
		global::TextureData alphadata = new global::TextureData(this.alphamap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, -this.Radius));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, -this.Radius));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, this.Radius));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, this.Radius));
		global::TerrainMeta.AlphaMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.AlphaMap.Coordinate(z);
			float normX = global::TerrainMeta.AlphaMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float num = Mathf.InverseLerp(this.Radius, this.Radius - this.Fade, vector.Magnitude2D());
			if (num == 0f)
			{
				return;
			}
			float w = alphadata.GetInterpolatedVector((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z).w;
			global::TerrainMeta.AlphaMap.SetAlpha(x, z, w, num);
		});
	}

	// Token: 0x060064CE RID: 25806 RVA: 0x00245C38 File Offset: 0x00243E38
	protected override void ApplyBiome(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
		bool should0 = base.ShouldBiome(1);
		bool should1 = base.ShouldBiome(2);
		bool should2 = base.ShouldBiome(4);
		bool should3 = base.ShouldBiome(8);
		bool should4 = base.ShouldBiome(16);
		if (!should0 && !should1 && !should2 && !should3 && !should4)
		{
			return;
		}
		global::TextureData biomedata = new global::TextureData(this.biomemap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, -this.Radius));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, -this.Radius));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, this.Radius));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, this.Radius));
		global::TerrainMeta.BiomeMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.BiomeMap.Coordinate(z);
			float normX = global::TerrainMeta.BiomeMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			float num = Mathf.InverseLerp(this.Radius, this.Radius - this.Fade, vector.Magnitude2D());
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

	// Token: 0x060064CF RID: 25807 RVA: 0x00245DBC File Offset: 0x00243FBC
	protected override void ApplyTopology(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
		if (this.Radius == 0f)
		{
			this.Radius = this.extents.x;
		}
		global::TextureData topologydata = new global::TextureData(this.topologymap.Get());
		Vector3 v = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, -this.Radius));
		Vector3 v2 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, -this.Radius));
		Vector3 v3 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(-this.Radius, 0f, this.Radius));
		Vector3 v4 = localToWorld.MultiplyPoint3x4(this.offset + new Vector3(this.Radius, 0f, this.Radius));
		global::TerrainMeta.TopologyMap.ForEachParallel(v, v2, v3, v4, delegate(int x, int z)
		{
			float normZ = global::TerrainMeta.TopologyMap.Coordinate(z);
			float normX = global::TerrainMeta.TopologyMap.Coordinate(x);
			Vector3 point = new Vector3(global::TerrainMeta.DenormalizeX(normX), 0f, global::TerrainMeta.DenormalizeZ(normZ));
			Vector3 vector = worldToLocal.MultiplyPoint3x4(point) - this.offset;
			int interpolatedInt = topologydata.GetInterpolatedInt((vector.x + this.extents.x) / this.size.x, (vector.z + this.extents.z) / this.size.z);
			bool flag = this.ShouldTopology(interpolatedInt);
			if (flag && this.RemoveExistingTopology)
			{
				global::TerrainMeta.TopologyMap.RemoveTopology(x, z, (int)this.TopologyMask);
			}
			if (this.AutoCliffTopology)
			{
				global::GenerateCliffTopology.Process(x, z);
			}
			if (flag)
			{
				global::TerrainMeta.TopologyMap.AddTopology(x, z, interpolatedInt & (int)this.TopologyMask);
			}
		});
	}

	// Token: 0x060064D0 RID: 25808 RVA: 0x00245ED8 File Offset: 0x002440D8
	protected override void ApplyWater(Matrix4x4 localToWorld, Matrix4x4 worldToLocal)
	{
	}

	// Token: 0x040053E9 RID: 21481
	public float Radius;

	// Token: 0x040053EA RID: 21482
	public float Fade = 10f;

	// Token: 0x040053EB RID: 21483
	public bool AutoCliffSplat = true;

	// Token: 0x040053EC RID: 21484
	public bool AutoCliffTopology = true;

	// Token: 0x040053ED RID: 21485
	public bool RemoveExistingTopology;
}
