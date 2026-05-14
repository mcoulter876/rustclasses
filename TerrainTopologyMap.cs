using System;
using System.Threading;
using System.Threading.Tasks;
using TerrainTopologyMapJobs;
using Unity.Burst;
using Unity.Burst.CompilerServices;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x02000DD5 RID: 3541
public class TerrainTopologyMap : global::TerrainMap<int>
{
	// Token: 0x06006207 RID: 25095 RVA: 0x0022C194 File Offset: 0x0022A394
	public override void Setup()
	{
		this.res = this.terrain.terrainData.alphamapResolution;
		base.InitArrays(this.res * this.res);
		if (this.TopologyTexture != null)
		{
			if (this.TopologyTexture.width == this.TopologyTexture.height && this.TopologyTexture.width == this.res)
			{
				Color32[] pixels = this.TopologyTexture.GetPixels32();
				int i = 0;
				int num = 0;
				while (i < this.res)
				{
					int j = 0;
					while (j < this.res)
					{
						this.dst[i * this.res + j] = BitUtility.DecodeInt(pixels[num]);
						j++;
						num++;
					}
					i++;
				}
				return;
			}
			Debug.LogError("Invalid topology texture: " + this.TopologyTexture.name);
		}
	}

	// Token: 0x06006208 RID: 25096 RVA: 0x0022C278 File Offset: 0x0022A478
	public void GenerateTextures()
	{
		this.TopologyTexture = new Texture2D(this.res, this.res, TextureFormat.RGBA32, false, true);
		this.TopologyTexture.name = "TopologyTexture";
		this.TopologyTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] col = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				col[z * this.res + i] = BitUtility.EncodeInt(this.src[z * this.res + i]);
			}
		});
		this.TopologyTexture.SetPixels32(col);
		this._generatedTopologyTexture = Application.isPlaying;
	}

	// Token: 0x06006209 RID: 25097 RVA: 0x0022C318 File Offset: 0x0022A518
	public void ApplyTextures()
	{
		this.TopologyTexture.Apply(false, true);
	}

	// Token: 0x0600620A RID: 25098 RVA: 0x0022C328 File Offset: 0x0022A528
	public bool GetTopology(Vector3 worldPos, int mask)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetTopology(normX, normZ, mask);
	}

	// Token: 0x0600620B RID: 25099 RVA: 0x0022C358 File Offset: 0x0022A558
	public bool GetTopology(float normX, float normZ, int mask)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetTopology(x, z, mask);
	}

	// Token: 0x0600620C RID: 25100 RVA: 0x0022C380 File Offset: 0x0022A580
	public bool GetTopology(int x, int z, int mask)
	{
		return (this.src[z * this.res + x] & mask) != 0;
	}

	// Token: 0x0600620D RID: 25101 RVA: 0x0022C39C File Offset: 0x0022A59C
	public int GetTopology(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetTopology(normX, normZ);
	}

	// Token: 0x0600620E RID: 25102 RVA: 0x0022C3CC File Offset: 0x0022A5CC
	public int GetTopology(float normX, float normZ)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetTopology(x, z);
	}

	// Token: 0x0600620F RID: 25103 RVA: 0x0022C3F4 File Offset: 0x0022A5F4
	public int GetTopologyFast(Vector2 uv)
	{
		int num = this.res - 1;
		int num2 = (int)(uv.x * (float)this.res);
		int num3 = (int)(uv.y * (float)this.res);
		num2 = ((num2 >= 0) ? num2 : 0);
		num3 = ((num3 >= 0) ? num3 : 0);
		num2 = ((num2 <= num) ? num2 : num);
		num3 = ((num3 <= num) ? num3 : num);
		return this.src[num3 * this.res + num2];
	}

	// Token: 0x06006210 RID: 25104 RVA: 0x0022C464 File Offset: 0x0022A664
	public global::TerrainTopologyMap.TopologyQueryStructure GetQueryStructure()
	{
		return new global::TerrainTopologyMap.TopologyQueryStructure
		{
			source = this.src.AsReadOnly(),
			res = this.res
		};
	}

	// Token: 0x06006211 RID: 25105 RVA: 0x0022C49C File Offset: 0x0022A69C
	public int GetTopology(int x, int z)
	{
		return this.src[z * this.res + x];
	}

	// Token: 0x06006212 RID: 25106 RVA: 0x0022C4B4 File Offset: 0x0022A6B4
	public void GetTopologies(NativeArray<Vector3> worldPos, NativeArray<int> results)
	{
		TerrainTopologyMapJobs.GetTopologyByPosJob getTopologyByPosJob = new TerrainTopologyMapJobs.GetTopologyByPosJob
		{
			Topologies = results,
			Pos = worldPos,
			Data = this.src,
			Res = this.res,
			DataOrigin = new Vector2(global::TerrainMeta.Position.x, global::TerrainMeta.Position.z),
			DataScale = new Vector2(global::TerrainMeta.OneOverSize.x, global::TerrainMeta.OneOverSize.z)
		};
		ref getTopologyByPosJob.RunByRef<TerrainTopologyMapJobs.GetTopologyByPosJob>();
	}

	// Token: 0x06006213 RID: 25107 RVA: 0x0022C53C File Offset: 0x0022A73C
	public void GetTopologies(NativeArray<Vector2> uvs, NativeArray<int> results)
	{
		TerrainTopologyMapJobs.GetTopologyByUVJob getTopologyByUVJob = new TerrainTopologyMapJobs.GetTopologyByUVJob
		{
			Topologies = results,
			UV = uvs,
			Data = this.src,
			Res = this.res
		};
		ref getTopologyByUVJob.RunByRef<TerrainTopologyMapJobs.GetTopologyByUVJob>();
	}

	// Token: 0x06006214 RID: 25108 RVA: 0x0022C584 File Offset: 0x0022A784
	public void GetTopologies(NativeArray<Vector2i> indices, NativeArray<int> results)
	{
		TerrainTopologyMapJobs.GetTopologyByIndexJob getTopologyByIndexJob = new TerrainTopologyMapJobs.GetTopologyByIndexJob
		{
			Topologies = results,
			Indices = indices,
			Data = this.src,
			Res = this.res
		};
		ref getTopologyByIndexJob.RunByRef<TerrainTopologyMapJobs.GetTopologyByIndexJob>();
	}

	// Token: 0x06006215 RID: 25109 RVA: 0x0022C5CC File Offset: 0x0022A7CC
	public void GetTopologiesIndirect(NativeArray<Vector2>.ReadOnly uvs, NativeArray<int>.ReadOnly indices, NativeArray<int> results)
	{
		TerrainTopologyMapJobs.GetTopologyByUVJobIndirect getTopologyByUVJobIndirect = new TerrainTopologyMapJobs.GetTopologyByUVJobIndirect
		{
			Topologies = results,
			UV = uvs,
			Indices = indices,
			Data = this.src.AsReadOnly(),
			Res = this.res
		};
		ref getTopologyByUVJobIndirect.RunByRef<TerrainTopologyMapJobs.GetTopologyByUVJobIndirect>();
	}

	// Token: 0x06006216 RID: 25110 RVA: 0x0022C624 File Offset: 0x0022A824
	public void GetTopologiesIndirect(NativeArray<Vector3>.ReadOnly worldPositions, NativeArray<float>.ReadOnly radii, NativeArray<int> results)
	{
		GetTopologyRadiusJobIndirect getTopologyRadiusJobIndirect = new GetTopologyRadiusJobIndirect
		{
			WorldX = global::TerrainMeta.Position.x,
			WorldZ = global::TerrainMeta.Position.z,
			OneOverSizeX = global::TerrainMeta.OneOverSize.x,
			OneOverSizeZ = global::TerrainMeta.OneOverSize.z,
			Src = this.src.AsReadOnly(),
			Res = this.res,
			WorldPositions = worldPositions,
			Radii = radii,
			Topologies = results
		};
		ref getTopologyRadiusJobIndirect.ScheduleParallelByRef(worldPositions.Length, default(JobHandle)).Complete();
	}

	// Token: 0x06006217 RID: 25111 RVA: 0x0022C6D8 File Offset: 0x0022A8D8
	public void GetTopologiesIndirect(NativeArray<Vector2>.ReadOnly normalizedCoords, NativeArray<float>.ReadOnly radii, NativeArray<int> results)
	{
		GetTopologyRadiusNormalizedJobIndirect getTopologyRadiusNormalizedJobIndirect = new GetTopologyRadiusNormalizedJobIndirect
		{
			OneOverSizeX = global::TerrainMeta.OneOverSize.x,
			Src = this.src.AsReadOnly(),
			Res = this.res,
			WorldNXZ = normalizedCoords,
			Radii = radii,
			Topologies = results
		};
		ref getTopologyRadiusNormalizedJobIndirect.ScheduleParallelByRef(normalizedCoords.Length, default(JobHandle)).Complete();
	}

	// Token: 0x06006218 RID: 25112 RVA: 0x0022C758 File Offset: 0x0022A958
	public void SetTopology(Vector3 worldPos, int mask)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetTopology(normX, normZ, mask);
	}

	// Token: 0x06006219 RID: 25113 RVA: 0x0022C788 File Offset: 0x0022A988
	public void SetTopology(float normX, float normZ, int mask)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetTopology(x, z, mask);
	}

	// Token: 0x0600621A RID: 25114 RVA: 0x0022C7B0 File Offset: 0x0022A9B0
	public void SetTopology(int x, int z, int mask)
	{
		this.dst[z * this.res + x] = mask;
	}

	// Token: 0x0600621B RID: 25115 RVA: 0x0022C7C8 File Offset: 0x0022A9C8
	public void AddTopology(Vector3 worldPos, int mask)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddTopology(normX, normZ, mask);
	}

	// Token: 0x0600621C RID: 25116 RVA: 0x0022C7F8 File Offset: 0x0022A9F8
	public void AddTopology(float normX, float normZ, int mask)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.AddTopology(x, z, mask);
	}

	// Token: 0x0600621D RID: 25117 RVA: 0x0022C820 File Offset: 0x0022AA20
	public void AddTopology(int x, int z, int mask)
	{
		ref NativeArray<int> ptr = ref this.dst;
		int index = z * this.res + x;
		ptr[index] |= mask;
	}

	// Token: 0x0600621E RID: 25118 RVA: 0x0022C850 File Offset: 0x0022AA50
	public void RemoveTopology(Vector3 worldPos, int mask)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.RemoveTopology(normX, normZ, mask);
	}

	// Token: 0x0600621F RID: 25119 RVA: 0x0022C880 File Offset: 0x0022AA80
	public void RemoveTopology(float normX, float normZ, int mask)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.RemoveTopology(x, z, mask);
	}

	// Token: 0x06006220 RID: 25120 RVA: 0x0022C8A8 File Offset: 0x0022AAA8
	public void RemoveTopology(int x, int z, int mask)
	{
		ref NativeArray<int> ptr = ref this.dst;
		int index = z * this.res + x;
		ptr[index] &= ~mask;
	}

	// Token: 0x06006221 RID: 25121 RVA: 0x0022C8D8 File Offset: 0x0022AAD8
	public int GetTopology(Vector3 worldPos, float radius)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetTopology(normX, normZ, radius);
	}

	// Token: 0x06006222 RID: 25122 RVA: 0x0022C908 File Offset: 0x0022AB08
	public int GetTopologyJob(Vector3 worldPos, float radius)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetTopologyJob(normX, normZ, radius);
	}

	// Token: 0x06006223 RID: 25123 RVA: 0x0022C938 File Offset: 0x0022AB38
	public int GetTopologyJob(float normX, float normZ, float radius)
	{
		float num = global::TerrainMeta.OneOverSize.x * radius;
		int x_mid = base.Index(normX);
		int z_mid = base.Index(normZ);
		int x_min = base.Index(normX - num);
		int x_max = base.Index(normX + num);
		int z_min = base.Index(normZ - num);
		int z_max = base.Index(normZ + num);
		NativeReference<int> value = this.topoNative.Value;
		GetTopologyRadiusJob getTopologyRadiusJob = new GetTopologyRadiusJob
		{
			Res = this.res,
			Src = this.src.AsReadOnly(),
			Topo = value,
			radius = radius,
			x_mid = x_mid,
			z_mid = z_mid,
			x_min = x_min,
			x_max = x_max,
			z_min = z_min,
			z_max = z_max
		};
		ref getTopologyRadiusJob.RunByRef<GetTopologyRadiusJob>();
		return value.Value;
	}

	// Token: 0x06006224 RID: 25124 RVA: 0x0022CA18 File Offset: 0x0022AC18
	public int GetTopology(float normX, float normZ, float radius)
	{
		return this.GetTopologyJob(normX, normZ, radius);
	}

	// Token: 0x06006225 RID: 25125 RVA: 0x0022CA24 File Offset: 0x0022AC24
	public void SetTopology(Vector3 worldPos, int mask, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetTopology(normX, normZ, mask, radius, fade);
	}

	// Token: 0x06006226 RID: 25126 RVA: 0x0022CA58 File Offset: 0x0022AC58
	public void SetTopology(float normX, float normZ, int mask, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if ((double)lerp > 0.5)
			{
				this.dst[z * this.res + x] = mask;
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x06006227 RID: 25127 RVA: 0x0022CA94 File Offset: 0x0022AC94
	public void AddTopology(Vector3 worldPos, int mask, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddTopology(normX, normZ, mask, radius, fade);
	}

	// Token: 0x06006228 RID: 25128 RVA: 0x0022CAC8 File Offset: 0x0022ACC8
	public void AddTopology(float normX, float normZ, int mask, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if ((double)lerp > 0.5)
			{
				ref NativeArray<int> ptr = ref this.dst;
				int index = z * this.res + x;
				ptr[index] |= mask;
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x06006229 RID: 25129 RVA: 0x0022CB04 File Offset: 0x0022AD04
	public override void Dispose()
	{
		base.Dispose();
		if (this._generatedTopologyTexture && this.TopologyTexture != null)
		{
			UnityEngine.Object.Destroy(this.TopologyTexture);
			this.TopologyTexture = null;
		}
		foreach (NativeReference<int> nativeReference in this.topoNative.Values)
		{
			if (nativeReference.IsCreated)
			{
				nativeReference.Dispose();
			}
		}
	}

	// Token: 0x040050B0 RID: 20656
	public Texture2D TopologyTexture;

	// Token: 0x040050B1 RID: 20657
	private bool _generatedTopologyTexture;

	// Token: 0x040050B2 RID: 20658
	private ThreadLocal<NativeReference<int>> topoNative = new ThreadLocal<NativeReference<int>>(() => new NativeReference<int>(0, Allocator.Persistent), true);

	// Token: 0x02000DD6 RID: 3542
	public struct TopologyQueryStructure
	{
		// Token: 0x0600622B RID: 25131 RVA: 0x0022CBC4 File Offset: 0x0022ADC4
		[BurstCompile]
		public readonly int GetTopologyFast(Vector2 uv)
		{
			NativeArray<int>.ReadOnly readOnly = this.source;
			if (Hint.Unlikely(!readOnly.IsCreated))
			{
				return 0;
			}
			int num = this.res - 1;
			int num2 = (int)(uv.x * (float)this.res);
			int num3 = (int)(uv.y * (float)this.res);
			num2 = ((num2 >= 0) ? num2 : 0);
			num3 = ((num3 >= 0) ? num3 : 0);
			num2 = ((num2 <= num) ? num2 : num);
			num3 = ((num3 <= num) ? num3 : num);
			readOnly = this.source;
			return readOnly[num3 * this.res + num2];
		}

		// Token: 0x0600622C RID: 25132 RVA: 0x0022CC50 File Offset: 0x0022AE50
		public readonly bool GetTopology(float normX, float normZ, int mask)
		{
			int x = this.Index(normX);
			int z = this.Index(normZ);
			return this.GetTopology(x, z, mask);
		}

		// Token: 0x0600622D RID: 25133 RVA: 0x0022CC78 File Offset: 0x0022AE78
		public readonly int Index(float normalized)
		{
			int num = (int)(normalized * (float)this.res);
			if (num < 0)
			{
				return 0;
			}
			if (num <= this.res - 1)
			{
				return num;
			}
			return this.res - 1;
		}

		// Token: 0x0600622E RID: 25134 RVA: 0x0022CCAC File Offset: 0x0022AEAC
		public readonly bool GetTopology(int x, int z, int mask)
		{
			NativeArray<int>.ReadOnly readOnly = this.source;
			return (readOnly[z * this.res + x] & mask) != 0;
		}

		// Token: 0x040050B3 RID: 20659
		public NativeArray<int>.ReadOnly source;

		// Token: 0x040050B4 RID: 20660
		public int res;
	}
}
