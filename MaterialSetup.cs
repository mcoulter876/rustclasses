using System;
using Rust;

// Token: 0x02001260 RID: 4704
public class MaterialSetup : global::ProceduralObject, IClientComponent
{
	// Token: 0x06006E7C RID: 28284 RVA: 0x00274BF0 File Offset: 0x00272DF0
	protected void OnEnable()
	{
		if (!Application.isLoading)
		{
			this.Setup();
		}
	}

	// Token: 0x06006E7D RID: 28285 RVA: 0x00274C00 File Offset: 0x00272E00
	public override void Process()
	{
		this.Setup();
	}

	// Token: 0x06006E7E RID: 28286 RVA: 0x00274C08 File Offset: 0x00272E08
	private void Setup()
	{
	}

	// Token: 0x040067ED RID: 26605
	public global::MaterialConfig config;

	// Token: 0x040067EE RID: 26606
	public bool IncludeChildren;
}
