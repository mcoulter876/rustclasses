using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002B9 RID: 697
public class SmallEngine : global::DecayEntity, IBoatBuildingPiece, global::IBoatPropulsion, global::IEngineControllerUser, IEntity
{
	// Token: 0x06002D7D RID: 11645 RVA: 0x001210F4 File Offset: 0x0011F2F4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SmallEngine.OnRpcMessage", 0))
		{
			if (rpc == 1851540757U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_OpenFuel ");
				}
				using (TimeWarning.New("RPC_OpenFuel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1851540757U, "RPC_OpenFuel", this, player, 3f))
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
							this.RPC_OpenFuel(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_OpenFuel", true);
					}
				}
				return true;
			}
			if (rpc == 4093422150U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_ToggleReverse ");
				}
				using (TimeWarning.New("SV_ToggleReverse", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4093422150U, "SV_ToggleReverse", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4093422150U, "SV_ToggleReverse", this, player, 3f))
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
							this.SV_ToggleReverse(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SV_ToggleReverse", true);
					}
				}
				return true;
			}
			if (rpc == 2179891358U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TurnOff ");
				}
				using (TimeWarning.New("TurnOff", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2179891358U, "TurnOff", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2179891358U, "TurnOff", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.TurnOff(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in TurnOff", true);
					}
				}
				return true;
			}
			if (rpc == 6309714U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - TurnOn ");
				}
				using (TimeWarning.New("TurnOn", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(6309714U, "TurnOn", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(6309714U, "TurnOn", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.TurnOn(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in TurnOn", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700032D RID: 813
	// (get) Token: 0x06002D7E RID: 11646 RVA: 0x00121734 File Offset: 0x0011F934
	public bool InReverse
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
	}

	// Token: 0x1700032E RID: 814
	// (get) Token: 0x06002D7F RID: 11647 RVA: 0x00121744 File Offset: 0x0011F944
	public float ReverseMod
	{
		get
		{
			return -this.ReverseSpeedRatio;
		}
	}

	// Token: 0x1700032F RID: 815
	// (get) Token: 0x06002D80 RID: 11648 RVA: 0x00121750 File Offset: 0x0011F950
	public float CurrentThrust
	{
		get
		{
			if (!base.IsOn())
			{
				return 0f;
			}
			return this.MaxThrust;
		}
	}

	// Token: 0x17000330 RID: 816
	// (get) Token: 0x06002D81 RID: 11649 RVA: 0x00121768 File Offset: 0x0011F968
	float global::IBoatPropulsion.MaxThrust
	{
		get
		{
			return this.MaxThrust;
		}
	}

	// Token: 0x17000331 RID: 817
	// (get) Token: 0x06002D82 RID: 11650 RVA: 0x00121770 File Offset: 0x0011F970
	public Vector3 ThrustPosition
	{
		get
		{
			return base.transform.position + base.transform.up * 1f;
		}
	}

	// Token: 0x06002D83 RID: 11651 RVA: 0x00121798 File Offset: 0x0011F998
	public override void InitShared()
	{
		base.InitShared();
		this.fuelSystem = new global::EntityFuelSystem(base.isServer, this.fuelStoragePrefab, this.children, true, new Action<bool>(this.FuelAddedRemovedCallback));
	}

	// Token: 0x06002D84 RID: 11652 RVA: 0x001217CC File Offset: 0x0011F9CC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.smallEngine == null)
		{
			return;
		}
		this.fuelSystem.SetInstanceID(info.msg.smallEngine.fuelStorageID);
	}

	// Token: 0x06002D85 RID: 11653 RVA: 0x00121800 File Offset: 0x0011FA00
	public bool AdminFixUp()
	{
		if (this.IsDead() || this.fuelSystem == null)
		{
			return false;
		}
		this.fuelSystem.FillFuel();
		return true;
	}

	// Token: 0x06002D86 RID: 11654 RVA: 0x00121820 File Offset: 0x0011FA20
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		base.OnPickedUp(createdItem, player);
		if (this.fuelSystem.GetFuelAmount() > 0)
		{
			player.GiveItem(this.fuelSystem.GetFuelItem(), global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
		}
	}

	// Token: 0x06002D87 RID: 11655 RVA: 0x0012184C File Offset: 0x0011FA4C
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer && this.isSpawned)
		{
			this.fuelSystem.CheckNewChild(child);
		}
	}

	// Token: 0x06002D88 RID: 11656 RVA: 0x00121874 File Offset: 0x0011FA74
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.smallEngine = Facepunch.Pool.Get<ProtoBuf.SmallEngine>();
		info.msg.smallEngine.fuelStorageID = this.fuelSystem.GetInstanceID();
	}

	// Token: 0x06002D89 RID: 11657 RVA: 0x001218A8 File Offset: 0x0011FAA8
	private void FuelAddedRemovedCallback(bool added)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved2, this.fuelSystem.HasFuel(false), false, true);
	}

	// Token: 0x06002D8A RID: 11658 RVA: 0x001218C4 File Offset: 0x0011FAC4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void TurnOn(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnEngineStart", this, msg.player) != null)
		{
			return;
		}
		if (!this.fuelSystem.HasFuel(false))
		{
			return;
		}
		if (!global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, msg.player, true))
		{
			return;
		}
		this.TurnOn();
	}

	// Token: 0x06002D8B RID: 11659 RVA: 0x00121900 File Offset: 0x0011FB00
	public void TurnOn()
	{
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
	}

	// Token: 0x06002D8C RID: 11660 RVA: 0x0012190C File Offset: 0x0011FB0C
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void TurnOff(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnEngineStop", this, msg.player) != null)
		{
			return;
		}
		if (!global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, msg.player, true))
		{
			return;
		}
		this.TurnOff();
	}

	// Token: 0x06002D8D RID: 11661 RVA: 0x0012193C File Offset: 0x0011FB3C
	public void TurnOff()
	{
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06002D8E RID: 11662 RVA: 0x00121948 File Offset: 0x0011FB48
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SV_ToggleReverse(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnEngineReverse", this, msg.player) != null)
		{
			return;
		}
		if (!global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, msg.player, true))
		{
			return;
		}
		if (!global::PlayerBoat.IsChildOfInteractablePlayerBoat(this))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, !this.InReverse, false, true);
	}

	// Token: 0x06002D8F RID: 11663 RVA: 0x0012199C File Offset: 0x0011FB9C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RPC_OpenFuel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, msg.player, true))
		{
			return;
		}
		this.fuelSystem.LootFuel(player);
	}

	// Token: 0x06002D90 RID: 11664 RVA: 0x001219D8 File Offset: 0x0011FBD8
	public override void Hurt(global::HitInfo info)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (parentPlayerBoat != null)
		{
			parentPlayerBoat.OnBoatDeployableHurt(this, info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06002D91 RID: 11665 RVA: 0x00121A08 File Offset: 0x0011FC08
	public bool TryUseFuel()
	{
		if (!base.IsOn())
		{
			return false;
		}
		if (!this.fuelSystem.HasFuel(false))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
			if (base.IsOn())
			{
				this.TurnOff();
			}
		}
		this.fuelSystem.TryUseFuel(UnityEngine.Time.fixedDeltaTime, this.fuelPerSec);
		return true;
	}

	// Token: 0x06002D92 RID: 11666 RVA: 0x00121A64 File Offset: 0x0011FC64
	public void OnEngineStartFailed()
	{
	}

	// Token: 0x06002D93 RID: 11667 RVA: 0x00121A68 File Offset: 0x0011FC68
	public bool MeetsEngineRequirements()
	{
		return true;
	}

	// Token: 0x06002D94 RID: 11668 RVA: 0x00121A6C File Offset: 0x0011FC6C
	void IBoatBuildingPiece.OnAddedToBoat(global::PlayerBoat boat)
	{
		this.TurnOff();
	}

	// Token: 0x06002D95 RID: 11669 RVA: 0x00121A74 File Offset: 0x0011FC74
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
	}

	// Token: 0x06002D96 RID: 11670 RVA: 0x00121A80 File Offset: 0x0011FC80
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfInteractablePlayerBoat(this);
	}

	// Token: 0x06002D98 RID: 11672 RVA: 0x00121AB8 File Offset: 0x0011FCB8
	void global::IEngineControllerUser.Invoke(Action action, float time)
	{
		base.Invoke(action, time);
	}

	// Token: 0x06002D99 RID: 11673 RVA: 0x00121AC4 File Offset: 0x0011FCC4
	void global::IEngineControllerUser.CancelInvoke(Action action)
	{
		base.CancelInvoke(action);
	}

	// Token: 0x0400197A RID: 6522
	[Header("Small Engine")]
	public float MaxThrust = 1000f;

	// Token: 0x0400197B RID: 6523
	[SerializeField]
	private float ReverseSpeedRatio = 0.5f;

	// Token: 0x0400197C RID: 6524
	[Header("Fuel")]
	public global::GameObjectRef fuelStoragePrefab;

	// Token: 0x0400197D RID: 6525
	public float fuelPerSec;

	// Token: 0x0400197E RID: 6526
	[Header("Visuals")]
	public Animator Animator;

	// Token: 0x0400197F RID: 6527
	private global::EntityFuelSystem fuelSystem;

	// Token: 0x04001980 RID: 6528
	private const global::BaseEntity.Flags Flag_HasFuel = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001981 RID: 6529
	private const global::BaseEntity.Flags Flag_InReverse = global::BaseEntity.Flags.Reserved3;
}
