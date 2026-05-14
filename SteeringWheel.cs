using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002D2 RID: 722
public class SteeringWheel : global::BaseMountable, IBoatBuildingPiece
{
	// Token: 0x06002E90 RID: 11920 RVA: 0x00128B8C File Offset: 0x00126D8C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SteeringWheel.OnRpcMessage", 0))
		{
			if (rpc == 3277541392U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - ReceiveClientRotation ");
				}
				using (TimeWarning.New("ReceiveClientRotation", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3277541392U, "ReceiveClientRotation", this, player, 15UL))
						{
							return true;
						}
						long position = msg.read.Position;
						msg.read.Read<float>();
						msg.read.Position = position;
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3277541392U, "ReceiveClientRotation", this, player, 3f))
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
							this.ReceiveClientRotation(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in ReceiveClientRotation", true);
					}
				}
				return true;
			}
			if (rpc == 1618039250U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestDeployAndEditBoat ");
				}
				using (TimeWarning.New("RequestDeployAndEditBoat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1618039250U, "RequestDeployAndEditBoat", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1618039250U, "RequestDeployAndEditBoat", this, player, 3f))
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
							this.RequestDeployAndEditBoat(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RequestDeployAndEditBoat", true);
					}
				}
				return true;
			}
			if (rpc == 3915953376U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestEditBoat ");
				}
				using (TimeWarning.New("RequestEditBoat", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3915953376U, "RequestEditBoat", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3915953376U, "RequestEditBoat", this, player, 3f))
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
							this.RequestEditBoat(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RequestEditBoat", true);
					}
				}
				return true;
			}
			if (rpc == 3194773350U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestFinishBuilding ");
				}
				using (TimeWarning.New("RequestFinishBuilding", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3194773350U, "RequestFinishBuilding", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3194773350U, "RequestFinishBuilding", this, player, 3f))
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
							this.RequestFinishBuilding(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RequestFinishBuilding", true);
					}
				}
				return true;
			}
			if (rpc == 3963850389U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestFinishBuildingFromWheel ");
				}
				using (TimeWarning.New("RequestFinishBuildingFromWheel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3963850389U, "RequestFinishBuildingFromWheel", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3963850389U, "RequestFinishBuildingFromWheel", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg6 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RequestFinishBuildingFromWheel(msg6);
						}
					}
					catch (Exception exception5)
					{
						Debug.LogException(exception5);
						player.Kick("RPC Error in RequestFinishBuildingFromWheel", true);
					}
				}
				return true;
			}
			if (rpc == 3710764312U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestAddLock ");
				}
				using (TimeWarning.New("RPC_RequestAddLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3710764312U, "RPC_RequestAddLock", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3710764312U, "RPC_RequestAddLock", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg7 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestAddLock(msg7);
						}
					}
					catch (Exception exception6)
					{
						Debug.LogException(exception6);
						player.Kick("RPC Error in RPC_RequestAddLock", true);
					}
				}
				return true;
			}
			if (rpc == 2818660542U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_TryMountWithKeycode ");
				}
				using (TimeWarning.New("RPC_TryMountWithKeycode", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2818660542U, "RPC_TryMountWithKeycode", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg8 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_TryMountWithKeycode(msg8);
						}
					}
					catch (Exception exception7)
					{
						Debug.LogException(exception7);
						player.Kick("RPC Error in RPC_TryMountWithKeycode", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x06002E91 RID: 11921 RVA: 0x00129694 File Offset: 0x00127894
	// (set) Token: 0x06002E92 RID: 11922 RVA: 0x0012969C File Offset: 0x0012789C
	public global::PlayerBoatLock BoatLock { get; private set; }

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06002E93 RID: 11923 RVA: 0x001296A8 File Offset: 0x001278A8
	// (set) Token: 0x06002E94 RID: 11924 RVA: 0x001296B0 File Offset: 0x001278B0
	[global::Sync(Pack = false, Autosave = true)]
	public float ServerSteeringRotation
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_ServerSteeringRotation;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<float>(this.__sync_ServerSteeringRotation, value))
			{
				return;
			}
			this.__sync_ServerSteeringRotation = value;
			byte nameID = this.__GetWeaverID("ServerSteeringRotation");
			base.SV_SyncVarSend(nameID);
		}
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x001296F4 File Offset: 0x001278F4
	public global::PlayerBoat GetParentBoat()
	{
		return global::PlayerBoat.GetParentPlayerBoat(this, false);
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x00129700 File Offset: 0x00127900
	public override bool DirectlyMountable()
	{
		return true;
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x00129704 File Offset: 0x00127904
	private global::BoatBuildingStation GetCurrentBoatBuildingStation(global::BasePlayer player)
	{
		global::TriggerBoatBuildingArea triggerBoatBuildingArea = player.FindTrigger<global::TriggerBoatBuildingArea>();
		if (triggerBoatBuildingArea == null)
		{
			return null;
		}
		return triggerBoatBuildingArea.GetComponentInParent<global::BoatBuildingStation>();
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x0012972C File Offset: 0x0012792C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.BoatLock.Load(info);
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x00129744 File Offset: 0x00127944
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		global::PlayerBoatPrivilege playerBoatPrivilege = child as global::PlayerBoatPrivilege;
		if (playerBoatPrivilege != null)
		{
			this.Privilege = playerBoatPrivilege;
		}
	}

	// Token: 0x06002E9A RID: 11930 RVA: 0x0012976C File Offset: 0x0012796C
	public override void InitShared()
	{
		base.InitShared();
		if (this.BoatLock == null)
		{
			this.BoatLock = new global::PlayerBoatLock(this, base.isServer);
		}
	}

	// Token: 0x06002E9B RID: 11931 RVA: 0x00129790 File Offset: 0x00127990
	public bool IsFlipped()
	{
		return Vector3.Dot(Vector3.up, base.transform.up) <= 0.175f;
	}

	// Token: 0x06002E9C RID: 11932 RVA: 0x001297B4 File Offset: 0x001279B4
	public bool IsAuthed(global::BasePlayer player)
	{
		return !(this.Privilege == null) && this.Privilege.IsAuthed(player);
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x001297D4 File Offset: 0x001279D4
	public override void ServerInit()
	{
		base.ServerInit();
		base.SetFlag(global::BaseEntity.Flags.Locked, this.BoatLock != null && this.BoatLock.HasALock, false, true);
		this.ServerSteeringRotation = 0f;
		this.CreatePrivilege();
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x00129810 File Offset: 0x00127A10
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.AuthPlayer(deployedBy);
		base.ClientRPC(global::RpcTarget.Player("CLIENT_OnDeployed", deployedBy));
	}

	// Token: 0x06002E9F RID: 11935 RVA: 0x00129834 File Offset: 0x00127A34
	private void CreatePrivilege()
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		this.Privilege = null;
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.PrivPrefab.resourcePath, base.transform.position, base.transform.rotation, true);
		if (baseEntity != null)
		{
			baseEntity.SetParent(this, true, false);
			baseEntity.Spawn();
		}
		this.Privilege = (baseEntity as global::PlayerBoatPrivilege);
	}

	// Token: 0x06002EA0 RID: 11936 RVA: 0x001298A4 File Offset: 0x00127AA4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.steeringWheel = Facepunch.Pool.Get<ProtoBuf.SteeringWheel>();
		this.BoatLock.Save(info);
	}

	// Token: 0x06002EA1 RID: 11937 RVA: 0x001298CC File Offset: 0x00127ACC
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		if (!base.isServer)
		{
			return;
		}
		this.BoatLock.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Locked, this.BoatLock.HasALock, false, true);
	}

	// Token: 0x06002EA2 RID: 11938 RVA: 0x00129900 File Offset: 0x00127B00
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_RequestAddLock(global::BaseEntity.RPCMessage msg)
	{
		if (this.BoatLock.HasALock)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string code = msg.read.String(256, false);
		this.BoatLock.TryAddALock(code, player);
		base.SetFlag(global::BaseEntity.Flags.Locked, this.BoatLock.HasALock, false, true);
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x00129964 File Offset: 0x00127B64
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_TryMountWithKeycode(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		string codeEntered = msg.read.String(256, false);
		if (this.BoatLock.TryOpenWithCode(player, codeEntered))
		{
			this.AuthPlayer(player);
			base.WantsMount(player);
		}
	}

	// Token: 0x06002EA4 RID: 11940 RVA: 0x001299B4 File Offset: 0x00127BB4
	private void AuthPlayer(global::BasePlayer player)
	{
		if (this.Privilege == null)
		{
			return;
		}
		if (this.Privilege.IsAuthed(player))
		{
			return;
		}
		this.Privilege.AddPlayer(player);
		this.Privilege.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002EA5 RID: 11941 RVA: 0x001299EC File Offset: 0x00127BEC
	public override void AttemptMount(global::BasePlayer player, bool doMountChecks = true)
	{
		if (this.BoatLock.HasALock && !this.BoatLock.HasLockPermission(player))
		{
			return;
		}
		if (this.IsFlipped())
		{
			return;
		}
		base.AttemptMount(player, doMountChecks);
	}

	// Token: 0x06002EA6 RID: 11942 RVA: 0x00129A1C File Offset: 0x00127C1C
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		if (this.ParentBoat)
		{
			this.ParentBoat.SetFlag(global::BaseEntity.Flags.Reserved17, true, false, true);
		}
		if (this._mountedPlayerClipCheck == null)
		{
			this._mountedPlayerClipCheck = new Action(this.CheckSeatClipping);
		}
		base.InvokeRepeatingFixedTime(this._mountedPlayerClipCheck);
	}

	// Token: 0x06002EA7 RID: 11943 RVA: 0x00129A78 File Offset: 0x00127C78
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		if (this.ParentBoat)
		{
			this.ParentBoat.SetFlag(global::BaseEntity.Flags.Reserved17, false, false, true);
		}
		if (this._mountedPlayerClipCheck == null)
		{
			this._mountedPlayerClipCheck = new Action(this.CheckSeatClipping);
		}
		base.CancelInvokeFixedTime(this._mountedPlayerClipCheck);
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x00129AD4 File Offset: 0x00127CD4
	private void CheckSeatClipping()
	{
		if (this._mountedPlayerClipCheck == null)
		{
			this._mountedPlayerClipCheck = new Action(this.CheckSeatClipping);
		}
		if (!this.AnyMounted())
		{
			base.CancelInvokeFixedTime(this._mountedPlayerClipCheck);
			return;
		}
		if (this.IsSeatClipping(this))
		{
			this.DismountAllPlayers();
			base.CancelInvokeFixedTime(this._mountedPlayerClipCheck);
		}
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x00129B2C File Offset: 0x00127D2C
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void RequestFinishBuilding(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		global::BoatBuildingStation currentBoatBuildingStation = this.GetCurrentBoatBuildingStation(player);
		if (currentBoatBuildingStation == null)
		{
			return;
		}
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, player, null, "SteeringWheel rquesting FinishBuilding");
		currentBoatBuildingStation.FinishBuilding(msg.player);
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x00129B80 File Offset: 0x00127D80
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void RequestFinishBuildingFromWheel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, msg.player, null, "Finish boat requested via steering wheel.");
		global::BoatBuildingStation currentBoatBuildingStation = this.GetCurrentBoatBuildingStation(player);
		if (currentBoatBuildingStation != null && currentBoatBuildingStation.FinishBuilding(msg.player))
		{
			currentBoatBuildingStation.KilledDuringWheelFinish = true;
			currentBoatBuildingStation.Kill(global::BaseNetworkable.DestroyMode.None);
			if (this.ParentBoat == null)
			{
				return;
			}
			global::Item item = global::ItemManager.Create(this.ParentBoat.BoatBuildingStationItem, 1, 0UL, true);
			item.SetItemOwnership(player, global::ItemOwnershipPhrases.PickedUp);
			player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			if (this.finishBuildingEffect.isValid)
			{
				global::Effect.server.Run(this.finishBuildingEffect.resourcePath, this, 0U, default(Vector3), default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
			}
		}
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x00129C5C File Offset: 0x00127E5C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void RequestEditBoat(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		global::BoatBuildingStation currentBoatBuildingStation = this.GetCurrentBoatBuildingStation(player);
		if (currentBoatBuildingStation == null)
		{
			return;
		}
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, player, null, "Edit boat requested from steering wheel.");
		if (!currentBoatBuildingStation.CanEnterEditMode(player, true))
		{
			return;
		}
		currentBoatBuildingStation.EnterEditMode();
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x00129CB4 File Offset: 0x00127EB4
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void RequestDeployAndEditBoat(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		global::PlayerBoat parentBoat = this.GetParentBoat();
		if (parentBoat == null)
		{
			return;
		}
		global::BoatBuildingStation.LogBuildingEvent(base.transform.position, player, parentBoat, "Deploy and Edit requested via steering wheel.");
		parentBoat.DeployAndEdit(msg.player);
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x00129D08 File Offset: 0x00127F08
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

	// Token: 0x06002EAE RID: 11950 RVA: 0x00129D38 File Offset: 0x00127F38
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(15UL)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(float)
	})]
	public void ReceiveClientRotation(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null)
		{
			return;
		}
		if (this.GetMounted() != msg.player)
		{
			return;
		}
		if (this.ParentBoat == null)
		{
			return;
		}
		float num = msg.read.Float();
		this.ServerSteeringRotation = num;
		this.ParentBoat.steering = Mathx.RemapValClamped(num, -170f, 170f, 1f, -1f);
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x00129DB0 File Offset: 0x00127FB0
	public void ResetSteering()
	{
		this.ServerSteeringRotation = 0f;
		this.ParentBoat.steering = 0f;
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00129DD0 File Offset: 0x00127FD0
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (this.ParentBoat != null)
		{
			this.ParentBoat.ResetTimeSinceUsed();
		}
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x00129DF4 File Offset: 0x00127FF4
	void IBoatBuildingPiece.OnAddedToBoat(global::PlayerBoat boat)
	{
		this.ParentBoat = boat;
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x00129E00 File Offset: 0x00128000
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfInteractablePlayerBoat(this);
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x00129E18 File Offset: 0x00128018
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		if (id == 0)
		{
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: ServerSteeringRotation for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			base.SyncVarNetWrite<float>(writer, this.__sync_ServerSteeringRotation);
			return true;
		}
		return base.WriteSyncVar(id, writer);
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x00129E70 File Offset: 0x00128070
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		if (id == 0)
		{
			try
			{
				float _sync_ServerSteeringRotation = this.__sync_ServerSteeringRotation;
				float _sync_ServerSteeringRotation2 = reader.Float();
				this.__sync_ServerSteeringRotation = _sync_ServerSteeringRotation2;
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		}
		return base.OnSyncVar(id, reader, fromAutoSave);
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x00129EC0 File Offset: 0x001280C0
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "ServerSteeringRotation")
		{
			return 0;
		}
		return byte.MaxValue;
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x00129ED8 File Offset: 0x001280D8
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(0, writer);
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x00129EEC File Offset: 0x001280EC
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(0, reader, true);
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x00129F00 File Offset: 0x00128100
	protected override bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		base.AutoSaveSyncVars(save);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		this.WriteAutoSaveSyncVars(netWrite);
		ValueTuple<byte[], int> buffer = netWrite.GetBuffer();
		byte[] item = buffer.Item1;
		int item2 = buffer.Item2;
		if (this._autosaveBuffer == null)
		{
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		if (this._autosaveBuffer.Length < item2)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
			this._autosaveBuffer = global::BaseEntity._autosaveBufferPool.Rent(item2);
		}
		Buffer.BlockCopy(item, 0, this._autosaveBuffer, 0, item2);
		save.msg.baseEntity.syncVars = this._autosaveBuffer;
		Facepunch.Pool.Free<NetWrite>(ref netWrite);
		return true;
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x00129FAC File Offset: 0x001281AC
	protected override bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		base.AutoLoadSyncVars(load);
		if (load.msg.baseEntity != null && load.msg.baseEntity.syncVars != null)
		{
			NetRead netRead = Facepunch.Pool.Get<NetRead>();
			netRead.Init(load.msg.baseEntity.syncVars.AsSpan<byte>());
			this.ReadAutoSaveSyncVars(netRead);
			Facepunch.Pool.Free<NetRead>(ref netRead);
		}
		return true;
	}

	// Token: 0x06002EBA RID: 11962 RVA: 0x0012A014 File Offset: 0x00128214
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_ServerSteeringRotation = 0f;
	}

	// Token: 0x06002EBB RID: 11963 RVA: 0x0012A028 File Offset: 0x00128228
	protected override bool ShouldInvalidateCache(byte id)
	{
		return id == 0 || base.ShouldInvalidateCache(id);
	}

	// Token: 0x04001A49 RID: 6729
	public static Translate.Phrase TipPhrase = new Translate.Phrase("boat_steeringwheel_tip", "Interact with the steering wheel to code lock your boat.");

	// Token: 0x04001A4A RID: 6730
	public static Translate.Phrase MountedTipPhrase = new Translate.Phrase("boat_steeringwheel_tip_mounted", "Look at the center of the wheel for options when mounted.");

	// Token: 0x04001A4B RID: 6731
	[Header("Steering Wheel")]
	public global::GameObjectRef PrivPrefab;

	// Token: 0x04001A4C RID: 6732
	public global::GameObjectRef KeyEnterDialog;

	// Token: 0x04001A4D RID: 6733
	public float TurnLerpSpeed = 1f;

	// Token: 0x04001A4E RID: 6734
	public Transform Wheel;

	// Token: 0x04001A4F RID: 6735
	public global::PlayerBoatPrivilege Privilege;

	// Token: 0x04001A51 RID: 6737
	public global::SoundDefinition wheelTurnLoopDef;

	// Token: 0x04001A52 RID: 6738
	public global::SoundDefinition wheelTurnStartDef;

	// Token: 0x04001A53 RID: 6739
	public global::SoundDefinition wheelTurnStopDef;

	// Token: 0x04001A54 RID: 6740
	public float wheelTurnLoopFadeTime = 0.1f;

	// Token: 0x04001A55 RID: 6741
	public float stopDelay;

	// Token: 0x04001A56 RID: 6742
	public global::GameObjectRef finishBuildingEffect;

	// Token: 0x04001A57 RID: 6743
	public global::SoundDefinition wheelCenterDef;

	// Token: 0x04001A58 RID: 6744
	[Header("Effects")]
	public Transform EffectLocation;

	// Token: 0x04001A59 RID: 6745
	public global::GameObjectRef effectUnlocked;

	// Token: 0x04001A5A RID: 6746
	public global::GameObjectRef effectLocked;

	// Token: 0x04001A5B RID: 6747
	public global::GameObjectRef effectDenied;

	// Token: 0x04001A5C RID: 6748
	public global::GameObjectRef effectCodeChanged;

	// Token: 0x04001A5D RID: 6749
	public global::GameObjectRef effectShock;

	// Token: 0x04001A5E RID: 6750
	[NonSerialized]
	public global::PlayerBoat ParentBoat;

	// Token: 0x04001A5F RID: 6751
	private Action _mountedPlayerClipCheck;

	// Token: 0x04001A61 RID: 6753
	private float __sync_ServerSteeringRotation;
}
