using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012FE RID: 4862
public class FoodViewModel : global::BaseViewModel
{
	// Token: 0x04006998 RID: 27032
	public List<GameObject> VisualRoots;

	// Token: 0x04006999 RID: 27033
	public global::FoodViewModel.FoodVisualConfig VisualConfig;

	// Token: 0x020012FF RID: 4863
	[Serializable]
	public class FoodVisualConfig
	{
		// Token: 0x0600711D RID: 28957 RVA: 0x0027FEB8 File Offset: 0x0027E0B8
		public void InitForItem(global::Item item)
		{
			if (item == null)
			{
				return;
			}
			if (item.info == null)
			{
				return;
			}
			this.InitForItemDef(item.info);
		}

		// Token: 0x0600711E RID: 28958 RVA: 0x0027FEDC File Offset: 0x0027E0DC
		public void InitForItemDef(global::ItemDefinition itemDef)
		{
			if (itemDef == null)
			{
				return;
			}
			if (this.materialPB == null)
			{
				this.materialPB = new MaterialPropertyBlock();
				this.detailAlbedo = Shader.PropertyToID(this.TintMaterialProperty);
			}
			global::FoodViewModel.FoodVisualObject foodVisualObject = null;
			foreach (global::FoodViewModel.FoodVisualObject foodVisualObject2 in this.VisualItems)
			{
				if (foodVisualObject2 != null)
				{
					foodVisualObject2.SetVisible(false);
					if (foodVisualObject2.ItemDef == itemDef)
					{
						foodVisualObject = foodVisualObject2;
					}
				}
			}
			if (foodVisualObject != null)
			{
				foodVisualObject.SetVisible(true);
				foodVisualObject.ApplyTint(this.materialPB, this.detailAlbedo);
			}
		}

		// Token: 0x0600711F RID: 28959 RVA: 0x0027FF90 File Offset: 0x0027E190
		public void HideAll()
		{
			foreach (global::FoodViewModel.FoodVisualObject foodVisualObject in this.VisualItems)
			{
				if (foodVisualObject != null)
				{
					foodVisualObject.SetVisible(false);
				}
			}
		}

		// Token: 0x0400699A RID: 27034
		public List<global::FoodViewModel.FoodVisualObject> VisualItems = new List<global::FoodViewModel.FoodVisualObject>();

		// Token: 0x0400699B RID: 27035
		public string TintMaterialProperty;

		// Token: 0x0400699C RID: 27036
		private MaterialPropertyBlock materialPB;

		// Token: 0x0400699D RID: 27037
		private int detailAlbedo;
	}

	// Token: 0x02001300 RID: 4864
	[Serializable]
	public class FoodVisualObject
	{
		// Token: 0x06007121 RID: 28961 RVA: 0x0027FFFC File Offset: 0x0027E1FC
		public void SetVisible(bool flag)
		{
			if (this.GameObjects == null)
			{
				return;
			}
			foreach (GameObject gameObject in this.GameObjects)
			{
				gameObject.SetActive(flag);
			}
		}

		// Token: 0x06007122 RID: 28962 RVA: 0x00280058 File Offset: 0x0027E258
		public void ApplyTint(MaterialPropertyBlock mpb, int matPropertyName)
		{
			if (mpb == null)
			{
				return;
			}
			if (this.TintSkinnedRenderer == null && this.TintRenderers == null)
			{
				return;
			}
			if (matPropertyName == 0)
			{
				return;
			}
			mpb.SetColor(matPropertyName, this.ColorTint);
			if (this.TintSkinnedRenderer != null)
			{
				this.TintSkinnedRenderer.SetPropertyBlock(mpb, 0);
			}
			if (this.TintRenderers != null)
			{
				foreach (MeshRenderer meshRenderer in this.TintRenderers)
				{
					if (!(meshRenderer == null))
					{
						meshRenderer.SetPropertyBlock(mpb, 0);
					}
				}
			}
		}

		// Token: 0x0400699E RID: 27038
		public global::ItemDefinition ItemDef;

		// Token: 0x0400699F RID: 27039
		public List<GameObject> GameObjects;

		// Token: 0x040069A0 RID: 27040
		public SkinnedMeshRenderer TintSkinnedRenderer;

		// Token: 0x040069A1 RID: 27041
		public List<MeshRenderer> TintRenderers;

		// Token: 0x040069A2 RID: 27042
		public Color ColorTint;
	}
}
