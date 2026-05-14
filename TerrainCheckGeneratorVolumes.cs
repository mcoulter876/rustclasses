using System;
using UnityEngine;

// Token: 0x02000DAA RID: 3498
public class TerrainCheckGeneratorVolumes : MonoBehaviour, IEditorComponent
{
	// Token: 0x060060D1 RID: 24785 RVA: 0x00225738 File Offset: 0x00223938
	protected void OnDrawGizmosSelected()
	{
		Gizmos.color = new Color(0.5f, 0.5f, 0.5f, 1f);
		global::GizmosUtil.DrawWireCircleY(base.transform.position, this.PlacementRadius);
	}

	// Token: 0x0400501B RID: 20507
	public float PlacementRadius;

	// Token: 0x0400501C RID: 20508
	public float PlacementOffset;
}
