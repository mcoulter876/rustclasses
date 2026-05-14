using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011D7 RID: 4567
public class UIInvertedMaskImage : Image
{
	// Token: 0x17000874 RID: 2164
	// (get) Token: 0x06006D42 RID: 27970 RVA: 0x002718E0 File Offset: 0x0026FAE0
	public override Material materialForRendering
	{
		get
		{
			if (this.cachedMaterial == null)
			{
				this.cachedMaterial = UnityEngine.Object.Instantiate<Material>(base.materialForRendering);
				this.cachedMaterial.SetInt("_StencilComp", 6);
			}
			return this.cachedMaterial;
		}
	}

	// Token: 0x04006605 RID: 26117
	private Material cachedMaterial;
}
