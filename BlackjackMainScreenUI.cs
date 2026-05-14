using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001073 RID: 4211
public class BlackjackMainScreenUI : FacepunchBehaviour
{
	// Token: 0x04005CEB RID: 23787
	[SerializeField]
	private CanvasGroup inGameDisplay;

	// Token: 0x04005CEC RID: 23788
	[SerializeField]
	private CanvasGroup notInGameDisplay;

	// Token: 0x04005CED RID: 23789
	[SerializeField]
	private Sprite faceNeutral;

	// Token: 0x04005CEE RID: 23790
	[SerializeField]
	private Sprite faceShocked;

	// Token: 0x04005CEF RID: 23791
	[SerializeField]
	private Sprite faceSad;

	// Token: 0x04005CF0 RID: 23792
	[SerializeField]
	private Sprite faceCool;

	// Token: 0x04005CF1 RID: 23793
	[SerializeField]
	private Sprite faceHappy;

	// Token: 0x04005CF2 RID: 23794
	[SerializeField]
	private Sprite faceLove;

	// Token: 0x04005CF3 RID: 23795
	[SerializeField]
	private Image faceInGame;

	// Token: 0x04005CF4 RID: 23796
	[SerializeField]
	private Image faceNotInGame;

	// Token: 0x04005CF5 RID: 23797
	[SerializeField]
	private Sprite[] faceNeutralVariants;

	// Token: 0x04005CF6 RID: 23798
	[SerializeField]
	private Sprite[] faceHalloweenVariants;

	// Token: 0x04005CF7 RID: 23799
	[SerializeField]
	private RustText cardCountText;

	// Token: 0x04005CF8 RID: 23800
	[SerializeField]
	private RustText payoutText;

	// Token: 0x04005CF9 RID: 23801
	[SerializeField]
	private RustText insuranceText;

	// Token: 0x04005CFA RID: 23802
	[SerializeField]
	private CanvasGroup placeBetsCanvas;

	// Token: 0x04005CFB RID: 23803
	[SerializeField]
	private HorizontalLayoutGroup cardsLayout;

	// Token: 0x04005CFC RID: 23804
	[SerializeField]
	private global::BlackjackScreenCardUI[] cards;

	// Token: 0x04005CFD RID: 23805
	[SerializeField]
	private Translate.Phrase phraseBust;
}
