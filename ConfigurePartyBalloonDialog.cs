using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02000885 RID: 2181
public class ConfigurePartyBalloonDialog : global::UIDialog
{
	// Token: 0x06004A15 RID: 18965 RVA: 0x001B049C File Offset: 0x001AE69C
	public void OnClickedConfirm()
	{
	}

	// Token: 0x06004A16 RID: 18966 RVA: 0x001B04A0 File Offset: 0x001AE6A0
	public void OnTextChanged(string newText)
	{
	}

	// Token: 0x06004A17 RID: 18967 RVA: 0x001B04A4 File Offset: 0x001AE6A4
	public void OnColourChanged(Color newColour)
	{
	}

	// Token: 0x06004A18 RID: 18968 RVA: 0x001B04A8 File Offset: 0x001AE6A8
	public void OnTextColourChanged(Color newColour)
	{
	}

	// Token: 0x04003694 RID: 13972
	public RustInput textInput;

	// Token: 0x04003695 RID: 13973
	public FlexibleColorPicker balloonColorPicker;

	// Token: 0x04003696 RID: 13974
	public FlexibleColorPicker textColorPicker;
}
