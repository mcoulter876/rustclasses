using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010F2 RID: 4338
public class ArmorInformationPanel : global::ItemInformationPanel
{
	// Token: 0x040060B0 RID: 24752
	public global::ItemTextValue projectileDisplay;

	// Token: 0x040060B1 RID: 24753
	public global::ItemTextValue meleeDisplay;

	// Token: 0x040060B2 RID: 24754
	public global::ItemTextValue coldDisplay;

	// Token: 0x040060B3 RID: 24755
	public global::ItemTextValue explosionDisplay;

	// Token: 0x040060B4 RID: 24756
	public global::ItemTextValue radiationDisplay;

	// Token: 0x040060B5 RID: 24757
	public global::ItemTextValue biteDisplay;

	// Token: 0x040060B6 RID: 24758
	public global::ItemTextValue speedDisplay;

	// Token: 0x040060B7 RID: 24759
	public global::ItemTextValue spacer;

	// Token: 0x040060B8 RID: 24760
	public Text areaProtectionText;

	// Token: 0x040060B9 RID: 24761
	public Translate.Phrase LegText;

	// Token: 0x040060BA RID: 24762
	public Translate.Phrase ChestText;

	// Token: 0x040060BB RID: 24763
	public Translate.Phrase HeadText;

	// Token: 0x040060BC RID: 24764
	public Translate.Phrase ChestLegsText;

	// Token: 0x040060BD RID: 24765
	public Translate.Phrase WholeBodyText;

	// Token: 0x040060BE RID: 24766
	public global::ItemTextValue eggVision;

	// Token: 0x040060BF RID: 24767
	public global::ItemIcon[] insertIcons;

	// Token: 0x040060C0 RID: 24768
	public GridLayoutGroup informationGridLayout;

	// Token: 0x040060C1 RID: 24769
	public RectOffset paddingOnResize;

	// Token: 0x040060C2 RID: 24770
	public Vector2 cellSizeOnResize;

	// Token: 0x040060C3 RID: 24771
	public Vector2 spacingOnResize;

	// Token: 0x040060C4 RID: 24772
	private RectOffset originalPadding;

	// Token: 0x040060C5 RID: 24773
	private Vector2 originalCellSize;

	// Token: 0x040060C6 RID: 24774
	private Vector2 originalSpacing;

	// Token: 0x040060C7 RID: 24775
	private global::ProtectionProperties protection;
}
