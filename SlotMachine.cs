using System;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002B6 RID: 694
public class SlotMachine : global::BaseMountable, global::INotifyLOD
{
	// Token: 0x06002D5F RID: 11615 RVA: 0x00120058 File Offset: 0x0011E258
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SlotMachine.OnRpcMessage", 0))
		{
			if (rpc == 1251063754U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Deposit ");
				}
				using (TimeWarning.New("RPC_Deposit", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1251063754U, "RPC_Deposit", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Deposit(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Deposit", true);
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
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1455840454U, "RPC_Spin", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_Spin(rpc3);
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
			if (rpc == 3942337446U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestMultiplierChange ");
				}
				using (TimeWarning.New("Server_RequestMultiplierChange", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3942337446U, "Server_RequestMultiplierChange", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3942337446U, "Server_RequestMultiplierChange", this, player, 3f, false))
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
							this.Server_RequestMultiplierChange(msg2);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in Server_RequestMultiplierChange", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700032B RID: 811
	// (get) Token: 0x06002D60 RID: 11616 RVA: 0x001204F8 File Offset: 0x0011E6F8
	private bool IsSpinning
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved2);
		}
	}

	// Token: 0x1700032C RID: 812
	// (get) Token: 0x06002D61 RID: 11617 RVA: 0x00120508 File Offset: 0x0011E708
	// (set) Token: 0x06002D62 RID: 11618 RVA: 0x00120510 File Offset: 0x0011E710
	public int CurrentMultiplier { get; private set; } = 1;

	// Token: 0x06002D63 RID: 11619 RVA: 0x0012051C File Offset: 0x0011E71C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.slotMachine = Facepunch.Pool.Get<ProtoBuf.SlotMachine>();
		info.msg.slotMachine.oldResult1 = this.SpinResultPrevious1;
		info.msg.slotMachine.oldResult2 = this.SpinResultPrevious2;
		info.msg.slotMachine.oldResult3 = this.SpinResultPrevious3;
		info.msg.slotMachine.newResult1 = this.SpinResult1;
		info.msg.slotMachine.newResult2 = this.SpinResult2;
		info.msg.slotMachine.newResult3 = this.SpinResult3;
		info.msg.slotMachine.isSpinning = this.IsSpinning;
		info.msg.slotMachine.spinTime = this.SpinTime;
		info.msg.slotMachine.storageID = this.StorageInstance.uid;
		info.msg.slotMachine.multiplier = this.CurrentMultiplier;
	}

