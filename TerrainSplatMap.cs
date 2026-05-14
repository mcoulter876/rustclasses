using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000DCF RID: 3535
public class TerrainSplatMap : global::TerrainMap<byte>
{
	// Token: 0x060061DB RID: 25051 RVA: 0x0022AC80 File Offset: 0x00228E80
	public override void Setup()
	{
		this.res = this.terrain.terrainData.alphamapResolution;
		this.num = this.config.Splats.Length;
		base.InitArrays(this.num * this.res * this.res);
		if (this.SplatTexture0 != null)
		{
			if (this.SplatTexture0.width == this.SplatTexture0.height && this.SplatTexture0.width == this.res)
			{
				Color32[] pixels = this.SplatTexture0.GetPixels32();
				int i = 0;
				int num = 0;
				while (i < this.res)
				{
					int j = 0;
					while (j < this.res)
					{
						Color32 color = pixels[num];
						if (this.num > 0)
						{
							int res = this.res;
							this.dst[(0 + i) * this.res + j] = color.r;
						}
						if (this.num > 1)
						{
							this.dst[(this.res + i) * this.res + j] = color.g;
						}
						if (this.num > 2)
						{
							this.dst[(2 * this.res + i) * this.res + j] = color.b;
						}
						if (this.num > 3)
						{
							this.dst[(3 * this.res + i) * this.res + j] = color.a;
						}
						j++;
						num++;
					}
					i++;
				}
			}
			else
			{
				Debug.LogError("Invalid splat texture: " + this.SplatTexture0.name, this.SplatTexture0);
			}
		}
		if (this.SplatTexture1 != null)
		{
			if (this.SplatTexture1.width == this.SplatTexture1.height && this.SplatTexture1.width == this.res && this.num > 5)
			{
				Color32[] pixels2 = this.SplatTexture1.GetPixels32();
				int k = 0;
				int num2 = 0;
				while (k < this.res)
				{
					int l = 0;
					while (l < this.res)
					{
						Color32 color2 = pixels2[num2];
						if (this.num > 4)
						{
							this.dst[(4 * this.res + k) * this.res + l] = color2.r;
						}
						if (this.num > 5)
						{
							this.dst[(5 * this.res + k) * this.res + l] = color2.g;
						}
						if (this.num > 6)
						{
							this.dst[(6 * this.res + k) * this.res + l] = color2.b;
						}
						if (this.num > 7)
						{
							this.dst[(7 * this.res + k) * this.res + l] = color2.a;
						}
						l++;
						num2++;
					}
					k++;
				}
				return;
			}
			Debug.LogError("Invalid splat texture: " + this.SplatTexture1.name, this.SplatTexture1);
		}
	}

	// Token: 0x060061DC RID: 25052 RVA: 0x0022AFBC File Offset: 0x002291BC
	public override void Dispose()
	{
		base.Dispose();
		if (this._generatedSplatTexture0 && this.SplatTexture0 != null)
		{
			UnityEngine.Object.Destroy(this.SplatTexture0);
			this.SplatTexture0 = null;
		}
		if (this._generatedSplatTexture1 && this.SplatTexture1 != null)
		{
			UnityEngine.Object.Destroy(this.SplatTexture1);
			this.SplatTexture1 = null;
		}
	}

