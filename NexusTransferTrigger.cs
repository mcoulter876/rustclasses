using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200004E RID: 78
public class NexusTransferTrigger : global::BaseMonoBehaviour, IServerComponent
{
	// Token: 0x0600014D RID: 333 RVA: 0x00007FD0 File Offset: 0x000061D0
	protected void Start()
	{
		this._controller = (this.Controller as global::INexusTransferTriggerController);
		if (this._controller == null)
		{
			Debug.LogError("NexusTransferTrigger doesn't have a valid controller assigned!", this);
		}
	}

	// Token: 0x0600014E RID: 334 RVA: 0x00007FF8 File Offset: 0x000061F8
	protected void OnTriggerEnter(Collider other)
	{
		global::NexusTransferTrigger.<>c__DisplayClass4_0 CS$<>8__locals1 = new global::NexusTransferTrigger.<>c__DisplayClass4_0();
		if (this._controller == null)
		{
			return;
		}
		ValueTuple<string, string> transferDestination = this._controller.GetTransferDestination();
		CS$<>8__locals1.zoneKey = transferDestination.Item1;
		CS$<>8__locals1.method = transferDestination.Item2;
		if (string.IsNullOrEmpty(CS$<>8__locals1.zoneKey))
		{
			return;
		}
		CS$<>8__locals1.entity = other.gameObject.ToBaseEntity(false);
		if (CS$<>8__locals1.entity == null)
		{
			return;
		}
		global::BaseEntity baseEntity = global::NexusServer.FindRootEntity(CS$<>8__locals1.entity, true);
		if (!this._controller.CanTransfer(baseEntity))
		{
			return;
		}
		if (!global::NexusTransferTrigger.PendingEntities.Add(baseEntity))
		{
			return;
		}
		CS$<>8__locals1.<OnTriggerEnter>g__TransferAndWait|0();
	}

	// Token: 0x04000148 RID: 328
	[Tooltip("Must implement INexusTransferTriggerController!")]
	public MonoBehaviour Controller;

	// Token: 0x04000149 RID: 329
	private static readonly HashSet<global::BaseEntity> PendingEntities = new HashSet<global::BaseEntity>();

	// Token: 0x0400014A RID: 330
	private global::INexusTransferTriggerController _controller;
}
