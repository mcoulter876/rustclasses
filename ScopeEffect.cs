using System;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects
{
	// Token: 0x020014BC RID: 5308
	[AddComponentMenu("Image Effects/Other/Scope Overlay")]
	[ExecuteInEditMode]
	public class ScopeEffect : PostEffectsBase, IImageEffect
	{
		// Token: 0x0600777C RID: 30588 RVA: 0x002A1914 File Offset: 0x0029FB14
		public override bool CheckResources()
		{
			return true;
		}

		// Token: 0x0600777D RID: 30589 RVA: 0x002A1918 File Offset: 0x0029FB18
		public bool IsActive()
		{
			return base.enabled && this.CheckResources();
		}

		// Token: 0x0600777E RID: 30590 RVA: 0x002A192C File Offset: 0x0029FB2C
		public void OnRenderImage(RenderTexture source, RenderTexture destination)
		{
			this.overlayMaterial.SetVector("_Screen", new Vector2((float)Screen.width, (float)Screen.height));
			Graphics.Blit(source, destination, this.overlayMaterial);
		}

		// Token: 0x040071EC RID: 29164
		public Material overlayMaterial;
	}
}
