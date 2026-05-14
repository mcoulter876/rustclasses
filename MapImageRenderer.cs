using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02000FCA RID: 4042
public static class MapImageRenderer
{
	// Token: 0x06006996 RID: 27030 RVA: 0x00267008 File Offset: 0x00265208
	public unsafe static byte[] Render(out int imageWidth, out int imageHeight, out Color background, float scale = 0.5f, bool lossy = true, bool transparent = false, int oceanMargin = 500)
	{
		global::MapImageRenderer.<>c__DisplayClass17_0 CS$<>8__locals1 = new global::MapImageRenderer.<>c__DisplayClass17_0();
		CS$<>8__locals1.oceanMargin = oceanMargin;
		CS$<>8__locals1.transparent = transparent;
		if (lossy & CS$<>8__locals1.transparent)
		{
			throw new ArgumentException("Rendering a transparent map is not possible when using lossy compression (JPG)");
		}
		imageWidth = 0;
		imageHeight = 0;
		background = global::MapImageRenderer.OffShoreColor;
		global::TerrainTexturing instance = global::TerrainTexturing.Instance;
		if (instance == null)
		{
			return null;
		}
		UnityEngine.Object component = instance.GetComponent<Terrain>();
		global::TerrainMeta component2 = instance.GetComponent<global::TerrainMeta>();
		CS$<>8__locals1.terrainHeightMap = instance.GetComponent<global::TerrainHeightMap>();
		CS$<>8__locals1.terrainSplatMap = instance.GetComponent<global::TerrainSplatMap>();
		CS$<>8__locals1.terrainTopologyMap = instance.GetComponent<global::TerrainTopologyMap>();
		if (component == null || component2 == null || CS$<>8__locals1.terrainHeightMap == null || CS$<>8__locals1.terrainSplatMap == null || CS$<>8__locals1.terrainTopologyMap == null)
		{
			return null;
		}
		CS$<>8__locals1.mapRes = (int)(global::World.Size * Mathf.Clamp(scale, 0.1f, 4f));
		CS$<>8__locals1.invMapRes = 1f / (float)CS$<>8__locals1.mapRes;
		if (CS$<>8__locals1.mapRes <= 0)
		{
			return null;
		}
		imageWidth = CS$<>8__locals1.mapRes + CS$<>8__locals1.oceanMargin * 2;
		imageHeight = CS$<>8__locals1.mapRes + CS$<>8__locals1.oceanMargin * 2;
		Color[] array = new Color[imageWidth * imageHeight];
		CS$<>8__locals1.output = new global::MapImageRenderer.Array2D<Color>(array, imageWidth, imageHeight);
		CS$<>8__locals1.maxDepth = (CS$<>8__locals1.transparent ? Mathf.Max(Mathf.Abs(CS$<>8__locals1.<Render>g__GetHeight|0(0f, 0f)), 5f) : 50f);
		CS$<>8__locals1.offShoreColor = (CS$<>8__locals1.transparent ? Vector4.zero : global::MapImageRenderer.OffShoreColor);
		CS$<>8__locals1.waterColor = (CS$<>8__locals1.transparent ? new Vector4(global::MapImageRenderer.WaterColor.x, global::MapImageRenderer.WaterColor.y, global::MapImageRenderer.WaterColor.z, 0.5f) : global::MapImageRenderer.WaterColor);
		Parallel.For(0, imageHeight, delegate(int y)
		{
			y -= CS$<>8__locals1.oceanMargin;
			float y2 = (float)y * CS$<>8__locals1.invMapRes;
			int num = CS$<>8__locals1.mapRes + CS$<>8__locals1.oceanMargin;
			for (int i = -CS$<>8__locals1.oceanMargin; i < num; i++)
			{
				float x = (float)i * CS$<>8__locals1.invMapRes;
				Vector4 vector = global::MapImageRenderer.StartColor;
				float num2 = base.<Render>g__GetHeight|0(x, y2);
				Vector3 lhs = base.<Render>g__GetNormal|1(x, y2);
				float num3 = global::MapImageRenderer.<Render>g__GetShoreDist|17_3(x, y2);
				bool flag = (base.<Render>g__GetTopology|4(x, y2) & 384) != 0;
				float num4 = Math.Max(Vector3.Dot(lhs, global::MapImageRenderer.SunDirection), 0f);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.GravelColor, base.<Render>g__GetSplat|2(x, y2, 128) * global::MapImageRenderer.GravelColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.PebbleColor, base.<Render>g__GetSplat|2(x, y2, 64) * global::MapImageRenderer.PebbleColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.RockColor, base.<Render>g__GetSplat|2(x, y2, 8) * global::MapImageRenderer.RockColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.DirtColor, base.<Render>g__GetSplat|2(x, y2, 1) * global::MapImageRenderer.DirtColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.GrassColor, base.<Render>g__GetSplat|2(x, y2, 16) * global::MapImageRenderer.GrassColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.ForestColor, base.<Render>g__GetSplat|2(x, y2, 32) * global::MapImageRenderer.ForestColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.SandColor, base.<Render>g__GetSplat|2(x, y2, 4) * global::MapImageRenderer.SandColor.w);
				vector = Vector4.Lerp(vector, global::MapImageRenderer.SnowColor, base.<Render>g__GetSplat|2(x, y2, 2) * global::MapImageRenderer.SnowColor.w);
				float num5 = 0f;
				if (num3 > 0f)
				{
					num5 = 0f - num2;
					if (num5 <= 0f || !flag)
					{
						num5 = Mathf.Max(num5, 0.1f * num3);
					}
				}
				if (num5 > 0f)
				{
					vector = Vector4.Lerp(vector, CS$<>8__locals1.waterColor, Mathf.Clamp(0.5f + num5 / 5f, 0f, 1f));
					vector = Vector4.Lerp(vector, CS$<>8__locals1.offShoreColor, Mathf.Clamp(num5 / CS$<>8__locals1.maxDepth, 0f, 1f));
				}
				else
				{
					vector += (num4 - 0.5f) * 0.65f * vector;
					vector = (vector - global::MapImageRenderer.Half) * 0.94f + global::MapImageRenderer.Half;
				}
				vector *= 1.05f;
				*CS$<>8__locals1.output[i + CS$<>8__locals1.oceanMargin, y + CS$<>8__locals1.oceanMargin] = (CS$<>8__locals1.transparent ? new Color(vector.x, vector.y, vector.z, vector.w) : new Color(vector.x, vector.y, vector.z));
			}
		});
		background = *CS$<>8__locals1.output[0, 0];
		return global::MapImageRenderer.EncodeToFile(imageWidth, imageHeight, array, lossy);
	}

	// Token: 0x06006997 RID: 27031 RVA: 0x00267214 File Offset: 0x00265414
	private static byte[] EncodeToFile(int width, int height, Color[] pixels, bool lossy)
	{
		Texture2D texture2D = null;
		byte[] result;
		try
		{
			texture2D = new Texture2D(width, height, TextureFormat.RGBA32, false);
			texture2D.SetPixels(pixels);
			texture2D.Apply();
			result = (lossy ? texture2D.EncodeToJPG(85) : texture2D.EncodeToPNG());
		}
		finally
		{
			if (texture2D != null)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
		}
		return result;
	}

	// Token: 0x06006998 RID: 27032 RVA: 0x00267274 File Offset: 0x00265474
	private static Vector3 UnpackNormal(Vector4 value)
	{
		value.x *= value.w;
		Vector3 vector = default(Vector3);
		vector.x = value.x * 2f - 1f;
		vector.y = value.y * 2f - 1f;
		Vector2 vector2 = new Vector2(vector.x, vector.y);
		vector.z = Mathf.Sqrt(1f - Mathf.Clamp(Vector2.Dot(vector2, vector2), 0f, 1f));
		return vector;
	}

	// Token: 0x0600699A RID: 27034 RVA: 0x0026749C File Offset: 0x0026569C
	[CompilerGenerated]
	internal static float <Render>g__GetShoreDist|17_3(float x, float y)
	{
		return global::TerrainTexturing.Instance.GetMainlandCoarseVectorToShore(x, y).Item2;
	}

	// Token: 0x0400599F RID: 22943
	private static readonly Vector4 StartColor = new Vector4(0.28627452f, 0.27058825f, 0.24705884f, 1f);

	// Token: 0x040059A0 RID: 22944
	private static readonly Vector4 WaterColor = new Vector4(0.16941601f, 0.31755757f, 0.36200002f, 1f);

	// Token: 0x040059A1 RID: 22945
	private static readonly Vector4 GravelColor = new Vector4(0.25f, 0.24342105f, 0.22039475f, 1f);

	// Token: 0x040059A2 RID: 22946
	private static readonly Vector4 DirtColor = new Vector4(0.6f, 0.47959462f, 0.33f, 1f);

	// Token: 0x040059A3 RID: 22947
	private static readonly Vector4 SandColor = new Vector4(0.7f, 0.65968585f, 0.5277487f, 1f);

	// Token: 0x040059A4 RID: 22948
	private static readonly Vector4 GrassColor = new Vector4(0.35486364f, 0.37f, 0.2035f, 1f);

	// Token: 0x040059A5 RID: 22949
	private static readonly Vector4 ForestColor = new Vector4(0.24843751f, 0.3f, 0.0703125f, 1f);

	// Token: 0x040059A6 RID: 22950
	private static readonly Vector4 RockColor = new Vector4(0.4f, 0.39379844f, 0.37519377f, 1f);

	// Token: 0x040059A7 RID: 22951
	private static readonly Vector4 SnowColor = new Vector4(0.86274517f, 0.9294118f, 0.94117653f, 1f);

	// Token: 0x040059A8 RID: 22952
	private static readonly Vector4 PebbleColor = new Vector4(0.13725491f, 0.2784314f, 0.2761563f, 1f);

	// Token: 0x040059A9 RID: 22953
	private static readonly Vector4 OffShoreColor = new Vector4(0.04090196f, 0.22060032f, 0.27450982f, 1f);

	// Token: 0x040059AA RID: 22954
	private static readonly Vector3 SunDirection = Vector3.Normalize(new Vector3(0.95f, 2.87f, 2.37f));

	// Token: 0x040059AB RID: 22955
	private const float SunPower = 0.65f;

	// Token: 0x040059AC RID: 22956
	private const float Brightness = 1.05f;

	// Token: 0x040059AD RID: 22957
	private const float Contrast = 0.94f;

	// Token: 0x040059AE RID: 22958
	private const float OceanWaterLevel = 0f;

	// Token: 0x040059AF RID: 22959
	private static readonly Vector4 Half = new Vector4(0.5f, 0.5f, 0.5f, 0.5f);

	// Token: 0x02000FCB RID: 4043
	private readonly struct Array2D<T>
	{
		// Token: 0x0600699B RID: 27035 RVA: 0x002674B0 File Offset: 0x002656B0
		public Array2D(T[] items, int width, int height)
		{
			this._items = items;
			this._width = width;
			this._height = height;
		}

		// Token: 0x17000845 RID: 2117
		public T this[int x, int y]
		{
			get
			{
				int num = Mathf.Clamp(x, 0, this._width - 1);
				int num2 = Mathf.Clamp(y, 0, this._height - 1);
				return ref this._items[num2 * this._width + num];
			}
		}

		// Token: 0x040059B0 RID: 22960
		private readonly T[] _items;

		// Token: 0x040059B1 RID: 22961
		private readonly int _width;

		// Token: 0x040059B2 RID: 22962
		private readonly int _height;
	}
}
