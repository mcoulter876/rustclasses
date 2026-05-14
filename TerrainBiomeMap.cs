using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000DBA RID: 3514
public class TerrainBiomeMap : global::TerrainMap<byte>
{
	// Token: 0x0600612F RID: 24879 RVA: 0x002270C0 File Offset: 0x002252C0
	public override void Setup()
	{
		this.res = this.terrain.terrainData.alphamapResolution;
		this.num = 5;
		base.InitArrays(this.num * this.res * this.res);
		if (this.BiomeTexture != null)
		{
			if (this.BiomeTexture.width == this.BiomeTexture.height && this.BiomeTexture.width == this.res)
			{
				Color32[] pixels = this.BiomeTexture.GetPixels32();
				int i = 0;
				int num = 0;
				while (i < this.res)
				{
					int j = 0;
					while (j < this.res)
					{
						Color32 color = pixels[num];
						int res = this.res;
						this.dst[(0 + i) * this.res + j] = color.r;
						this.dst[(this.res + i) * this.res + j] = color.g;
						this.dst[(2 * this.res + i) * this.res + j] = color.b;
						this.dst[(3 * this.res + i) * this.res + j] = color.a;
						this.dst[(4 * this.res + i) * this.res + j] = byte.MaxValue - color.r - color.g - color.b - color.a;
						j++;
						num++;
					}
					i++;
				}
				return;
			}
			Debug.LogError("Invalid biome texture: " + this.BiomeTexture.name);
		}
	}

	// Token: 0x06006130 RID: 24880 RVA: 0x00227280 File Offset: 0x00225480
	public override void Dispose()
	{
		base.Dispose();
		if (this._generatedBiomeTexture && this.BiomeTexture != null)
		{
			UnityEngine.Object.Destroy(this.BiomeTexture);
			this.BiomeTexture = null;
		}
	}

