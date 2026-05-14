using System;
using UnityEngine;

// Token: 0x02000AD4 RID: 2772
public class LakeInfo : MonoBehaviour
{
	// Token: 0x06005596 RID: 21910 RVA: 0x001E7ACC File Offset: 0x001E5CCC
	protected void Awake()
	{
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.LakeObjs.Add(this);
		}
	}
}
