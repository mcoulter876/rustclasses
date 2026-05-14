using System;
using UnityEngine;

// Token: 0x02001350 RID: 4944
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, Inherited = true)]
public class FPD_HideOnBoolAttribute : PropertyAttribute
{
	// Token: 0x060071C4 RID: 29124 RVA: 0x00282E44 File Offset: 0x00281044
	public FPD_HideOnBoolAttribute(string boolVariableName)
	{
		this.BoolVarName = boolVariableName;
		this.HideInInspector = false;
	}

	// Token: 0x060071C5 RID: 29125 RVA: 0x00282E68 File Offset: 0x00281068
	public FPD_HideOnBoolAttribute(string conditionalSourceField, bool hideInInspector)
	{
		this.BoolVarName = conditionalSourceField;
		this.HideInInspector = hideInInspector;
	}

	// Token: 0x04006B12 RID: 27410
	public string BoolVarName = "";

	// Token: 0x04006B13 RID: 27411
	public bool HideInInspector;
}
