using System;
using UnityEngine;

// Token: 0x02001353 RID: 4947
public class FPD_OverridableFloatAttribute : PropertyAttribute
{
	// Token: 0x060071C8 RID: 29128 RVA: 0x00282EC4 File Offset: 0x002810C4
	public FPD_OverridableFloatAttribute(string boolVariableName, string targetVariableName, int labelWidth = 90)
	{
		this.BoolVarName = boolVariableName;
		this.TargetVarName = targetVariableName;
		this.LabelWidth = labelWidth;
	}

	// Token: 0x04006B16 RID: 27414
	public string BoolVarName;

	// Token: 0x04006B17 RID: 27415
	public string TargetVarName;

	// Token: 0x04006B18 RID: 27416
	public int LabelWidth;
}
