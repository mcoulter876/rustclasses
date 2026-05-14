using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200024D RID: 589
public class ModularCarOven : global::BaseOven
{
	// Token: 0x060026A0 RID: 9888 RVA: 0x000F3078 File Offset: 0x000F1278
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ModularCarOven.OnRpcMessage", 0))
		{
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SVSwitch ");
				}
				using (TimeWarning.New("SVSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(4167839872U, "SVSwitch", this, player, 3f, false))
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
							this.SVSwitch(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SVSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x060026A1 RID: 9889 RVA: 0x000F322C File Offset: 0x000F142C
	private global::BaseVehicleModule ModuleParent
	{
		get
		{
			if (this.moduleParent != null)
			{
				return this.moduleParent;
			}
			this.moduleParent = (base.GetParentEntity() as global::BaseVehicleModule);
			return this.moduleParent;
		}
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x000F325C File Offset: 0x000F145C
	public override void ResetState()
	{
		base.ResetState();
		this.moduleParent = null;
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x000F326C File Offset: 0x000F146C
	protected override void SVSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (this.ModuleParent == null || !this.ModuleParent.CanBeLooted(msg.player) || global::WaterLevel.Test(base.transform.position, true, false, null))
		{
			return;
		}
		base.SVSwitch(msg);
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x000F32AC File Offset: 0x000F14AC
	public override bool PlayerOpenLoot(global::BasePlayer player, string panelToOpen = "", bool doPositionChecks = true)
	{
		return !(this.ModuleParent == null) && this.ModuleParent.CanBeLooted(player) && base.PlayerOpenLoot(player, panelToOpen, doPositionChecks);
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x000F32D8 File Offset: 0x000F14D8
	protected override void OnCooked()
	{
		base.OnCooked();
		if (global::WaterLevel.Test(base.transform.position, true, false, null))
		{
			this.StopCooking();
		}
	}

	// Token: 0x040014AA RID: 5290
	private global::BaseVehicleModule moduleParent;
}
