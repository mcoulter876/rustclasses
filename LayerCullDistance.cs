using System;
using UnityEngine;

// Token: 0x02001253 RID: 4691
public class LayerCullDistance : MonoBehaviour
{
	// Token: 0x06006E5F RID: 28255 RVA: 0x002744A4 File Offset: 0x002726A4
	protected void OnEnable()
	{
		Camera component = base.GetComponent<Camera>();
		float[] layerCullDistances = component.layerCullDistances;
		layerCullDistances[LayerMask.NameToLayer(this.Layer)] = this.Distance;
		component.layerCullDistances = layerCullDistances;
	}

	// Token: 0x040067C3 RID: 26563
	public string Layer = "Default";

	// Token: 0x040067C4 RID: 26564
	public float Distance = 1000f;
}
