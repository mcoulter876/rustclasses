using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000A3A RID: 2618
public class BaseHuntEvent : global::BaseEntity
{
	// Token: 0x06005320 RID: 21280 RVA: 0x001DBE48 File Offset: 0x001DA048
	public override void ServerInit()
	{
		base.ServerInit();
		this.HuntableResourcePathCached = new List<string>();
		for (int i = 0; i < this.HuntablePrefab.Length; i++)
		{
			this.HuntableResourcePathCached.Add(this.HuntablePrefab[i].resourcePath);
		}
	}

	// Token: 0x0400410A RID: 16650
	public global::GameObjectRef[] HuntablePrefab;

	// Token: 0x0400410B RID: 16651
	protected List<string> HuntableResourcePathCached;

	// Token: 0x0400410C RID: 16652
	public AudioSource huntStartSound;
}
