using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001078 RID: 4216
public class CardGamePlayerWidget : MonoBehaviour
{
	// Token: 0x04005D40 RID: 23872
	[SerializeField]
	private global::GameObjectRef cardImageSmallPrefab;

	// Token: 0x04005D41 RID: 23873
	[SerializeField]
	private RawImage avatar;

	// Token: 0x04005D42 RID: 23874
	[SerializeField]
	private RustText playerName;

	// Token: 0x04005D43 RID: 23875
	[SerializeField]
	private RustText scrapTotal;

	// Token: 0x04005D44 RID: 23876
	[SerializeField]
	private RustText betText;

	// Token: 0x04005D45 RID: 23877
	[SerializeField]
	private Image background;

	// Token: 0x04005D46 RID: 23878
	[SerializeField]
	private Color inactiveBackground;

	// Token: 0x04005D47 RID: 23879
	[SerializeField]
	private Color activeBackground;

	// Token: 0x04005D48 RID: 23880
	[SerializeField]
	private Color foldedBackground;

	// Token: 0x04005D49 RID: 23881
	[SerializeField]
	private Color winnerBackground;

	// Token: 0x04005D4A RID: 23882
	[SerializeField]
	private Animation actionShowAnimation;

	// Token: 0x04005D4B RID: 23883
	[SerializeField]
	private RustText actionText;

	// Token: 0x04005D4C RID: 23884
	[SerializeField]
	private Sprite canSeeIcon;

	// Token: 0x04005D4D RID: 23885
	[SerializeField]
	private Sprite cannotSeeIcon;

	// Token: 0x04005D4E RID: 23886
	[SerializeField]
	private Sprite blankSprite;

	// Token: 0x04005D4F RID: 23887
	[SerializeField]
	private Image cornerIcon;

	// Token: 0x04005D50 RID: 23888
	[SerializeField]
	private Transform cardDisplayParent;

	// Token: 0x04005D51 RID: 23889
	[SerializeField]
	private GridLayoutGroup cardDisplayGridLayout;

	// Token: 0x04005D52 RID: 23890
	[SerializeField]
	private GameObject circle;

	// Token: 0x04005D53 RID: 23891
	[SerializeField]
	private RustText circleText;
}