	// Token: 0x06002D64 RID: 11620 RVA: 0x00120624 File Offset: 0x0011E824
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.slotMachine != null)
		{
			this.SpinResultPrevious1 = info.msg.slotMachine.oldResult1;
			this.SpinResultPrevious2 = info.msg.slotMachine.oldResult2;
			this.SpinResultPrevious3 = info.msg.slotMachine.oldResult3;
			this.SpinResult1 = info.msg.slotMachine.newResult1;
			this.SpinResult2 = info.msg.slotMachine.newResult2;
			this.SpinResult3 = info.msg.slotMachine.newResult3;
			this.CurrentMultiplier = info.msg.slotMachine.multiplier;
			if (base.isServer)
			{
				this.SpinTime = info.msg.slotMachine.spinTime;
			}
			this.StorageInstance.uid = info.msg.slotMachine.storageID;
			if (info.fromDisk && base.isServer)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
			}
		}
	}

	// Token: 0x06002D65 RID: 11621 RVA: 0x0012073C File Offset: 0x0011E93C
	public override global::BaseVehicle VehicleParent()
	{
		return null;
	}

	// Token: 0x06002D66 RID: 11622 RVA: 0x00120740 File Offset: 0x0011E940
	public override float GetComfort()
	{
		return 1f;
	}

	// Token: 0x06002D67 RID: 11623 RVA: 0x00120748 File Offset: 0x0011E948
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.StoragePrefab.resourcePath, default(Vector3), default(Quaternion), true);
			baseEntity.Spawn();
			baseEntity.SetParent(this, false, false);
			this.StorageInstance.Set(baseEntity);
		}
	}

	// Token: 0x06002D68 RID: 11624 RVA: 0x001207A8 File Offset: 0x0011E9A8
	internal override void DoServerDestroy()
	{
		global::SlotMachineStorage slotMachineStorage = this.StorageInstance.Get(base.isServer) as global::SlotMachineStorage;
		if (slotMachineStorage.IsValid())
		{
			slotMachineStorage.DropItems(null);
		}
		base.DoServerDestroy();
	}

	// Token: 0x06002D69 RID: 11625 RVA: 0x001207E4 File Offset: 0x0011E9E4
	private int GetBettingAmount()
	{
		global::SlotMachineStorage component = this.StorageInstance.Get(base.isServer).GetComponent<global::SlotMachineStorage>();
		if (component == null)
		{
			return 0;
		}
		global::Item slot = component.inventory.GetSlot(0);
		if (slot != null)
		{
			return slot.amount;
		}
		return 0;
	}

	// Token: 0x06002D6A RID: 11626 RVA: 0x0012082C File Offset: 0x0011EA2C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_Spin(global::BaseEntity.RPCMessage rpc)
	{
		if (this.IsSpinning)
		{
			return;
		}
		if (rpc.player != this.GetMounted())
		{
			return;
		}
		global::SlotMachineStorage component = this.StorageInstance.Get(base.isServer).GetComponent<global::SlotMachineStorage>();
		int num = (int)this.PayoutSettings.SpinCost.amount * this.CurrentMultiplier;
		if (this.GetBettingAmount() < num)
		{
			return;
		}
		if (rpc.player == null)
		{
			return;
		}
		global::BasePlayer player = rpc.player;
		this.CurrentSpinPlayer = player;
		player.inventory.loot.Clear();
		global::Item slot = component.inventory.GetSlot(0);
		int amount = 0;
		if (slot != null)
		{
			if (slot.amount > num)
			{
				slot.MarkDirty();
				slot.amount -= num;
				amount = slot.amount;
			}
			else
			{
				slot.amount -= num;
				slot.RemoveFromContainer();
			}
		}
		component.UpdateAmount(amount);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		this.SpinResultPrevious1 = this.SpinResult1;
		this.SpinResultPrevious2 = this.SpinResult2;
		this.SpinResultPrevious3 = this.SpinResult3;
		this.CalculateSpinResults();
		this.SpinTime = UnityEngine.Time.time;
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_OnSpin"), (sbyte)this.SpinResult1, (sbyte)this.SpinResult2, (sbyte)this.SpinResult3);
		base.Invoke(new Action(this.CheckPayout), this.SpinDuration);
	}

	// Token: 0x06002D6B RID: 11627 RVA: 0x00120994 File Offset: 0x0011EB94
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_Deposit(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			return;
		}
		if (this.StorageInstance.IsValid(base.isServer))
		{
			this.StorageInstance.Get(base.isServer).GetComponent<global::StorageContainer>().PlayerOpenLoot(player, "", false);
		}
	}

	// Token: 0x06002D6C RID: 11628 RVA: 0x001209F8 File Offset: 0x0011EBF8
	private void CheckPayout()
	{
		bool flag = false;
		if (this.PayoutSettings != null)
		{
			global::SlotMachinePayoutSettings.PayoutInfo payoutInfo;
			int num;
			if (this.CalculatePayout(out payoutInfo, out num))
			{
				int num2 = ((int)payoutInfo.Item.amount + num) * this.CurrentMultiplier;
				global::BaseEntity baseEntity = this.StorageInstance.Get(true);
				if (baseEntity != null)
				{
					global::SlotMachineStorage slotMachineStorage = baseEntity as global::SlotMachineStorage;
					if (slotMachineStorage != null)
					{
						global::Item slot = slotMachineStorage.inventory.GetSlot(1);
						if (slot != null)
						{
							slot.amount += num2;
							slot.MarkDirty();
						}
						else
						{
							global::ItemManager.Create(payoutInfo.Item.itemDef, num2, 0UL, true).MoveToContainer(slotMachineStorage.inventory, 1, true, false, null, true);
						}
					}
				}
				if (this.CurrentSpinPlayer.IsValid() && this.CurrentSpinPlayer == this.GetMounted())
				{
					this.CurrentSpinPlayer.ChatMessage(string.Format("You received {0}x {1} for slots payout!", num2, payoutInfo.Item.itemDef.displayName.english));
				}
				Facepunch.Rust.Analytics.Azure.OnGamblingResult(this.CurrentSpinPlayer, this, (int)this.PayoutSettings.SpinCost.amount * this.CurrentMultiplier, num2, null);
				if (payoutInfo.OverrideWinEffect != null && payoutInfo.OverrideWinEffect.isValid)
				{
					global::Effect.server.Run(payoutInfo.OverrideWinEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				}
				else if (this.PayoutSettings.DefaultWinEffect != null && this.PayoutSettings.DefaultWinEffect.isValid)
				{
					global::Effect.server.Run(this.PayoutSettings.DefaultWinEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
				}
				if (payoutInfo.OverrideWinEffect != null && payoutInfo.OverrideWinEffect.isValid)
				{
					flag = true;
				}
			}
			else
			{
				Facepunch.Rust.Analytics.Azure.OnGamblingResult(this.CurrentSpinPlayer, this, (int)this.PayoutSettings.SpinCost.amount * this.CurrentMultiplier, 0, null);
			}
		}
		else
		{
			Debug.LogError(string.Format("Failed to process spin results: PayoutSettings != null {0} CurrentSpinPlayer.IsValid {1} CurrentSpinPlayer == mounted {2}", this.PayoutSettings != null, this.CurrentSpinPlayer.IsValid(), this.CurrentSpinPlayer == this.GetMounted()));
		}
		if (!flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		}
		else
		{
			base.Invoke(new Action(this.DelayedSpinningReset), 4f);
		}
		this.CurrentSpinPlayer = null;
	}

	// Token: 0x06002D6D RID: 11629 RVA: 0x00120C74 File Offset: 0x0011EE74
	private void DelayedSpinningReset()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
	}

	// Token: 0x06002D6E RID: 11630 RVA: 0x00120C84 File Offset: 0x0011EE84
	private void CalculateSpinResults()
	{
		if (global::SlotMachine.ForcePayoutIndex != -1)
		{
			this.SpinResult1 = this.PayoutSettings.Payouts[global::SlotMachine.ForcePayoutIndex].Result1;
			this.SpinResult2 = this.PayoutSettings.Payouts[global::SlotMachine.ForcePayoutIndex].Result2;
			this.SpinResult3 = this.PayoutSettings.Payouts[global::SlotMachine.ForcePayoutIndex].Result3;
			return;
		}
		this.SpinResult1 = this.RandomSpinResult();
		this.SpinResult2 = this.RandomSpinResult();
		this.SpinResult3 = this.RandomSpinResult();
	}

	// Token: 0x06002D6F RID: 11631 RVA: 0x00120D20 File Offset: 0x0011EF20
	private int RandomSpinResult()
	{
		int num = new System.Random(UnityEngine.Random.Range(0, 1000)).Next(0, this.PayoutSettings.TotalStops);
		int num2 = 0;
		int num3 = 0;
		foreach (int num4 in this.PayoutSettings.VirtualFaces)
		{
			if (num < num4 + num2)
			{
				return num3;
			}
			num2 += num4;
			num3++;
		}
		return 15;
	}

	// Token: 0x06002D70 RID: 11632 RVA: 0x00120D8C File Offset: 0x0011EF8C
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		global::BaseEntity baseEntity = this.StorageInstance.Get(true);
		if (baseEntity != null)
		{
			global::SlotMachineStorage slotMachineStorage = baseEntity as global::SlotMachineStorage;
			if (slotMachineStorage != null)
			{
				global::Item slot = slotMachineStorage.inventory.GetSlot(1);
				if (slot != null)
				{
					slot.MoveToContainer(player.inventory.containerMain, -1, true, false, null, true);
				}
			}
		}
	}

	// Token: 0x06002D71 RID: 11633 RVA: 0x00120DE8 File Offset: 0x0011EFE8
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void Server_RequestMultiplierChange(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player != this.GetMounted())
		{
			return;
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved2))
		{
			return;
		}
		this.CurrentMultiplier = Mathf.Clamp(msg.read.Int32(), 1, 5);
		this.OnBettingScrapUpdated(this.GetBettingAmount());
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002D72 RID: 11634 RVA: 0x00120E44 File Offset: 0x0011F044
	public void OnBettingScrapUpdated(int amount)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, (float)amount >= this.PayoutSettings.SpinCost.amount * (float)this.CurrentMultiplier, false, true);
	}

	// Token: 0x06002D73 RID: 11635 RVA: 0x00120E74 File Offset: 0x0011F074
	private bool CalculatePayout(out global::SlotMachinePayoutSettings.PayoutInfo info, out int bonus)
	{
		info = default(global::SlotMachinePayoutSettings.PayoutInfo);
		bonus = 0;
		foreach (global::SlotMachinePayoutSettings.IndividualPayouts individualPayouts in this.PayoutSettings.FacePayouts)
		{
			if (individualPayouts.Result == this.SpinResult1)
			{
				bonus += (int)individualPayouts.Item.amount;
			}
			if (individualPayouts.Result == this.SpinResult2)
			{
				bonus += (int)individualPayouts.Item.amount;
			}
			if (individualPayouts.Result == this.SpinResult3)
			{
				bonus += (int)individualPayouts.Item.amount;
			}
			if (bonus > 0)
			{
				info.Item = new global::ItemAmount(individualPayouts.Item.itemDef, 0f);
			}
		}
		foreach (global::SlotMachinePayoutSettings.PayoutInfo payoutInfo in this.PayoutSettings.Payouts)
		{
			if (payoutInfo.Result1 == this.SpinResult1 && payoutInfo.Result2 == this.SpinResult2 && payoutInfo.Result3 == this.SpinResult3)
			{
				info = payoutInfo;
				return true;
			}
		}
		return bonus > 0;
	}

	// Token: 0x04001946 RID: 6470
	[ServerVar]
	public static int ForcePayoutIndex = -1;

	// Token: 0x04001947 RID: 6471
	[Header("Slot Machine")]
	public Transform Reel1;

	// Token: 0x04001948 RID: 6472
	public Transform Reel2;

	// Token: 0x04001949 RID: 6473
	public Transform Reel3;

	// Token: 0x0400194A RID: 6474
	public Transform Arm;

	// Token: 0x0400194B RID: 6475
	public AnimationCurve Curve;

	// Token: 0x0400194C RID: 6476
	public int Reel1Spins = 16;

	// Token: 0x0400194D RID: 6477
	public int Reel2Spins = 48;

	// Token: 0x0400194E RID: 6478
	public int Reel3Spins = 80;

	// Token: 0x0400194F RID: 6479
	public int MaxReelSpins = 96;

	// Token: 0x04001950 RID: 6480
	public float SpinDuration = 2f;

	// Token: 0x04001951 RID: 6481
	private int SpinResult1;

	// Token: 0x04001952 RID: 6482
	private int SpinResult2;

	// Token: 0x04001953 RID: 6483
	private int SpinResult3;

	// Token: 0x04001954 RID: 6484
	private int SpinResultPrevious1;

	// Token: 0x04001955 RID: 6485
	private int SpinResultPrevious2;

	// Token: 0x04001956 RID: 6486
	private int SpinResultPrevious3;

	// Token: 0x04001957 RID: 6487
	private float SpinTime;

	// Token: 0x04001958 RID: 6488
	public global::GameObjectRef StoragePrefab;

	// Token: 0x04001959 RID: 6489
	public global::EntityRef StorageInstance;

	// Token: 0x0400195A RID: 6490
	public global::SoundDefinition SpinSound;

	// Token: 0x0400195B RID: 6491
	public global::SlotMachinePayoutDisplay PayoutDisplay;

	// Token: 0x0400195C RID: 6492
	public global::SlotMachinePayoutSettings PayoutSettings;

	// Token: 0x0400195D RID: 6493
	public Transform HandIkTarget;

	// Token: 0x0400195E RID: 6494
	private const global::BaseEntity.Flags HasScrapForSpin = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400195F RID: 6495
	private const global::BaseEntity.Flags IsSpinningFlag = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001960 RID: 6496
	public Material PayoutIconMaterial;

	// Token: 0x04001961 RID: 6497
	public bool UseTimeOfDayAdjustedSprite = true;

	// Token: 0x04001962 RID: 6498
	public MeshRenderer PulseRenderer;

	// Token: 0x04001963 RID: 6499
	public float PulseSpeed = 5f;

	// Token: 0x04001964 RID: 6500
	[ColorUsage(true, true)]
	public Color PulseFrom;

	// Token: 0x04001965 RID: 6501
	[ColorUsage(true, true)]
	public Color PulseTo;

	// Token: 0x04001967 RID: 6503
	private global::BasePlayer CurrentSpinPlayer;

	// Token: 0x020002B7 RID: 695
	public enum SlotFaces
	{
		// Token: 0x04001969 RID: 6505
		Scrap,
		// Token: 0x0400196A RID: 6506
		Rope,
		// Token: 0x0400196B RID: 6507
		Apple,
		// Token: 0x0400196C RID: 6508
		LowGrade,
		// Token: 0x0400196D RID: 6509
		Wood,
		// Token: 0x0400196E RID: 6510
		Bandage,
		// Token: 0x0400196F RID: 6511
		Charcoal,
		// Token: 0x04001970 RID: 6512
		Gunpowder,
		// Token: 0x04001971 RID: 6513
		Rust,
		// Token: 0x04001972 RID: 6514
		Meat,
		// Token: 0x04001973 RID: 6515
		Hammer,
		// Token: 0x04001974 RID: 6516
		Sulfur,
		// Token: 0x04001975 RID: 6517
		TechScrap,
		// Token: 0x04001976 RID: 6518
		Frags,
		// Token: 0x04001977 RID: 6519
		Cloth,
		// Token: 0x04001978 RID: 6520
		LuckySeven
	}
}
