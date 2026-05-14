using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001087 RID: 4231
public class KeyCodeEntry : global::UIDialog
{
	// Token: 0x04005DD5 RID: 24021
	public Text textDisplay;

	// Token: 0x04005DD6 RID: 24022
	public Action onClosed;

	// Token: 0x04005DD7 RID: 24023
	public Text typeDisplay;

	// Token: 0x04005DD8 RID: 24024
	public Translate.Phrase masterCodePhrase;

	// Token: 0x04005DD9 RID: 24025
	public Translate.Phrase guestCodePhrase;

	// Token: 0x04005DDA RID: 24026
	public GameObject memoryKeycodeButton;
}
