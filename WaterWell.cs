using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000310 RID: 784
public class WaterWell : global::LiquidContainer
{
	// Token: 0x06003251 RID: 12881 RVA: 0x00142C80 File Offset: 0x00140E80
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WaterWell.OnRpcMessage", 0))
		{
			if (rpc == 2538739344U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Pump ");
				}
				using (TimeWarning.New("RPC_Pump", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2538739344U, "RPC_Pump", this, player, 3f, false))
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
							this.RPC_Pump(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Pump", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x00142E34 File Offset: 0x00141034
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x00142E58 File Offset: 0x00141058
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_Pump(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || player.IsDead() || player.IsSleeping())
		{
			return;
		}
		if (player.metabolism.calories.value < this.caloriesPerPump)
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		player.metabolism.calories.value -= this.caloriesPerPump;
		player.metabolism.SendChangesToClient();
		this.currentPressure = Mathf.Clamp01(this.currentPressure + this.pressurePerPump);
		base.Invoke(new Action(this.StopPump), 1.8f);
		if (this.currentPressure >= 0f)
		{
			base.CancelInvoke(new Action(this.Produce));
			base.Invoke(new Action(this.Produce), 1f);
		}
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06003254 RID: 12884 RVA: 0x00142F50 File Offset: 0x00141150
	public void StopPump()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x00142F68 File Offset: 0x00141168
	public override void OnItemAddedOrRemoved(global::Item item, bool added)
	{
		base.OnItemAddedOrRemoved(item, added);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x00142F7C File Offset: 0x0014117C
	public void Produce()
	{
		base.inventory.AddItem(this.defaultLiquid, this.waterPerPump, 0UL, global::ItemContainer.LimitStack.Existing);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		this.ScheduleTapOff();
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x00142FB4 File Offset: 0x001411B4
	public void ScheduleTapOff()
	{
		base.CancelInvoke(new Action(this.TapOff));
		base.Invoke(new Action(this.TapOff), 1f);
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x00142FE0 File Offset: 0x001411E0
	private void TapOff()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x00142FF0 File Offset: 0x001411F0
	public void ReducePressure()
	{
		float num = UnityEngine.Random.Range(0.1f, 0.2f);
		this.currentPressure = Mathf.Clamp01(this.currentPressure - num);
	}

	// Token: 0x0600325A RID: 12890 RVA: 0x00143020 File Offset: 0x00141220
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.waterwell = Facepunch.Pool.Get<ProtoBuf.WaterWell>();
		info.msg.waterwell.pressure = this.currentPressure;
		info.msg.waterwell.waterLevel = this.GetWaterAmount();
	}

	// Token: 0x0600325B RID: 12891 RVA: 0x00143070 File Offset: 0x00141270
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.waterwell != null)
		{
			this.currentPressure = info.msg.waterwell.pressure;
		}
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x0014309C File Offset: 0x0014129C
	public float GetWaterAmount()
	{
		if (!base.isServer)
		{
			return 0f;
		}
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null)
		{
			return 0f;
		}
		return (float)slot.amount;
	}

	// Token: 0x04001D6C RID: 7532
	public Animator animator;

	// Token: 0x04001D6D RID: 7533
	private const global::BaseEntity.Flags Pumping = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001D6E RID: 7534
	private const global::BaseEntity.Flags WaterFlow = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001D6F RID: 7535
	public float caloriesPerPump = 5f;

	// Token: 0x04001D70 RID: 7536
	public float pressurePerPump = 0.2f;

	// Token: 0x04001D71 RID: 7537
	public float pressureForProduction = 1f;

	// Token: 0x04001D72 RID: 7538
	public float currentPressure;

	// Token: 0x04001D73 RID: 7539
	public int waterPerPump = 50;

	// Token: 0x04001D74 RID: 7540
	public GameObject waterLevelObj;

	// Token: 0x04001D75 RID: 7541
	public float waterLevelObjFullOffset;
}
