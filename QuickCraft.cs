using System;
using UnityEngine;

// Token: 0x02001140 RID: 4416
public class QuickCraft : SingletonComponent<global::QuickCraft>, global::IInventoryChanged
{
	// Token: 0x04006283 RID: 25219
	public global::GameObjectRef craftButton;

	// Token: 0x04006284 RID: 25220
	public GameObject empty;

	// Token: 0x04006285 RID: 25221
	public Sprite FavouriteOnSprite;

	// Token: 0x04006286 RID: 25222
	public Sprite FavouriteOffSprite;

	// Token: 0x04006287 RID: 25223
	public Color FavouriteOnColor;

	// Token: 0x04006288 RID: 25224
	public Color FavouriteOffColor;
}
