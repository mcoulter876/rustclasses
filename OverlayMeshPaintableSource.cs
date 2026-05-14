using System;
using UnityEngine;

// Token: 0x02000668 RID: 1640
public class OverlayMeshPaintableSource : global::MeshPaintableSource
{
	// Token: 0x060040E7 RID: 16615 RVA: 0x00187FE8 File Offset: 0x001861E8
	public override void UpdateMaterials(MaterialPropertyBlock block, Texture2D textureOverride = null, bool forEditing = false, bool isSelected = false)
	{
		base.UpdateMaterials(block, textureOverride, forEditing, isSelected);
		if (this.baseTexture != null)
		{
			float num = (float)this.baseTexture.width / (float)this.baseTexture.height;
			float num2 = (float)(this.texWidth / this.texHeight);
			float num3 = 1f;
			float z = 0f;
			float num4 = 1f;
			float w = 0f;
			if (num2 <= num)
			{
				float num5 = (float)this.texHeight * num;
				num3 = (float)this.texWidth / num5;
				z = (1f - num3) / 2f;
			}
			else
			{
				float num6 = (float)this.texWidth / num;
				num4 = (float)this.texHeight / num6;
				w = (1f - num4) / 2f;
			}
			block.SetTexture(this.baseTextureName, this.baseTexture);
			block.SetVector(global::OverlayMeshPaintableSource.STPrefixed.Get(this.baseTextureName), new Vector4(num3, num4, z, w));
			return;
		}
		block.SetTexture(this.baseTextureName, Texture2D.blackTexture);
	}

	// Token: 0x04002E03 RID: 11779
	private static readonly Memoized<string, string> STPrefixed = new Memoized<string, string>((string s) => s + "_ST");

	// Token: 0x04002E04 RID: 11780
	public string baseTextureName = "_Decal1Texture";

	// Token: 0x04002E05 RID: 11781
	[NonSerialized]
	public Texture2D baseTexture;
}
