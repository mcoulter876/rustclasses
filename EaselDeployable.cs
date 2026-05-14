using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001D8 RID: 472
public class EaselDeployable : global::DecorDeployable
{
	// Token: 0x060020BB RID: 8379 RVA: 0x000CAC0C File Offset: 0x000C8E0C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("EaselDeployable.OnRpcMessage", 0))
		{
			if (rpc == 1365820335U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StartPainting ");
				}
				using (TimeWarning.New("Server_StartPainting", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1365820335U, "Server_StartPainting", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1365820335U, "Server_StartPainting", this, player, 6f, false))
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
							this.Server_StartPainting(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_StartPainting", true);
					}
				}
				return true;
			}
			if (rpc == 3444709649U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_StopPainting ");
				}
				using (TimeWarning.New("Server_StopPainting", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3444709649U, "Server_StopPainting", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3444709649U, "Server_StopPainting", this, player, 6f, false))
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
							this.Server_StopPainting(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in Server_StopPainting", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020BC RID: 8380 RVA: 0x000CAF60 File Offset: 0x000C9160
	public void SetPainting(global::IEaselPaintable newPaintable)
	{
		this.paintable = newPaintable;
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.paintable != null, false, true);
		global::IEaselPaintable easelPaintable = this.paintable;
	}

	// Token: 0x060020BD RID: 8381 RVA: 0x000CAF88 File Offset: 0x000C9188
	public void RemovePainting(global::IEaselPaintable newSign)
	{
		if (newSign != this.paintable)
		{
			return;
		}
		this.paintable = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x060020BE RID: 8382 RVA: 0x000CAFAC File Offset: 0x000C91AC
	public override void OnDied(global::HitInfo info)
	{
		if (this.paintable != null)
		{
			global::DecayEntity component = this.paintable.GameObject.GetComponent<global::DecayEntity>();
			if (component != null)
			{
				global::Item item = global::ItemManager.Create(component.pickup.itemTarget, 1, 0UL, true);
				this.paintable.SaveSignageToItem(item);
				item.CreateWorldObject(this.cameraPaintingAnchor.position, default(Quaternion), null, 0U);
				component.Die(null);
			}
		}
		base.OnDied(info);
	}

	// Token: 0x060020BF RID: 8383 RVA: 0x000CB028 File Offset: 0x000C9228
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.MaxDistance(6f)]
	[global::BaseEntity.RPC_Server]
	public void Server_StartPainting(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x060020C0 RID: 8384 RVA: 0x000CB02C File Offset: 0x000C922C
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(6f)]
	public void Server_StopPainting(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x060020C1 RID: 8385 RVA: 0x000CB030 File Offset: 0x000C9230
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x0400104D RID: 4173
	[Header("Painting Easel")]
	public Transform easelTopBar;

	// Token: 0x0400104E RID: 4174
	public Transform easelBottomBar;

	// Token: 0x0400104F RID: 4175
	public Transform cameraPaintingAnchor;

	// Token: 0x04001050 RID: 4176
	public global::IEaselPaintable paintable;

	// Token: 0x04001051 RID: 4177
	private const global::BaseEntity.Flags HasPaintingFlag = global::BaseEntity.Flags.Reserved3;
}
