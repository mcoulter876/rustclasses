using System;
using System.Collections.Generic;
using Rust.Workshop;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001473 RID: 5235
	public class WorkshopSkinScheduler
	{
		// Token: 0x06007705 RID: 30469 RVA: 0x0029D148 File Offset: 0x0029B348
		public WorkshopSkinScheduler.SkinTexture[] GetTextures(Skin skinDef, ulong skinId)
		{
			WorkshopSkinScheduler.SkinData skinData;
			if (!this.skinLookup.TryGetValue(skinId, out skinData))
			{
				skinData = this.InitializeSkin(skinDef, skinId);
			}
			return skinData.Textures;
		}

		// Token: 0x06007706 RID: 30470 RVA: 0x0029D174 File Offset: 0x0029B374
		private WorkshopSkinScheduler.SkinnableData GetOrCreateSkinnable(Skin skinDef)
		{
			new WorkshopSkinScheduler.SkinnableData();
			throw new NotImplementedException();
		}

		// Token: 0x06007707 RID: 30471 RVA: 0x0029D184 File Offset: 0x0029B384
		private WorkshopSkinScheduler.SkinData InitializeSkin(Skin skinDef, ulong skinId)
		{
			WorkshopSkinScheduler.SkinData skinData = new WorkshopSkinScheduler.SkinData
			{
				SkinId = skinId
			};
			this.skinLookup.Add(skinId, skinData);
			WorkshopSkinScheduler.SkinnableData orCreateSkinnable = this.GetOrCreateSkinnable(skinDef);
			List<WorkshopSkinScheduler.SkinTexture> list = new List<WorkshopSkinScheduler.SkinTexture>();
			foreach (WorkshopSkinScheduler.DefaultSkinTexture defaultSkinTexture in orCreateSkinnable.DefaultTextures)
			{
				int textureIndex = TextureAtlasScheduler.Instanced.AddTextureToAtlas(defaultSkinTexture.Texture);
				list.Add(new WorkshopSkinScheduler.SkinTexture(defaultSkinTexture.Resolution, textureIndex));
				string path = this.FindSkinTexturePath(skinId);
				this.LoadTextureAsync(path, defaultSkinTexture.Resolution, textureIndex);
			}
			return skinData;
		}

		// Token: 0x06007708 RID: 30472 RVA: 0x0029D238 File Offset: 0x0029B438
		private string FindSkinTexturePath(ulong workshopSkin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06007709 RID: 30473 RVA: 0x0029D240 File Offset: 0x0029B440
		private void LoadTextureAsync(string path, int resolution, int textureIndex)
		{
			Texture texture = new Texture2D(resolution, resolution);
			TextureAtlasScheduler.Instanced.ReplaceTextureInAtlas(texture, textureIndex);
		}

		// Token: 0x04007072 RID: 28786
		private Dictionary<ulong, WorkshopSkinScheduler.SkinData> skinLookup = new Dictionary<ulong, WorkshopSkinScheduler.SkinData>();

		// Token: 0x04007073 RID: 28787
		private Dictionary<ulong, Skinnable> skinnableLookup = new Dictionary<ulong, Skinnable>();

		// Token: 0x02001474 RID: 5236
		private class SkinnableData
		{
			// Token: 0x04007074 RID: 28788
			public List<WorkshopSkinScheduler.DefaultSkinTexture> DefaultTextures = new List<WorkshopSkinScheduler.DefaultSkinTexture>();
		}

		// Token: 0x02001475 RID: 5237
		private class SkinData
		{
			// Token: 0x04007075 RID: 28789
			public ulong SkinId;

			// Token: 0x04007076 RID: 28790
			public WorkshopSkinScheduler.SkinTexture[] Textures;
		}

		// Token: 0x02001476 RID: 5238
		public struct DefaultSkinTexture
		{
			// Token: 0x04007077 RID: 28791
			public int Resolution;

			// Token: 0x04007078 RID: 28792
			public string Path;

			// Token: 0x04007079 RID: 28793
			public Texture Texture;
		}

		// Token: 0x02001477 RID: 5239
		public struct SkinTexture
		{
			// Token: 0x0600770D RID: 30477 RVA: 0x0029D2A0 File Offset: 0x0029B4A0
			public SkinTexture(int resolution, int textureIndex)
			{
				this.Resolution = resolution;
				this.TextureIndex = textureIndex;
			}

			// Token: 0x0400707A RID: 28794
			public int Resolution;

			// Token: 0x0400707B RID: 28795
			public int TextureIndex;
		}
	}
}
