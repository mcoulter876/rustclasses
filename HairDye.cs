using System;
using UnityEngine;

// Token: 0x02000FBB RID: 4027
[Serializable]
public class HairDye
{
	// Token: 0x0600696F RID: 26991 RVA: 0x002663DC File Offset: 0x002645DC
	public void Apply(global::HairDyeCollection collection, MaterialPropertyBlock block)
	{
		if (this.sourceMaterial != null)
		{
			for (int i = 0; i < 8; i++)
			{
				if ((this.copyProperties & (global::HairDye.CopyPropertyMask)(1 << i)) != (global::HairDye.CopyPropertyMask)0)
				{
					global::MaterialPropertyDesc materialPropertyDesc = global::HairDye.transferableProps[i];
					if (this.sourceMaterial.HasProperty(materialPropertyDesc.nameID))
					{
						if (materialPropertyDesc.type == typeof(Color))
						{
							block.SetColor(materialPropertyDesc.nameID, this.sourceMaterial.GetColor(materialPropertyDesc.nameID));
						}
						else if (materialPropertyDesc.type == typeof(float))
						{
							block.SetFloat(materialPropertyDesc.nameID, this.sourceMaterial.GetFloat(materialPropertyDesc.nameID));
						}
					}
				}
			}
		}
	}

	// Token: 0x06006970 RID: 26992 RVA: 0x002664A8 File Offset: 0x002646A8
	public void ApplyCap(global::HairDyeCollection collection, global::HairType type, MaterialPropertyBlock block)
	{
		if (collection.applyCap)
		{
			if (type == global::HairType.Head || type == global::HairType.Armpit || type == global::HairType.Pubic)
			{
				block.SetColor(global::HairDye._HairBaseColorUV1, this.capBaseColor.gamma);
				block.SetTexture(global::HairDye._HairPackedMapUV1, (collection.capMask != null) ? collection.capMask : Texture2D.blackTexture);
				return;
			}
			if (type == global::HairType.Facial)
			{
				block.SetColor(global::HairDye._HairBaseColorUV2, this.capBaseColor.gamma);
				block.SetTexture(global::HairDye._HairPackedMapUV2, (collection.capMask != null) ? collection.capMask : Texture2D.blackTexture);
			}
		}
	}

	// Token: 0x04005954 RID: 22868
	[ColorUsage(false, true)]
	public Color capBaseColor;

	// Token: 0x04005955 RID: 22869
	public Material sourceMaterial;

	// Token: 0x04005956 RID: 22870
	[InspectorFlags]
	public global::HairDye.CopyPropertyMask copyProperties;

	// Token: 0x04005957 RID: 22871
	private static global::MaterialPropertyDesc[] transferableProps = new global::MaterialPropertyDesc[]
	{
		new global::MaterialPropertyDesc("_DyeColor", typeof(Color)),
		new global::MaterialPropertyDesc("_RootColor", typeof(Color)),
		new global::MaterialPropertyDesc("_TipColor", typeof(Color)),
		new global::MaterialPropertyDesc("_Brightness", typeof(float)),
		new global::MaterialPropertyDesc("_DyeRoughness", typeof(float)),
		new global::MaterialPropertyDesc("_DyeScatter", typeof(float)),
		new global::MaterialPropertyDesc("_HairSpecular", typeof(float)),
		new global::MaterialPropertyDesc("_HairRoughness", typeof(float))
	};

	// Token: 0x04005958 RID: 22872
	public static int _HairBaseColorUV1 = Shader.PropertyToID("_HairBaseColorUV1");

	// Token: 0x04005959 RID: 22873
	public static int _HairBaseColorUV2 = Shader.PropertyToID("_HairBaseColorUV2");

	// Token: 0x0400595A RID: 22874
	public static int _HairPackedMapUV1 = Shader.PropertyToID("_HairPackedMapUV1");

	// Token: 0x0400595B RID: 22875
	public static int _HairPackedMapUV2 = Shader.PropertyToID("_HairPackedMapUV2");

	// Token: 0x02000FBC RID: 4028
	public enum CopyProperty
	{
		// Token: 0x0400595D RID: 22877
		DyeColor,
		// Token: 0x0400595E RID: 22878
		RootColor,
		// Token: 0x0400595F RID: 22879
		TipColor,
		// Token: 0x04005960 RID: 22880
		Brightness,
		// Token: 0x04005961 RID: 22881
		DyeRoughness,
		// Token: 0x04005962 RID: 22882
		DyeScatter,
		// Token: 0x04005963 RID: 22883
		Specular,
		// Token: 0x04005964 RID: 22884
		Roughness,
		// Token: 0x04005965 RID: 22885
		Count
	}

	// Token: 0x02000FBD RID: 4029
	[Flags]
	public enum CopyPropertyMask
	{
		// Token: 0x04005967 RID: 22887
		DyeColor = 1,
		// Token: 0x04005968 RID: 22888
		RootColor = 2,
		// Token: 0x04005969 RID: 22889
		TipColor = 4,
		// Token: 0x0400596A RID: 22890
		Brightness = 8,
		// Token: 0x0400596B RID: 22891
		DyeRoughness = 16,
		// Token: 0x0400596C RID: 22892
		DyeScatter = 32,
		// Token: 0x0400596D RID: 22893
		Specular = 64,
		// Token: 0x0400596E RID: 22894
		Roughness = 128
	}
}
