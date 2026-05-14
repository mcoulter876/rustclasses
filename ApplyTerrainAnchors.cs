using System;
using UnityEngine;

// Token: 0x02000DA2 RID: 3490
public class ApplyTerrainAnchors : MonoBehaviour
{
	// Token: 0x060060C3 RID: 24771 RVA: 0x00225294 File Offset: 0x00223494
	protected void Awake()
	{
		global::BaseEntity component = base.GetComponent<global::BaseEntity>();
		global::TerrainAnchor[] anchors = null;
		if (component.isServer)
		{
			anchors = global::PrefabAttribute.server.FindAll<global::TerrainAnchor>(component.prefabID);
		}
		base.transform.ApplyTerrainAnchors(anchors);
		global::GameManager.Destroy(this, 0f);
	}
}
