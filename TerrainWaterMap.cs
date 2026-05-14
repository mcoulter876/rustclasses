using System;
using System.Threading.Tasks;
using TerrainWaterMapJobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000DE0 RID: 3552
public class TerrainWaterMap : global::TerrainMap<short>
{
	// Token: 0x06006254 RID: 25172 RVA: 0x0022D450 File Offset: 0x0022B650
	public override void Setup()
	{
		this.res = this.terrain.terrainData.heightmapResolution;
		base.InitArrays(this.res * this.res);
		this.normY = global::TerrainMeta.Size.x / global::TerrainMeta.Size.y / (float)this.res;
		if (this.WaterTexture != null)
		{
			if (this.WaterTexture.width == this.WaterTexture.height && this.WaterTexture.width == this.res)
			{
				Color32[] pixels = this.WaterTexture.GetPixels32();
				int i = 0;
				int num = 0;
				while (i < this.res)
				{
					int j = 0;
					while (j < this.res)
					{
						Color32 c = pixels[num];
						this.dst[i * this.res + j] = BitUtility.DecodeShort(c);
						j++;
						num++;
					}
					i++;
				}
				return;
			}
			Debug.LogError("Invalid water texture: " + this.WaterTexture.name);
		}
	}

	// Token: 0x06006255 RID: 25173 RVA: 0x0022D55C File Offset: 0x0022B75C
	public override void Dispose()
	{
		base.Dispose();
		if (this._generatedWaterTexture && this.WaterTexture != null)
		{
			UnityEngine.Object.Destroy(this.WaterTexture);
			this.WaterTexture = null;
		}
	}

