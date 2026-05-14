using System;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000DBF RID: 3519
public class TerrainDistanceMap : global::TerrainMap<byte>
{
	// Token: 0x0600615B RID: 24923 RVA: 0x00228040 File Offset: 0x00226240
	public override void Setup()
	{
		this.res = this.terrain.terrainData.heightmapResolution;
		base.InitArrays(4 * this.res * this.res);
		if (this.DistanceTexture != null)
		{
			if (this.DistanceTexture.width == this.DistanceTexture.height && this.DistanceTexture.width == this.res)
			{
				Color32[] pixels = this.DistanceTexture.GetPixels32();
				int i = 0;
				int num = 0;
				while (i < this.res)
				{
					int j = 0;
					while (j < this.res)
					{
						this.SetDistance(j, i, BitUtility.DecodeVector2i(pixels[num]));
						j++;
						num++;
					}
					i++;
				}
				return;
			}
			Debug.LogError("Invalid distance texture: " + this.DistanceTexture.name, this.DistanceTexture);
		}
	}

	// Token: 0x0600615C RID: 24924 RVA: 0x00228120 File Offset: 0x00226320
	public void GenerateTextures()
	{
		this.DistanceTexture = new Texture2D(this.res, this.res, TextureFormat.RGBA32, true, true);
		this.DistanceTexture.name = "DistanceTexture";
		this.DistanceTexture.wrapMode = TextureWrapMode.Clamp;
		Color32[] cols = new Color32[this.res * this.res];
		Parallel.For(0, this.res, delegate(int z)
		{
			for (int i = 0; i < this.res; i++)
			{
				cols[z * this.res + i] = BitUtility.EncodeVector2i(this.GetDistance(i, z));
			}
		});
		this.DistanceTexture.SetPixels32(cols);
	}

	// Token: 0x0600615D RID: 24925 RVA: 0x002281B4 File Offset: 0x002263B4
	public void ApplyTextures()
	{
		this.DistanceTexture.Apply(true, true);
	}

	// Token: 0x0600615E RID: 24926 RVA: 0x002281C4 File Offset: 0x002263C4
	public Vector2i GetDistance(Vector3 worldPos)
	{
		float normX = global::TerrainMeta.NormalizeX(worldPos.x);
		float normZ = global::TerrainMeta.NormalizeZ(worldPos.z);
		return this.GetDistance(normX, normZ);
	}

	// Token: 0x0600615F RID: 24927 RVA: 0x002281F4 File Offset: 0x002263F4
	public Vector2i GetDistance(float normX, float normZ)
	{
		int num = this.res - 1;
		int x = Mathf.Clamp(Mathf.RoundToInt(normX * (float)num), 0, num);
		int z = Mathf.Clamp(Mathf.RoundToInt(normZ * (float)num), 0, num);
		return this.GetDistance(x, z);
	}

	// Token: 0x06006160 RID: 24928 RVA: 0x00228234 File Offset: 0x00226434
	public Vector2i GetDistance(int x, int z)
	{
		int res = this.res;
		byte b = this.src[(0 + z) * this.res + x];
		byte b2 = this.src[(this.res + z) * this.res + x];
		byte b3 = this.src[(2 * this.res + z) * this.res + x];
		byte b4 = this.src[(3 * this.res + z) * this.res + x];
		if (b == 255 && b2 == 255 && b3 == 255 && b4 == 255)
		{
			return new Vector2i(256, 256);
		}
		return new Vector2i((int)(b - b2), (int)(b3 - b4));
	}

	// Token: 0x06006161 RID: 24929 RVA: 0x002282F8 File Offset: 0x002264F8
	public void SetDistance(int x, int z, Vector2i v)
	{
		int res = this.res;
		this.dst[(0 + z) * this.res + x] = (byte)Mathf.Clamp(v.x, 0, 255);
		this.dst[(this.res + z) * this.res + x] = (byte)Mathf.Clamp(-v.x, 0, 255);
		this.dst[(2 * this.res + z) * this.res + x] = (byte)Mathf.Clamp(v.y, 0, 255);
		this.dst[(3 * this.res + z) * this.res + x] = (byte)Mathf.Clamp(-v.y, 0, 255);
	}

	// Token: 0x04005067 RID: 20583
	public Texture2D DistanceTexture;
}
