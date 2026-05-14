using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000C70 RID: 3184
public class ItemManager
{
	// Token: 0x06005C38 RID: 23608 RVA: 0x0020A2D0 File Offset: 0x002084D0
	public static void InvalidateWorkshopSkinCache()
	{
		if (global::ItemManager.itemList == null)
		{
			return;
		}
		foreach (global::ItemDefinition itemDefinition in global::ItemManager.itemList)
		{
			itemDefinition.InvalidateWorkshopSkinCache();
		}
	}

	// Token: 0x06005C39 RID: 23609 RVA: 0x0020A328 File Offset: 0x00208528
	public static void Initialize()
	{
		if (global::ItemManager.itemList != null)
		{
			return;
		}
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		GameObject[] array = FileSystem.LoadAllFromBundle<GameObject>("items.preload.bundle", "l:ItemDefinition");
		if (array.Length == 0)
		{
			throw new Exception("items.preload.bundle has no items!");
		}
		if (stopwatch.Elapsed.TotalSeconds > 1.0)
		{
			UnityEngine.Debug.Log("Loading Items Took: " + (stopwatch.Elapsed.TotalMilliseconds / 1000.0).ToString() + " seconds");
		}
		List<global::ItemDefinition> list = (from x in array
		select x.GetComponent<global::ItemDefinition>() into x
		where x != null
		select x).ToList<global::ItemDefinition>();
		List<global::ItemBlueprint> list2 = (from x in array
		select x.GetComponent<global::ItemBlueprint>() into x
		where x != null && x.userCraftable
		select x).ToList<global::ItemBlueprint>();
		Dictionary<int, global::ItemDefinition> dictionary = new Dictionary<int, global::ItemDefinition>();
		Dictionary<string, global::ItemDefinition> dictionary2 = new Dictionary<string, global::ItemDefinition>(StringComparer.OrdinalIgnoreCase);
		foreach (global::ItemDefinition itemDefinition in list)
		{
			itemDefinition.Initialize(list);
			if (dictionary.ContainsKey(itemDefinition.itemid))
			{
				global::ItemDefinition itemDefinition2 = dictionary[itemDefinition.itemid];
				UnityEngine.Debug.LogWarning(string.Concat(new string[]
				{
					"Item ID duplicate ",
					itemDefinition.itemid.ToString(),
					" (",
					itemDefinition.name,
					") - have you given your items unique shortnames?"
				}), itemDefinition.gameObject);
				UnityEngine.Debug.LogWarning("Other item is " + itemDefinition2.name, itemDefinition2);
			}
			else if (string.IsNullOrEmpty(itemDefinition.shortname))
			{
				UnityEngine.Debug.LogWarning(string.Format("{0} has a null short name! id: {1} {2}", itemDefinition, itemDefinition.itemid, itemDefinition.displayName.english));
			}
			else
			{
				dictionary.Add(itemDefinition.itemid, itemDefinition);
				dictionary2.Add(itemDefinition.shortname, itemDefinition);
			}
		}
		stopwatch.Stop();
		if (stopwatch.Elapsed.TotalSeconds > 1.0)
		{
			UnityEngine.Debug.Log(string.Concat(new string[]
			{
				"Building Items Took: ",
				(stopwatch.Elapsed.TotalMilliseconds / 1000.0).ToString(),
				" seconds / Items: ",
				list.Count.ToString(),
				" / Blueprints: ",
				list2.Count.ToString()
			}));
		}
		global::ItemManager.defaultBlueprints = (from x in list2
		where !x.NeedsSteamItem && !x.NeedsSteamDLC && x.defaultBlueprint
		select x.targetItem.itemid).ToArray<int>();
		global::ItemManager.itemList = list;
		global::ItemManager.bpList = list2;
		global::ItemManager.itemDictionary = dictionary;
		global::ItemManager.itemDictionaryByName = dictionary2;
		global::ItemManager.blueprintBaseDef = global::ItemManager.FindItemDefinition("blueprintbase");
		foreach (global::ItemDefinition itemDefinition3 in global::ItemManager.itemList)
		{
			if (itemDefinition3 != null && itemDefinition3.isRedirectOf != null)
			{
				List<global::ItemDefinition> list3;
				if (!global::ItemManager.redirectPerItem.TryGetValue(itemDefinition3.isRedirectOf, out list3))
				{
					list3 = new List<global::ItemDefinition>();
					global::ItemManager.redirectPerItem[itemDefinition3.isRedirectOf] = list3;
				}
				list3.Add(itemDefinition3);
			}
		}
	}