	// Token: 0x06006256 RID: 25174 RVA: 0x0022D58C File Offset: 0x0022B78C
	public void GenerateTextures()
	{
		Color32[] heights = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				heights[z * this.res + i] = BitUtility.EncodeShort(this.src[z * this.res + i]);
			}
		});
		this.WaterTexture = new Texture2D(this.res, this.res, TextureFormat.RGBA32, true, true);
		this.WaterTexture.name = "WaterTexture";
		this.WaterTexture.wrapMode = TextureWrapMode.Clamp;
		this.WaterTexture.SetPixels32(heights);
		this._generatedWaterTexture = Application.isPlaying;
	}

	// Token: 0x06006257 RID: 25175 RVA: 0x0022D62C File Offset: 0x0022B82C
	public void ApplyTextures()
	{
		this.WaterTexture.Apply(true, true);
	}

	// Token: 0x06006258 RID: 25176 RVA: 0x0022D63C File Offset: 0x0022B83C
	private float DeepSeaDepth()
	{
		return global::DeepSeaManager.SeaFloorDepth;
	}

	// Token: 0x06006259 RID: 25177 RVA: 0x0022D644 File Offset: 0x0022B844
	public float GetHeight(Vector3 worldPos)
	{
		if (global::DeepSeaManager.IsInsideDeepSea(worldPos))
		{
			return this.DeepSeaDepth();
		}
		return global::TerrainMeta.Position.y + this.GetHeight01(worldPos) * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600625A RID: 25178 RVA: 0x0022D674 File Offset: 0x0022B874
	public float GetHeight(float normX, float normZ)
	{
		return global::TerrainMeta.Position.y + this.GetHeight01(normX, normZ) * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600625B RID: 25179 RVA: 0x0022D694 File Offset: 0x0022B894
	public float GetHeightFast(Vector2 uv, bool isDeepSea)
	{
		if (isDeepSea)
		{
			return this.DeepSeaDepth();
		}
		int num = this.res - 1;
		float num2 = uv.x * (float)num;
		float num3 = uv.y * (float)num;
		int num4 = (int)num2;
		int num5 = (int)num3;
		float num6 = num2 - (float)num4;
		float num7 = num3 - (float)num5;
		num4 = ((num4 >= 0) ? num4 : 0);
		num5 = ((num5 >= 0) ? num5 : 0);
		num4 = ((num4 <= num) ? num4 : num);
		num5 = ((num5 <= num) ? num5 : num);
		int num8 = (num2 < (float)num) ? 1 : 0;
		int num9 = (num3 < (float)num) ? this.res : 0;
		int num10 = num5 * this.res + num4;
		int index = num10 + num8;
		int num11 = num10 + num9;
		int index2 = num11 + num8;
		float num12 = (float)this.src[num10] * 3.051944E-05f;
		float num13 = (float)this.src[index] * 3.051944E-05f;
		float num14 = (float)this.src[num11] * 3.051944E-05f;
		float num15 = (float)this.src[index2] * 3.051944E-05f;
		float num16 = (num13 - num12) * num6 + num12;
		float num17 = ((num15 - num14) * num6 + num14 - num16) * num7 + num16;
		return global::TerrainMeta.Position.y + num17 * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600625C RID: 25180 RVA: 0x0022D7C8 File Offset: 0x0022B9C8
	public float GetHeight(int x, int z)
	{
		return global::TerrainMeta.Position.y + this.GetHeight01(x, z) * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600625D RID: 25181 RVA: 0x0022D7E8 File Offset: 0x0022B9E8
	public void GetHeights(NativeArray<Vector3> worldPos, NativeArray<float> results)
	{
		TerrainWaterMapJobs.GetHeightByPosJob getHeightByPosJob = new TerrainWaterMapJobs.GetHeightByPosJob
		{
			Heights = results,
			Pos = worldPos,
			Data = this.src,
			Res = this.res,
			Offset = global::TerrainMeta.Position.y,
			Scale = global::TerrainMeta.Size.y,
			DataOrigin = new Vector2(global::TerrainMeta.Position.x, global::TerrainMeta.Position.z),
			DataScale = new Vector2(global::TerrainMeta.OneOverSize.x, global::TerrainMeta.OneOverSize.z)
		};
		ref getHeightByPosJob.RunByRef<TerrainWaterMapJobs.GetHeightByPosJob>();
	}

	// Token: 0x0600625E RID: 25182 RVA: 0x0022D894 File Offset: 0x0022BA94
	public global::TerrainWaterMap.WaterMapQueryStructure GetQueryStructure()
	{
		return new global::TerrainWaterMap.WaterMapQueryStructure
		{
			res = this.res,
			Position = global::TerrainMeta.Position,
			Size = global::TerrainMeta.Size,
			src = this.src.AsReadOnly()
		};
	}

	// Token: 0x0600625F RID: 25183 RVA: 0x0022D8EC File Offset: 0x0022BAEC
	public TerrainWaterMapJobs.GetHeightByUVJob FetchUVsHeightsJob(NativeArray<Vector2> uvs, NativeArray<float> results)
	{
		return new TerrainWaterMapJobs.GetHeightByUVJob
		{
			Heights = results,
			UV = uvs,
			Data = this.src,
			Res = this.res,
			Offset = global::TerrainMeta.Position.y,
			Scale = global::TerrainMeta.Size.y
		};
	}

	// Token: 0x06006260 RID: 25184 RVA: 0x0022D950 File Offset: 0x0022BB50
	public void GetHeights(NativeArray<Vector2> uvs, NativeArray<float> results)
	{
		TerrainWaterMapJobs.GetHeightByUVJob getHeightByUVJob = new TerrainWaterMapJobs.GetHeightByUVJob
		{
			Heights = results,
			UV = uvs,
			Data = this.src,
			Res = this.res,
			Offset = global::TerrainMeta.Position.y,
			Scale = global::TerrainMeta.Size.y
		};
		ref getHeightByUVJob.RunByRef<TerrainWaterMapJobs.GetHeightByUVJob>();
	}

	// Token: 0x06006261 RID: 25185 RVA: 0x0022D9BC File Offset: 0x0022BBBC
	public void GetHeightsIndirect(NativeArray<Vector2>.ReadOnly uvs, NativeArray<int>.ReadOnly indices, NativeArray<float> results)
	{
		TerrainWaterMapJobs.GetHeightByUVJobIndirect getHeightByUVJobIndirect = new TerrainWaterMapJobs.GetHeightByUVJobIndirect
		{
			Heights = results,
			UV = uvs,
			Indices = indices,
			Data = this.src.AsReadOnly(),
			Res = this.res,
			Offset = global::TerrainMeta.Position.y,
			Scale = global::TerrainMeta.Size.y
		};
		ref getHeightByUVJobIndirect.RunByRef<TerrainWaterMapJobs.GetHeightByUVJobIndirect>();
	}

	// Token: 0x06006262 RID: 25186 RVA: 0x0022DA34 File Offset: 0x0022BC34
	public void GetHeights(NativeArray<Vector2i> indices, NativeArray<float> results)
	{
		TerrainWaterMapJobs.GetHeightByIndexJob getHeightByIndexJob = new TerrainWaterMapJobs.GetHeightByIndexJob
		{
			Heights = results,
			Indices = indices,
			Data = this.src,
			Res = this.res,
			Offset = global::TerrainMeta.Position.y,
			Scale = global::TerrainMeta.Size.y
		};
		ref getHeightByIndexJob.RunByRef<TerrainWaterMapJobs.GetHeightByIndexJob>();
	}

	// Token: 0x06006263 RID: 25187 RVA: 0x0022DAA0 File Offset: 0x0022BCA0
	public float GetHeight01(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetHeight01(normX, normZ);
	}

	// Token: 0x06006264 RID: 25188 RVA: 0x0022DAD0 File Offset: 0x0022BCD0
	public float GetHeight01(float normX, float normZ)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float a = Mathf.Lerp(this.GetHeight01(num4, num5), this.GetHeight01(x, num5), num2 - (float)num4);
		float b = Mathf.Lerp(this.GetHeight01(num4, z), this.GetHeight01(x, z), num2 - (float)num4);
		return Mathf.Lerp(a, b, num3 - (float)num5);
	}

	// Token: 0x06006265 RID: 25189 RVA: 0x0022DB64 File Offset: 0x0022BD64
	public float GetHeight01(int x, int z)
	{
		return BitUtility.Short2Float((int)this.src[z * this.res + x]);
	}

	// Token: 0x06006266 RID: 25190 RVA: 0x0022DB80 File Offset: 0x0022BD80
	public Vector3 GetNormal(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetNormal(normX, normZ);
	}

	// Token: 0x06006267 RID: 25191 RVA: 0x0022DBB0 File Offset: 0x0022BDB0
	public Vector3 GetNormal(float normX, float normZ)
	{
		int num = this.res - 1;
		int num2 = (int)(normX * (float)num);
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp(num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float num6 = this.GetHeight01(x, num5) - this.GetHeight01(num4, num5);
		float num7 = this.GetHeight01(num4, z) - this.GetHeight01(num4, num5);
		return new Vector3(-num6, this.normY, -num7).normalized;
	}

	// Token: 0x06006268 RID: 25192 RVA: 0x0022DC38 File Offset: 0x0022BE38
	public Vector3 GetNormalFast(Vector2 uv)
	{
		int num = this.res - 1;
		int num2 = (int)(uv.x * (float)num);
		int num3 = (int)(uv.y * (float)num);
		num2 = ((num2 >= 0) ? num2 : 0);
		num3 = ((num3 >= 0) ? num3 : 0);
		num2 = ((num2 <= num) ? num2 : num);
		num3 = ((num3 <= num) ? num3 : num);
		int num4 = (num2 < num) ? 1 : 0;
		int num5 = (num3 < num) ? this.res : 0;
		int num6 = num3 * this.res + num2;
		int index = num6 + num4;
		int index2 = num6 + num5;
		short num7 = this.src[num6];
		float num8 = (float)this.src[index];
		short num9 = this.src[index2];
		float num10 = (num8 - (float)num7) * 3.051944E-05f;
		float num11 = (float)(num9 - num7) * 3.051944E-05f;
		return new Vector3(-num10, this.normY, -num11);
	}

	// Token: 0x06006269 RID: 25193 RVA: 0x0022DD0C File Offset: 0x0022BF0C
	public Vector3 GetNormal(int x, int z)
	{
		int max = this.res - 1;
		int x2 = Mathf.Clamp(x - 1, 0, max);
		int z2 = Mathf.Clamp(z - 1, 0, max);
		int x3 = Mathf.Clamp(x + 1, 0, max);
		int z3 = Mathf.Clamp(z + 1, 0, max);
		float num = (this.GetHeight01(x3, z2) - this.GetHeight01(x2, z2)) * 0.5f;
		float num2 = (this.GetHeight01(x2, z3) - this.GetHeight01(x2, z2)) * 0.5f;
		return new Vector3(-num, this.normY, -num2).normalized;
	}

	// Token: 0x0600626A RID: 25194 RVA: 0x0022DD98 File Offset: 0x0022BF98
	public float GetSlope(Vector3 worldPos)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(worldPos));
	}

	// Token: 0x0600626B RID: 25195 RVA: 0x0022DDAC File Offset: 0x0022BFAC
	public float GetSlope(float normX, float normZ)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(normX, normZ));
	}

	// Token: 0x0600626C RID: 25196 RVA: 0x0022DDC0 File Offset: 0x0022BFC0
	public float GetSlope(int x, int z)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(x, z));
	}

	// Token: 0x0600626D RID: 25197 RVA: 0x0022DDD4 File Offset: 0x0022BFD4
	public float GetSlope01(Vector3 worldPos)
	{
		return this.GetSlope(worldPos) * 0.011111111f;
	}

	// Token: 0x0600626E RID: 25198 RVA: 0x0022DDE4 File Offset: 0x0022BFE4
	public float GetSlope01(float normX, float normZ)
	{
		return this.GetSlope(normX, normZ) * 0.011111111f;
	}

	// Token: 0x0600626F RID: 25199 RVA: 0x0022DDF4 File Offset: 0x0022BFF4
	public float GetSlope01(int x, int z)
	{
		return this.GetSlope(x, z) * 0.011111111f;
	}

	// Token: 0x06006270 RID: 25200 RVA: 0x0022DE04 File Offset: 0x0022C004
	public float GetDepth(Vector3 worldPos)
	{
		return this.GetHeight(worldPos) - global::TerrainMeta.HeightMap.GetHeight(worldPos);
	}

	// Token: 0x06006271 RID: 25201 RVA: 0x0022DE1C File Offset: 0x0022C01C
	public float GetDepth(float normX, float normZ)
	{
		return this.GetHeight(normX, normZ) - global::TerrainMeta.HeightMap.GetHeight(normX, normZ);
	}

	// Token: 0x06006272 RID: 25202 RVA: 0x0022DE34 File Offset: 0x0022C034
	public void SetHeight(Vector3 worldPos, float height)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetHeight(normX, normZ, height);
	}

	// Token: 0x06006273 RID: 25203 RVA: 0x0022DE64 File Offset: 0x0022C064
	public void SetHeight(float normX, float normZ, float height)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetHeight(x, z, height);
	}

	// Token: 0x06006274 RID: 25204 RVA: 0x0022DE8C File Offset: 0x0022C08C
	public void SetHeight(int x, int z, float height)
	{
		this.dst[z * this.res + x] = BitUtility.Float2Short(height);
	}

	// Token: 0x040050C5 RID: 20677
	public Texture2D WaterTexture;

	// Token: 0x040050C6 RID: 20678
	private bool _generatedWaterTexture;

	// Token: 0x040050C7 RID: 20679
	private float normY;

	// Token: 0x02000DE1 RID: 3553
	public struct WaterMapQueryStructure
	{
		// Token: 0x06006276 RID: 25206 RVA: 0x0022DEB4 File Offset: 0x0022C0B4
		public float GetHeightFast(Vector2 uv, bool isDeepSea)
		{
			if (isDeepSea)
			{
				return -50f;
			}
			int num = this.res - 1;
			float num2 = uv.x * (float)num;
			float num3 = uv.y * (float)num;
			int num4 = (int)num2;
			int num5 = (int)num3;
			float num6 = num2 - (float)num4;
			float num7 = num3 - (float)num5;
			num4 = ((num4 >= 0) ? num4 : 0);
			num5 = ((num5 >= 0) ? num5 : 0);
			num4 = ((num4 <= num) ? num4 : num);
			num5 = ((num5 <= num) ? num5 : num);
			int num8 = (num2 < (float)num) ? 1 : 0;
			int num9 = (num3 < (float)num) ? this.res : 0;
			int num10 = num5 * this.res + num4;
			int index = num10 + num8;
			int num11 = num10 + num9;
			int index2 = num11 + num8;
			float num12 = (float)this.src[num10] * 3.051944E-05f;
			float num13 = (float)this.src[index] * 3.051944E-05f;
			float num14 = (float)this.src[num11] * 3.051944E-05f;
			float num15 = (float)this.src[index2] * 3.051944E-05f;
			float num16 = (num13 - num12) * num6 + num12;
			float num17 = ((num15 - num14) * num6 + num14 - num16) * num7 + num16;
			return this.Position.y + num17 * this.Size.y;
		}

		// Token: 0x040050C8 RID: 20680
		public NativeArray<short>.ReadOnly src;

		// Token: 0x040050C9 RID: 20681
		public int res;

		// Token: 0x040050CA RID: 20682
		public Vector2 Position;

		// Token: 0x040050CB RID: 20683
		public Vector2 Size;
	}
}
