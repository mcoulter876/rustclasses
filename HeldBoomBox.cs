using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001F7 RID: 503
public class HeldBoomBox : global::HeldEntity, global::ICassettePlayer
{
	// Token: 0x06002299 RID: 8857 RVA: 0x000D69D0 File Offset: 0x000D4BD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("HeldBoomBox.OnRpcMessage", 0))
		{
			if (rpc == 1918716764U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_UpdateRadioIP ");
				}
				using (TimeWarning.New("Server_UpdateRadioIP", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1918716764U, "Server_UpdateRadioIP", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1918716764U, "Server_UpdateRadioIP", this, player))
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
							this.Server_UpdateRadioIP(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_UpdateRadioIP", true);
					}
				}
				return true;
			}
			if (rpc == 1785864031U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ServerTogglePlay ");
				}
				using (TimeWarning.New("ServerTogglePlay", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1785864031U, "ServerTogglePlay", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1785864031U, "ServerTogglePlay", this, player))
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
							this.ServerTogglePlay(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in ServerTogglePlay", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x0600229A RID: 8858 RVA: 0x000D6D18 File Offset: 0x000D4F18
	public global::BaseEntity ToBaseEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x000D6D1C File Offset: 0x000D4F1C
	public override void ServerInit()
	{
		base.ServerInit();
		this.BoxController.HurtCallback = new Action<float>(this.HurtCallback);
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x000D6D3C File Offset: 0x000D4F3C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	public void ServerTogglePlay(global::BaseEntity.RPCMessage msg)
	{
		this.BoxController.ServerTogglePlay(msg, false);
	}

	// Token: 0x0600229D RID: 8861 RVA: 0x000D6D4C File Offset: 0x000D4F4C
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server]
	private void Server_UpdateRadioIP(global::BaseEntity.RPCMessage msg)
	{
		this.BoxController.Server_UpdateRadioIP(msg);
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x000D6D5C File Offset: 0x000D4F5C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.BoxController.Save(info);
	}

	// Token: 0x0600229F RID: 8863 RVA: 0x000D6D74 File Offset: 0x000D4F74
	public void OnCassetteInserted(global::Cassette c)
	{
		this.BoxController.OnCassetteInserted(c);
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x000D6D84 File Offset: 0x000D4F84
	public void OnCassetteRemoved(global::Cassette c)
	{
		this.BoxController.OnCassetteRemoved(c);
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x000D6D94 File Offset: 0x000D4F94
	public bool ClearRadioByUserId(ulong id)
	{
		return this.BoxController.ClearRadioByUserId(id);
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x000D6DA4 File Offset: 0x000D4FA4
	public void HurtCallback(float amount)
	{
		if (base.GetOwnerPlayer() != null && base.GetOwnerPlayer().IsSleeping())
		{
			this.BoxController.ServerTogglePlay(false);
			return;
		}
		global::Item item = this.GetItem();
		if (item == null)
		{
			return;
		}
		item.LoseCondition(amount);
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x000D6DE0 File Offset: 0x000D4FE0
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (base.IsDisabled())
		{
			this.BoxController.ServerTogglePlay(false);
		}
	}

	// Token: 0x060022A4 RID: 8868 RVA: 0x000D6DFC File Offset: 0x000D4FFC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		this.BoxController.Load(info);
		base.Load(info);
	}

	// Token: 0x0400117B RID: 4475
	public global::BoomBox BoxController;

	// Token: 0x0400117C RID: 4476
	public global::SwapKeycard cassetteSwapper;
}
