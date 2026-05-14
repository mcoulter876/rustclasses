using System;
using UnityEngine;

// Token: 0x0200048F RID: 1167
public class HideIfScoped : MonoBehaviour
{
	// Token: 0x06003974 RID: 14708 RVA: 0x00165738 File Offset: 0x00163938
	public void SetVisible(bool vis)
	{
		foreach (Renderer renderer in this.renderers)
		{
			if (renderer != null)
			{
				renderer.enabled = vis;
			}
		}
	}

	// Token: 0x0400256E RID: 9582
	public Renderer[] renderers;
}
