using System;
using UnityEngine;

// Token: 0x02000A8A RID: 2698
public class PreventBuildingMonumentTag : MonoBehaviour
{
	// Token: 0x0600547E RID: 21630 RVA: 0x001E2E58 File Offset: 0x001E1058
	public global::MonumentInfo GetAttachedMonument()
	{
		if (this.autoFindMonument && this.AttachedMonument == null)
		{
			global::MonumentInfo attachedMonument = global::TerrainMeta.Path.FindClosest<global::MonumentInfo>(global::TerrainMeta.Path.Monuments, base.transform.position);
			this.AttachedMonument = attachedMonument;
		}
		return this.AttachedMonument;
	}

	// Token: 0x0600547F RID: 21631 RVA: 0x001E2EA8 File Offset: 0x001E10A8
	public void SetMonument(global::MonumentInfo monument)
	{
		this.AttachedMonument = monument;
	}

	// Token: 0x04004245 RID: 16965
	public bool autoFindMonument;

	// Token: 0x04004246 RID: 16966
	[SerializeField]
	private global::MonumentInfo AttachedMonument;
}
