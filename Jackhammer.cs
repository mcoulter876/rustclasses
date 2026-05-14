using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000223 RID: 547
public class Jackhammer : global::BaseMelee
{
	// Token: 0x0600244E RID: 9294 RVA: 0x000E1F8C File Offset: 0x000E018C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Jackhammer.OnRpcMessage", 0))
		{
			if (rpc == 1699910227U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetEngineStatus ");
				}
				using (TimeWarning.New("Server_SetEngineStatus", 0))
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
							this.Server_SetEngineStatus(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_SetEngineStatus", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x000E20C0 File Offset: 0x000E02C0
	public bool HasAmmo()
	{
		return true;
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x000E20C4 File Offset: 0x000E02C4
	[global::BaseEntity.RPC_Server]
	public void Server_SetEngineStatus(global::BaseEntity.RPCMessage msg)
	{
		this.SetEngineStatus(msg.read.Bit());
	}

	// Token: 0x06002451 RID: 9297 RVA: 0x000E20D8 File Offset: 0x000E02D8
	public void SetEngineStatus(bool on)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, on, false, true);
	}

	// Token: 0x06002452 RID: 9298 RVA: 0x000E20E8 File Offset: 0x000E02E8
	public override void SetHeld(bool bHeld)
	{
		if (!bHeld)
		{
			this.SetEngineStatus(false);
		}
		base.SetHeld(bHeld);
	}

	// Token: 0x040012DA RID: 4826
	public float HotspotBonusScale = 1f;
}
