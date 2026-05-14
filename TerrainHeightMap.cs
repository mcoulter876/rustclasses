using System;
using System.Threading.Tasks;
using TerrainHeightMapJobs;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000DC1 RID: 3521
public class TerrainHeightMap : global::TerrainMap<short>
{
	// Token: 0x06006165 RID: 24933 RVA: 0x00228428 File Offset: 0x00226628
	public override void Setup()
	{
		this.res = this.terrain.terrainData.heightmapResolution;
		base.InitArrays(this.res * this.res);
		this.deepSeaHeights = new NativeArray<short>(this.res * this.res, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		this.ResetDeepSeaToFloor();
		this.normY = global::TerrainMeta.Size.x / global::TerrainMeta.Size.y / (float)this.res;
		if (this.HeightTexture != null)
		{
			if (this.HeightTexture.width == this.HeightTexture.height && this.HeightTexture.width == this.res)
			{
				Color32[] pixels = this.HeightTexture.GetPixels32();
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
			Debug.LogError("Invalid height texture: " + this.HeightTexture.name);
		}
	}

	// Token: 0x06006166 RID: 24934 RVA: 0x00228554 File Offset: 0x00226754
	public override void Dispose()
	{
		base.Dispose();
		ref this.deepSeaHeights.SafeDispose<short>();
		if (this._generatedHeightTexture && this.HeightTexture != null)
		{
			UnityEngine.Object.Destroy(this.HeightTexture);
			this.HeightTexture = null;
		}
		if (this._generatedNormalTexture && this.NormalTexture != null)
		{
			UnityEngine.Object.Destroy(this.NormalTexture);
			this.NormalTexture = null;
		}
	}

	// Token: 0x06006167 RID: 24935 RVA: 0x002285C4 File Offset: 0x002267C4
	public void ResetDeepSeaToFloor()
	{
		short value = BitUtility.Float2Short(global::TerrainMeta.NormalizeY(global::DeepSeaManager.SeaFloorDepth));
		for (int i = 0; i < this.res * this.res; i++)
		{
			this.deepSeaHeights[i] = value;
		}
	}

	// Token: 0x06006168 RID: 24936 RVA: 0x00228608 File Offset: 0x00226808
	public void ApplyToTerrain()
	{
		float[,] heights = this.terrain.terrainData.GetHeights(0, 0, this.res, this.res);
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				heights[z, i] = this.GetHeight01(i, z);
			}
		});
		this.terrain.terrainData.SetHeights(0, 0, heights);
		TerrainCollider component = this.terrain.GetComponent<TerrainCollider>();
		if (component)
		{
			component.enabled = false;
			component.enabled = true;
		}
	}

	// Token: 0x06006169 RID: 24937 RVA: 0x0022869C File Offset: 0x0022689C
	public void GenerateTextures(bool heightTexture = true, bool normalTexture = true)
	{
		if (heightTexture)
		{
			Color32[] heights = new Color32[this.res * this.res];
			Parallel.For(0, this.res, delegate(int z)
			{
				for (int i = 0; i < this.res; i++)
				{
					heights[z * this.res + i] = BitUtility.EncodeShort(this.src[z * this.res + i]);
				}
			});
			this.HeightTexture = new Texture2D(this.res, this.res, TextureFormat.RGBA32, true, true);
			this.HeightTexture.name = "HeightTexture";
			this.HeightTexture.wrapMode = TextureWrapMode.Clamp;
			this.HeightTexture.SetPixels32(heights);
			this.HeightTexture.ignoreMipmapLimit = true;
			this._generatedHeightTexture = Application.isPlaying;
		}
		if (normalTexture)
		{
			int normalres = (this.res - 1) / 2;
			Color32[] normals = new Color32[normalres * normalres];
			Parallel.For(0, normalres, delegate(int z)
			{
				float normZ = ((float)z + 0.5f) / (float)normalres;
				for (int i = 0; i < normalres; i++)
				{
					float normX = ((float)i + 0.5f) / (float)normalres;
					Vector3 vector = this.GetNormal(normX, normZ);
					float value = Vector3.Angle(Vector3.up, vector);
					float t = Mathf.InverseLerp(50f, 70f, value);
					vector = Vector3.Slerp(vector, Vector3.up, t);
					normals[z * normalres + i] = BitUtility.EncodeNormal(vector);
				}
			});
			this.NormalTexture = new Texture2D(normalres, normalres, TextureFormat.RGBA32, false, true);
			this.NormalTexture.name = "NormalTexture";
			this.NormalTexture.wrapMode = TextureWrapMode.Clamp;
			this.NormalTexture.SetPixels32(normals);
			this._generatedNormalTexture = Application.isPlaying;
		}
	}

	// Token: 0x0600616A RID: 24938 RVA: 0x002287F4 File Offset: 0x002269F4
	public void ApplyTextures()
	{
		this.HeightTexture.Apply(true, false);
		this.NormalTexture.Apply(true, false);
		this.NormalTexture.Compress(false);
		this.HeightTexture.Apply(false, true);
		this.NormalTexture.Apply(false, true);
	}

	// Token: 0x0600616B RID: 24939 RVA: 0x00228844 File Offset: 0x00226A44
	public float GetHeight(Vector3 worldPos)
	{
		float num;
		if (global::DeepSeaManager.IsInsideDeepSea(worldPos))
		{
			float normX = global::DeepSeaManager.NormalizeX(worldPos.x);
			float normZ = global::DeepSeaManager.NormalizeZ(worldPos.z);
			num = this.GetDeepSeaHeight01(normX, normZ);
		}
		else
		{
			float normX2 = global::TerrainMeta.NormalizeX(worldPos.x);
			float normZ2 = global::TerrainMeta.NormalizeZ(worldPos.z);
			num = this.GetHeight01(normX2, normZ2);
		}
		return global::TerrainMeta.Position.y + num * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600616C RID: 24940 RVA: 0x002288B8 File Offset: 0x00226AB8
	public JobHandle GetHeights(NativeArray<Vector3>.ReadOnly worldPos, NativeArray<float> results)
	{
		return new TerrainHeightMapJobs.GetHeightsJob
		{
			Heights = results,
			Pos = worldPos,
			Data = this.src.AsReadOnly(),
			Res = this.res,
			TerrainPos = global::TerrainMeta.Position,
			TerrainScale = global::TerrainMeta.Size.y,
			TerrainOneOverSize = global::TerrainMeta.OneOverSize.XZ2D()
		}.Schedule(default(JobHandle));
	}

	// Token: 0x0600616D RID: 24941 RVA: 0x0022893C File Offset: 0x00226B3C
	public void GetHeightsIndirect(NativeArray<Vector3>.ReadOnly worldPos, NativeArray<int>.ReadOnly indices, NativeArray<float> results)
	{
		TerrainHeightMapJobs.GetHeightsJobIndirect getHeightsJobIndirect = new TerrainHeightMapJobs.GetHeightsJobIndirect
		{
			Heights = results,
			Pos = worldPos,
			Data = this.src.AsReadOnly(),
			Res = this.res,
			TerrainPos = global::TerrainMeta.Position,
			TerrainScale = global::TerrainMeta.Size.y,
			TerrainOneOverSize = global::TerrainMeta.OneOverSize.XZ2D(),
			Indices = indices
		};
		ref getHeightsJobIndirect.RunByRef<TerrainHeightMapJobs.GetHeightsJobIndirect>();
	}

	// Token: 0x0600616E RID: 24942 RVA: 0x002289C0 File Offset: 0x00226BC0
	public float GetHeight(float normX, float normZ)
	{
		return global::TerrainMeta.Position.y + this.GetHeight01(normX, normZ) * global::TerrainMeta.Size.y;
	}

	// Token: 0x0600616F RID: 24943 RVA: 0x002289E0 File Offset: 0x00226BE0
	public global::TerrainHeightMap.HeightMapQueryStructure GetQueryStructure()
	{
		return new global::TerrainHeightMap.HeightMapQueryStructure
		{
			Data = this.src.AsReadOnly(),
			Res = this.res,
			TerrainPosition = global::TerrainMeta.Position,
			TerrainSize = global::TerrainMeta.Size,
			TerrainOneOverSize = global::TerrainMeta.OneOverSize
		};
	}

	// Token: 0x06006170 RID: 24944 RVA: 0x00228A3C File Offset: 0x00226C3C
	public float GetHeightFast(Vector2 uv)
	{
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

	// Token: 0x06006171 RID: 24945 RVA: 0x00228B68 File Offset: 0x00226D68
	public float GetHeight(int x, int z)
	{
		return global::TerrainMeta.Position.y + this.GetHeight01(x, z) * global::TerrainMeta.Size.y;
	}

	// Token: 0x06006172 RID: 24946 RVA: 0x00228B88 File Offset: 0x00226D88
	public void GetHeightsFastIndirect(NativeArray<Vector2>.ReadOnly uvs, NativeArray<int>.ReadOnly indices, NativeArray<float> results)
	{
		TerrainHeightMapJobs.GetHeightsFastJobIndirect getHeightsFastJobIndirect = new TerrainHeightMapJobs.GetHeightsFastJobIndirect
		{
			Heights = results,
			UVs = uvs,
			Indices = indices,
			Data = this.src.AsReadOnly(),
			Res = this.res,
			TerrainPos = global::TerrainMeta.Position.y,
			TerrainScale = global::TerrainMeta.Size.y
		};
		ref getHeightsFastJobIndirect.RunByRef<TerrainHeightMapJobs.GetHeightsFastJobIndirect>();
	}

	// Token: 0x06006173 RID: 24947 RVA: 0x00228C00 File Offset: 0x00226E00
	public float GetDeepSeaHeight01(float normX, float normZ)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float deepSeaHeight = this.GetDeepSeaHeight01(num4, num5);
		float deepSeaHeight2 = this.GetDeepSeaHeight01(x, num5);
		float deepSeaHeight3 = this.GetDeepSeaHeight01(num4, z);
		float deepSeaHeight4 = this.GetDeepSeaHeight01(x, z);
		float t = num2 - (float)num4;
		float t2 = num3 - (float)num5;
		float a = Mathf.Lerp(deepSeaHeight, deepSeaHeight2, t);
		float b = Mathf.Lerp(deepSeaHeight3, deepSeaHeight4, t);
		return Mathf.Lerp(a, b, t2);
	}

	// Token: 0x06006174 RID: 24948 RVA: 0x00228CA4 File Offset: 0x00226EA4
	public float GetHeight01(float normX, float normZ)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float height = this.GetHeight01(num4, num5);
		float height2 = this.GetHeight01(x, num5);
		float height3 = this.GetHeight01(num4, z);
		float height4 = this.GetHeight01(x, z);
		float t = num2 - (float)num4;
		float t2 = num3 - (float)num5;
		float a = Mathf.Lerp(height, height2, t);
		float b = Mathf.Lerp(height3, height4, t);
		return Mathf.Lerp(a, b, t2);
	}

	// Token: 0x06006175 RID: 24949 RVA: 0x00228D48 File Offset: 0x00226F48
	public float GetHeight01(int x, int z)
	{
		return BitUtility.Short2Float((int)this.src[z * this.res + x]);
	}

	// Token: 0x06006176 RID: 24950 RVA: 0x00228D64 File Offset: 0x00226F64
	public float GetDeepSeaHeight01(int x, int z)
	{
		return BitUtility.Short2Float((int)this.deepSeaHeights[z * this.res + x]);
	}

	// Token: 0x06006177 RID: 24951 RVA: 0x00228D80 File Offset: 0x00226F80
	private float GetSrcHeight01(int x, int z)
	{
		return BitUtility.Short2Float((int)this.src[z * this.res + x]);
	}

	// Token: 0x06006178 RID: 24952 RVA: 0x00228D9C File Offset: 0x00226F9C
	private float GetDstHeight01(int x, int z)
	{
		return BitUtility.Short2Float((int)this.dst[z * this.res + x]);
	}

	// Token: 0x06006179 RID: 24953 RVA: 0x00228DB8 File Offset: 0x00226FB8
	public Vector3 GetNormal(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetNormal(normX, normZ);
	}

	// Token: 0x0600617A RID: 24954 RVA: 0x00228DE8 File Offset: 0x00226FE8
	public Vector3 GetNormal(float normX, float normZ)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		Vector3 normal = this.GetNormal(num4, num5);
		Vector3 normal2 = this.GetNormal(x, num5);
		Vector3 normal3 = this.GetNormal(num4, z);
		Vector3 normal4 = this.GetNormal(x, z);
		float t = num2 - (float)num4;
		float t2 = num3 - (float)num5;
		Vector3 a = Vector3.Slerp(normal, normal2, t);
		Vector3 b = Vector3.Slerp(normal3, normal4, t);
		return Vector3.Slerp(a, b, t2).normalized;
	}

	// Token: 0x0600617B RID: 24955 RVA: 0x00228E98 File Offset: 0x00227098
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

	// Token: 0x0600617C RID: 24956 RVA: 0x00228F24 File Offset: 0x00227124
	public float GetSlope(Vector3 worldPos)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(worldPos));
	}

	// Token: 0x0600617D RID: 24957 RVA: 0x00228F38 File Offset: 0x00227138
	public float GetSlope(float normX, float normZ)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(normX, normZ));
	}

	// Token: 0x0600617E RID: 24958 RVA: 0x00228F4C File Offset: 0x0022714C
	public float GetSlope(int x, int z)
	{
		return Vector3.Angle(Vector3.up, this.GetNormal(x, z));
	}

	// Token: 0x0600617F RID: 24959 RVA: 0x00228F60 File Offset: 0x00227160
	public float GetSlope01(Vector3 worldPos)
	{
		return this.GetSlope(worldPos) * 0.011111111f;
	}

	// Token: 0x06006180 RID: 24960 RVA: 0x00228F70 File Offset: 0x00227170
	public float GetSlope01(float normX, float normZ)
	{
		return this.GetSlope(normX, normZ) * 0.011111111f;
	}

	// Token: 0x06006181 RID: 24961 RVA: 0x00228F80 File Offset: 0x00227180
	public float GetSlope01(int x, int z)
	{
		return this.GetSlope(x, z) * 0.011111111f;
	}

	// Token: 0x06006182 RID: 24962 RVA: 0x00228F90 File Offset: 0x00227190
	public void SetHeight(Vector3 worldPos, float height)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetHeight(normX, normZ, height);
	}

	// Token: 0x06006183 RID: 24963 RVA: 0x00228FC0 File Offset: 0x002271C0
	public void SetHeight(float normX, float normZ, float height)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetHeight(x, z, height);
	}

	// Token: 0x06006184 RID: 24964 RVA: 0x00228FE8 File Offset: 0x002271E8
	public void SetHeight(int x, int z, float height)
	{
		this.dst[z * this.res + x] = BitUtility.Float2Short(height);
	}

	// Token: 0x06006185 RID: 24965 RVA: 0x00229008 File Offset: 0x00227208
	public void SetHeight(Vector3 worldPos, float height, float opacity)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetHeight(normX, normZ, height, opacity);
	}

	// Token: 0x06006186 RID: 24966 RVA: 0x00229038 File Offset: 0x00227238
	public void SetHeight(float normX, float normZ, float height, float opacity)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetHeight(x, z, height, opacity);
	}

	// Token: 0x06006187 RID: 24967 RVA: 0x00229060 File Offset: 0x00227260
	public void SetHeight(int x, int z, float height, float opacity)
	{
		float height2 = Mathf.SmoothStep(this.GetSrcHeight01(x, z), height, opacity);
		this.SetHeight(x, z, height2);
	}

	// Token: 0x06006188 RID: 24968 RVA: 0x00229088 File Offset: 0x00227288
	public void AddHeight(Vector3 worldPos, float delta)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddHeight(normX, normZ, delta);
	}

	// Token: 0x06006189 RID: 24969 RVA: 0x002290B8 File Offset: 0x002272B8
	public void AddHeight(float normX, float normZ, float delta)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.AddHeight(x, z, delta);
	}

	// Token: 0x0600618A RID: 24970 RVA: 0x002290E0 File Offset: 0x002272E0
	public void AddHeight(int x, int z, float delta)
	{
		float height = Mathf.Clamp01(this.GetDstHeight01(x, z) + delta);
		this.SetHeight(x, z, height);
	}

	// Token: 0x0600618B RID: 24971 RVA: 0x00229108 File Offset: 0x00227308
	public void LowerHeight(Vector3 worldPos, float height, float opacity)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.LowerHeight(normX, normZ, height, opacity);
	}

	// Token: 0x0600618C RID: 24972 RVA: 0x00229138 File Offset: 0x00227338
	public void LowerHeight(float normX, float normZ, float height, float opacity)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.LowerHeight(x, z, height, opacity);
	}

	// Token: 0x0600618D RID: 24973 RVA: 0x00229160 File Offset: 0x00227360
	public void LowerHeight(int x, int z, float height, float opacity)
	{
		float height2 = Mathf.Min(this.GetDstHeight01(x, z), Mathf.SmoothStep(this.GetSrcHeight01(x, z), height, opacity));
		this.SetHeight(x, z, height2);
	}

	// Token: 0x0600618E RID: 24974 RVA: 0x00229194 File Offset: 0x00227394
	public void RaiseHeight(Vector3 worldPos, float height, float opacity)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.RaiseHeight(normX, normZ, height, opacity);
	}

	// Token: 0x0600618F RID: 24975 RVA: 0x002291C4 File Offset: 0x002273C4
	public void RaiseHeight(float normX, float normZ, float height, float opacity)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.RaiseHeight(x, z, height, opacity);
	}

	// Token: 0x06006190 RID: 24976 RVA: 0x002291EC File Offset: 0x002273EC
	public void RaiseHeight(int x, int z, float height, float opacity)
	{
		float height2 = Mathf.Max(this.GetDstHeight01(x, z), Mathf.SmoothStep(this.GetSrcHeight01(x, z), height, opacity));
		this.SetHeight(x, z, height2);
	}

	// Token: 0x06006191 RID: 24977 RVA: 0x00229220 File Offset: 0x00227420
	public void SetHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		float height = global::TerrainMeta.NormalizeY(worldPos.y);
		this.SetHeight(normX, normZ, height, opacity, radius, fade);
	}

	// Token: 0x06006192 RID: 24978 RVA: 0x00229260 File Offset: 0x00227460
	public void SetHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				this.SetHeight(x, z, height, lerp * opacity);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x06006193 RID: 24979 RVA: 0x002292A4 File Offset: 0x002274A4
	public void LowerHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		float height = global::TerrainMeta.NormalizeY(worldPos.y);
		this.LowerHeight(normX, normZ, height, opacity, radius, fade);
	}

	// Token: 0x06006194 RID: 24980 RVA: 0x002292E4 File Offset: 0x002274E4
	public void LowerHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				this.LowerHeight(x, z, height, lerp * opacity);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x06006195 RID: 24981 RVA: 0x00229328 File Offset: 0x00227528
	public void RaiseHeight(Vector3 worldPos, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		float height = global::TerrainMeta.NormalizeY(worldPos.y);
		this.RaiseHeight(normX, normZ, height, opacity, radius, fade);
	}

	// Token: 0x06006196 RID: 24982 RVA: 0x00229368 File Offset: 0x00227568
	public void RaiseHeight(float normX, float normZ, float height, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				this.RaiseHeight(x, z, height, lerp * opacity);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x06006197 RID: 24983 RVA: 0x002293AC File Offset: 0x002275AC
	public void AddHeight(Vector3 worldPos, float delta, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddHeight(normX, normZ, delta, radius, fade);
	}

	// Token: 0x06006198 RID: 24984 RVA: 0x002293E0 File Offset: 0x002275E0
	public void AddHeight(float normX, float normZ, float delta, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				this.AddHeight(x, z, lerp * delta);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x0400506A RID: 20586
	public Texture2D HeightTexture;

	// Token: 0x0400506B RID: 20587
	public Texture2D NormalTexture;

	// Token: 0x0400506C RID: 20588
	public float normY;

	// Token: 0x0400506D RID: 20589
	private bool _generatedHeightTexture;

	// Token: 0x0400506E RID: 20590
	private bool _generatedNormalTexture;

	// Token: 0x0400506F RID: 20591
	public NativeArray<short> deepSeaHeights;

	// Token: 0x02000DC2 RID: 3522
	public struct HeightMapQueryStructure
	{
		// Token: 0x0600619A RID: 24986 RVA: 0x00229424 File Offset: 0x00227624
		public readonly float GetHeightFast(Vector2 uv)
		{
			int num = this.Res - 1;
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
			int num9 = (num3 < (float)num) ? this.Res : 0;
			int num10 = num5 * this.Res + num4;
			int index = num10 + num8;
			int num11 = num10 + num9;
			int index2 = num11 + num8;
			NativeArray<short>.ReadOnly data = this.Data;
			float num12 = (float)data[num10] * 3.051944E-05f;
			data = this.Data;
			float num13 = (float)data[index] * 3.051944E-05f;
			data = this.Data;
			float num14 = (float)data[num11] * 3.051944E-05f;
			data = this.Data;
			float num15 = (float)data[index2] * 3.051944E-05f;
			float num16 = (num13 - num12) * num6 + num12;
			float num17 = ((num15 - num14) * num6 + num14 - num16) * num7 + num16;
			return this.TerrainPosition.y + num17 * this.TerrainSize.y;
		}

		// Token: 0x04005070 RID: 20592
		public NativeArray<short>.ReadOnly Data;

		// Token: 0x04005071 RID: 20593
		public int Res;

		// Token: 0x04005072 RID: 20594
		public Vector3 TerrainPosition;

		// Token: 0x04005073 RID: 20595
		public Vector3 TerrainSize;

		// Token: 0x04005074 RID: 20596
		public Vector3 TerrainOneOverSize;
	}
}
