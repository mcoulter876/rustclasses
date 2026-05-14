using System;
using UnityEngine;

// Token: 0x02000B2C RID: 2860
public class RiverInfo : MonoBehaviour
{
	// Token: 0x06005677 RID: 22135 RVA: 0x001EAF90 File Offset: 0x001E9190
	protected void Awake()
	{
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.RiverObjs.Add(this);
		}
	}
}
