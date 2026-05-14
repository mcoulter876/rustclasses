using System;
using System.Collections.Generic;
using UnityEngine;

namespace Instancing
{
	// Token: 0x0200146D RID: 5229
	public class TextureAtlasScheduler
	{
		// Token: 0x060076F5 RID: 30453 RVA: 0x0029CF30 File Offset: 0x0029B130
		private int AddTexture(TextureAtlasScheduler.TextureAtlas atlas, Texture texture)
		{
			int num = atlas.Textures.FindIndex((TextureAtlasScheduler.TextureAtlasItem x) => !x.Occupied);
			if (num == -1)
			{
				atlas.Textures.Add(new TextureAtlasScheduler.TextureAtlasItem());
				num = atlas.Textures.Count - 1;
			}
			TextureAtlasScheduler.TextureAtlasItem textureAtlasItem = atlas.Textures[num];
			textureAtlasItem.Occupied = false;
			if (atlas.TextureArray.depth < atlas.Textures.Count)
			{
				Texture2DArray texture2DArray = new Texture2DArray(atlas.Resolution, atlas.Resolution, atlas.TextureArray.depth * 2, atlas.TextureArray.format, false);
				Graphics.CopyTexture(atlas.TextureArray, texture2DArray);
				UnityEngine.Object.Destroy(atlas.TextureArray);
				atlas.TextureArray = texture2DArray;
			}
			textureAtlasItem.Texture = texture;
			textureAtlasItem.Occupied = true;
			return num;
		}

		// Token: 0x060076F6 RID: 30454 RVA: 0x0029D00C File Offset: 0x0029B20C
		private void UpdateTexture(TextureAtlasScheduler.TextureAtlas atlas, Texture texture, int index)
		{
			atlas.Textures[index].Texture = texture;
			Graphics.CopyTexture(texture, atlas.TextureArray);
		}

		// Token: 0x060076F7 RID: 30455 RVA: 0x0029D02C File Offset: 0x0029B22C
		public int AddTextureToAtlas(Texture texture)
		{
			TextureAtlasScheduler.TextureAtlas orCreateAtlas = this.GetOrCreateAtlas(texture.width, texture.height);
			return this.AddTexture(orCreateAtlas, texture);
		}

		// Token: 0x060076F8 RID: 30456 RVA: 0x0029D054 File Offset: 0x0029B254
		public void ReplaceTextureInAtlas(Texture texture, int index)
		{
			this.GetOrCreateAtlas(texture.width, texture.height);
		}

		// Token: 0x060076F9 RID: 30457 RVA: 0x0029D06C File Offset: 0x0029B26C
		private TextureAtlasScheduler.TextureAtlas GetOrCreateAtlas(int width, int height)
		{
			if (width != height)
			{
				throw new NotSupportedException("Textures must be the same width and height");
			}
			TextureAtlasScheduler.TextureAtlas textureAtlas;
			if (!this.textureAtlases.TryGetValue(width, out textureAtlas))
			{
				textureAtlas = new TextureAtlasScheduler.TextureAtlas
				{
					Resolution = width,
					TextureArray = new Texture2DArray(width, height, 8, TextureFormat.ARGB32, false)
				};
				this.textureAtlases[width] = textureAtlas;
			}
			return textureAtlas;
		}

		// Token: 0x060076FA RID: 30458 RVA: 0x0029D0C4 File Offset: 0x0029B2C4
		private int GetResolutionKey(int xSize, int ySize)
		{
			return xSize * 10000 + ySize;
		}

		// Token: 0x04007068 RID: 28776
		public static readonly TextureAtlasScheduler Instanced = new TextureAtlasScheduler();

		// Token: 0x04007069 RID: 28777
		private Dictionary<int, TextureAtlasScheduler.TextureAtlas> textureAtlases = new Dictionary<int, TextureAtlasScheduler.TextureAtlas>();

		// Token: 0x0200146E RID: 5230
		private class TextureAtlas
		{
			// Token: 0x0400706A RID: 28778
			public int Resolution;

			// Token: 0x0400706B RID: 28779
			public Texture2DArray TextureArray;

			// Token: 0x0400706C RID: 28780
			public List<TextureAtlasScheduler.TextureAtlasItem> Textures = new List<TextureAtlasScheduler.TextureAtlasItem>();
		}

		// Token: 0x0200146F RID: 5231
		private class TextureAtlasItem
		{
			// Token: 0x0400706D RID: 28781
			public Texture Texture;

			// Token: 0x0400706E RID: 28782
			public bool Occupied;
		}
	}
}
