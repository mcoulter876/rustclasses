using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02001259 RID: 4697
[CreateAssetMenu(menuName = "Rust/Material Config")]
public class MaterialConfig : ScriptableObject
{
	// Token: 0x06006E72 RID: 28274 RVA: 0x002747E4 File Offset: 0x002729E4
	public MaterialPropertyBlock GetMaterialPropertyBlock(Material mat, Vector3 pos, Vector3 scale)
	{
		if (this.properties == null)
		{
			this.properties = new MaterialPropertyBlock();
		}
		this.properties.Clear();
		int biomeOverride = 0;
		if (this.EnvironmentVolumeOverrides.Length != 0)
		{
			global::EnvironmentType environmentType = global::EnvironmentManager.Get(pos, 0.01f);
			if (global::TerrainMeta.IsPointWithinTutorialBounds(pos))
			{
				biomeOverride = 2;
			}
			else
			{
				foreach (global::MaterialConfig.EnvironmentVolumeOverride environmentVolumeOverride in this.EnvironmentVolumeOverrides)
				{
					if ((environmentType & environmentVolumeOverride.Environment) != (global::EnvironmentType)0)
					{
						biomeOverride = (int)environmentVolumeOverride.Biome;
						break;
					}
				}
			}
		}
		for (int j = 0; j < this.Floats.Length; j++)
		{
			global::MaterialConfig.ShaderParametersFloat shaderParametersFloat = this.Floats[j];
			float a;
			float b;
			float t = shaderParametersFloat.FindBlendParameters(pos, biomeOverride, out a, out b);
			this.properties.SetFloat(shaderParametersFloat.Name, Mathf.Lerp(a, b, t));
		}
		for (int k = 0; k < this.Colors.Length; k++)
		{
			global::MaterialConfig.ShaderParametersColor shaderParametersColor = this.Colors[k];
			Color a2;
			Color b2;
			float t2 = shaderParametersColor.FindBlendParameters(pos, biomeOverride, out a2, out b2);
			this.properties.SetColor(shaderParametersColor.Name, Color.Lerp(a2, b2, t2));
		}
		for (int l = 0; l < this.Textures.Length; l++)
		{
			global::MaterialConfig.ShaderParametersTexture shaderParametersTexture = this.Textures[l];
			Texture texture = shaderParametersTexture.FindBlendParameters(pos, biomeOverride);
			if (texture)
			{
				this.properties.SetTexture(shaderParametersTexture.Name, texture);
			}
		}
		for (int m = 0; m < this.Toggles.Length; m++)
		{
			global::MaterialConfig.ShaderParametersToggle shaderParametersToggle = this.Toggles[m];
			bool flag = shaderParametersToggle.FindBlendParameters(pos, biomeOverride);
			this.properties.SetFloat(shaderParametersToggle.Name, flag ? 1f : 0f);
		}
		for (int n = 0; n < this.ScaleUV.Length; n++)
		{
			Vector4 vector = mat.GetVector(this.ScaleUV[n]);
			vector = new Vector4(vector.x * scale.y, vector.y * scale.y, vector.z, vector.w);
			this.properties.SetVector(this.ScaleUV[n], vector);
		}
		return this.properties;
	}

	// Token: 0x040067DC RID: 26588
	[Horizontal(5, 0)]
	public global::MaterialConfig.ShaderParametersFloat[] Floats;

	// Token: 0x040067DD RID: 26589
	[Horizontal(5, 0)]
	public global::MaterialConfig.ShaderParametersColor[] Colors;

	// Token: 0x040067DE RID: 26590
	[Horizontal(5, 0)]
	public global::MaterialConfig.ShaderParametersTexture[] Textures;

	// Token: 0x040067DF RID: 26591
	[Horizontal(5, 0)]
	public global::MaterialConfig.ShaderParametersToggle[] Toggles;

	// Token: 0x040067E0 RID: 26592
	public string[] ScaleUV;