	// Token: 0x06005C3A RID: 23610 RVA: 0x0020A724 File Offset: 0x00208924
	public static global::Item CreateByName(string strName, int iAmount = 1, ulong skin = 0UL)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.itemList.Find((global::ItemDefinition x) => x.shortname == strName);
		if (itemDefinition == null)
		{
			return null;
		}
		return global::ItemManager.CreateByItemID(itemDefinition.itemid, iAmount, skin);
	}

	// Token: 0x06005C3B RID: 23611 RVA: 0x0020A770 File Offset: 0x00208970
	public static global::Item CreateByPartialName(string strName, int iAmount = 1, ulong skin = 0UL)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindDefinitionByPartialName(strName);
		if (itemDefinition == null)
		{
			return null;
		}
		return global::ItemManager.CreateByItemID(itemDefinition.itemid, iAmount, skin);
	}

	// Token: 0x06005C3C RID: 23612 RVA: 0x0020A79C File Offset: 0x0020899C
	public static global::ItemDefinition FindDefinitionByPartialName(string strName)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.itemList.Find((global::ItemDefinition x) => x.shortname == strName);
		if (itemDefinition == null)
		{
			itemDefinition = global::ItemManager.itemList.Find((global::ItemDefinition x) => x.shortname.Contains(strName, CompareOptions.IgnoreCase));
		}
		return itemDefinition;
	}

	// Token: 0x06005C3D RID: 23613 RVA: 0x0020A7F0 File Offset: 0x002089F0
	public static global::Item CreateByItemID(int itemID, int iAmount = 1, ulong skin = 0UL)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemID);
		if (itemDefinition == null)
		{
			return null;
		}
		return global::ItemManager.Create(itemDefinition, iAmount, skin, true);
	}

	// Token: 0x06005C3E RID: 23614 RVA: 0x0020A818 File Offset: 0x00208A18
	public static global::Item Create(global::ItemDefinition template, int iAmount = 1, ulong skin = 0UL, bool isServerSide = true)
	{
		UnityEngine.Debug.Assert(isServerSide, "Tried to create client item on server!");
		global::ItemManager.TrySkinChangeItem(ref template, ref skin);
		if (template == null)
		{
			UnityEngine.Debug.LogWarning("Creating invalid/missing item!");
			return null;
		}
		if (iAmount <= 0)
		{
			UnityEngine.Debug.LogError("Creating item with less than 1 amount! (" + template.displayName.english + ")");
			return null;
		}
		global::Item item = (global::ItemManager.EnablePooling && isServerSide) ? Pool.Get<global::Item>() : new global::Item();
		item.isServer = isServerSide;
		item.info = template;
		item.amount = iAmount;
		item.skin = skin;
		item.Initialize(template);
		global::RustLog.Log<string, global::Item>(global::RustLog.EntryType.Item, 1, null, "Created <color={0}>{1}</color>", item.isServer ? "yellow" : "cyan", item);
		return item;
	}

	// Token: 0x06005C3F RID: 23615 RVA: 0x0020A8D0 File Offset: 0x00208AD0
	private static void TrySkinChangeItem(ref global::ItemDefinition template, ref ulong skinId)
	{
		if (skinId == 0UL)
		{
			return;
		}
		global::ItemSkinDirectory.Skin skin = global::ItemSkinDirectory.FindByInventoryDefinitionId((int)skinId);
		if (skin.id == 0)
		{
			return;
		}
		global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
		if (itemSkin == null)
		{
			return;
		}
		if (itemSkin.Redirect == null)
		{
			return;
		}
		template = itemSkin.Redirect;
		skinId = 0UL;
	}

	// Token: 0x06005C40 RID: 23616 RVA: 0x0020A928 File Offset: 0x00208B28
	public static global::Item Load(ProtoBuf.Item load, global::Item created, bool isServer)
	{
		if (created == null)
		{
			created = ((global::ItemManager.EnablePooling && isServer) ? Pool.Get<global::Item>() : new global::Item());
		}
		created.isServer = isServer;
		created.Load(load);
		if (created.info == null)
		{
			UnityEngine.Debug.LogWarning("Item loading failed - item is invalid");
			return null;
		}
		if (created.info == global::ItemManager.blueprintBaseDef && created.blueprintTargetDef == null)
		{
			UnityEngine.Debug.LogWarning("Blueprint item loading failed - invalid item target");
			return null;
		}
		global::RustLog.Log<string, global::Item>(global::RustLog.EntryType.Item, 1, null, "Loaded <color={0}>{1}</color>", created.isServer ? "yellow" : "cyan", created);
		return created;
	}

	// Token: 0x06005C41 RID: 23617 RVA: 0x0020A9C8 File Offset: 0x00208BC8
	public static global::ItemDefinition FindItemDefinition(int itemID)
	{
		global::ItemManager.Initialize();
		return global::ItemManager.itemDictionary.GetValueOrDefault(itemID, null);
	}

	// Token: 0x06005C42 RID: 23618 RVA: 0x0020A9DC File Offset: 0x00208BDC
	public static global::ItemDefinition FindItemDefinition(string shortName)
	{
		global::ItemManager.Initialize();
		return global::ItemManager.itemDictionaryByName.GetValueOrDefault(shortName, null);
	}

	// Token: 0x06005C43 RID: 23619 RVA: 0x0020A9F0 File Offset: 0x00208BF0
	public static global::ItemBlueprint FindBlueprint(global::ItemDefinition item)
	{
		return item.GetComponent<global::ItemBlueprint>();
	}

	// Token: 0x06005C44 RID: 23620 RVA: 0x0020A9F8 File Offset: 0x00208BF8
	public static List<global::ItemDefinition> GetItemDefinitions()
	{
		global::ItemManager.Initialize();
		return global::ItemManager.itemList;
	}

	// Token: 0x06005C45 RID: 23621 RVA: 0x0020AA04 File Offset: 0x00208C04
	public static List<global::ItemBlueprint> GetBlueprints()
	{
		global::ItemManager.Initialize();
		return global::ItemManager.bpList;
	}

	// Token: 0x06005C46 RID: 23622 RVA: 0x0020AA10 File Offset: 0x00208C10
	public static void DoRemoves(bool force = false)
	{
		using (TimeWarning.New("DoRemoves", 0))
		{
			float time = Time.time;
			for (int i = 0; i < global::ItemManager.ItemRemoves.Count; i++)
			{
				if (force || global::ItemManager.ItemRemoves[i].time <= time)
				{
					global::Item item = global::ItemManager.ItemRemoves[i].item;
					global::ItemManager.ItemRemoves.RemoveAt(i--);
					global::RustLog.Log<string, global::Item>(global::RustLog.EntryType.Item, 1, null, "Removing <color={0}>{1}</color>", item.isServer ? "yellow" : "cyan", item);
					item.DoRemove();
					if (global::ItemManager.EnablePooling)
					{
						Pool.Free<global::Item>(ref item);
					}
				}
			}
		}
	}

	// Token: 0x06005C47 RID: 23623 RVA: 0x0020AACC File Offset: 0x00208CCC
	public static void Heartbeat()
	{
		global::ItemManager.DoRemoves(false);
	}

	// Token: 0x06005C48 RID: 23624 RVA: 0x0020AAD4 File Offset: 0x00208CD4
	public static void RemoveItem(global::Item item, float fTime = 0f)
	{
		global::RustLog.Log<string, global::Item>(global::RustLog.EntryType.Item, 2, null, "Scheduled removal of <color={0}>{1}</color>", item.isServer ? "yellow" : "cyan", item);
		global::ItemManager.ItemRemove item2 = default(global::ItemManager.ItemRemove);
		item2.item = item;
		item2.time = Time.time + fTime;
		global::ItemManager.ItemRemoves.Add(item2);
	}

	// Token: 0x06005C49 RID: 23625 RVA: 0x0020AB2C File Offset: 0x00208D2C
	public static IEnumerable<global::Item> GetAllItems()
	{
		Queue<global::Item> buffer = new Queue<global::Item>();
		HashSet<global::Item> bufferHash = new HashSet<global::Item>();
		foreach (global::Item item in global::ItemManager.GetAllItemsInternal())
		{
			if (item != null)
			{
				yield return item;
				if (item.contents != null)
				{
					bufferHash.Clear();
					buffer.Enqueue(item);
					global::Item item2;
					while (buffer.TryDequeue(out item2))
					{
						global::ItemContainer contents = item2.contents;
						if (((contents != null) ? contents.itemList : null) != null)
						{
							foreach (global::Item child in item2.contents.itemList)
							{
								yield return child;
								if (bufferHash.Add(child))
								{
									buffer.Enqueue(child);
								}
								child = null;
							}
							List<global::Item>.Enumerator enumerator2 = default(List<global::Item>.Enumerator);
						}
					}
					item = null;
				}
			}
		}
		IEnumerator<global::Item> enumerator = null;
		yield break;
		yield break;
	}

	// Token: 0x06005C4A RID: 23626 RVA: 0x0020AB38 File Offset: 0x00208D38
	private static IEnumerable<global::Item> GetAllItemsInternal()
	{
		List<global::ItemContainer> buffer = new List<global::ItemContainer>();
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
		{
			global::IInventoryProvider inventoryProvider = baseNetworkable as global::IInventoryProvider;
			if (inventoryProvider != null)
			{
				buffer.Clear();
				inventoryProvider.GetAllInventories(buffer);
				foreach (global::ItemContainer itemContainer in buffer)
				{
					foreach (global::Item item in itemContainer.itemList)
					{
						yield return item;
					}
					List<global::Item>.Enumerator enumerator3 = default(List<global::Item>.Enumerator);
				}
				List<global::ItemContainer>.Enumerator enumerator2 = default(List<global::ItemContainer>.Enumerator);
			}
			else
			{
				global::DroppedItem droppedItem = baseNetworkable as global::DroppedItem;
				if (droppedItem != null)
				{
					yield return droppedItem.item;
				}
			}
		}
		BufferList<global::BaseNetworkable>.Enumerator enumerator = default(BufferList<global::BaseNetworkable>.Enumerator);
		yield break;
		yield break;
	}

	// Token: 0x04004A9D RID: 19101
	[ServerVar]
	public static bool EnablePooling = true;

	// Token: 0x04004A9E RID: 19102
	public static List<global::ItemDefinition> itemList;

	// Token: 0x04004A9F RID: 19103
	public static Dictionary<int, global::ItemDefinition> itemDictionary;

	// Token: 0x04004AA0 RID: 19104
	public static Dictionary<string, global::ItemDefinition> itemDictionaryByName;

	// Token: 0x04004AA1 RID: 19105
	public static List<global::ItemBlueprint> bpList;

	// Token: 0x04004AA2 RID: 19106
	public static int[] defaultBlueprints;

	// Token: 0x04004AA3 RID: 19107
	public static global::ItemDefinition blueprintBaseDef;

	// Token: 0x04004AA4 RID: 19108
	public static Dictionary<global::ItemDefinition, List<global::ItemDefinition>> redirectPerItem = new Dictionary<global::ItemDefinition, List<global::ItemDefinition>>();

	// Token: 0x04004AA5 RID: 19109
	private static List<global::ItemManager.ItemRemove> ItemRemoves = new List<global::ItemManager.ItemRemove>();

	// Token: 0x02000C71 RID: 3185
	private struct ItemRemove
	{
		// Token: 0x04004AA6 RID: 19110
		public global::Item item;

		// Token: 0x04004AA7 RID: 19111
		public float time;
	}
}
