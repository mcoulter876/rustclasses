using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001982 RID: 6530
	public class UI_Store : UI_Page
	{
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06009464 RID: 37988 RVA: 0x0034A3B8 File Offset: 0x003485B8
		// (set) Token: 0x06009465 RID: 37989 RVA: 0x0034A404 File Offset: 0x00348604
		public static Guid JourneyId
		{
			get
			{
				Guid result;
				if (Guid.TryParse(PlayerPrefs.GetString("journey_id", ""), out result))
				{
					return result;
				}
				Guid result2 = Guid.NewGuid();
				PlayerPrefs.SetString("journey_id", result2.ToString());
				PlayerPrefs.Save();
				return result2;
			}
			private set
			{
				PlayerPrefs.SetString("journey_id", value.ToString());
				PlayerPrefs.Save();
			}
		}

		// Token: 0x06009466 RID: 37990 RVA: 0x0034A424 File Offset: 0x00348624
		public void EnsureJourneyId()
		{
			Guid journeyId = UI_Store.JourneyId;
		}

		// Token: 0x06009467 RID: 37991 RVA: 0x0034A42C File Offset: 0x0034862C
		public void CreateNewJourneyId()
		{
			PlayerPrefs.DeleteKey("journey_id");
			PlayerPrefs.Save();
			this.EnsureJourneyId();
		}

		// Token: 0x06009468 RID: 37992 RVA: 0x0034A444 File Offset: 0x00348644
		private StoreSource ParseSource(string query)
		{
			StoreSource result = default(StoreSource);
			foreach (string text in query.Split('&', StringSplitOptions.None))
			{
				if (text.StartsWith("source_area="))
				{
					result.source_area = text.Substring(12);
				}
				else if (text.StartsWith("source="))
				{
					result.source = text.Substring(7);
				}
				else if (text.StartsWith("source_id="))
				{
					result.source_id = text.Substring(10);
				}
			}
			return result;
		}

		// Token: 0x04008FBD RID: 36797
		private const string JOURNEY_ID_KEY = "journey_id";

		// Token: 0x04008FBE RID: 36798
		public static UI_Store Instance;

		// Token: 0x04008FBF RID: 36799
		[SerializeField]
		private List<UI_Store.StoreTab> tabs;

		// Token: 0x04008FC0 RID: 36800
		[SerializeField]
		private global::SteamDLCItem[] dlcItems;

		// Token: 0x04008FC1 RID: 36801
		[SerializeField]
		private UI_StoreLimitedItemModal weeklySkinModal;

		// Token: 0x04008FC2 RID: 36802
		[SerializeField]
		private UI_StoreCart cart;

		// Token: 0x04008FC3 RID: 36803
		[SerializeField]
		private RectTransform pageOverlayParent;

		// Token: 0x04008FC4 RID: 36804
		[SerializeField]
		private GameObject loadingOverlay;

		// Token: 0x04008FC5 RID: 36805
		[SerializeField]
		private GameObject noConnectionOverlay;

		// Token: 0x04008FC6 RID: 36806
		public UI_StoreTakeover Takeovers;

		// Token: 0x04008FC7 RID: 36807
		public UI_StoreCheckoutResultPage checkoutResultPagePrefab;

		// Token: 0x04008FC8 RID: 36808
		[SerializeField]
		private GameObject newHeaderButtonTag;

		// Token: 0x04008FC9 RID: 36809
		public static int CurrentWeekID;

		// Token: 0x04008FCA RID: 36810
		private const string CART_KEY = "STORE_CART_ITEMS";

		// Token: 0x04008FCB RID: 36811
		[Header("Search")]
		[SerializeField]
		private UI_StoreItemGrid searchGrid;

		// Token: 0x04008FCC RID: 36812
		[SerializeField]
		private RustText searchSubtitleText;

		// Token: 0x02001983 RID: 6531
		[Serializable]
		private class StoreTab
		{
			// Token: 0x04008FCD RID: 36813
			public string name;

			// Token: 0x04008FCE RID: 36814
			public RustButton button;

			// Token: 0x04008FCF RID: 36815
			public UI_StoreTabBase page;
		}
	}
}
