using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x0200168A RID: 5770
	public class FBasic_MaterialTiler : FBasic_MaterialScriptBase
	{
		// Token: 0x06008273 RID: 33395 RVA: 0x002E0450 File Offset: 0x002DE650
		private void OnValidate()
		{
			base.GetRendererMaterial();
			if (this.EqualDimensions)
			{
				this.ScaleValues.y = this.ScaleValues.x;
			}
			this.TileMaterialToScale();
		}

		// Token: 0x06008274 RID: 33396 RVA: 0x002E0480 File Offset: 0x002DE680
		private void TileMaterialToScale()
		{
			if (this.RendererMaterial == null || this.ObjectRenderer == null)
			{
				return;
			}
			Vector2 scaleValues = this.ScaleValues;
			scaleValues.x *= base.transform.localScale.x;
			scaleValues.y *= base.transform.localScale.z;
			this.RendererMaterial.SetTextureScale("_MainTex", scaleValues);
			this.ObjectRenderer.material = this.RendererMaterial;
		}

		// Token: 0x04007C08 RID: 31752
		[Tooltip("Texture identificator in shader")]
		[Space(10f)]
		[Header("something in script to apply")]
		[Header("When you scale object change")]
		public string TextureProperty = "_MainTex";

		// Token: 0x04007C09 RID: 31753
		[Tooltip("How much tiles should be multiplied according to gameObject's scale")]
		public Vector2 ScaleValues = new Vector2(1f, 1f);

		// Token: 0x04007C0A RID: 31754
		[Tooltip("When scale on Y should be same as X")]
		public bool EqualDimensions;
	}
}
