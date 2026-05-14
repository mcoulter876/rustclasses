using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001103 RID: 4355
public class ChickenCoopStatusWidget : MonoBehaviour
{
	// Token: 0x04006133 RID: 24883
	public RustText HatchTime;

	// Token: 0x04006134 RID: 24884
	public Image HatchProgressBar;

	// Token: 0x04006135 RID: 24885
	public GameObject HatchingRoot;

	// Token: 0x04006136 RID: 24886
	public GameObject AliveRoot;

	// Token: 0x04006137 RID: 24887
	public RustText NameText;

	// Token: 0x04006138 RID: 24888
	public global::ChickenCoopStatusNeedWidget HungerWidget;

	// Token: 0x04006139 RID: 24889
	public global::ChickenCoopStatusNeedWidget ThirstWidget;

	// Token: 0x0400613A RID: 24890
	public global::ChickenCoopStatusNeedWidget LoveWidget;

	// Token: 0x0400613B RID: 24891
	public global::ChickenCoopStatusNeedWidget SunlightWidget;

	// Token: 0x0400613C RID: 24892
	public GameObject HappyFace;

	// Token: 0x0400613D RID: 24893
	public GameObject NeutralFace;

	// Token: 0x0400613E RID: 24894
	public GameObject SadFace;

	// Token: 0x0400613F RID: 24895
	public TMP_InputField NameInput;

	// Token: 0x04006140 RID: 24896
	public GameObject NameEditRoot;

	// Token: 0x04006141 RID: 24897
	public bool IsLootPanel;
}
