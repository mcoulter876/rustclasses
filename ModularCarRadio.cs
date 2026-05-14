using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200024E RID: 590
public class ModularCarRadio : global::BaseCombatEntity
{
	// Token: 0x060026A7 RID: 9895 RVA: 0x000F3304 File Offset: 0x000F1504
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ModularCarRadio.OnRpcMessage", 0))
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
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1918716764U, "Server_UpdateRadioIP", this, player, 3f))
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
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1785864031U, "ServerTogglePlay", this, player, 3f))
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

	// Token: 0x060026A8 RID: 9896 RVA: 0x000F3658 File Offset: 0x000F1858
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x060026A9 RID: 9897 RVA: 0x000F3664 File Offset: 0x000F1864
	public void TryForceOff()
	{
		if (this.CarRadio != null)
		{
			this.CarRadio.ServerTogglePlay(false);
		}
	}

	// Token: 0x060026AA RID: 9898 RVA: 0x000F3680 File Offset: 0x000F1880
	public global::BaseVehicleModule GetParentModule()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			global::BaseVehicleModule baseVehicleModule = parentEntity as global::BaseVehicleModule;
			if (baseVehicleModule != null)
			{
				return baseVehicleModule;
			}
		}
		return null;
	}

	// Token: 0x060026AB RID: 9899 RVA: 0x000F36AC File Offset: 0x000F18AC
	public global::ModularCar GetParentCar()
	{
		global::BaseVehicleModule parentModule = this.GetParentModule();
		if (parentModule != null)
		{
			global::ModularCar modularCar = parentModule.Vehicle as global::ModularCar;
			if (modularCar != null)
			{
				return modularCar;
			}
		}
		return null;
	}

	// Token: 0x060026AC RID: 9900 RVA: 0x000F36DC File Offset: 0x000F18DC
	private bool CanPickupRadio(global::BasePlayer player)
	{
		global::ModularCar parentCar = this.GetParentCar();
		return parentCar != null && parentCar.PlayerHasUnlockPermission(player);
	}

	// Token: 0x060026AD RID: 9901 RVA: 0x000F3704 File Offset: 0x000F1904
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return this.CanPickupRadio(player) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x060026AE RID: 9902 RVA: 0x000F3718 File Offset: 0x000F1918
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void ServerTogglePlay(global::BaseEntity.RPCMessage msg)
	{
		this.CarRadio.ServerTogglePlay(msg, true);
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x000F3728 File Offset: 0x000F1928
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void Server_UpdateRadioIP(global::BaseEntity.RPCMessage msg)
	{
		this.CarRadio.Server_UpdateRadioIP(msg);
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x000F3738 File Offset: 0x000F1938
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.CarRadio.Save(info);
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x000F3750 File Offset: 0x000F1950
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		this.CarRadio.Load(info);
		base.Load(info);
	}

	// Token: 0x040014AB RID: 5291
	public global::BoomBox CarRadio;
}
