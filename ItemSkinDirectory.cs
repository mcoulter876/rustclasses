using System;
using Facepunch;
using UnityEngine;

// Token: 0x02000FC5 RID: 4037
public class ItemSkinDirectory : ScriptableObject
{
	// Token: 0x17000843 RID: 2115
	// (get) Token: 0x06006982 RID: 27010 RVA: 0x00266948 File Offset: 0x00264B48
	public static global::ItemSkinDirectory Instance
	{
		get
		{
			if (global::ItemSkinDirectory._Instance == null)
			{
				global::ItemSkinDirectory._Instance = FileSystem.Load<global::ItemSkinDirectory>("assets/skins.asset", true);
				if (global::ItemSkinDirectory._Instance == null)
				{
					throw new Exception("Couldn't load assets/skins.asset");
				}
				if (global::ItemSkinDirectory._Instance.skins == null || global::ItemSkinDirectory._Instance.skins.Length == 0)
				{
					throw new Exception("Loaded assets/skins.asset but something is wrong");
				}
			}
			return global::ItemSkinDirectory._Instance;
		}
	}

	// Token: 0x06006983 RID: 27011 RVA: 0x002669B4 File Offset: 0x00264BB4
	public static global::ItemSkinDirectory.Skin[] ForItem(global::ItemDefinition item)
	{
		global::ItemSkinDirectory.Skin[] result;
		using (PooledList<global::ItemSkinDirectory.Skin> pooledList = Pool.Get<PooledList<global::ItemSkinDirectory.Skin>>())
		{
			for (int i = 0; i < global::ItemSkinDirectory.Instance.skins.Length; i++)
			{
				global::ItemSkinDirectory.Skin skin = global::ItemSkinDirectory.Instance.skins[i];
				if (skin.isSkin && skin.itemid == item.itemid)
				{
					pooledList.Add(skin);
				}
			}
			result = pooledList.ToArray();
		}
		return result;
	}

	// Token: 0x06006984 RID: 27012 RVA: 0x00266A30 File Offset: 0x00264C30
	public static global::ItemSkinDirectory.Skin FindByInventoryDefinitionId(int id)
	{
		for (int i = 0; i < global::ItemSkinDirectory.Instance.skins.Length; i++)
		{
			global::ItemSkinDirectory.Skin skin = global::ItemSkinDirectory.Instance.skins[i];
			if (skin.id == id)
			{
				return skin;
			}
		}
		return default(global::ItemSkinDirectory.Skin);
	}

	// Token: 0x06006985 RID: 27013 RVA: 0x00266A7C File Offset: 0x00264C7C
	public static bool TryGetItemFromDefinitionID(int id, out global::ItemDefinition result)
	{
		result = null;
		global::ItemSkinDirectory.Skin skin = global::ItemSkinDirectory.FindByInventoryDefinitionId(id);
		if (skin.invItem != null)
		{
			result = skin.invItem.itemDefinition;
			global::ItemSkin itemSkin = skin.invItem as global::ItemSkin;
			if (itemSkin != null && itemSkin.Redirect != null)
			{
				result = itemSkin.Redirect;
			}
		}
		return result != null;
	}

	// Token: 0x0400598A RID: 22922
	private static global::ItemSkinDirectory _Instance;

	// Token: 0x0400598B RID: 22923
	public global::ItemSkinDirectory.Skin[] skins;

	// Token: 0x02000FC6 RID: 4038
	[Serializable]
	public struct Skin
	{
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06006987 RID: 27015 RVA: 0x00266AE8 File Offset: 0x00264CE8
		public global::SteamInventoryItem invItem
		{
			get
			{
				if (this._invItem == null && !string.IsNullOrEmpty(this.name))
				{
					this._invItem = FileSystem.Load<global::SteamInventoryItem>(this.name, true);
				}
				return this._invItem;
			}
		}

		// Token: 0x0400598C RID: 22924
		public int id;

		// Token: 0x0400598D RID: 22925
		public int itemid;

		// Token: 0x0400598E RID: 22926
		public string name;

		// Token: 0x0400598F RID: 22927
		public bool isSkin;

		// Token: 0x04005990 RID: 22928
		private global::SteamInventoryItem _invItem;
	}
}
