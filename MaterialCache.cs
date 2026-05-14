using System;
using System.Collections.Generic;
using UnityEngine;

namespace Instancing
{
	// Token: 0x02001468 RID: 5224
	public class MaterialCache
	{
		// Token: 0x060076CA RID: 30410 RVA: 0x0029C658 File Offset: 0x0029A858
		public Material EnableProceduralInstancing(Material material)
		{
			Material material2;
			if (this.modifiedMaterials.TryGetValue(material, out material2))
			{
				return material2;
			}
			material2 = new Material(material);
			material2.enableInstancing = true;
			material2.EnableKeyword("PROCEDURAL_INSTANCING_ON");
			this.modifiedMaterials.Add(material, material2);
			this.RequestTextureStreaming(material);
			return material2;
		}

		// Token: 0x060076CB RID: 30411 RVA: 0x0029C6A8 File Offset: 0x0029A8A8
		private void RequestTextureStreaming(Material material)
		{
			this.RequestMipmap(material, "_MainTex");
			this.RequestMipmap(material, "_MetallicGlossMap");
			this.RequestMipmap(material, "_SpecGlossMap");
			this.RequestMipmap(material, "_BumpMap");
			this.RequestMipmap(material, "_OcclusionMap");
			this.RequestMipmap(material, "_EmissionMap");
			this.RequestMipmap(material, "_TransmissionMap");
			this.RequestMipmap(material, "_SubsurfaceMaskMap");
			this.RequestMipmap(material, "_TransmissionMaskMap");
			this.RequestMipmap(material, "_DetailMask");
			this.RequestMipmap(material, "_DetailOcclusionMap");
			this.RequestMipmap(material, "_BiomeLayer_TintMask");
			this.RequestMipmap(material, "_WetnessLayer_Mask");
			this.RequestMipmap(material, "_DetailAlbedoMap");
			this.RequestMipmap(material, "_DetailMetallicGlossMap");
			this.RequestMipmap(material, "_DetailNormalMap");
			this.RequestMipmap(material, "_DetailTintMap");
			this.RequestMipmap(material, "_DetailBlendMaskMap");
		}

		// Token: 0x060076CC RID: 30412 RVA: 0x0029C790 File Offset: 0x0029A990
		private void RequestMipmap(Material material, string textureName)
		{
			if (material.HasTexture(textureName))
			{
				Texture2D texture2D = material.GetTexture(textureName) as Texture2D;
				if (texture2D != null)
				{
					texture2D.requestedMipmapLevel = 0;
				}
			}
		}

		// Token: 0x060076CD RID: 30413 RVA: 0x0029C7C4 File Offset: 0x0029A9C4
		public void FreeMemory()
		{
			foreach (Material obj in this.modifiedMaterials.Values)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			this.modifiedMaterials = new Dictionary<Material, Material>();
		}

		// Token: 0x04007052 RID: 28754
		public Dictionary<Material, Material> modifiedMaterials = new Dictionary<Material, Material>();
	}
}
