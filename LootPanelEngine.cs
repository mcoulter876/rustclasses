using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001127 RID: 4391
public class LootPanelEngine : global::LootPanel
{
	// Token: 0x040061E4 RID: 25060
	[SerializeField]
	private Image engineImage;

	// Token: 0x040061E5 RID: 25061
	[SerializeField]
	private global::ItemIcon[] icons;

	// Token: 0x040061E6 RID: 25062
	[SerializeField]
	private GameObject warning;

	// Token: 0x040061E7 RID: 25063
	[SerializeField]
	private RustText hp;

	// Token: 0x040061E8 RID: 25064
	[SerializeField]
	private RustText power;

	// Token: 0x040061E9 RID: 25065
	[SerializeField]
	private RustText acceleration;

	// Token: 0x040061EA RID: 25066
	[SerializeField]
	private RustText topSpeed;

	// Token: 0x040061EB RID: 25067
	[SerializeField]
	private RustText fuelEconomy;
}
