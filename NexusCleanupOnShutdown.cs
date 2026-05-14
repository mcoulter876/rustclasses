using System;
using UnityEngine;

// Token: 0x02000F74 RID: 3956
public class NexusCleanupOnShutdown : MonoBehaviour
{
	// Token: 0x060067E2 RID: 26594 RVA: 0x002598C4 File Offset: 0x00257AC4
	public void OnDestroy()
	{
		global::NexusServer.Shutdown();
	}
}
