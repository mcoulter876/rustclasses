using System;
using UnityEngine;

// Token: 0x02000386 RID: 902
public class DynamicDirtLayerController : MonoBehaviour, IClientComponent, ICustomMaterialReplacer
{
	// Token: 0x04001FD3 RID: 8147
	[Range(0f, 1f)]
	public float Amount = 0.5f;

	// Token: 0x04001FD4 RID: 8148
	public Texture DirtTexture;
}
