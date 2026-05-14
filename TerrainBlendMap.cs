using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000DBC RID: 3516
public class TerrainBlendMap : global::TerrainMap<byte>
{
	// Token: 0x0600614A RID: 24906 RVA: 0x00227BB8 File Offset: 0x00225DB8
	public override void Setup()
	{
		if (!(this.BlendTexture != null))
		{
			this.res = this.terrain.terrainData.alphamapResolution;
			base.InitArrays(this.res * this.res);
			for (int i = 0; i < this.res; i++)
			{
				for (int j = 0; j < this.res; j++)
				{
					this.dst[i * this.res + j] = 0;
				}
			}
			return;
		}
		if (this.BlendTexture.width == this.BlendTexture.height)
		{
			this.res = this.BlendTexture.width;
			base.InitArrays(this.res * this.res);
			Color32[] pixels = this.BlendTexture.GetPixels32();
			int k = 0;
			int num = 0;
			while (k < this.res)
			{
				int l = 0;
				while (l < this.res)
				{
					this.dst[k * this.res + l] = pixels[num].a;
					l++;
					num++;
				}
				k++;
			}
			return;
		}
		Debug.LogError("Invalid alpha texture: " + this.BlendTexture.name);
	}

	// Token: 0x0600614B RID: 24907 RVA: 0x00227CF0 File Offset: 0x00225EF0
	public void GenerateTextures()
	{
		this.BlendTexture = new Texture2D(this.res, this.res, TextureFormat.Alpha8, true, true);
		this.BlendTexture.name = "BlendTexture";
		this.BlendTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] col = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				byte b = this.src[z * this.res + i];
				col[z * this.res + i] = new Color32(b, b, b, b);
			}
		});
		this.BlendTexture.SetPixels32(col);
	}

	// Token: 0x0600614C RID: 24908 RVA: 0x00227D84 File Offset: 0x00225F84
	public void ApplyTextures()
	{
		this.BlendTexture.Apply(true, false);
		this.BlendTexture.Compress(false);
		this.BlendTexture.Apply(false, true);
	}

	// Token: 0x0600614D RID: 24909 RVA: 0x00227DAC File Offset: 0x00225FAC
	public float GetAlpha(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetAlpha(normX, normZ);
	}

	// Token: 0x0600614E RID: 24910 RVA: 0x00227DDC File Offset: 0x00225FDC
	public float GetAlpha(float normX, float normZ)
	{
		int num = this.res - 1;
		float num2 = normX * (float)num;
		float num3 = normZ * (float)num;
		int num4 = Mathf.Clamp((int)num2, 0, num);
		int num5 = Mathf.Clamp((int)num3, 0, num);
		int x = Mathf.Min(num4 + 1, num);
		int z = Mathf.Min(num5 + 1, num);
		float a = Mathf.Lerp(this.GetAlpha(num4, num5), this.GetAlpha(x, num5), num2 - (float)num4);
		float b = Mathf.Lerp(this.GetAlpha(num4, z), this.GetAlpha(x, z), num2 - (float)num4);
		return Mathf.Lerp(a, b, num3 - (float)num5);
	}

	// Token: 0x0600614F RID: 24911 RVA: 0x00227E70 File Offset: 0x00226070
	public float GetAlpha(int x, int z)
	{
		return BitUtility.Byte2Float((int)this.src[z * this.res + x]);
	}

	// Token: 0x06006150 RID: 24912 RVA: 0x00227E8C File Offset: 0x0022608C
	public void SetAlpha(Vector3 worldPos, float a)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetAlpha(normX, normZ, a);
	}

	// Token: 0x06006151 RID: 24913 RVA: 0x00227EBC File Offset: 0x002260BC
	public void SetAlpha(float normX, float normZ, float a)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetAlpha(x, z, a);
	}

	// Token: 0x06006152 RID: 24914 RVA: 0x00227EE4 File Offset: 0x002260E4
	public void SetAlpha(int x, int z, float a)
	{
		this.dst[z * this.res + x] = BitUtility.Float2Byte(a);
	}

	// Token: 0x06006153 RID: 24915 RVA: 0x00227F04 File Offset: 0x00226104
	public void SetAlpha(int x, int z, float a, float opacity)
	{
		this.SetAlpha(x, z, Mathf.Lerp(this.GetAlpha(x, z), a, opacity));
	}

	// Token: 0x06006154 RID: 24916 RVA: 0x00227F20 File Offset: 0x00226120
	public void SetAlpha(Vector3 worldPos, float a, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetAlpha(normX, normZ, a, opacity, radius, fade);
	}

	// Token: 0x06006155 RID: 24917 RVA: 0x00227F54 File Offset: 0x00226154
	public void SetAlpha(float normX, float normZ, float a, float opacity, float radius, float fade = 0f)
	{
		Action<int, int, float> action = delegate(int x, int z, float lerp)
		{
			lerp *= opacity;
			if (lerp > 0f)
			{
				this.SetAlpha(x, z, a, lerp);
			}
		};
		base.ApplyFilter(normX, normZ, radius, fade, action);
	}

	// Token: 0x04005061 RID: 20577
	public Texture2D BlendTexture;
}
