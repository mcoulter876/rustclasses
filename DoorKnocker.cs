using System;
using Network;
using Oxide.Core;
using UnityEngine;

// Token: 0x020001D2 RID: 466
public class DoorKnocker : global::BaseCombatEntity
{
	// Token: 0x0600205F RID: 8287 RVA: 0x000C8A18 File Offset: 0x000C6C18
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DoorKnocker.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002060 RID: 8288 RVA: 0x000C8A58 File Offset: 0x000C6C58
	public void Knock(global::BasePlayer player)
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("ClientKnock"), player.transform.position);
		Interface.CallHook("OnDoorKnocked", this, player);
	}

	// Token: 0x04000FEF RID: 4079
	public Animator knocker1;

	// Token: 0x04000FF0 RID: 4080
	public Animator knocker2;
}
