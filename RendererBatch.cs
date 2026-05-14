using System;
using Rust.Workshop;
using UnityEngine;

// Token: 0x02000ADF RID: 2783
public class RendererBatch : MonoBehaviour, IClientComponent, ICustomMaterialReplacer, IWorkshopPreview
{
	// Token: 0x040043BE RID: 17342
	[SerializeField]
	[HideInInspector]
	public int MaxVertexCountOverride;
}
