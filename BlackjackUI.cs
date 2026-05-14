using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001077 RID: 4215
public class BlackjackUI : MonoBehaviour
{
	// Token: 0x04005D24 RID: 23844
	[SerializeField]
	private Image[] playerCardImages;

	// Token: 0x04005D25 RID: 23845
	[SerializeField]
	private Image[] dealerCardImages;

	// Token: 0x04005D26 RID: 23846
	[SerializeField]
	private Image[] splitCardImages;

	// Token: 0x04005D27 RID: 23847
	[SerializeField]
	private Image[] playerCardBackings;

	// Token: 0x04005D28 RID: 23848
	[SerializeField]
	private Image[] dealerCardBackings;

	// Token: 0x04005D29 RID: 23849
	[SerializeField]
	private Image[] splitCardBackings;

	// Token: 0x04005D2A RID: 23850
	[SerializeField]
	private global::CardGamePlayerWidget[] playerWidgets;

	// Token: 0x04005D2B RID: 23851
	[SerializeField]
	private GameObject dealerValueObj;

	// Token: 0x04005D2C RID: 23852
	[SerializeField]
	private RustText dealerValueText;

	// Token: 0x04005D2D RID: 23853
	[SerializeField]
	private GameObject yourValueObj;

	// Token: 0x04005D2E RID: 23854
	[SerializeField]
	private RustText yourValueText;

	// Token: 0x04005D2F RID: 23855
	[SerializeField]
	private Translate.Phrase phrasePlaceYourBet;

	// Token: 0x04005D30 RID: 23856
	[SerializeField]
	private Translate.Phrase phraseHit;

	// Token: 0x04005D31 RID: 23857
	[SerializeField]
	private Translate.Phrase phraseStand;

	// Token: 0x04005D32 RID: 23858
	[SerializeField]
	private Translate.Phrase phraseSplit;

	// Token: 0x04005D33 RID: 23859
	[SerializeField]
	private Translate.Phrase phraseDouble;

	// Token: 0x04005D34 RID: 23860
	[SerializeField]
	private Translate.Phrase phraseInsurance;

	// Token: 0x04005D35 RID: 23861
	[SerializeField]
	private Translate.Phrase phraseBust;

	// Token: 0x04005D36 RID: 23862
	[SerializeField]
	private Translate.Phrase phraseBlackjack;

	// Token: 0x04005D37 RID: 23863
	[SerializeField]
	private Translate.Phrase phraseStandoff;

	// Token: 0x04005D38 RID: 23864
	[SerializeField]
	private Translate.Phrase phraseYouWin;

	// Token: 0x04005D39 RID: 23865
	[SerializeField]
	private Translate.Phrase phraseYouLose;

	// Token: 0x04005D3A RID: 23866
	[SerializeField]
	private Translate.Phrase phraseWaitingForOtherPlayers;

	// Token: 0x04005D3B RID: 23867
	[SerializeField]
	private Translate.Phrase phraseHand;

	// Token: 0x04005D3C RID: 23868
	[SerializeField]
	private Translate.Phrase phraseInsurancePaidOut;

	// Token: 0x04005D3D RID: 23869
	[SerializeField]
	private Sprite insuranceIcon;

	// Token: 0x04005D3E RID: 23870
	[SerializeField]
	private Sprite noIcon;

	// Token: 0x04005D3F RID: 23871
	[SerializeField]
	private Color bustTextColour;
}
