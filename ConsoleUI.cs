using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001053 RID: 4179
public class ConsoleUI : SingletonComponent<global::ConsoleUI>
{
	// Token: 0x04005C50 RID: 23632
	public RustText text;

	// Token: 0x04005C51 RID: 23633
	public InputField outputField;

	// Token: 0x04005C52 RID: 23634
	public InputField inputField;

	// Token: 0x04005C53 RID: 23635
	public GameObject AutocompleteDropDown;

	// Token: 0x04005C54 RID: 23636
	public GameObject ItemTemplate;

	// Token: 0x04005C55 RID: 23637
	public Color errorColor;

	// Token: 0x04005C56 RID: 23638
	public Color warningColor;

	// Token: 0x04005C57 RID: 23639
	public Color inputColor;

	// Token: 0x04005C58 RID: 23640
	[Header("Multi-line")]
	public bool enableMultiline;

	// Token: 0x04005C59 RID: 23641
	public RectTransform inputRect;

	// Token: 0x04005C5A RID: 23642
	public RectTransform outputRect;

	// Token: 0x04005C5B RID: 23643
	public float textHeight;

	// Token: 0x04005C5C RID: 23644
	public int maxLines = 8;

	// Token: 0x04005C5D RID: 23645
	public float defaultHeight;
}
