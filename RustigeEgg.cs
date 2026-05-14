using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200029D RID: 669
public class RustigeEgg : global::BaseCombatEntity
{
	// Token: 0x06002BDA RID: 11226 RVA: 0x001166E8 File Offset: 0x001148E8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RustigeEgg.OnRpcMessage", 0))
		{
			if (rpc == 4254195175U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Open ");
				}
				using (TimeWarning.New("RPC_Open", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4254195175U, "RPC_Open", this, player, 3f))
						{
							return true;
						}
					}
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
							this.RPC_Open(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Open", true);
					}
				}
				return true;
			}
			if (rpc == 1455840454U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Spin ");
				}
				using (TimeWarning.New("RPC_Spin", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1455840454U, "RPC_Spin", this, player, 3f))
						{
							return true;
						}
					}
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
							this.RPC_Spin(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Spin", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002BDB RID: 11227 RVA: 0x00116A04 File Offset: 0x00114C04
	public bool IsSpinning()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x00116A14 File Offset: 0x00114C14
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Spin(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x00116A18 File Offset: 0x00114C18
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_Open(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		bool flag = msg.read.Bit();
		if (flag == base.IsOpen())
		{
			return;
		}
		if (flag)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("FaceEggPosition"), msg.player.eyes.position);
			base.Invoke(new Action(this.CloseEgg), 60f);
		}
		else
		{
			base.CancelInvoke(new Action(this.CloseEgg));
		}
		base.SetFlag(global::BaseEntity.Flags.Open, flag, false, false);
		if (this.IsSpinning() && flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
		}
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x00116AC0 File Offset: 0x00114CC0
	public void CloseEgg()
	{
		base.SetFlag(global::BaseEntity.Flags.Open, false, false, true);
	}

	// Token: 0x04001851 RID: 6225
	public const global::BaseEntity.Flags Flag_Spin = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001852 RID: 6226
	public Transform eggRotationTransform;
}
