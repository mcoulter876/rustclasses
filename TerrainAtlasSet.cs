using System;
using UnityEngine;

// Token: 0x02000DAE RID: 3502
[CreateAssetMenu(menuName = "Rust/Terrain Atlas Set")]
public class TerrainAtlasSet : ScriptableObject
{
	// Token: 0x060060F4 RID: 24820 RVA: 0x002260A8 File Offset: 0x002242A8
	public void CheckReset()
	{
		if (this.splatNames == null)
		{
			this.splatNames = new string[]
			{
				"Dirt",
				"Snow",
				"Sand",
				"Rock",
				"Grass",
				"Forest",
				"Stones",
				"Gravel"
			};
		}
		else if (this.splatNames.Length != 8)
		{
			Array.Resize<string>(ref this.splatNames, 8);
		}
		if (this.albedoHighpass == null)
		{
			this.albedoHighpass = new bool[8];
		}
		else if (this.albedoHighpass.Length != 8)
		{
			Array.Resize<bool>(ref this.albedoHighpass, 8);
		}
		if (this.albedoPaths == null)
		{
			this.albedoPaths = new string[8];
		}
		else if (this.albedoPaths.Length != 8)
		{
			Array.Resize<string>(ref this.albedoPaths, 8);
		}
		if (this.defaultValues == null)
		{
			this.defaultValues = new Color[]
			{
				new Color(1f, 1f, 1f, 0.5f),
				new Color(0.5f, 0.5f, 1f, 0f),
				new Color(0f, 0f, 1f, 0.5f)
			};
		}
		else if (this.defaultValues.Length != 3)
		{
			Array.Resize<Color>(ref this.defaultValues, 3);
		}
		if (this.sourceMaps == null)
		{
			this.sourceMaps = new global::TerrainAtlasSet.SourceMapSet[3];
		}
		else if (this.sourceMaps.Length != 3)
		{
			Array.Resize<global::TerrainAtlasSet.SourceMapSet>(ref this.sourceMaps, 3);
		}
		for (int i = 0; i < 3; i++)
		{
			this.sourceMaps[i] = ((this.sourceMaps[i] != null) ? this.sourceMaps[i] : new global::TerrainAtlasSet.SourceMapSet());
			this.sourceMaps[i].CheckReset();
		}
	}

	// Token: 0x04005029 RID: 20521
	public const int SplatCount = 8;

	// Token: 0x0400502A RID: 20522
	public const int SplatSize = 2048;

	// Token: 0x0400502B RID: 20523
	public const int MaxSplatSize = 2047;

	// Token: 0x0400502C RID: 20524
	public const int SplatPadding = 256;

	// Token: 0x0400502D RID: 20525
	public const int AtlasSize = 8192;

	// Token: 0x0400502E RID: 20526
	public const int RegionSize = 2560;

	// Token: 0x0400502F RID: 20527
	public const int SplatsPerLine = 3;

	// Token: 0x04005030 RID: 20528
	public const int SourceTypeCount = 3;

	// Token: 0x04005031 RID: 20529
	public const int AtlasMipCount = 10;

	// Token: 0x04005032 RID: 20530
	public static string[] sourceTypeNames = new string[]
	{
		"Albedo",
		"Normal",
		"Packed"
	};

	// Token: 0x04005033 RID: 20531
	public static string[] sourceTypeNamesExt = new string[]
	{
		"Albedo (rgb)",
		"Normal (rgb)",
		"Metal[ignored]_Height_AO_Gloss (rgba)"
	};

	// Token: 0x04005034 RID: 20532
	public static string[] sourceTypePostfix = new string[]
	{
		"_albedo",
		"_normal",
		"_metal_hm_ao_gloss"
	};

	// Token: 0x04005035 RID: 20533
	public string[] splatNames;

	// Token: 0x04005036 RID: 20534
	public bool[] albedoHighpass;

	// Token: 0x04005037 RID: 20535
	public string[] albedoPaths;

	// Token: 0x04005038 RID: 20536
	public Color[] defaultValues;

	// Token: 0x04005039 RID: 20537
	public global::TerrainAtlasSet.SourceMapSet[] sourceMaps;

	// Token: 0x0400503A RID: 20538
	public bool highQualityCompression = true;

	// Token: 0x0400503B RID: 20539
	public bool generateTextureAtlases = true;

	// Token: 0x0400503C RID: 20540
	public bool generateTextureArrays;

	// Token: 0x0400503D RID: 20541
	public string splatSearchPrefix = "terrain_";

	// Token: 0x0400503E RID: 20542
	public string splatSearchFolder = "Assets/Content/Nature/Terrain";

	// Token: 0x0400503F RID: 20543
	public string albedoAtlasSavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_albedo_atlas";

	// Token: 0x04005040 RID: 20544
	public string normalAtlasSavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_normal_atlas";

	// Token: 0x04005041 RID: 20545
	public string albedoArraySavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_albedo_array";

	// Token: 0x04005042 RID: 20546
	public string normalArraySavePath = "Assets/Content/Nature/Terrain/Atlas/terrain_normal_array";

	// Token: 0x02000DAF RID: 3503
	public enum SourceType
	{
		// Token: 0x04005044 RID: 20548
		ALBEDO,
		// Token: 0x04005045 RID: 20549
		NORMAL,
		// Token: 0x04005046 RID: 20550
		PACKED,
		// Token: 0x04005047 RID: 20551
		COUNT
	}

	// Token: 0x02000DB0 RID: 3504
	[Serializable]
	public class SourceMapSet
	{
		// Token: 0x060060F7 RID: 24823 RVA: 0x0022634C File Offset: 0x0022454C
		internal void CheckReset()
		{
			if (this.maps == null)
			{
				this.maps = new Texture2D[8];
				return;
			}
			if (this.maps.Length != 8)
			{
				Array.Resize<Texture2D>(ref this.maps, 8);
			}
		}

		// Token: 0x04005048 RID: 20552
		public Texture2D[] maps;
	}
}
