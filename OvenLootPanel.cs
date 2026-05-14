using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200113A RID: 4410
public class OvenLootPanel : MonoBehaviour
{
	// Token: 0x04006250 RID: 25168
	public GameObject controlsOn;

	// Token: 0x04006251 RID: 25169
	public GameObject controlsOff;

	// Token: 0x04006252 RID: 25170
	public Image TitleBackground;

	// Token: 0x04006253 RID: 25171
	public RustText TitleText;

	// Token: 0x04006254 RID: 25172
	public Color AlertBackgroundColor;

	// Token: 0x04006255 RID: 25173
	public Color AlertTextColor;

	// Token: 0x04006256 RID: 25174
	public Color OffBackgroundColor;

	// Token: 0x04006257 RID: 25175
	public Color OffTextColor;

	// Token: 0x04006258 RID: 25176
	public Color OnBackgroundColor;

	// Token: 0x04006259 RID: 25177
	public Color OnTextColor;

	// Token: 0x0400625A RID: 25178
	private Translate.Phrase OffPhrase = new Translate.Phrase("off", "off");

	// Token: 0x0400625B RID: 25179
	private Translate.Phrase OnPhrase = new Translate.Phrase("on", "on");

	// Token: 0x0400625C RID: 25180
	private Translate.Phrase NoFuelPhrase = new Translate.Phrase("no_fuel", "No Fuel");

	// Token: 0x0400625D RID: 25181
	public GameObject FuelRowPrefab;

	// Token: 0x0400625E RID: 25182
	public GameObject MaterialRowPrefab;

	// Token: 0x0400625F RID: 25183
	public GameObject ItemRowPrefab;

	// Token: 0x04006260 RID: 25184
	public Sprite IconBackground_Wood;

	// Token: 0x04006261 RID: 25185
	public Sprite IconBackGround_Input;

	// Token: 0x04006262 RID: 25186
	public global::LootGrid LootGrid_Wood;

	// Token: 0x04006263 RID: 25187
	public global::LootGrid LootGrid_Input;

	// Token: 0x04006264 RID: 25188
	public global::LootGrid LootGrid_Output;

	// Token: 0x04006265 RID: 25189
	public GameObject Contents;

	// Token: 0x04006266 RID: 25190
	public GameObject[] ElectricDisableRoots = new GameObject[0];
}
