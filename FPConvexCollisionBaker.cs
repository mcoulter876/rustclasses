using System;
using UnityEngine;

// Token: 0x020006A2 RID: 1698
public class FPConvexCollisionBaker : CoACD, IPrefabPreProcess
{
	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x06004180 RID: 16768 RVA: 0x0018A768 File Offset: 0x00188968
	public bool CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06004181 RID: 16769 RVA: 0x0018A76C File Offset: 0x0018896C
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		preProcess.RemoveComponent(this);
	}
}
