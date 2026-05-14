using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001EE RID: 494
public class GestureDoor : global::Door
{
	// Token: 0x060021D4 RID: 8660 RVA: 0x000D17D0 File Offset: 0x000CF9D0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("GestureDoor.OnRpcMessage", 0))
		{
			if (rpc == 872065295U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerKick ");
				}
				using (TimeWarning.New("ServerKick", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(872065295U, "ServerKick", this, player, 3f, false))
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
							this.ServerKick(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ServerKick", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060021D5 RID: 8661 RVA: 0x000D1984 File Offset: 0x000CFB84
	protected override void OnPlayerOpenedDoor(global::BasePlayer p)
	{
		base.OnPlayerOpenedDoor(p);
		if (this.wasKick)
		{
			p.Server_StartGesture(this.KickGesture, global::BasePlayer.GestureStartSource.ServerAction, false);
		}
		else
		{
			p.Server_StartGesture(this.OpenGesture, global::BasePlayer.GestureStartSource.ServerAction, false);
		}
		this.wasKick = false;
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x000D19BC File Offset: 0x000CFBBC
	protected override bool ShouldDelayOpen(global::BasePlayer player, out float delay)
	{
		delay = this.PushAnimationDelay;
		if (this.wasKick)
		{
			delay = this.KickAnimationDelay;
		}
		if (player.GetHeldEntity() != null)
		{
			delay += this.WeaponAdditiveDelay;
		}
		return delay > 0f;
	}

	// Token: 0x060021D7 RID: 8663 RVA: 0x000D19F8 File Offset: 0x000CFBF8
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void ServerKick(global::BaseEntity.RPCMessage msg)
	{
		this.wasKick = true;
		base.RPC_OpenDoor(msg);
	}

	// Token: 0x04001110 RID: 4368
	public global::GestureConfig OpenGesture;

	// Token: 0x04001111 RID: 4369
	public global::GestureConfig KickGesture;

	// Token: 0x04001112 RID: 4370
	public float KickAnimationDelay = 1f;

	// Token: 0x04001113 RID: 4371
	public float PushAnimationDelay = 0.25f;

	// Token: 0x04001114 RID: 4372
	public float WeaponAdditiveDelay = 0.1f;

	// Token: 0x04001115 RID: 4373
	private bool wasKick;
}
