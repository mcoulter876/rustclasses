using System;
using UnityEngine;

// Token: 0x02000EF9 RID: 3833
public class ImpostorAsset : ScriptableObject
{
	// Token: 0x060065CF RID: 26063 RVA: 0x0024A578 File Offset: 0x00248778
	public Texture2D FindTexture(string name)
	{
		foreach (global::ImpostorAsset.TextureEntry textureEntry in this.textures)
		{
			if (textureEntry.name == name)
			{
				return textureEntry.texture;
			}
		}
		return null;
	}

	// Token: 0x0400552B RID: 21803
	public global::ImpostorAsset.TextureEntry[] textures;

	// Token: 0x0400552C RID: 21804
	public Vector2 size;

	// Token: 0x0400552D RID: 21805
	public Vector2 pivot;

	// Token: 0x0400552E RID: 21806
	public Mesh mesh;

	// Token: 0x02000EFA RID: 3834
	[Serializable]
	public class TextureEntry
	{
		// Token: 0x060065D1 RID: 26065 RVA: 0x0024A5BC File Offset: 0x002487BC
		public TextureEntry(string name, Texture2D texture)
		{
			this.name = name;
			this.texture = texture;
		}

		// Token: 0x0400552F RID: 21807
		public string name;

		// Token: 0x04005530 RID: 21808
		public Texture2D texture;
	}
}
