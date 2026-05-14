using System;
using UnityEngine;

// Token: 0x02000E9D RID: 3741
public class ApplyTerrainModifiers : MonoBehaviour
{
	// Token: 0x060064B0 RID: 25776 RVA: 0x00245424 File Offset: 0x00243624
	protected void Awake()
	{
		global::BaseEntity component = base.GetComponent<global::BaseEntity>();
		global::TerrainModifier[] modifiers = null;
		if (component.isServer)
		{
			modifiers = global::PrefabAttribute.server.FindAll<global::TerrainModifier>(component.prefabID);
		}
		base.transform.ApplyTerrainModifiers(modifiers);
		global::GameManager.Destroy(this, 0f);
	}
}