	// Token: 0x06006131 RID: 24881 RVA: 0x002272B0 File Offset: 0x002254B0
	public void GenerateTextures()
	{
		this.BiomeTexture = new Texture2D(this.res, this.res, TextureFormat.RGBA32, true, true);
		this.BiomeTexture.name = "BiomeTexture";
		this.BiomeTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] col = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				global::TerrainMap<byte> <>4__this = this;
				int res = this.res;
				byte r = <>4__this.src[(0 + z) * this.res + i];
				byte g = this.src[(this.res + z) * this.res + i];
				byte b = this.src[(2 * this.res + z) * this.res + i];
				byte a = this.src[(3 * this.res + z) * this.res + i];
				col[z * this.res + i] = new Color32(r, g, b, a);
			}
		});
		this.BiomeTexture.SetPixels32(col);
		this._generatedBiomeTexture = Application.isPlaying;
	}

	// Token: 0x06006132 RID: 24882 RVA: 0x00227350 File Offset: 0x00225550
	public void ApplyTextures()
	{
		this.BiomeTexture.Apply(true, false);
		this.BiomeTexture.Compress(false);
		this.BiomeTexture.Apply(false, true);
	}

	// Token: 0x06006133 RID: 24883 RVA: 0x00227378 File Offset: 0x00225578
	public float GetBiomeMax(Vector3 worldPos, int mask = -1)
	{
		if (!global::DeepSeaManager.IsInsideDeepSea(worldPos))
		{
			float normX = global::TerrainMeta.NormalizeX(worldPos.x);
			float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
			return this.GetBiomeMax(normX, normZ, mask);
		}
		if ((mask & 32) == 0)
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x06006134 RID: 24884 RVA: 0x002273C0 File Offset: 0x002255C0
	public float GetBiomeMax(float normX, float normZ, int mask = -1)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetBiomeMax(x, z, mask);
	}

	// Token: 0x06006135 RID: 24885 RVA: 0x002273E8 File Offset: 0x002255E8
	public float GetBiomeMax(int x, int z, int mask = -1)
	{
		byte b = 0;
		for (int i = 0; i < this.num; i++)
		{
			if ((TerrainBiome.IndexToType(i) & mask) != 0)
			{
				byte b2 = this.src[(i * this.res + z) * this.res + x];
				if (b2 >= b)
				{
					b = b2;
				}
			}
		}
		return (float)b;
	}

	// Token: 0x06006136 RID: 24886 RVA: 0x0022743C File Offset: 0x0022563C
	public int GetBiomeMaxIndex(Vector3 worldPos, int mask = -1)
	{
		if (!global::DeepSeaManager.IsInsideDeepSea(worldPos))
		{
			float normX = global::TerrainMeta.NormalizeX(worldPos.x);
			float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
			return this.GetBiomeMaxIndex(normX, normZ, mask);
		}
		if ((mask & 32) == 0)
		{
			return 0;
		}
		return 5;
	}

	// Token: 0x06006137 RID: 24887 RVA: 0x0022747C File Offset: 0x0022567C
	public int GetBiomeMaxIndex(float normX, float normZ, int mask = -1)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetBiomeMaxIndex(x, z, mask);
	}

	// Token: 0x06006138 RID: 24888 RVA: 0x002274A4 File Offset: 0x002256A4
	public int GetBiomeMaxIndex(int x, int z, int mask = -1)
	{
		byte b = 0;
		int result = 0;
		for (int i = 0; i < this.num; i++)
		{
			if ((TerrainBiome.IndexToType(i) & mask) != 0)
			{
				byte b2 = this.src[(i * this.res + z) * this.res + x];
				if (b2 >= b)
				{
					b = b2;
					result = i;
				}
			}
		}
		return result;
	}

	// Token: 0x06006139 RID: 24889 RVA: 0x002274F8 File Offset: 0x002256F8
	public int GetBiomeMaxType(Vector3 worldPos, int mask = -1)
	{
		return TerrainBiome.IndexToType(this.GetBiomeMaxIndex(worldPos, mask));
	}

	// Token: 0x0600613A RID: 24890 RVA: 0x00227508 File Offset: 0x00225708
	public int GetBiomeMaxType(float normX, float normZ, int mask = -1)
	{
		return TerrainBiome.IndexToType(this.GetBiomeMaxIndex(normX, normZ, mask));
	}

	// Token: 0x0600613B RID: 24891 RVA: 0x00227518 File Offset: 0x00225718
	public int GetBiomeMaxType(int x, int z, int mask = -1)
	{
		return TerrainBiome.IndexToType(this.GetBiomeMaxIndex(x, z, mask));
	}

	// Token: 0x0600613C RID: 24892 RVA: 0x00227528 File Offset: 0x00225728
	public float GetBiome(Vector3 worldPos, int mask)
	{
		if (!global::DeepSeaManager.IsInsideDeepSea(worldPos))
		{
			float normX = global::TerrainMeta.NormalizeX(worldPos.x);
			float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
			return this.GetBiome(normX, normZ, mask);
		}
		if ((mask & 32) == 0)
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x0600613D RID: 24893 RVA: 0x00227570 File Offset: 0x00225770
	public float GetBiome(float normX, float normZ, int mask)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetBiome(x, z, mask);
	}

	// Token: 0x0600613E RID: 24894 RVA: 0x00227598 File Offset: 0x00225798
	public float GetBiome(int x, int z, int mask)
	{
		if (!Mathf.IsPowerOfTwo(mask))
		{
			int num = 0;
			for (int i = 0; i < this.num; i++)
			{
				if ((TerrainBiome.IndexToType(i) & mask) != 0)
				{
					num += (int)this.src[(i * this.res + z) * this.res + x];
				}
			}
			return Mathf.Clamp01(BitUtility.Byte2Float(num));
		}
		if (mask == 32)
		{
			return 0f;
		}
		return BitUtility.Byte2Float((int)this.src[(TerrainBiome.TypeToIndex(mask) * this.res + z) * this.res + x]);
	}

	// Token: 0x0600613F RID: 24895 RVA: 0x0022762C File Offset: 0x0022582C
	public void SetBiome(Vector3 worldPos, int id)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetBiome(normX, normZ, id);
	}

	// Token: 0x06006140 RID: 24896 RVA: 0x0022765C File Offset: 0x0022585C
	public void SetBiome(float normX, float normZ, int id)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetBiome(x, z, id);
	}

	// Token: 0x06006141 RID: 24897 RVA: 0x00227684 File Offset: 0x00225884
	public void SetBiome(int x, int z, int id)
	{
		int num = TerrainBiome.TypeToIndex(id);
		for (int i = 0; i < this.num; i++)
		{
			if (i == num)
			{
				this.dst[(i * this.res + z) * this.res + x] = byte.MaxValue;
			}
			else
			{
				this.dst[(i * this.res + z) * this.res + x] = 0;
			}
		}
	}

	// Token: 0x06006142 RID: 24898 RVA: 0x002276F4 File Offset: 0x002258F4
	public void SetBiome(Vector3 worldPos, int id, float v)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetBiome(normX, normZ, id, v);
	}

	// Token: 0x06006143 RID: 24899 RVA: 0x00227724 File Offset: 0x00225924
	public void SetBiome(float normX, float normZ, int id, float v)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetBiome(x, z, id, v);
	}

	// Token: 0x06006144 RID: 24900 RVA: 0x0022774C File Offset: 0x0022594C
	public void SetBiome(int x, int z, int id, float v)
	{
		this.SetBiome(x, z, id, this.GetBiome(x, z, id), v);
	}

	// Token: 0x06006145 RID: 24901 RVA: 0x00227764 File Offset: 0x00225964
	public void SetBiomeRaw(int x, int z, float biome0, float biome1, float biome2, float biome3, float biome4, float opacity)
	{
		if (opacity == 0f)
		{
			return;
		}
		float num = Mathf.Clamp01(biome0 + biome1 + biome2 + biome3 + biome4);
		if (num == 0f)
		{
			return;
		}
		float num2 = 1f - opacity * num;
		if (num2 == 0f && opacity == 1f)
		{
			int res = this.res;
			this.dst[(0 + z) * this.res + x] = BitUtility.Float2Byte(biome0);
			this.dst[(this.res + z) * this.res + x] = BitUtility.Float2Byte(biome1);
			this.dst[(2 * this.res + z) * this.res + x] = BitUtility.Float2Byte(biome2);
			this.dst[(3 * this.res + z) * this.res + x] = BitUtility.Float2Byte(biome3);
			this.dst[(4 * this.res + z) * this.res + x] = BitUtility.Float2Byte(biome4);
			return;
		}
		int res2 = this.res;
		int index = (0 + z) * this.res + x;
		int res3 = this.res;
		this.dst[index] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(0 + z) * this.res + x]) * num2 + biome0 * opacity);
		this.dst[(this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(this.res + z) * this.res + x]) * num2 + biome1 * opacity);
		this.dst[(2 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(2 * this.res + z) * this.res + x]) * num2 + biome2 * opacity);
		this.dst[(3 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(3 * this.res + z) * this.res + x]) * num2 + biome3 * opacity);
		this.dst[(4 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(4 * this.res + z) * this.res + x]) * num2 + biome4 * opacity);
	}

	// Token: 0x06006146 RID: 24902 RVA: 0x002279F0 File Offset: 0x00225BF0
	private void SetBiome(int x, int z, int id, float old_val, float new_val)
	{
		int num = TerrainBiome.TypeToIndex(id);
		if (old_val >= 1f)
		{
			return;
		}
		float num2 = (1f - new_val) / (1f - old_val);
		for (int i = 0; i < this.num; i++)
		{
			if (i == num)
			{
				this.dst[(i * this.res + z) * this.res + x] = BitUtility.Float2Byte(new_val);
			}
			else
			{
				this.dst[(i * this.res + z) * this.res + x] = BitUtility.Float2Byte(num2 * BitUtility.Byte2Float((int)this.dst[(i * this.res + z) * this.res + x]));
			}
		}
	}

	// Token: 0x0400505C RID: 20572
	public Texture2D BiomeTexture;

	// Token: 0x0400505D RID: 20573
	private bool _generatedBiomeTexture;

	// Token: 0x0400505E RID: 20574
	internal int num;
}
