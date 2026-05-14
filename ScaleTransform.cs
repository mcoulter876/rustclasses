using System;
using UnityEngine;

// Token: 0x02000722 RID: 1826
public class ScaleTransform : global::ScaleRenderer
{
	// Token: 0x0600438F RID: 17295 RVA: 0x00195BA8 File Offset: 0x00193DA8
	public override void SetScale_Internal(float scale)
	{
		base.SetScale_Internal(scale);
		this.myRenderer.transform.localScale = this.initialScale * scale;
	}

	// Token: 0x06004390 RID: 17296 RVA: 0x00195BD0 File Offset: 0x00193DD0
	public override void GatherInitialValues()
	{
		this.initialScale = this.myRenderer.transform.localScale;
		base.GatherInitialValues();
	}

	// Token: 0x04003103 RID: 12547
	private Vector3 initialScale;
}
