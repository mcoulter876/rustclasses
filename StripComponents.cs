using System;
using UnityEngine;

// Token: 0x02000B65 RID: 2917
public abstract class StripComponents<T> : global::BaseMonoBehaviour, IPrefabPreProcess where T : Component
{
	// Token: 0x170006E2 RID: 1762
	// (get) Token: 0x060057CD RID: 22477 RVA: 0x001F1844 File Offset: 0x001EFA44
	public bool CanRunDuringBundling { get; } = 1;

	// Token: 0x060057CE RID: 22478 RVA: 0x001F184C File Offset: 0x001EFA4C
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
	}
}
