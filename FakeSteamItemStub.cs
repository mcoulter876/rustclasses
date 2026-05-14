using System;
using System.Collections.Generic;
using Rust.UI.MainMenu;
using UnityEngine;

// Token: 0x020006C1 RID: 1729
public class FakeSteamItemStub : IPlayerItemDefinition, IEquatable<IPlayerItemDefinition>
{
	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x0600428A RID: 17034 RVA: 0x00191240 File Offset: 0x0018F440
	public IPlayerItemDefinition Source
	{
		get
		{
			return this._itemSource;
		}
	}

	// Token: 0x0600428B RID: 17035 RVA: 0x00191248 File Offset: 0x0018F448
	public FakeSteamItemStub(Rust.UI.MainMenu.ItemStoreTakeover backing, IPlayerItemDefinition itemDef)
	{
		if (backing.Item != null)
		{
			this.TakeoverSource = backing;
			this._steamItemSource = backing.Item;
			this._itemSource = itemDef;
		}
	}

	// Token: 0x0600428C RID: 17036 RVA: 0x00191278 File Offset: 0x0018F478
	public FakeSteamItemStub(global::SteamInventoryItem steamInventoryItemSource, string tags = null)
	{
		this._steamItemSource = steamInventoryItemSource;
		this.tags = tags;
	}

	// Token: 0x0600428D RID: 17037 RVA: 0x00191290 File Offset: 0x0018F490
	public FakeSteamItemStub(global::SteamDLCItem dlcItemBacking)
	{
		global::SteamInventoryItem steamInventoryItem = ScriptableObject.CreateInstance<global::SteamInventoryItem>();
		steamInventoryItem.id = dlcItemBacking.dlcAppID;
		steamInventoryItem.displayName = dlcItemBacking.dlcName;
		this.tags = "DLC";
		this._steamItemSource = steamInventoryItem;
	}

	// Token: 0x0600428E RID: 17038 RVA: 0x001912D4 File Offset: 0x0018F4D4
	public bool Equals(IPlayerItemDefinition other)
	{
		return other.DefinitionId == this.DefinitionId;
	}

	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x0600428F RID: 17039 RVA: 0x001912E4 File Offset: 0x0018F4E4
	public int DefinitionId
	{
		get
		{
			return this._steamItemSource.id;
		}
	}

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06004290 RID: 17040 RVA: 0x001912F4 File Offset: 0x0018F4F4
	public string Name
	{
		get
		{
			if (!this.TakeoverSource.IsValid())
			{
				return this._steamItemSource.displayName.translated;
			}
			return this.TakeoverSource.NameOverride.english;
		}
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06004291 RID: 17041 RVA: 0x00191324 File Offset: 0x0018F524
	public string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x170004D0 RID: 1232
	// (get) Token: 0x06004292 RID: 17042 RVA: 0x0019132C File Offset: 0x0018F52C
	public string Type
	{
		get
		{
			IPlayerItemDefinition itemSource = this._itemSource;
			if (itemSource == null)
			{
				return null;
			}
			return itemSource.Type;
		}
	}

	// Token: 0x170004D1 RID: 1233
	// (get) Token: 0x06004293 RID: 17043 RVA: 0x00191340 File Offset: 0x0018F540
	public string IconUrl
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x170004D2 RID: 1234
	// (get) Token: 0x06004294 RID: 17044 RVA: 0x00191348 File Offset: 0x0018F548
	public int LocalPrice
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170004D3 RID: 1235
	// (get) Token: 0x06004295 RID: 17045 RVA: 0x0019134C File Offset: 0x0018F54C
	public string LocalPriceFormatted
	{
		get
		{
			IPlayerItemDefinition itemSource = this._itemSource;
			if (itemSource == null)
			{
				return null;
			}
			return itemSource.LocalPriceFormatted;
		}
	}

	// Token: 0x170004D4 RID: 1236
	// (get) Token: 0x06004296 RID: 17046 RVA: 0x00191360 File Offset: 0x0018F560
	public string PriceCategory
	{
		get
		{
			IPlayerItemDefinition itemSource = this._itemSource;
			if (itemSource == null)
			{
				return null;
			}
			return itemSource.PriceCategory;
		}
	}

	// Token: 0x170004D5 RID: 1237
	// (get) Token: 0x06004297 RID: 17047 RVA: 0x00191374 File Offset: 0x0018F574
	public bool IsGenerator
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170004D6 RID: 1238
	// (get) Token: 0x06004298 RID: 17048 RVA: 0x00191378 File Offset: 0x0018F578
	public bool IsTradable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170004D7 RID: 1239
	// (get) Token: 0x06004299 RID: 17049 RVA: 0x0019137C File Offset: 0x0018F57C
	public bool IsMarketable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170004D8 RID: 1240
	// (get) Token: 0x0600429A RID: 17050 RVA: 0x00191380 File Offset: 0x0018F580
	public string StoreTags
	{
		get
		{
			return this.tags;
		}
	}

	// Token: 0x170004D9 RID: 1241
	// (get) Token: 0x0600429B RID: 17051 RVA: 0x00191388 File Offset: 0x0018F588
	public DateTime Created { get; }

	// Token: 0x170004DA RID: 1242
	// (get) Token: 0x0600429C RID: 17052 RVA: 0x00191390 File Offset: 0x0018F590
	public DateTime Modified { get; }

	// Token: 0x170004DB RID: 1243
	// (get) Token: 0x0600429D RID: 17053 RVA: 0x00191398 File Offset: 0x0018F598
	public string ItemShortName
	{
		get
		{
			return this._steamItemSource.itemname;
		}
	}

	// Token: 0x170004DC RID: 1244
	// (get) Token: 0x0600429E RID: 17054 RVA: 0x001913A8 File Offset: 0x0018F5A8
	public ulong WorkshopId
	{
		get
		{
			global::ItemSkin itemSkin = this._steamItemSource as global::ItemSkin;
			if (itemSkin == null)
			{
				return 0UL;
			}
			return itemSkin.workshopID;
		}
	}

	// Token: 0x170004DD RID: 1245
	// (get) Token: 0x0600429F RID: 17055 RVA: 0x001913D0 File Offset: 0x0018F5D0
	public ulong WorkshopDownload { get; }

	// Token: 0x060042A0 RID: 17056 RVA: 0x001913D8 File Offset: 0x0018F5D8
	public IEnumerable<PlayerItemRecipe> GetRecipesContainingThis()
	{
		return null;
	}

	// Token: 0x04002F8D RID: 12173
	private readonly global::SteamInventoryItem _steamItemSource;

	// Token: 0x04002F8E RID: 12174
	private readonly IPlayerItemDefinition _itemSource;

	// Token: 0x04002F8F RID: 12175
	public readonly Rust.UI.MainMenu.ItemStoreTakeover TakeoverSource;

	// Token: 0x04002F90 RID: 12176
	private string tags;
}
