using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200096C RID: 2412
public class DamageRenderer : MonoBehaviour, IClientComponent
{
	// Token: 0x04003C96 RID: 15510
	[SerializeField]
	private List<Material> damageShowingMats;

	// Token: 0x04003C97 RID: 15511
	[SerializeField]
	private float maxDamageOpacity = 0.9f;

	// Token: 0x04003C98 RID: 15512
	[SerializeField]
	[HideInInspector]
	private List<global::DamageRenderer.DamageShowingRenderer> damageShowingRenderers;

	// Token: 0x04003C99 RID: 15513
	[SerializeField]
	[HideInInspector]
	private List<global::GlassPane> damageShowingGlassRenderers;

	// Token: 0x0200096D RID: 2413
	[Serializable]
	private struct DamageShowingRenderer
	{
		// Token: 0x06004EDB RID: 20187 RVA: 0x001CA5D0 File Offset: 0x001C87D0
		public DamageShowingRenderer(Renderer renderer, int[] indices)
		{
			this.renderer = renderer;
			this.indices = indices;
		}

		// Token: 0x04003C9A RID: 15514
		public Renderer renderer;

		// Token: 0x04003C9B RID: 15515
		public int[] indices;
	}
}
