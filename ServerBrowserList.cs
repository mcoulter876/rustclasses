using System;
using Facepunch;
using UnityEngine;

// Token: 0x020011A1 RID: 4513
public class ServerBrowserList : global::ServerBrowserListBase, Facepunch.VirtualScroll.IDataSource, Facepunch.VirtualScroll.IVisualUpdate
{
	// Token: 0x06006CDD RID: 27869 RVA: 0x002703F4 File Offset: 0x0026E5F4
	public void OnVisualUpdate(int i, GameObject obj)
	{
	}

	// Token: 0x06006CDE RID: 27870 RVA: 0x002703F8 File Offset: 0x0026E5F8
	public int GetItemCount()
	{
		return 0;
	}

	// Token: 0x06006CDF RID: 27871 RVA: 0x002703FC File Offset: 0x0026E5FC
	public void SetItemData(int i, GameObject obj)
	{
	}

	// Token: 0x06006CE0 RID: 27872 RVA: 0x00270400 File Offset: 0x0026E600
	private void VisualUpdate(int i, GameObject obj)
	{
	}

	// Token: 0x06006CE1 RID: 27873 RVA: 0x00270404 File Offset: 0x0026E604
	private void VisualUpdateLegacy(int i, GameObject obj)
	{
	}

	// Token: 0x040064D4 RID: 25812
	public bool legacyUIDisplay = true;

	// Token: 0x040064D5 RID: 25813
	public bool UseOfficialServers;

	// Token: 0x040064D6 RID: 25814
	public Facepunch.VirtualScroll VirtualScroll;

	// Token: 0x040064D7 RID: 25815
	public global::FlexVirtualScroll VirtualScrollFlex;

	// Token: 0x040064D8 RID: 25816
	public bool prioritizePremiumServers;

	// Token: 0x040064D9 RID: 25817
	public global::ServerBrowserList.Rules[] rules;

	// Token: 0x040064DA RID: 25818
	public bool hideOfficialServers;

	// Token: 0x040064DB RID: 25819
	public bool excludeEmptyServersUsingQuery;

	// Token: 0x040064DC RID: 25820
	public bool alwaysIncludeEmptyServers;

	// Token: 0x040064DD RID: 25821
	public bool clampPlayerCountsToTrustedValues = true;

	// Token: 0x040064DE RID: 25822
	public bool replacePingWithTimeSinceLastPlayed;

	// Token: 0x040064DF RID: 25823
	private static string[] pingStrings = new string[]
	{
		".",
		"..",
		"..."
	};

	// Token: 0x040064E0 RID: 25824
	public global::ServerBrowserList.QueryType queryType;

	// Token: 0x040064E1 RID: 25825
	public static string VersionTag = "v" + 2621.ToString();

	// Token: 0x040064E2 RID: 25826
	public global::ServerBrowserList.ServerKeyvalues[] keyValues = new global::ServerBrowserList.ServerKeyvalues[0];

	// Token: 0x020011A2 RID: 4514
	[Serializable]
	public struct Rules
	{
		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06006CE4 RID: 27876 RVA: 0x00270478 File Offset: 0x0026E678
		// (set) Token: 0x06006CE5 RID: 27877 RVA: 0x00270480 File Offset: 0x0026E680
		public string CompressedTag { readonly get; set; }

		// Token: 0x040064E3 RID: 25827
		public string tag;

		// Token: 0x040064E5 RID: 25829
		public global::ServerBrowserList serverList;

		// Token: 0x040064E6 RID: 25830
		public bool keepInList;
	}

	// Token: 0x020011A3 RID: 4515
	public enum QueryType
	{
		// Token: 0x040064E8 RID: 25832
		RegularInternet,
		// Token: 0x040064E9 RID: 25833
		Friends,
		// Token: 0x040064EA RID: 25834
		History,
		// Token: 0x040064EB RID: 25835
		LAN,
		// Token: 0x040064EC RID: 25836
		Favourites,
		// Token: 0x040064ED RID: 25837
		None
	}

	// Token: 0x020011A4 RID: 4516
	[Serializable]
	public struct ServerKeyvalues
	{
		// Token: 0x040064EE RID: 25838
		public string key;

		// Token: 0x040064EF RID: 25839
		public string value;
	}
}
