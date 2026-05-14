using System;

// Token: 0x0200064C RID: 1612
public class DecalScale : global::DecalComponent
{
	// Token: 0x04002D80 RID: 11648
	[global::MinMax(0f, 2f)]
	public global::MinMax range = new global::MinMax(0.9f, 1.1f);

	// Token: 0x04002D81 RID: 11649
	public bool uniform = true;
}
