using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x02001686 RID: 5766
	public abstract class FBasic_MaterialScriptBase : MonoBehaviour
	{
		// Token: 0x0600826B RID: 33387 RVA: 0x002DFA1C File Offset: 0x002DDC1C
		protected Material GetRendererMaterial()
		{
			if (!Application.isPlaying && this.ObjectRenderer != null && this.ObjectRenderer.sharedMaterial != this.RendererMaterial)
			{
				this.RendererMaterial = null;
			}
			if (this.RendererMaterial == null || this.ObjectRenderer == null)
			{
				Renderer renderer = base.gameObject.GetComponent<Renderer>();
				if (renderer == null)
				{
					renderer = base.gameObject.GetComponentInChildren<Renderer>();
				}
				if (renderer == null)
				{
					Debug.Log("<color=red>No renderer in " + base.gameObject.name + "!</color>");
					return null;
				}
				this.ObjectRenderer = renderer;
				if (Application.isPlaying)
				{
					this.RendererMaterial = renderer.material;
				}
				else
				{
					this.RendererMaterial = new Material(renderer.sharedMaterial);
				}
			}
			return this.RendererMaterial;
		}

		// Token: 0x04007BF4 RID: 31732
		protected Material RendererMaterial;

		// Token: 0x04007BF5 RID: 31733
		protected Renderer ObjectRenderer;
	}
}
