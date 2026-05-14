using System;

// Token: 0x020003C3 RID: 963
public class MenuButtonArcadeEntity : global::TextArcadeEntity
{
	// Token: 0x060035F5 RID: 13813 RVA: 0x00155C5C File Offset: 0x00153E5C
	public bool IsHighlighted()
	{
		return this.alpha == 1f;
	}

	// Token: 0x04002167 RID: 8551
	public string titleText = "";

	// Token: 0x04002168 RID: 8552
	public string selectionSuffix = " - ";

	// Token: 0x04002169 RID: 8553
	public string clickMessage = "";
}
