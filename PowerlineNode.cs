using System;
using UnityEngine;

// Token: 0x02000D96 RID: 3478
public class PowerlineNode : MonoBehaviour
{
	// Token: 0x060060AA RID: 24746 RVA: 0x0022483C File Offset: 0x00222A3C
	protected void Awake()
	{
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.AddWire(this);
		}
	}

	// Token: 0x04004FDD RID: 20445
	public global::GameObjectRef WirePrefab;

	// Token: 0x04004FDE RID: 20446
	public float MaxDistance = 50f;
}
