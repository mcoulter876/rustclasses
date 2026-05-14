using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001085 RID: 4229
public class UIFireworkDesignItem : MonoBehaviour
{
	// Token: 0x04005DCB RID: 24011
	public static readonly Translate.Phrase EmptyPhrase = new Translate.Phrase("firework.pattern.design.empty", "Empty");

	// Token: 0x04005DCC RID: 24012
	public static readonly Translate.Phrase UntitledPhrase = new Translate.Phrase("firework.pattern.design.untitled", "Untitled");

	// Token: 0x04005DCD RID: 24013
	public RustText Title;

	// Token: 0x04005DCE RID: 24014
	public RustButton LoadButton;

	// Token: 0x04005DCF RID: 24015
	public RustButton SaveButton;

	// Token: 0x04005DD0 RID: 24016
	public RustButton EraseButton;

	// Token: 0x04005DD1 RID: 24017
	public global::UIFireworkDesigner Designer;

	// Token: 0x04005DD2 RID: 24018
	public int Index;
}
