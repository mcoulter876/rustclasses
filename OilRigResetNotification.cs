using System;
using ConVar;
using Network;
using UnityEngine;

// Token: 0x02000258 RID: 600
public class OilRigResetNotification : global::BaseEntity
{
	// Token: 0x06002756 RID: 10070 RVA: 0x000F8BB0 File Offset: 0x000F6DB0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("OilRigResetNotification.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x000F8BF0 File Offset: 0x000F6DF0
	public void OnPuzzleReset()
	{
		this.Server_HandlePuzzleReset();
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x000F8BF8 File Offset: 0x000F6DF8
	public void Server_HandlePuzzleReset()
	{
		if (ConVar.Global.legacymonumentnotifications)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoLegacyMonumentNotification"), (byte)this.oilRigType);
			return;
		}
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PuzzleResetRPC"), (byte)this.oilRigType);
	}

	// Token: 0x04001562 RID: 5474
	[SerializeField]
	private global::OilRigResetNotification.OilRigType oilRigType;

	// Token: 0x04001563 RID: 5475
	[SerializeField]
	private Translate.Phrase smallRigResetPhrase;

	// Token: 0x04001564 RID: 5476
	[SerializeField]
	private Translate.Phrase largeRigResetPhrase;

	// Token: 0x02000259 RID: 601
	private enum OilRigType
	{
		// Token: 0x04001566 RID: 5478
		Undefined,
		// Token: 0x04001567 RID: 5479
		Small,
		// Token: 0x04001568 RID: 5480
		Large
	}
}
