using System;
using UnityEngine;

// Token: 0x020007F0 RID: 2032
public class WallpaperModelRenderer : MonoBehaviour, ICustomMaterialReplacer, IClientComponent
{
	// Token: 0x04003448 RID: 13384
	public Renderer rend;

	// Token: 0x04003449 RID: 13385
	public Material[] defaultMaterials;

	// Token: 0x0400344A RID: 13386
	public Material baseMaterial;

	// Token: 0x0400344B RID: 13387
	public bool autoLoad;

	// Token: 0x0400344C RID: 13388
	public Material targetMaterial;
}
