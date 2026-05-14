using System;
using UnityEngine;

// Token: 0x020007E7 RID: 2023
public class DoorWithLock : global::Door
{
	// Token: 0x04003442 RID: 13378
	[Header("Lock Settings")]
	[global::ItemSelector]
	public global::GameObjectRef lockObject;
}
