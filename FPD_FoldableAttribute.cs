using System;
using UnityEngine;

// Token: 0x0200134E RID: 4942
public class FPD_FoldableAttribute : PropertyAttribute
{
	// Token: 0x060071C2 RID: 29122 RVA: 0x00282E0C File Offset: 0x0028100C
	public FPD_FoldableAttribute(string boolFoldVariable)
	{
		this.FoldVariable = boolFoldVariable;
	}

	// Token: 0x04006B0D RID: 27405
	public string FoldVariable;
}
