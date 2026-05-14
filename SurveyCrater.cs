using System;
using ConVar;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002D7 RID: 727
public class SurveyCrater : global::BaseCombatEntity
{
	// Token: 0x06002F13 RID: 12051 RVA: 0x0012BC5C File Offset: 0x00129E5C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SurveyCrater.OnRpcMessage", 0))
		{
			if (rpc == 3491246334U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - AnalysisComplete ");
				}
				using (TimeWarning.New("AnalysisComplete", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.AnalysisComplete(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in AnalysisComplete", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F14 RID: 12052 RVA: 0x0012BD90 File Offset: 0x00129F90
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.RemoveMe), 1800f);
	}

	// Token: 0x06002F15 RID: 12053 RVA: 0x0012BDB0 File Offset: 0x00129FB0
	public override void OnAttacked(global::HitInfo info)
	{
		bool isServer = base.isServer;
		base.OnAttacked(info);
	}

	// Token: 0x06002F16 RID: 12054 RVA: 0x0012BDC0 File Offset: 0x00129FC0
	public void RemoveMe()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002F17 RID: 12055 RVA: 0x0012BDCC File Offset: 0x00129FCC
	[global::BaseEntity.RPC_Server]
	public void AnalysisComplete(global::BaseEntity.RPCMessage msg)
	{
		Interface.CallHook("OnAnalysisComplete", this, msg.player);
	}

	// Token: 0x06002F18 RID: 12056 RVA: 0x0012BDE0 File Offset: 0x00129FE0
	public override float AntiHackPadding()
	{
		return 2f;
	}

	// Token: 0x04001AA3 RID: 6819
	private global::ResourceDispenser resourceDispenser;
}
