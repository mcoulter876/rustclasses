using System;
using UnityEngine;

// Token: 0x02000806 RID: 2054
public class HideIfOwnerFirstPerson : global::EntityComponent<global::BaseEntity>, IClientComponent, global::IViewModeChanged
{
	// Token: 0x04003492 RID: 13458
	public GameObject[] disableGameObjects;

	// Token: 0x04003493 RID: 13459
	public bool worldModelEffect;
}
