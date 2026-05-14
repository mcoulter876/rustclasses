using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001058 RID: 4184
public abstract class CostIndicatorRow : MonoBehaviour
{
	// Token: 0x17000851 RID: 2129
	// (get) Token: 0x06006AA5 RID: 27301 RVA: 0x0026A984 File Offset: 0x00268B84
	// (set) Token: 0x06006AA6 RID: 27302 RVA: 0x0026A98C File Offset: 0x00268B8C
	public global::ItemDefinition currentDef { get; private set; }

	// Token: 0x04005C6A RID: 23658
	public RustText ItemName;

	// Token: 0x04005C6B RID: 23659
	public Image ItemSprite;

	// Token: 0x04005C6C RID: 23660
	public RustText Amount;

	// Token: 0x04005C6D RID: 23661
	public RectTransform FillRect;

	// Token: 0x04005C6E RID: 23662
	public Image BackgroundImage;

	// Token: 0x04005C6F RID: 23663
	public Color OkColour;

	// Token: 0x04005C70 RID: 23664
	public Color MissingColour;
}
