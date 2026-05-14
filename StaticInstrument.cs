using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002CF RID: 719
public class StaticInstrument : global::BaseMountable
{
	// Token: 0x06002E85 RID: 11909 RVA: 0x00128454 File Offset: 0x00126654
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StaticInstrument.OnRpcMessage", 0))
		{
			if (rpc == 1625188589U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_PlayNote ");
				}
				using (TimeWarning.New("Server_PlayNote", 0))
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
							this.Server_PlayNote(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_PlayNote", true);
					}
				}
				return true;
			}
			if (rpc == 705843933U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StopNote ");
				}
				using (TimeWarning.New("Server_StopNote", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_StopNote(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_StopNote", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E86 RID: 11910 RVA: 0x001286D0 File Offset: 0x001268D0
	[global::BaseEntity.RPC_Server]
	private void Server_PlayNote(global::BaseEntity.RPCMessage msg)
	{
		int arg = msg.read.Int32();
		int arg2 = msg.read.Int32();
		int arg3 = msg.read.Int32();
		float num = msg.read.Float();
		if (num.IsNaNOrInfinity())
		{
			return;
		}
		this.KeyController.ProcessServerPlayedNote(this.GetMounted());
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_PlayNote"), arg, arg2, arg3, num);
	}

	// Token: 0x06002E87 RID: 11911 RVA: 0x0012873C File Offset: 0x0012693C
	[global::BaseEntity.RPC_Server]
	private void Server_StopNote(global::BaseEntity.RPCMessage msg)
	{
		int arg = msg.read.Int32();
		int arg2 = msg.read.Int32();
		int arg3 = msg.read.Int32();
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_StopNote"), arg, arg2, arg3);
	}

	// Token: 0x06002E88 RID: 11912 RVA: 0x00128780 File Offset: 0x00126980
	public override bool IsInstrument()
	{
		return true;
	}

	// Token: 0x04001A3F RID: 6719
	public AnimatorOverrideController AnimatorOverride;

	// Token: 0x04001A40 RID: 6720
	public bool ShowDeployAnimation;

	// Token: 0x04001A41 RID: 6721
	public global::InstrumentKeyController KeyController;

	// Token: 0x04001A42 RID: 6722
	public bool ShouldSuppressHandsAnimationLayer;
}
