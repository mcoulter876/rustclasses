using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001971 RID: 6513
	public class UI_Settings : UI_Page
	{
		// Token: 0x04008F73 RID: 36723
		[SerializeField]
		private List<UI_Settings.SettingTab> tabs;

		// Token: 0x04008F74 RID: 36724
		[SerializeField]
		private global::UI_SearchBar searchBar;

		// Token: 0x04008F75 RID: 36725
		[SerializeField]
		[Space]
		private GameObject gestureGroup;

		// Token: 0x04008F76 RID: 36726
		[SerializeField]
		private CanvasGroup tooltipGroup;

		// Token: 0x04008F77 RID: 36727
		[SerializeField]
		private RustText tooltipNameText;

		// Token: 0x04008F78 RID: 36728
		[SerializeField]
		private RustText tooltipDescText;

		// Token: 0x04008F79 RID: 36729
		[SerializeField]
		private CanvasGroup tooltipImageGroup;

		// Token: 0x04008F7A RID: 36730
		[SerializeField]
		private CoverImage tooltipImage;

		// Token: 0x04008F7B RID: 36731
		[SerializeField]
		private CoverVideo tooltipVideo;

		// Token: 0x04008F7C RID: 36732
		[Space]
		[SerializeField]
		private ScrollRect scrollRect;

		// Token: 0x04008F7D RID: 36733
		[SerializeField]
		private CanvasGroup scrollbar;

		// Token: 0x04008F7E RID: 36734
		[SerializeField]
		private RectMask2D mask;

		// Token: 0x04008F7F RID: 36735
		[SerializeField]
		private UI_Popup safeModePopupPrefab;

		// Token: 0x04008F80 RID: 36736
		[SerializeField]
		private UI_SettingsGestureWheel gestureWheel;

		// Token: 0x04008F81 RID: 36737
		[SerializeField]
		private GameObject previewCrosshair;

		// Token: 0x04008F82 RID: 36738
		[SerializeField]
		private UI_Popup_CrosshairImportExport crosshairImportPopupPrefab;

		// Token: 0x04008F83 RID: 36739
		[SerializeField]
		private UI_Popup_CrosshairImportExport crosshairExportPopupPrefab;

		// Token: 0x02001972 RID: 6514
		[Serializable]
		private class SettingTab
		{
			// Token: 0x17000E1D RID: 3613
			// (get) Token: 0x0600944A RID: 37962 RVA: 0x0034A140 File Offset: 0x00348340
			public RustButton button
			{
				get
				{
					return this.tabButton.button;
				}
			}

			// Token: 0x17000E1E RID: 3614
			// (get) Token: 0x0600944B RID: 37963 RVA: 0x0034A150 File Offset: 0x00348350
			public CanvasGroup canvasGroup
			{
				get
				{
					return this.tabButton.canvasGroup;
				}
			}

			// Token: 0x04008F84 RID: 36740
			public string name;

			// Token: 0x04008F85 RID: 36741
			public UI_SettingsTabButton tabButton;

			// Token: 0x04008F86 RID: 36742
			public GameObject content;

			// Token: 0x04008F87 RID: 36743
			[ReadOnly]
			public List<UI_Settings.SettingEntry> settings;
		}

		// Token: 0x02001973 RID: 6515
		private class SettingEntry
		{
			// Token: 0x17000E1F RID: 3615
			// (get) Token: 0x0600944D RID: 37965 RVA: 0x0034A168 File Offset: 0x00348368
			public GameObject gameObject
			{
				get
				{
					UI_SettingsTweakBase ui_SettingsTweakBase = this.tweakUIBase;
					if (ui_SettingsTweakBase == null)
					{
						return null;
					}
					return ui_SettingsTweakBase.gameObject;
				}
			}

			// Token: 0x17000E20 RID: 3616
			// (get) Token: 0x0600944E RID: 37966 RVA: 0x0034A17C File Offset: 0x0034837C
			public CanvasGroup canvasGroup
			{
				get
				{
					if (this._canvasGroup == null)
					{
						this._canvasGroup = this.gameObject.GetComponent<CanvasGroup>();
					}
					return this._canvasGroup;
				}
			}

			// Token: 0x17000E21 RID: 3617
			// (get) Token: 0x0600944F RID: 37967 RVA: 0x0034A1A4 File Offset: 0x003483A4
			public RustText labelText
			{
				get
				{
					if (this._labelText == null)
					{
						this._labelText = this.gameObject.GetComponentInChildren<RustText>();
					}
					return this._labelText;
				}
			}

			// Token: 0x17000E22 RID: 3618
			// (get) Token: 0x06009450 RID: 37968 RVA: 0x0034A1CC File Offset: 0x003483CC
			public RustButton button
			{
				get
				{
					if (this._button == null)
					{
						this._button = this.gameObject.GetComponent<RustButton>();
					}
					return this._button;
				}
			}

			// Token: 0x06009451 RID: 37969 RVA: 0x0034A1F4 File Offset: 0x003483F4
			public SettingEntry(string convarName, UI_SettingsTweakBase tweakUIBase)
			{
				this.convarName = convarName;
				this.tweakUIBase = tweakUIBase;
			}

			// Token: 0x06009452 RID: 37970 RVA: 0x0034A20C File Offset: 0x0034840C
			public string GetSettingName()
			{
				return Translate.Get(this.nameToken, null, false);
			}

			// Token: 0x06009453 RID: 37971 RVA: 0x0034A21C File Offset: 0x0034841C
			public string GetTooltip()
			{
				return Translate.Get(this.tweakUIBase.tooltip.token, null, false);
			}

			// Token: 0x06009454 RID: 37972 RVA: 0x0034A238 File Offset: 0x00348438
			public void BuildSearchIndex()
			{
				this.searchIndex = string.Join(" ", new string[]
				{
					this.GetSettingName(),
					this.GetTooltip()
				});
			}

			// Token: 0x06009455 RID: 37973 RVA: 0x0034A264 File Offset: 0x00348464
			public bool Matches(string query)
			{
				if (string.IsNullOrWhiteSpace(query))
				{
					return false;
				}
				foreach (string text in query.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries))
				{
					int startIndex = 0;
					for (;;)
					{
						int num = this.searchIndex.IndexOf(text, startIndex, StringComparison.OrdinalIgnoreCase);
						if (num < 0)
						{
							break;
						}
						if (!RustText.IsInsideTag(this.searchIndex, num))
						{
							return true;
						}
						startIndex = num + text.Length;
					}
				}
				return false;
			}

			// Token: 0x04008F88 RID: 36744
			[NonSerialized]
			public UI_Settings.SettingTab ownerTab;

			// Token: 0x04008F89 RID: 36745
			public string convarName;

			// Token: 0x04008F8A RID: 36746
			public string nameToken;

			// Token: 0x04008F8B RID: 36747
			public UI_SettingsTweakBase tweakUIBase;

			// Token: 0x04008F8C RID: 36748
			private CanvasGroup _canvasGroup;

			// Token: 0x04008F8D RID: 36749
			private RustText _labelText;

			// Token: 0x04008F8E RID: 36750
			private RustButton _button;

			// Token: 0x04008F8F RID: 36751
			private string searchIndex;
		}
	}
}
