using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x02000B66 RID: 2918
public class StripRig : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x170006E3 RID: 1763
	// (get) Token: 0x060057D0 RID: 22480 RVA: 0x001F1860 File Offset: 0x001EFA60
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060057D1 RID: 22481 RVA: 0x001F1864 File Offset: 0x001EFA64
	public void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (this.root && ((serverside && this.fromServer) || (clientside && this.fromClient)))
		{
			SkinnedMeshRenderer component = base.GetComponent<SkinnedMeshRenderer>();
			this.Strip(preProcess, component);
		}
		preProcess.RemoveComponent(this);
	}

	// Token: 0x060057D2 RID: 22482 RVA: 0x001F18AC File Offset: 0x001EFAAC
	public void Strip(IPrefabProcessor preProcess, SkinnedMeshRenderer skinnedMeshRenderer)
	{
		List<Transform> list = Pool.Get<List<Transform>>();
		this.root.GetComponentsInChildren<Transform>(list);
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (preProcess != null)
			{
				preProcess.NominateForDeletion(list[i].gameObject);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(list[i].gameObject);
			}
		}
		Pool.FreeUnmanaged<Transform>(ref list);
	}

	// Token: 0x040045BF RID: 17855
	public Transform root;

	// Token: 0x040045C0 RID: 17856
	public bool fromClient;

	// Token: 0x040045C1 RID: 17857
	public bool fromServer;
}
