using System;
using UnityEngine;

// Token: 0x0200065F RID: 1631
public class MaterialParameterToggle : MonoBehaviour
{
	// Token: 0x04002DBD RID: 11709
	[InspectorFlags]
	public global::MaterialParameterToggle.ToggleMode Toggle;

	// Token: 0x04002DBE RID: 11710
	public Renderer[] TargetRenderers = new Renderer[0];

	// Token: 0x04002DBF RID: 11711
	[ColorUsage(true, true)]
	public Color EmissionColor;

	// Token: 0x02000660 RID: 1632
	[Flags]
	public enum ToggleMode
	{
		// Token: 0x04002DC1 RID: 11713
		Detail = 0,
		// Token: 0x04002DC2 RID: 11714
		Emission = 1
	}
}
