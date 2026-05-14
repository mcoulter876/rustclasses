using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002D0 RID: 720
public class SteamInventory : global::EntityComponent<global::BasePlayer>
{
	// Token: 0x06002E8A RID: 11914 RVA: 0x0012878C File Offset: 0x0012698C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SteamInventory.OnRpcMessage", 0))
		{
			if (rpc == 643458331U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdateSteamInventory ");
				}
				using (TimeWarning.New("UpdateSteamInventory", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(643458331U, "UpdateSteamInventory", this.GetBaseEntity(), player, false))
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
							this.UpdateSteamInventory(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in UpdateSteamInventory", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x00128940 File Offset: 0x00126B40
	public bool HasItem(int itemid)
	{
		if (!base.baseEntity.DefaultSkinAccess)
		{
			return base.baseEntity.AllSkinsUnlocked;
		}
		if (this.Items == null)
		{
			return false;
		}
		IPlayerItem[] items = this.Items;
		for (int i = 0; i < items.Length; i++)
		{
			if (items[i].DefinitionId == itemid)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x00128994 File Offset: 0x00126B94
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server]
	private Task UpdateSteamInventory(global::BaseEntity.RPCMessage msg)
	{
		global::SteamInventory.<UpdateSteamInventory>d__3 <UpdateSteamInventory>d__;
		<UpdateSteamInventory>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<UpdateSteamInventory>d__.<>4__this = this;
		<UpdateSteamInventory>d__.msg = msg;
		<UpdateSteamInventory>d__.<>1__state = -1;
		<UpdateSteamInventory>d__.<>t__builder.Start<global::SteamInventory.<UpdateSteamInventory>d__3>(ref <UpdateSteamInventory>d__);
		return <UpdateSteamInventory>d__.<>t__builder.Task;
	}

	// Token: 0x04001A43 RID: 6723
	public IPlayerItem[] Items;
}
