using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000DB7 RID: 3511
public class TerrainAlphaMap : global::TerrainMap<byte>
{
	// Token: 0x0600611D RID: 24861 RVA: 0x00226C0C File Offset: 0x00224E0C
	public override void Setup()
	{
		this.res = this.terrain.terrainData.alphamapResolution;
		base.InitArrays(this.res * this.res);
		for (int i = 0; i < this.res; i++)
		{
			for (int j = 0; j < this.res; j++)
			{
				this.dst[i * this.res + j] = byte.MaxValue;
			}
		}
		if (this.AlphaTexture != null)
		{
			if (this.AlphaTexture.width == this.AlphaTexture.height && this.AlphaTexture.width == this.res)
			{
				Color32[] pixels = this.AlphaTexture.GetPixels32();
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
			Debug.LogError("Invalid alpha texture: " + this.AlphaTexture.name);
		}
	}

	// Token: 0x0600611E RID: 24862 RVA: 0x00226D34 File Offset: 0x00224F34
	public override void Dispose()
	{
		base.Dispose();
		if (this._generatedAlphaTexture && this.AlphaTexture != null)
		{
			UnityEngine.Object.Destroy(this.AlphaTexture);
			this.AlphaTexture = null;
		}
	}

	// Token: 0x0600611F RID: 24863 RVA: 0x00226D64 File Offset: 0x00224F64
	public void GenerateTextures()
	{
		this.AlphaTexture = new Texture2D(this.res, this.res, TextureFormat.Alpha8, false, true);
		this.AlphaTexture.name = "AlphaTexture";
		this.AlphaTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] col = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				byte b = this.src[z * this.res + i];
				col[z * this.res + i] = new Color32(b, b, b, b);
			}
		});
		this.AlphaTexture.SetPixels32(col);
		this._generatedAlphaTexture = Application.isPlaying;
	}

	// Token: 0x06006120 RID: 24864 RVA: 0x00226E04 File Offset: 0x00225004
	public void ApplyTextures()
	{
		this.AlphaTexture.Apply(true, false);
		this.AlphaTexture.Compress(false);
		this.AlphaTexture.Apply(false, true);
	}

	// Token: 0x06006121 RID: 24865 RVA: 0x00226E2C File Offset: 0x0022502C
	public float GetAlpha(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetAlpha(normX, normZ);
	}

	// Token: 0x06006122 RID: 24866 RVA: 0x00226E5C File Offset: 0x0022505C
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

	// Token: 0x06006123 RID: 24867 RVA: 0x00226EF0 File Offset: 0x002250F0
	public float GetAlpha(int x, int z)
	{
		return BitUtility.Byte2Float((int)this.src[z * this.res + x]);
	}

	// Token: 0x06006124 RID: 24868 RVA: 0x00226F0C File Offset: 0x0022510C
	public void SetAlpha(Vector3 worldPos, float a)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetAlpha(normX, normZ, a);
	}

	// Token: 0x06006125 RID: 24869 RVA: 0x00226F3C File Offset: 0x0022513C
	public void SetAlpha(float normX, float normZ, float a)
	{
		int x = base.Index(normX);
		int z = base.Index(normZ);
		this.SetAlpha(x, z, a);
	}

	// Token: 0x06006126 RID: 24870 RVA: 0x00226F64 File Offset: 0x00225164
	public void SetAlpha(int x, int z, float a)
	{
		this.dst[z * this.res + x] = BitUtility.Float2Byte(a);
	}

	// Token: 0x06006127 RID: 24871 RVA: 0x00226F84 File Offset: 0x00225184
	public void SetAlpha(int x, int z, float a, float opacity)
	{
		this.SetAlpha(x, z, Mathf.Lerp(this.GetAlpha(x, z), a, opacity));
	}

	// Token: 0x06006128 RID: 24872 RVA: 0x00226FA0 File Offset: 0x002251A0
	public void SetAlpha(Vector3 worldPos, float a, float opacity, float radius, float fade = 0f)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		this.SetAlpha(normX, normZ, a, opacity, radius, fade);
	}

	// Token: 0x06006129 RID: 24873 RVA: 0x00226FD4 File Offset: 0x002251D4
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

	// Token: 0x04005055 RID: 20565
	[FormerlySerializedAs("ColorTexture")]
	public Texture2D AlphaTexture;

	// Token: 0x04005056 RID: 20566
	private bool _generatedAlphaTexture;
}
