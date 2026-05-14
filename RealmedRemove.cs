using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000B29 RID: 2857
public class RealmedRemove : MonoBehaviour, IPrefabPreProcess
{
	// Token: 0x170006BA RID: 1722
	// (get) Token: 0x0600566B RID: 22123 RVA: 0x001EAC74 File Offset: 0x001E8E74
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600566C RID: 22124 RVA: 0x001EAC78 File Offset: 0x001E8E78
	public void PreProcess(IPrefabProcessor process, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (clientside)
		{
			GameObject[] array = this.removedFromClient;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i], true);
			}
			Component[] array2 = this.removedComponentFromClient;
			for (int i = 0; i < array2.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array2[i], true);
			}
		}
		if (serverside)
		{
			GameObject[] array = this.removedFromServer;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i], true);
			}
			Component[] array2 = this.removedComponentFromServer;
			for (int i = 0; i < array2.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array2[i], true);
			}
		}
		process.RemoveComponent(this);
	}

	// Token: 0x0600566D RID: 22125 RVA: 0x001EAD0C File Offset: 0x001E8F0C
	public bool ShouldDelete(Component comp, bool client, bool server)
	{
		return (!client || this.doNotRemoveFromClient == null || !this.doNotRemoveFromClient.Contains(comp)) && (!server || this.doNotRemoveFromServer == null || !this.doNotRemoveFromServer.Contains(comp));
	}

	// Token: 0x040044A1 RID: 17569
	public GameObject[] removedFromClient;

	// Token: 0x040044A2 RID: 17570
	public Component[] removedComponentFromClient;

	// Token: 0x040044A3 RID: 17571
	public GameObject[] removedFromServer;

	// Token: 0x040044A4 RID: 17572
	public Component[] removedComponentFromServer;

	// Token: 0x040044A5 RID: 17573
	public Component[] doNotRemoveFromServer;

	// Token: 0x040044A6 RID: 17574
	public Component[] doNotRemoveFromClient;
}