	// Token: 0x040067E1 RID: 26593
	[Horizontal(2, -1)]
	public global::MaterialConfig.EnvironmentVolumeOverride[] EnvironmentVolumeOverrides;

	// Token: 0x040067E2 RID: 26594
	private MaterialPropertyBlock properties;

	// Token: 0x0200125A RID: 4698
	[Serializable]
	public class EnvironmentVolumeOverride
	{
		// Token: 0x040067E3 RID: 26595
		public global::EnvironmentType Environment;

		// Token: 0x040067E4 RID: 26596
		public TerrainBiome.Enum Biome;
	}

	// Token: 0x0200125B RID: 4699
	public class ShaderParameters<T>
	{
		// Token: 0x06006E75 RID: 28277 RVA: 0x00274A1C File Offset: 0x00272C1C
		public float FindBlendParameters(Vector3 pos, int biomeOverride, out T src, out T dst)
		{
			if (global::TerrainMeta.BiomeMap == null)
			{
				src = this.Temperate;
				dst = this.Tundra;
				return 0f;
			}
			if (this.climates == null || this.climates.Length == 0)
			{
				this.climates = new T[]
				{
					this.Arid,
					this.Temperate,
					this.Tundra,
					this.Arctic,
					this.Jungle,
					this.DeepSea
				};
			}
			int num = (biomeOverride != 0) ? biomeOverride : global::TerrainMeta.BiomeMap.GetBiomeMaxType(pos, -1);
			int num2 = (biomeOverride != 0) ? biomeOverride : global::TerrainMeta.BiomeMap.GetBiomeMaxType(pos, ~num);
			src = this.climates[TerrainBiome.TypeToIndex(num)];
			dst = this.climates[TerrainBiome.TypeToIndex(num2)];
			return global::TerrainMeta.BiomeMap.GetBiome(pos, num2);
		}

		// Token: 0x06006E76 RID: 28278 RVA: 0x00274B24 File Offset: 0x00272D24
		public T FindBlendParameters(Vector3 pos, int biomeOverride)
		{
			if (global::TerrainMeta.BiomeMap == null)
			{
				return this.Temperate;
			}
			if (this.climates == null || this.climates.Length == 0)
			{
				this.climates = new T[]
				{
					this.Arid,
					this.Temperate,
					this.Tundra,
					this.Arctic,
					this.Jungle
				};
			}
			int id = (biomeOverride != 0) ? biomeOverride : global::TerrainMeta.BiomeMap.GetBiomeMaxType(pos, -1);
			return this.climates[TerrainBiome.TypeToIndex(id)];
		}

		// Token: 0x040067E5 RID: 26597
		public string Name;

		// Token: 0x040067E6 RID: 26598
		public T Arid;

		// Token: 0x040067E7 RID: 26599
		public T Temperate;

		// Token: 0x040067E8 RID: 26600
		public T Tundra;

		// Token: 0x040067E9 RID: 26601
		public T Arctic;

		// Token: 0x040067EA RID: 26602
		[FormerlySerializedAs("Temperate")]
		public T Jungle;

		// Token: 0x040067EB RID: 26603
		[FormerlySerializedAs("Temperate")]
		public T DeepSea;

		// Token: 0x040067EC RID: 26604
		private T[] climates;
	}

	// Token: 0x0200125C RID: 4700
	[Serializable]
	public class ShaderParametersFloat : global::MaterialConfig.ShaderParameters<float>
	{
	}

	// Token: 0x0200125D RID: 4701
	[Serializable]
	public class ShaderParametersColor : global::MaterialConfig.ShaderParameters<Color>
	{
	}

	// Token: 0x0200125E RID: 4702
	[Serializable]
	public class ShaderParametersTexture : global::MaterialConfig.ShaderParameters<Texture>
	{
	}

	// Token: 0x0200125F RID: 4703
	[Serializable]
	public class ShaderParametersToggle : global::MaterialConfig.ShaderParameters<bool>
	{
	}
}
