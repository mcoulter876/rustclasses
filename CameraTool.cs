using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000171 RID: 369
public class CameraTool : global::HeldEntity
{
	// Token: 0x06001C3C RID: 7228 RVA: 0x000AB4F8 File Offset: 0x000A96F8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CameraTool.OnRpcMessage", 0))
		{
			if (rpc == 3167878597U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVNoteScreenshot ");
				}
				using (TimeWarning.New("SVNoteScreenshot", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(3167878597U, "SVNoteScreenshot", this, player, false))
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
							this.SVNoteScreenshot(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SVNoteScreenshot", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001C3D RID: 7229 RVA: 0x000AB6A8 File Offset: 0x000A98A8
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private void SVNoteScreenshot(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x04000CBB RID: 3259
	public global::GameObjectRef screenshotEffect;
}
