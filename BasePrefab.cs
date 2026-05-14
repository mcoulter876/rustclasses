using System;
using UnityEngine;

// Token: 0x02001246 RID: 4678
public class BasePrefab : global::BaseMonoBehaviour, IPrefabPreProcess
{
	// Token: 0x17000885 RID: 2181
	// (get) Token: 0x06006E37 RID: 28215 RVA: 0x00273BCC File Offset: 0x00271DCC
	public bool isServer
	{
		get
		{
			return !this.isClient;
		}
	}

	// Token: 0x17000886 RID: 2182
	// (get) Token: 0x06006E38 RID: 28216 RVA: 0x00273BD8 File Offset: 0x00271DD8
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06006E39 RID: 28217 RVA: 0x00273BDC File Offset: 0x00271DDC
	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.prefabID = global::StringPool.Get(name);
		this.isClient = clientside;
	}

	// Token: 0x0400679F RID: 26527
	[HideInInspector]
	public uint prefabID;

	// Token: 0x040067A0 RID: 26528
	[HideInInspector]
	public bool isClient;
}
