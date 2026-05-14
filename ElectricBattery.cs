using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000363 RID: 867
public class ElectricBattery : global::IOEntity, global::IInstanceDataReceiver
{
	// Token: 0x06003494 RID: 13460 RVA: 0x001502C0 File Offset: 0x0014E4C0
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x06003495 RID: 13461 RVA: 0x001502C4 File Offset: 0x0014E4C4
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06003496 RID: 13462 RVA: 0x001502C8 File Offset: 0x0014E4C8
	public override int MaximalPowerOutput()
	{
		return this.maxOutput;
	}

	// Token: 0x06003497 RID: 13463 RVA: 0x001502D0 File Offset: 0x0014E4D0
	public int GetActiveDrain()
	{
		if (!base.IsOn())
		{
			return 0;
		}
		return this.activeDrain;
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x001502E4 File Offset: 0x0014E4E4
	public void ReceiveInstanceData(ProtoBuf.Item.InstanceData data)
	{
		this.rustWattSeconds = (float)data.dataInt;
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x001502F4 File Offset: 0x0014E4F4
	public override void ServerInit()
	{
		base.ServerInit();
		this.lastDischargeCheck = 0f;
		global::ElectricBattery.DischargeQueue.Add(this);
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x00150318 File Offset: 0x0014E518
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::ElectricBattery.DischargeQueue.Remove(this);
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x0015032C File Offset: 0x0014E52C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.wasLoaded = true;
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x0015033C File Offset: 0x0014E53C
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		if (createdItem.instanceData == null)
		{
			createdItem.instanceData = new ProtoBuf.Item.InstanceData();
		}
		createdItem.instanceData.ShouldPool = false;
		createdItem.instanceData.dataInt = Mathf.FloorToInt(this.rustWattSeconds);
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x0015037C File Offset: 0x0014E57C
	public override int GetCurrentEnergy()
	{
		return this.currentEnergy;
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x00150384 File Offset: 0x0014E584
	public int GetDrain()
	{
		this.connectedList.Clear();
		this.auxConnectedList.Clear();
		global::IOEntity ioentity = this.outputs[0].connectedTo.Get(true);
		if (ioentity != null)
		{
			int connectedToSlot = this.outputs[0].connectedToSlot;
			if (ioentity.WantsPower(connectedToSlot))
			{
				this.AddConnectedRecursive(ioentity, connectedToSlot, ref this.connectedList);
			}
			else
			{
				this.connectedList.Add(new ValueTuple<global::IOEntity, int>(ioentity, connectedToSlot));
			}
		}
		int num = 0;
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9))
		{
			global::IOEntity ioentity2 = this.outputs[1].connectedTo.Get(true);
			if (ioentity2 != null)
			{
				int connectedToSlot2 = this.outputs[1].connectedToSlot;
				if (ioentity2.WantsPower(connectedToSlot2))
				{
					this.AddConnectedRecursive(ioentity2, connectedToSlot2, ref this.auxConnectedList);
				}
				else
				{
					this.auxConnectedList.Add(new ValueTuple<global::IOEntity, int>(ioentity2, connectedToSlot2));
				}
			}
			foreach (ValueTuple<global::IOEntity, int> valueTuple in this.auxConnectedList)
			{
				if (valueTuple.Item1.ShouldDrainBattery(this))
				{
					num += valueTuple.Item1.DesiredPower(valueTuple.Item2);
					if (num >= 1)
					{
						num = 1;
						break;
					}
				}
			}
		}
		int num2 = num;
		foreach (ValueTuple<global::IOEntity, int> valueTuple2 in this.connectedList)
		{
			if (valueTuple2.Item1.ShouldDrainBattery(this))
			{
				num2 += valueTuple2.Item1.DesiredPower(valueTuple2.Item2);
				if (num2 >= this.maxOutput)
				{
					num2 = this.maxOutput;
					break;
				}
			}
		}
		return num2;
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x00150558 File Offset: 0x0014E758
	public void AddConnectedRecursive(global::IOEntity root, int inputIndex, ref HashSet<ValueTuple<global::IOEntity, int>> listToUse)
	{
		listToUse.Add(new ValueTuple<global::IOEntity, int>(root, inputIndex));
		if (root.WantsPassthroughPower())
		{
			for (int i = 0; i < root.outputs.Length; i++)
			{
				if (root.AllowDrainFrom(i))
				{
					global::IOEntity.IOSlot ioslot = root.outputs[i];
					if (ioslot.type == global::IOEntity.IOType.Electric)
					{
						global::IOEntity ioentity = ioslot.connectedTo.Get(true);
						if (ioentity != null && !listToUse.Contains(new ValueTuple<global::IOEntity, int>(ioentity, ioslot.connectedToSlot)) && ioentity.WantsPower(ioslot.connectedToSlot))
						{
							this.AddConnectedRecursive(ioentity, ioslot.connectedToSlot, ref listToUse);
						}
					}
				}
			}
		}
	}

	// Token: 0x060034A0 RID: 13472 RVA: 0x001505F0 File Offset: 0x0014E7F0
	public override int DesiredPower(int inputIndex = 0)
	{
		if (this.rustWattSeconds >= this.maxCapactiySeconds)
		{
			return 0;
		}
		if (!base.IsFlickering())
		{
			return Mathf.Min(this.currentEnergy, Mathf.FloorToInt((float)this.maxOutput * this.maximumInboundEnergyRatio));
		}
		return this.GetHighestInputFromHistory();
	}

	// Token: 0x060034A1 RID: 13473 RVA: 0x00150630 File Offset: 0x0014E830
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (base.IsFlickering())
		{
			if (this.inputHistory.Count >= 5)
			{
				this.inputHistory.Dequeue();
			}
			this.inputHistory.Enqueue(inputAmount);
		}
		if (inputSlot == 0 && this.rechargable)
		{
			if (!this.IsPowered() && !base.IsFlickering())
			{
				base.CancelInvoke(new Action(this.AddCharge));
				this.lastChargeIn = 0f;
				return;
			}
			if (!base.IsInvoking(new Action(this.AddCharge)))
			{
				base.InvokeRandomized(new Action(this.AddCharge), 1f, 1f, 0.1f);
			}
		}
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x001506E4 File Offset: 0x0014E8E4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot == 0)
		{
			if (base.IsOn())
			{
				return Mathf.FloorToInt((float)this.maxOutput * ((this.rustWattSeconds >= 1f) ? 1f : 0f));
			}
			return 0;
		}
		else
		{
			if (outputSlot != 1)
			{
				return 0;
			}
			if (!base.HasFlag(global::BaseEntity.Flags.Reserved9))
			{
				return 0;
			}
			return 1;
		}
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x0015073C File Offset: 0x0014E93C
	public override bool WantsPower(int inputIndex)
	{
		return this.rustWattSeconds < this.maxCapactiySeconds;
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x0015074C File Offset: 0x0014E94C
	public override void SendAdditionalData(global::BasePlayer player, int slot, bool input)
	{
		int passthroughAmountForAnySlot = base.GetPassthroughAmountForAnySlot(slot, input);
		base.ClientRPC(global::RpcTarget.Player("Client_ReceiveAdditionalData", player), this.currentEnergy, passthroughAmountForAnySlot, this.rustWattSeconds, (float)this.activeDrain);
	}

	// Token: 0x060034A5 RID: 13477 RVA: 0x00150788 File Offset: 0x0014E988
	public override void OnCircuitChanged(bool forceUpdate)
	{
		base.OnCircuitChanged(forceUpdate);
		int drain = this.GetDrain();
		this.activeDrain = drain;
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x001507AC File Offset: 0x0014E9AC
	public void CheckDischarge()
	{
		if (this.rustWattSeconds < 5f)
		{
			this.SetDischarging(false);
			return;
		}
		global::IOEntity x = this.outputs[0].connectedTo.Get(true);
		global::IOEntity x2 = this.outputs[1].connectedTo.Get(true);
		int drain = this.GetDrain();
		this.activeDrain = drain;
		this.SetDischarging(x != null || x2 != null);
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x00150820 File Offset: 0x0014EA20
	public void SetDischarging(bool wantsOn)
	{
		this.SetPassthroughOn(wantsOn);
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x0015082C File Offset: 0x0014EA2C
	private int GetHighestInputFromHistory()
	{
		int num = 0;
		foreach (int num2 in this.inputHistory)
		{
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x00150884 File Offset: 0x0014EA84
	public void TickUsage()
	{
		float oldCharge = this.rustWattSeconds;
		bool flag = this.rustWattSeconds > 0f;
		if (this.rustWattSeconds >= 1f)
		{
			float num = 1f * (float)this.activeDrain;
			this.rustWattSeconds -= num;
		}
		if (this.rustWattSeconds <= 0f)
		{
			this.rustWattSeconds = 0f;
		}
		bool flag2 = this.rustWattSeconds > 0f;
		this.ChargeChanged(oldCharge);
		if (flag != flag2)
		{
			this.MarkDirty();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x0015090C File Offset: 0x0014EB0C
	public virtual void ChargeChanged(float oldCharge)
	{
		bool flag = this.rustWattSeconds > this.maxCapactiySeconds * 0.25f;
		bool flag2 = this.rustWattSeconds > this.maxCapactiySeconds * 0.75f;
		if (base.HasFlag(global::BaseEntity.Flags.Reserved5) != flag || base.HasFlag(global::BaseEntity.Flags.Reserved6) != flag2)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved5, flag, false, true);
			base.SetFlag(global::BaseEntity.Flags.Reserved6, flag2, false, true);
			base.SendNetworkUpdate_Flags();
		}
		this.RefreshFullChargeFlag();
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x00150988 File Offset: 0x0014EB88
	private void RefreshFullChargeFlag()
	{
		bool flag = (float)Mathf.RoundToInt(this.rustWattSeconds / 60f) >= this.maxCapactiySeconds / 60f;
		bool flag2 = base.HasFlag(global::BaseEntity.Flags.Reserved9);
		if (flag && !flag2)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, true, false, true);
			base.MarkDirtyForceUpdateOutputs();
			return;
		}
		if (!flag && flag2 && ((float)this.activeDrain > this.lastChargeIn || this.lastChargeIn == 0f))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
			base.MarkDirtyForceUpdateOutputs();
		}
	}

	// Token: 0x060034AC RID: 13484 RVA: 0x00150A18 File Offset: 0x0014EC18
	public void SetCharge(float charge)
	{
		float oldCharge = this.rustWattSeconds;
		this.rustWattSeconds = charge;
		this.ChargeChanged(oldCharge);
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x00150A3C File Offset: 0x0014EC3C
	public void AddCharge()
	{
		float oldCharge = this.rustWattSeconds;
		float num = (float)Mathf.Min(base.IsFlickering() ? this.GetHighestInputFromHistory() : this.currentEnergy, this.DesiredPower(0)) * 1f * this.chargeRatio;
		this.lastChargeIn = num;
		if (num > 0f)
		{
			this.rustWattSeconds += num;
			this.rustWattSeconds = Mathf.Clamp(this.rustWattSeconds, 0f, this.maxCapactiySeconds);
			this.ChargeChanged(oldCharge);
		}
	}

	// Token: 0x060034AE RID: 13486 RVA: 0x00150AC4 File Offset: 0x0014ECC4
	public void SetPassthroughOn(bool wantsOn)
	{
		if (wantsOn == base.IsOn() && !this.wasLoaded)
		{
			return;
		}
		this.wasLoaded = false;
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		if (base.IsOn())
		{
			if (!base.IsInvoking(new Action(this.TickUsage)))
			{
				base.InvokeRandomized(new Action(this.TickUsage), 1f, 1f, 0.1f);
			}
		}
		else
		{
			base.CancelInvoke(new Action(this.TickUsage));
		}
		this.MarkDirty();
	}

	// Token: 0x060034AF RID: 13487 RVA: 0x00150B4C File Offset: 0x0014ED4C
	public void UnBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x060034B0 RID: 13488 RVA: 0x00150B5C File Offset: 0x0014ED5C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.ioEntity == null)
		{
			info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
		}
		info.msg.ioEntity.genericFloat1 = this.rustWattSeconds;
	}

	// Token: 0x060034B1 RID: 13489 RVA: 0x00150B98 File Offset: 0x0014ED98
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.rustWattSeconds = info.msg.ioEntity.genericFloat1;
		}
	}

	// Token: 0x060034B2 RID: 13490 RVA: 0x00150BC4 File Offset: 0x0014EDC4
	[ServerVar]
	public static void batteryid(ConsoleSystem.Arg arg)
	{
		global::ElectricBattery electricBattery = global::BaseNetworkable.serverEntities.Find(arg.GetEntityID(1, default(NetworkableId))) as global::ElectricBattery;
		if (electricBattery == null)
		{
			arg.ReplyWith("Not a battery");
			return;
		}
		string @string = arg.GetString(0, "");
		if (@string == "charge")
		{
			float oldCharge = electricBattery.rustWattSeconds;
			float num = (float)arg.GetInt(2, (int)electricBattery.maxCapactiySeconds / 60);
			electricBattery.rustWattSeconds = Mathf.Clamp(electricBattery.rustWattSeconds + num * 60f, 0f, electricBattery.maxCapactiySeconds);
			electricBattery.ChargeChanged(oldCharge);
			arg.ReplyWith("Charged " + electricBattery.GetDisplayName().english);
			return;
		}
		if (!(@string == "deplete"))
		{
			arg.ReplyWith("Unknown command");
			return;
		}
		float oldCharge2 = electricBattery.rustWattSeconds;
		electricBattery.rustWattSeconds = 0f;
		electricBattery.ChargeChanged(oldCharge2);
		arg.ReplyWith("Depleted " + electricBattery.GetDisplayName().english);
	}

	// Token: 0x04001F61 RID: 8033
	public int maxOutput;

	// Token: 0x04001F62 RID: 8034
	public float maxCapactiySeconds;

	// Token: 0x04001F63 RID: 8035
	public float rustWattSeconds;

	// Token: 0x04001F64 RID: 8036
	[Tooltip("How much energy we can request from power sources for charging is this value multiplied by our maxOutput")]
	public float maximumInboundEnergyRatio = 4f;

	// Token: 0x04001F65 RID: 8037
	public bool rechargable;

	// Token: 0x04001F66 RID: 8038
	public float chargeRatio = 0.25f;

	// Token: 0x04001F67 RID: 8039
	private int activeDrain;

	// Token: 0x04001F68 RID: 8040
	private float lastChargeIn;

	// Token: 0x04001F69 RID: 8041
	private const float tickRateSeconds = 1f;

	// Token: 0x04001F6A RID: 8042
	public const global::BaseEntity.Flags Flag_HalfFull = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001F6B RID: 8043
	public const global::BaseEntity.Flags Flag_VeryFull = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04001F6C RID: 8044
	public const global::BaseEntity.Flags Flag_Full = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001F6D RID: 8045
	private bool wasLoaded;

	// Token: 0x04001F6E RID: 8046
	private TimeSince lastDischargeCheck;

	// Token: 0x04001F6F RID: 8047
	[TupleElementNames(new string[]
	{
		"entity",
		"inputIndex"
	})]
	private HashSet<ValueTuple<global::IOEntity, int>> connectedList = new HashSet<ValueTuple<global::IOEntity, int>>();

	// Token: 0x04001F70 RID: 8048
	[TupleElementNames(new string[]
	{
		"entity",
		"inputIndex"
	})]
	private HashSet<ValueTuple<global::IOEntity, int>> auxConnectedList = new HashSet<ValueTuple<global::IOEntity, int>>();

	// Token: 0x04001F71 RID: 8049
	[ServerVar(Saved = true)]
	public static float DischargeBudgetMs = 0.05f;

	// Token: 0x04001F72 RID: 8050
	public static global::ElectricBattery.DischargeWorkQueue DischargeQueue = new global::ElectricBattery.DischargeWorkQueue();

	// Token: 0x04001F73 RID: 8051
	private Queue<int> inputHistory = new Queue<int>();

	// Token: 0x04001F74 RID: 8052
	private const int inputHistorySize = 5;

	// Token: 0x02000364 RID: 868
	public class DischargeWorkQueue : PersistentObjectWorkQueue<global::ElectricBattery>
	{
		// Token: 0x060034B5 RID: 13493 RVA: 0x00150D30 File Offset: 0x0014EF30
		protected override void RunJob(global::ElectricBattery entity)
		{
			if (entity.lastDischargeCheck < 1f)
			{
				return;
			}
			entity.lastDischargeCheck = 0f;
			entity.CheckDischarge();
		}
	}
}
