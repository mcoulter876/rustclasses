using System;
using System.Collections.Generic;
using Facepunch.Flexbox;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200198E RID: 6542
	[RequireComponent(typeof(Facepunch.Flexbox.FlexGridsElement))]
	public class UI_StoreItemGrid : MonoBehaviour
	{
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06009477 RID: 38007 RVA: 0x0034A71C File Offset: 0x0034891C
		public Facepunch.Flexbox.FlexGridsElement Grid
		{
			get
			{
				return this.grid;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06009478 RID: 38008 RVA: 0x0034A724 File Offset: 0x00348924
		private UI_Store store
		{
			get
			{
				return UI_Store.Instance;
			}
		}

		// Token: 0x04009017 RID: 36887
		[SerializeField]
		private Facepunch.Flexbox.FlexGridsElement grid;

		// Token: 0x04009018 RID: 36888
		[SerializeField]
		[Tooltip("The source of the items, for analytics")]
		private StoreSource source;

		// Token: 0x04009019 RID: 36889
		[SerializeField]
		[Space]
		private UI_StoreItemTile skinItemTilePrefab;

		// Token: 0x0400901A RID: 36890
		[SerializeField]
		private UI_StoreItemTile featuredSkinItemTilePrefab;

		// Token: 0x0400901B RID: 36891
		[SerializeField]
		private int maxCellCount;

		// Token: 0x0400901C RID: 36892
		[SerializeField]
		[Min(0f)]
		public int cellWidth;

		// Token: 0x0400901D RID: 36893
		[Min(0f)]
		[SerializeField]
		public int cellHeight;

		// Token: 0x0400901E RID: 36894
		public bool fixedGrid;

		// Token: 0x0400901F RID: 36895
		public List<Vector2Int> fixedSizes = new List<Vector2Int>();

		// Token: 0x04009020 RID: 36896
		[SerializeField]
		private bool autoSizing;

		// Token: 0x04009021 RID: 36897
		[SerializeField]
		private Vector2 baseItemSize = new Vector2(1f, 1f);

		// Token: 0x04009022 RID: 36898
		[SerializeField]
		private Vector2 featuredItemSize;

		// Token: 0x04009023 RID: 36899
		[SerializeField]
		private UI_StoreItemGrid.ItemSizeSettings[] sizeOverrides;

		// Token: 0x04009024 RID: 36900
		[SerializeField]
		private List<UI_StoreItemGrid.OrderingRule> orderingRules = new List<UI_StoreItemGrid.OrderingRule>();

		// Token: 0x04009025 RID: 36901
		[SerializeField]
		private List<global::SteamInventoryItem> whiteListedItems = new List<global::SteamInventoryItem>();

		// Token: 0x04009026 RID: 36902
		[SerializeField]
		private UI_StoreFakeItemsTakeover fakeAdditionalItems;

		// Token: 0x04009027 RID: 36903
		public bool dynamicContent = true;

		// Token: 0x04009028 RID: 36904
		[SerializeField]
		private UI_StoreItemGrid.RuleMatchMode ruleMatchMode = UI_StoreItemGrid.RuleMatchMode.Any;

		// Token: 0x04009029 RID: 36905
		[SerializeField]
		private List<UI_StoreItemGrid.StoreFilterRule> rules = new List<UI_StoreItemGrid.StoreFilterRule>();

		// Token: 0x0200198F RID: 6543
		public enum OrderingRule
		{
			// Token: 0x0400902B RID: 36907
			TakeoverOrder,
			// Token: 0x0400902C RID: 36908
			WhitelistOrder,
			// Token: 0x0400902D RID: 36909
			OwnedLast,
			// Token: 0x0400902E RID: 36910
			OwnedFirst,
			// Token: 0x0400902F RID: 36911
			PriceLowToHigh,
			// Token: 0x04009030 RID: 36912
			PriceHighToLow,
			// Token: 0x04009031 RID: 36913
			Alphabetical,
			// Token: 0x04009032 RID: 36914
			ReverseAlphabetical,
			// Token: 0x04009033 RID: 36915
			FeaturedFirst,
			// Token: 0x04009034 RID: 36916
			LargestFirst,
			// Token: 0x04009035 RID: 36917
			Random,
			// Token: 0x04009036 RID: 36918
			FeaturedLast,
			// Token: 0x04009037 RID: 36919
			FakeItemsOrder,
			// Token: 0x04009038 RID: 36920
			FeaturingOrder
		}

		// Token: 0x02001990 RID: 6544
		public enum RuleMatchMode
		{
			// Token: 0x0400903A RID: 36922
			All,
			// Token: 0x0400903B RID: 36923
			Any
		}

		// Token: 0x02001991 RID: 6545
		public enum FilterRule
		{
			// Token: 0x0400903D RID: 36925
			TagInclude,
			// Token: 0x0400903E RID: 36926
			TagExclude,
			// Token: 0x0400903F RID: 36927
			OnlyFeatured,
			// Token: 0x04009040 RID: 36928
			ExcludeFeatured,
			// Token: 0x04009041 RID: 36929
			NeedTakeOver,
			// Token: 0x04009042 RID: 36930
			ItemShortName,
			// Token: 0x04009043 RID: 36931
			ExcludeOwned
		}

		// Token: 0x02001992 RID: 6546
		[Serializable]
		public class StoreFilterRule
		{
			// Token: 0x04009044 RID: 36932
			public bool enabled = true;

			// Token: 0x04009045 RID: 36933
			public UI_StoreItemGrid.FilterRule ruleType;

			// Token: 0x04009046 RID: 36934
			public List<string> tags = new List<string>();

			// Token: 0x04009047 RID: 36935
			public List<string> itemShortNames = new List<string>();
		}

		// Token: 0x02001993 RID: 6547
		[Serializable]
		public struct ItemSizeSettings
		{
			// Token: 0x17000E26 RID: 3622
			// (get) Token: 0x0600947B RID: 38011 RVA: 0x0034A7B8 File Offset: 0x003489B8
			public int GetItemID
			{
				get
				{
					if (!(this.Item != null))
					{
						return this.ItemID;
					}
					return this.Item.id;
				}
			}

			// Token: 0x04009048 RID: 36936
			public global::SteamInventoryItem Item;

			// Token: 0x04009049 RID: 36937
			public int ItemID;

			// Token: 0x0400904A RID: 36938
			[Range(1f, 12f)]
			public int SizeX;

			// Token: 0x0400904B RID: 36939
			[Range(1f, 5f)]
			public int SizeY;
		}
	}
}
