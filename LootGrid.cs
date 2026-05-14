using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001136 RID: 4406
public class LootGrid : MonoBehaviour
{
	// Token: 0x06006C03 RID: 27651 RVA: 0x0026DAEC File Offset: 0x0026BCEC
	public void CreateInventory(global::ItemContainerSource inventory, int? slots = null, int? offset = null)
	{
		foreach (global::ItemIcon itemIcon in this._icons)
		{
			UnityEngine.Object.Destroy(itemIcon.gameObject);
		}
		this._icons.Clear();
		this.Inventory = inventory;
		this.Count = (slots ?? this.Count);
		this.Offset = (offset ?? this.Offset);
		for (int i = 0; i < this.Count; i++)
		{
			global::ItemIcon component = UnityEngine.Object.Instantiate<GameObject>(this.ItemIconPrefab, base.transform).GetComponent<global::ItemIcon>();
			component.slot = this.Offset + i;
			component.emptySlotBackgroundSprite = (this.BackgroundImage ?? component.emptySlotBackgroundSprite);
			component.containerSource = inventory;
			this._icons.Add(component);
		}
	}

	// Token: 0x04006231 RID: 25137
	public int Container;

	// Token: 0x04006232 RID: 25138
	public int Offset;

	// Token: 0x04006233 RID: 25139
	public int Count = 1;

	// Token: 0x04006234 RID: 25140
	public GameObject ItemIconPrefab;

	// Token: 0x04006235 RID: 25141
	public Sprite BackgroundImage;

	// Token: 0x04006236 RID: 25142
	public global::ItemContainerSource Inventory;

	// Token: 0x04006237 RID: 25143
	private List<global::ItemIcon> _icons = new List<global::ItemIcon>();
}
