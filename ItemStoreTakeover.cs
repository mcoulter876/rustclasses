using System;
using Facepunch.Models;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200199B RID: 6555
	[Serializable]
	public struct ItemStoreTakeover
	{
		// Token: 0x06009485 RID: 38021 RVA: 0x0034A958 File Offset: 0x00348B58
		public readonly int GetItemID()
		{
			if (!(this.Item != null))
			{
				return this.ItemId;
			}
			return this.Item.id;
		}

		// Token: 0x06009486 RID: 38022 RVA: 0x0034A97C File Offset: 0x00348B7C
		public ItemStoreTakeover(StoreFeaturing storeFeaturing)
		{
			this.NameOverride = storeFeaturing.TitleText;
			this.SubtitleOverride = storeFeaturing.SubtitleText;
			this.HeaderPhrase = storeFeaturing.HeaderText;
			this.ImageURL = storeFeaturing.ImageUrl;
			this.VideoURL = storeFeaturing.VideoUrl;
			this.ItemId = storeFeaturing.ItemID;
			this.IconOverride = null;
			this.IconPortraitOverride = null;
			this.IconSquareOverride = null;
			this.PagePrefab = null;
			this.TilePrefabOverride = null;
			this.Item = null;
		}

		// Token: 0x06009487 RID: 38023 RVA: 0x0034AA0C File Offset: 0x00348C0C
		public readonly bool IsValid()
		{
			return this.GetItemID() != 0;
		}

		// Token: 0x06009488 RID: 38024 RVA: 0x0034AA18 File Offset: 0x00348C18
		public void OverridesWith(ItemStoreTakeover other)
		{
			if (!string.IsNullOrEmpty(other.NameOverride.translated))
			{
				this.NameOverride = other.NameOverride;
			}
			if (!string.IsNullOrEmpty(other.SubtitleOverride.translated))
			{
				this.SubtitleOverride = other.SubtitleOverride;
			}
			if (other.HeaderPhrase != null && !string.IsNullOrEmpty(other.HeaderPhrase.translated))
			{
				this.HeaderPhrase = other.HeaderPhrase;
			}
			if (other.IconOverride != null)
			{
				this.IconOverride = other.IconOverride;
			}
			if (other.IconPortraitOverride != null)
			{
				this.IconPortraitOverride = other.IconPortraitOverride;
			}
			if (other.IconSquareOverride != null)
			{
				this.IconSquareOverride = other.IconSquareOverride;
			}
			if (!string.IsNullOrEmpty(other.ImageURL))
			{
				this.ImageURL = other.ImageURL;
			}
			if (!string.IsNullOrEmpty(other.VideoURL))
			{
				this.VideoURL = other.VideoURL;
			}
			if (other.PagePrefab != null)
			{
				this.PagePrefab = other.PagePrefab;
			}
			if (other.TilePrefabOverride != null)
			{
				this.TilePrefabOverride = other.TilePrefabOverride;
			}
			if (other.Item != null)
			{
				this.Item = other.Item;
			}
			if (other.ItemId != 0)
			{
				this.ItemId = other.ItemId;
			}
		}

		// Token: 0x06009489 RID: 38025 RVA: 0x0034AB6C File Offset: 0x00348D6C
		public Sprite GetBestIconForRect(float width, float height)
		{
			float num = width / height;
			bool flag = num > 1.15f;
			bool flag2 = num < 0.8f;
			if (flag)
			{
				return this.IconOverride;
			}
			if (flag2)
			{
				if (this.IconPortraitOverride != null)
				{
					return this.IconPortraitOverride;
				}
				return this.IconOverride;
			}
			else
			{
				if (this.IconSquareOverride != null)
				{
					return this.IconSquareOverride;
				}
				return this.IconOverride;
			}
		}

		// Token: 0x04009092 RID: 37010
		public Translate.Phrase NameOverride;

		// Token: 0x04009093 RID: 37011
		public Translate.Phrase SubtitleOverride;

		// Token: 0x04009094 RID: 37012
		public Translate.Phrase HeaderPhrase;

		// Token: 0x04009095 RID: 37013
		public Sprite IconOverride;

		// Token: 0x04009096 RID: 37014
		public Sprite IconPortraitOverride;

		// Token: 0x04009097 RID: 37015
		public Sprite IconSquareOverride;

		// Token: 0x04009098 RID: 37016
		public string ImageURL;

		// Token: 0x04009099 RID: 37017
		public string VideoURL;

		// Token: 0x0400909A RID: 37018
		public UI_StoreItemOverlayPage PagePrefab;

		// Token: 0x0400909B RID: 37019
		public UI_StoreItemTile TilePrefabOverride;

		// Token: 0x0400909C RID: 37020
		public global::SteamInventoryItem Item;

		// Token: 0x0400909D RID: 37021
		[Tooltip("Will be used if you don't have an Item definition (DLCs)")]
		public int ItemId;
	}
}