	// Token: 0x060061DD RID: 25053 RVA: 0x0022B020 File Offset: 0x00229220
	public void GenerateTextures()
	{
		this.SplatTexture0 = new Texture2D(this.res, this.res, TextureFormat.RGBA32, false, true);
		this.SplatTexture0.name = "SplatTexture0";
		this.SplatTexture0.wrapMode = TextureWrapMode.Clamp;
		Color32[] cols2 = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				byte b;
				if (this.num <= 0)
				{
					b = 0;
				}
				else
				{
					global::TerrainMap<byte> <>4__this = this;
					int res = this.res;
					b = <>4__this.src[(0 + z) * this.res + i];
				}
				byte r = b;
				byte g = (this.num > 1) ? this.src[(this.res + z) * this.res + i] : 0;
				byte b2 = (this.num > 2) ? this.src[(2 * this.res + z) * this.res + i] : 0;
				byte a = (this.num > 3) ? this.src[(3 * this.res + z) * this.res + i] : 0;
				cols2[z * this.res + i] = new Color32(r, g, b2, a);
			}
		});
		this.SplatTexture0.SetPixels32(cols2);
		this._generatedSplatTexture0 = Application.isPlaying;
		this.SplatTexture1 = new Texture2D(this.res, this.res, TextureFormat.RGBA32, false, true);
		this.SplatTexture1.name = "SplatTexture1";
		this.SplatTexture1.wrapMode = TextureWrapMode.Clamp;
		Color32[] cols = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				byte r = (this.num > 4) ? this.src[(4 * this.res + z) * this.res + i] : 0;
				byte g = (this.num > 5) ? this.src[(5 * this.res + z) * this.res + i] : 0;
				byte b = (this.num > 6) ? this.src[(6 * this.res + z) * this.res + i] : 0;
				byte a = (this.num > 7) ? this.src[(7 * this.res + z) * this.res + i] : 0;
				cols[z * this.res + i] = new Color32(r, g, b, a);
			}
		});
		this.SplatTexture1.SetPixels32(cols);
		this._generatedSplatTexture1 = Application.isPlaying;
	}

	// Token: 0x060061DE RID: 25054 RVA: 0x0022B150 File Offset: 0x00229350
	public void ApplyTextures()
	{
		this.SplatTexture0.Apply(true, true);
		this.SplatTexture1.Apply(true, true);
	}

	// Token: 0x060061DF RID: 25055 RVA: 0x0022B16C File Offset: 0x0022936C
	public float GetSplatMax(Vector3 worldPos, int mask = -1)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetSplatMax(normX, normZ, mask);
	}

	// Token: 0x060061E0 RID: 25056 RVA: 0x0022B19C File Offset: 0x0022939C
	public float GetSplatMax(float normX, float normZ, int mask = -1)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetSplatMax(x, z, mask);
	}

	// Token: 0x060061E1 RID: 25057 RVA: 0x0022B1C4 File Offset: 0x002293C4
	public float GetSplatMax(int x, int z, int mask = -1)
	{
		byte b = 0;
		for (int i = 0; i < this.num; i++)
		{
			if ((TerrainSplat.IndexToType(i) & mask) != 0)
			{
				byte b2 = this.src[(i * this.res + z) * this.res + x];
				if (b2 >= b)
				{
					b = b2;
				}
			}
		}
		return BitUtility.Byte2Float((int)b);
	}

	// Token: 0x060061E2 RID: 25058 RVA: 0x0022B21C File Offset: 0x0022941C
	public int GetSplatMaxIndex(Vector3 worldPos, int mask = -1)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetSplatMaxIndex(normX, normZ, mask);
	}

	// Token: 0x060061E3 RID: 25059 RVA: 0x0022B24C File Offset: 0x0022944C
	public int GetSplatMaxIndex(float normX, float normZ, int mask = -1)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		return this.GetSplatMaxIndex(x, z, mask);
	}

	// Token: 0x060061E4 RID: 25060 RVA: 0x0022B274 File Offset: 0x00229474
	public int GetSplatMaxIndex(int x, int z, int mask = -1)
	{
		byte b = 0;
		int result = 0;
		for (int i = 0; i < this.num; i++)
		{
			if ((TerrainSplat.IndexToType(i) & mask) != 0)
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

	// Token: 0x060061E5 RID: 25061 RVA: 0x0022B2C8 File Offset: 0x002294C8
	public int GetSplatMaxType(Vector3 worldPos, int mask = -1)
	{
		return TerrainSplat.IndexToType(this.GetSplatMaxIndex(worldPos, mask));
	}

	// Token: 0x060061E6 RID: 25062 RVA: 0x0022B2D8 File Offset: 0x002294D8
	public int GetSplatMaxType(float normX, float normZ, int mask = -1)
	{
		return TerrainSplat.IndexToType(this.GetSplatMaxIndex(normX, normZ, mask));
	}

	// Token: 0x060061E7 RID: 25063 RVA: 0x0022B2E8 File Offset: 0x002294E8
	public int GetSplatMaxType(int x, int z, int mask = -1)
	{
		return TerrainSplat.IndexToType(this.GetSplatMaxIndex(x, z, mask));
	}

	// Token: 0x060061E8 RID: 25064 RVA: 0x0022B2F8 File Offset: 0x002294F8
	public float GetSplat(Vector3 worldPos, int mask)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetSplat(normX, normZ, mask);
	}

	// Token: 0x060061E9 RID: 25065 RVA: 0x0022B328 File Offset: 0x00229528
	public float GetSplat(float normX, float normZ, int mask)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float a = Mathf.Lerp(this.GetSplat(num4, num5, mask), this.GetSplat(x, num5, mask), num2 - (float)num4);
		float b = Mathf.Lerp(this.GetSplat(num4, z, mask), this.GetSplat(x, z, mask), num2 - (float)num4);
		return Mathf.Lerp(a, b, num3 - (float)num5);
	}

	// Token: 0x060061EA RID: 25066 RVA: 0x0022B3C0 File Offset: 0x002295C0
	public float GetSplat(int x, int z, int mask)
	{
		if (Mathf.IsPowerOfTwo(mask))
		{
			return BitUtility.Byte2Float((int)this.src[(TerrainSplat.TypeToIndex(mask) * this.res + z) * this.res + x]);
		}
		int num = 0;
		for (int i = 0; i < this.num; i++)
		{
			if ((TerrainSplat.IndexToType(i) & mask) != 0)
			{
				num += (int)this.src[(i * this.res + z) * this.res + x];
			}
		}
		return Mathf.Clamp01(BitUtility.Byte2Float(num));
	}

	// Token: 0x060061EB RID: 25067 RVA: 0x0022B448 File Offset: 0x00229648
	public void SetSplat(Vector3 worldPos, int id)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetSplat(normX, normZ, id);
	}

	// Token: 0x060061EC RID: 25068 RVA: 0x0022B478 File Offset: 0x00229678
	public void SetSplat(float normX, float normZ, int id)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetSplat(x, z, id);
	}

	// Token: 0x060061ED RID: 25069 RVA: 0x0022B4A0 File Offset: 0x002296A0
	public void SetSplat(int x, int z, int id)
	{
		int num = TerrainSplat.TypeToIndex(id);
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

	// Token: 0x060061EE RID: 25070 RVA: 0x0022B510 File Offset: 0x00229710
	public void SetSplat(Vector3 worldPos, int id, float v)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetSplat(normX, normZ, id, v);
	}

	// Token: 0x060061EF RID: 25071 RVA: 0x0022B540 File Offset: 0x00229740
	public void SetSplat(float normX, float normZ, int id, float v)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetSplat(x, z, id, v);
	}

	// Token: 0x060061F0 RID: 25072 RVA: 0x0022B568 File Offset: 0x00229768
	public void SetSplat(int x, int z, int id, float v)
	{
		this.SetSplat(x, z, id, this.GetSplat(x, z, id), v);
	}

	// Token: 0x060061F1 RID: 25073 RVA: 0x0022B580 File Offset: 0x00229780
	public void SetSplatRaw(int x, int z, Vector4 v1, Vector4 v2, float opacity)
	{
		if (opacity == 0f)
		{
			return;
		}
		float num = Mathf.Clamp01(v1.x + v1.y + v1.z + v1.w + v2.x + v2.y + v2.z + v2.w);
		if (num == 0f)
		{
			return;
		}
		float num2 = 1f - opacity * num;
		if (num2 == 0f && opacity == 1f)
		{
			int res = this.res;
			this.dst[(0 + z) * this.res + x] = BitUtility.Float2Byte(v1.x);
			this.dst[(this.res + z) * this.res + x] = BitUtility.Float2Byte(v1.y);
			this.dst[(2 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v1.z);
			this.dst[(3 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v1.w);
			this.dst[(4 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v2.x);
			this.dst[(5 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v2.y);
			this.dst[(6 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v2.z);
			this.dst[(7 * this.res + z) * this.res + x] = BitUtility.Float2Byte(v2.w);
			return;
		}
		int res2 = this.res;
		int index = (0 + z) * this.res + x;
		int res3 = this.res;
		this.dst[index] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(0 + z) * this.res + x]) * num2 + v1.x * opacity);
		this.dst[(this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(this.res + z) * this.res + x]) * num2 + v1.y * opacity);
		this.dst[(2 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(2 * this.res + z) * this.res + x]) * num2 + v1.z * opacity);
		this.dst[(3 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(3 * this.res + z) * this.res + x]) * num2 + v1.w * opacity);
		this.dst[(4 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(4 * this.res + z) * this.res + x]) * num2 + v2.x * opacity);
		this.dst[(5 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(5 * this.res + z) * this.res + x]) * num2 + v2.y * opacity);
		this.dst[(6 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(6 * this.res + z) * this.res + x]) * num2 + v2.z * opacity);
		this.dst[(7 * this.res + z) * this.res + x] = BitUtility.Float2Byte(BitUtility.Byte2Float((int)this.src[(7 * this.res + z) * this.res + x]) * num2 + v2.w * opacity);
	}

	// Token: 0x060061F2 RID: 25074 RVA: 0x0022B9D8 File Offset: 0x00229BD8
	public void AddSplat(Vector3 worldPos, int id, float d)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddSplat(normX, normZ, id, d);
	}

	// Token: 0x060061F3 RID: 25075 RVA: 0x0022BA08 File Offset: 0x00229C08
	public void AddSplat(float normX, float normZ, int id, float d)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.AddSplat(x, z, id, d);
	}

	// Token: 0x060061F4 RID: 25076 RVA: 0x0022BA30 File Offset: 0x00229C30
	public void AddSplat(int x, int z, int id, float d)
	{
		float splat = this.GetSplat(x, z, id);
		this.SetSplat(x, z, id, splat, Mathf.Clamp01(splat + d));
	}

	// Token: 0x060061F5 RID: 25077 RVA: 0x0022BA5C File Offset: 0x00229C5C
	public void SetSplat(Vector3 worldPos, int id, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetSplat(normX, normZ, id, opacity, radius, fade);
	}

	// Token: 0x060061F6 RID: 25078 RVA: 0x0022BA90 File Offset: 0x00229C90
	public void SetSplat(float normX, float normZ, int id, float opacity, float radius, float fade = 0f)
	{
		int idx = TerrainSplat.TypeToIndex(id);
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float num = BitUtility.Byte2Float((int)this.dst[(idx * this.res + z) * this.res + x]);
				float new_val = Mathf.Lerp(num, 1f, lerp * opacity);
				this.SetSplat(x, z, id, num, new_val);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x060061F7 RID: 25079 RVA: 0x0022BAE4 File Offset: 0x00229CE4
	public void AddSplat(Vector3 worldPos, int id, float delta, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.AddSplat(normX, normZ, id, delta, radius, fade);
	}

	// Token: 0x060061F8 RID: 25080 RVA: 0x0022BB18 File Offset: 0x00229D18
	public void AddSplat(float normX, float normZ, int id, float delta, float radius, float fade = 0f)
	{
		int idx = TerrainSplat.TypeToIndex(id);
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				float num = BitUtility.Byte2Float((int)this.dst[(idx * this.res + z) * this.res + x]);
				float new_val = Mathf.Clamp01(num + lerp * delta);
				this.SetSplat(x, z, id, num, new_val);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x060061F9 RID: 25081 RVA: 0x0022BB6C File Offset: 0x00229D6C
	public void RemoveSplat(Vector3 worldPos, int id, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.RemoveSplat(normX, normZ, id, opacity, radius, fade);
	}

	// Token: 0x060061FA RID: 25082 RVA: 0x0022BBA0 File Offset: 0x00229DA0
	public void RemoveSplat(float normX, float normZ, int id, float opacity, float radius, float fade = 0f)
	{
		int a_idx = TerrainSplat.TypeToIndex(id);
		int b_idx = 0;
		int biomeMaxType = global::TerrainMeta.BiomeMap.GetBiomeMaxType(normX, normZ, -1);
		switch (biomeMaxType)
		{
		case 1:
			b_idx = TerrainSplat.TypeToIndex(4);
			break;
		case 2:
			b_idx = TerrainSplat.TypeToIndex(16);
			break;
		case 3:
			break;
		case 4:
			b_idx = TerrainSplat.TypeToIndex(16);
			break;
		default:
			if (biomeMaxType == 8)
			{
				b_idx = TerrainSplat.TypeToIndex(2);
			}
			break;
		}
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			if (lerp > 0f)
			{
				int index = (a_idx * this.res + z) * this.res + x;
				int index2 = (b_idx * this.res + z) * this.res + x;
				float num = BitUtility.Byte2Float((int)this.dst[index]);
				float num2 = BitUtility.Byte2Float((int)this.dst[index2]);
				float num3 = lerp * opacity * num;
				float f = Mathf.Clamp01(num - num3);
				float f2 = Mathf.Clamp01(num2 + num3);
				this.dst[index] = BitUtility.Float2Byte(f);
				this.dst[index2] = BitUtility.Float2Byte(f2);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x060061FB RID: 25083 RVA: 0x0022BC54 File Offset: 0x00229E54
	private void SetSplat(int x, int z, int id, float old_val, float new_val)
	{
		int num = TerrainSplat.TypeToIndex(id);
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

	// Token: 0x0400509B RID: 20635
	public Texture2D SplatTexture0;

	// Token: 0x0400509C RID: 20636
	public Texture2D SplatTexture1;

	// Token: 0x0400509D RID: 20637
	private bool _generatedSplatTexture0;

	// Token: 0x0400509E RID: 20638
	private bool _generatedSplatTexture1;

	// Token: 0x0400509F RID: 20639
	internal int num;
}
