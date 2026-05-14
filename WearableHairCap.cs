using System;
using UnityEngine;

// Token: 0x0200069F RID: 1695
[RequireComponent(typeof(global::Wearable))]
public class WearableHairCap : MonoBehaviour
{
	// Token: 0x0600417B RID: 16763 RVA: 0x0018A648 File Offset: 0x00188848
	public void ApplyHairCap(MaterialPropertyBlock block)
	{
		if (this.Type == global::HairType.Head || this.Type == global::HairType.Armpit || this.Type == global::HairType.Pubic)
		{
			Texture texture = block.GetTexture(global::WearableHairCap._HairPackedMapUV1);
			block.SetColor(global::WearableHairCap._HairBaseColorUV1, this.BaseColor.gamma);
			block.SetTexture(global::WearableHairCap._HairPackedMapUV1, (this.Mask != null) ? this.Mask : texture);
			return;
		}
		if (this.Type == global::HairType.Facial)
		{
			Texture texture2 = block.GetTexture(global::WearableHairCap._HairPackedMapUV2);
			block.SetColor(global::WearableHairCap._HairBaseColorUV2, this.BaseColor.gamma);
			block.SetTexture(global::WearableHairCap._HairPackedMapUV2, (this.Mask != null) ? this.Mask : texture2);
		}
	}

	// Token: 0x04002EEE RID: 12014
	public global::HairType Type;

	// Token: 0x04002EEF RID: 12015
	[ColorUsage(false, true)]
	public Color BaseColor = Color.black;

	// Token: 0x04002EF0 RID: 12016
	public Texture Mask;

	// Token: 0x04002EF1 RID: 12017
	private static MaterialPropertyBlock block;

	// Token: 0x04002EF2 RID: 12018
	private static int _HairBaseColorUV1 = Shader.PropertyToID("_HairBaseColorUV1");

	// Token: 0x04002EF3 RID: 12019
	private static int _HairBaseColorUV2 = Shader.PropertyToID("_HairBaseColorUV2");

	// Token: 0x04002EF4 RID: 12020
	private static int _HairPackedMapUV1 = Shader.PropertyToID("_HairPackedMapUV1");

	// Token: 0x04002EF5 RID: 12021
	private static int _HairPackedMapUV2 = Shader.PropertyToID("_HairPackedMapUV2");
}
