using System;
using UnityEngine;

// Token: 0x0200086A RID: 2154
[Serializable]
public class LODGroupRenderers
{
	// Token: 0x060049B3 RID: 18867 RVA: 0x001AE8B0 File Offset: 0x001ACAB0
	public void SetRenderersEnabled(bool enabled)
	{
		Renderer[] array = this.renderers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = enabled;
		}
	}

	// Token: 0x040035FF RID: 13823
	public LODGroup lodGroup;

	// Token: 0x04003600 RID: 13824
	public Renderer[] renderers;
}
