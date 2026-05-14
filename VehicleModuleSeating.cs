using System;
using System.Collections.Generic;
using ConVar;
using Network;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002FA RID: 762
public class VehicleModuleSeating : global::BaseVehicleModule, IPrefabPreProcess
{
	// Token: 0x06003137 RID: 12599 RVA: 0x0013A7AC File Offset: 0x001389AC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VehicleModuleSeating.OnRpcMessage", 0))
		{
			if (rpc == 2791546333U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_DestroyLock ");
				}
				using (TimeWarning.New("RPC_DestroyLock", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2791546333U, "RPC_DestroyLock", this, player, 3f, false))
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
							this.RPC_DestroyLock(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_DestroyLock", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06003138 RID: 12600 RVA: 0x0013A960 File Offset: 0x00138B60
	public override bool HasSeating
	{
		get
		{
			return this.mountPoints.Count > 0;
		}
	}

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06003139 RID: 12601 RVA: 0x0013A970 File Offset: 0x00138B70
	// (set) Token: 0x0600313A RID: 12602 RVA: 0x0013A978 File Offset: 0x00138B78
	public global::ModularCar Car { get; private set; }

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x0600313B RID: 12603 RVA: 0x0013A984 File Offset: 0x00138B84
	protected bool IsOnACar
	{
		get
		{
			return this.Car != null;
		}
	}

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x0600313C RID: 12604 RVA: 0x0013A994 File Offset: 0x00138B94
	protected bool IsOnAVehicleLockUser
	{
		get
		{
			return this.VehicleLockUser != null;
		}
	}

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x0600313D RID: 12605 RVA: 0x0013A9A0 File Offset: 0x00138BA0
	public bool DoorsAreLockable
	{
		get
		{
			return this.seating.doorsAreLockable;
		}
	}

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x0600313E RID: 12606 RVA: 0x0013A9B0 File Offset: 0x00138BB0
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600313F RID: 12607 RVA: 0x0013A9B4 File Offset: 0x00138BB4
	public override void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.PreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
		if (this.seating.steeringWheel != null)
		{
			this.steerAngle = this.seating.steeringWheel.localEulerAngles;
		}
		if (this.seating.accelPedal != null)
		{
			this.accelAngle = this.seating.accelPedal.localEulerAngles;
		}
		if (this.seating.brakePedal != null)
		{
			this.brakeAngle = this.seating.brakePedal.localEulerAngles;
		}
		if (this.seating.speedometer != null)
		{
			this.speedometerAngle = new Vector3(-160f, 0f, -40f);
		}
		if (this.seating.fuelGauge != null)
		{
			this.fuelAngle = this.seating.fuelGauge.localEulerAngles;
		}
	}

	// Token: 0x06003140 RID: 12608 RVA: 0x0013AAA4 File Offset: 0x00138CA4
	public virtual bool IsOnThisModule(global::BasePlayer player)
	{
		global::BaseMountable mounted = player.GetMounted();
		return mounted != null && mounted.GetParentEntity() as global::VehicleModuleSeating == this;
	}

	// Token: 0x06003141 RID: 12609 RVA: 0x0013AAD4 File Offset: 0x00138CD4
	public bool HasADriverSeat()
	{
		using (List<global::BaseVehicle.MountPointInfo>.Enumerator enumerator = this.mountPoints.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.isDriver)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06003142 RID: 12610 RVA: 0x0013AB30 File Offset: 0x00138D30
	public override void ModuleAdded(global::BaseModularVehicle vehicle, int firstSocketIndex)
	{
		base.ModuleAdded(vehicle, firstSocketIndex);
		this.Car = (vehicle as global::ModularCar);
		this.VehicleLockUser = (vehicle as global::IVehicleLockUser);
		if (this.HasSeating && base.isServer)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
			{
				global::ModularCarSeat modularCarSeat = mountPointInfo.mountable as global::ModularCarSeat;
				if (modularCarSeat != null)
				{
					modularCarSeat.associatedSeatingModule = this;
				}
			}
		}
	}

	// Token: 0x06003143 RID: 12611 RVA: 0x0013ABC0 File Offset: 0x00138DC0
	public override void ModuleRemoved()
	{
		base.ModuleRemoved();
		this.Car = null;
		this.VehicleLockUser = null;
	}

	// Token: 0x06003144 RID: 12612 RVA: 0x0013ABD8 File Offset: 0x00138DD8
	public bool PlayerCanDestroyLock(global::BasePlayer player)
	{
		return this.IsOnAVehicleLockUser && !(player == null) && !base.Vehicle.IsDead() && this.HasADriverSeat() && this.VehicleLockUser.PlayerCanDestroyLock(player, this) && (!player.isMounted || !this.VehicleLockUser.PlayerHasUnlockPermission(player));
	}

	// Token: 0x06003145 RID: 12613 RVA: 0x0013AC3C File Offset: 0x00138E3C
	protected global::BaseVehicleSeat GetSeatAtIndex(int index)
	{
		return this.mountPoints[index].mountable as global::BaseVehicleSeat;
	}

	// Token: 0x06003146 RID: 12614 RVA: 0x0013AC54 File Offset: 0x00138E54
	public override void ScaleDamageForPlayer(global::BasePlayer player, global::HitInfo info)
	{
		base.ScaleDamageForPlayer(player, info);
		if (this.passengerProtection != null)
		{
			this.passengerProtection.Scale(info.damageTypes, 1f);
		}
	}

	// Token: 0x06003147 RID: 12615 RVA: 0x0013AC84 File Offset: 0x00138E84
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (this.hornLoop != null && this.IsOnThisModule(player))
		{
			bool flag = inputState.IsDown(global::BUTTON.FIRE_PRIMARY);
			if (flag != base.HasFlag(global::BaseEntity.Flags.Reserved8))
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved8, flag, false, true);
			}
			if (flag)
			{
				Interface.CallHook("OnVehicleHornPressed", this, player);
				this.hornPlayer = player;
			}
		}
	}

	// Token: 0x06003148 RID: 12616 RVA: 0x0013ACF0 File Offset: 0x00138EF0
	public override void OnPlayerDismountedVehicle(global::BasePlayer player)
	{
		base.OnPlayerDismountedVehicle(player);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved8) && player == this.hornPlayer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
		}
	}

	// Token: 0x06003149 RID: 12617 RVA: 0x0013AD24 File Offset: 0x00138F24
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_DestroyLock(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.IsOnAVehicleLockUser)
		{
			if (!this.PlayerCanDestroyLock(player))
			{
				return;
			}
			this.VehicleLockUser.RemoveLock();
		}
	}

	// Token: 0x0600314A RID: 12618 RVA: 0x0013AD58 File Offset: 0x00138F58
	protected virtual Vector3 ModifySeatPositionLocalSpace(int index, Vector3 desiredPos)
	{
		return desiredPos;
	}

	// Token: 0x0600314B RID: 12619 RVA: 0x0013AD5C File Offset: 0x00138F5C
	public override void OnEngineStateChanged(global::VehicleEngineController<global::GroundVehicle>.EngineState oldState, global::VehicleEngineController<global::GroundVehicle>.EngineState newState)
	{
		base.OnEngineStateChanged(oldState, newState);
		if (!GameInfo.HasAchievements || base.isClient || newState != global::VehicleEngineController<global::GroundVehicle>.EngineState.On || this.mountPoints == null)
		{
			return;
		}
		bool flag = true;
		foreach (global::BaseVehicleModule baseVehicleModule in this.Car.AttachedModuleEntities)
		{
			global::VehicleModuleEngine vehicleModuleEngine = baseVehicleModule as global::VehicleModuleEngine;
			if (vehicleModuleEngine != null && !vehicleModuleEngine.AtPeakPerformance)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
			{
				if (mountPointInfo.mountable.GetMounted() != null)
				{
					mountPointInfo.mountable.GetMounted().GiveAchievement("BUCKLE_UP", false);
				}
			}
		}
	}

	// Token: 0x04001C90 RID: 7312
	[SerializeField]
	private global::ProtectionProperties passengerProtection;

	// Token: 0x04001C91 RID: 7313
	[SerializeField]
	private global::ModularCarCodeLockVisuals codeLockVisuals;

	// Token: 0x04001C92 RID: 7314
	[SerializeField]
	private global::VehicleModuleSeating.Seating seating;

	// Token: 0x04001C93 RID: 7315
	[SerializeField]
	[HideInInspector]
	private Vector3 steerAngle;

	// Token: 0x04001C94 RID: 7316
	[HideInInspector]
	[SerializeField]
	private Vector3 accelAngle;

	// Token: 0x04001C95 RID: 7317
	[HideInInspector]
	[SerializeField]
	private Vector3 brakeAngle;

	// Token: 0x04001C96 RID: 7318
	[SerializeField]
	[HideInInspector]
	private Vector3 speedometerAngle;

	// Token: 0x04001C97 RID: 7319
	[HideInInspector]
	[SerializeField]
	private Vector3 fuelAngle;

	// Token: 0x04001C98 RID: 7320
	[SerializeField]
	[Header("Horn")]
	private global::SoundDefinition hornLoop;

	// Token: 0x04001C99 RID: 7321
	[SerializeField]
	private global::SoundDefinition hornStart;

	// Token: 0x04001C9A RID: 7322
	private const global::BaseEntity.Flags FLAG_HORN = global::BaseEntity.Flags.Reserved8;

	// Token: 0x04001C9B RID: 7323
	private float steerPercent;

	// Token: 0x04001C9C RID: 7324
	private float throttlePercent;

	// Token: 0x04001C9D RID: 7325
	private float brakePercent;

	// Token: 0x04001C9E RID: 7326
	private bool? checkEngineLightOn;

	// Token: 0x04001C9F RID: 7327
	private bool? fuelLightOn;

	// Token: 0x04001CA1 RID: 7329
	protected global::IVehicleLockUser VehicleLockUser;

	// Token: 0x04001CA2 RID: 7330
	private MaterialPropertyBlock dashboardLightPB;

	// Token: 0x04001CA3 RID: 7331
	private static int emissionColorID = Shader.PropertyToID("_EmissionColor");

	// Token: 0x04001CA4 RID: 7332
	private global::BasePlayer hornPlayer;

	// Token: 0x020002FB RID: 763
	[Serializable]
	public class MountHotSpot
	{
		// Token: 0x04001CA5 RID: 7333
		public Transform transform;

		// Token: 0x04001CA6 RID: 7334
		public Vector2 size;
	}

	// Token: 0x020002FC RID: 764
	[Serializable]
	public class Seating
	{
		// Token: 0x04001CA7 RID: 7335
		[Header("Seating & Controls")]
		public bool doorsAreLockable = true;

		// Token: 0x04001CA8 RID: 7336
		[Obsolete("Use BaseVehicle.mountPoints instead")]
		[HideInInspector]
		public global::BaseVehicle.MountPointInfo[] mountPoints;

		// Token: 0x04001CA9 RID: 7337
		public Transform steeringWheel;

		// Token: 0x04001CAA RID: 7338
		public Transform accelPedal;

		// Token: 0x04001CAB RID: 7339
		public Transform brakePedal;

		// Token: 0x04001CAC RID: 7340
		public Transform steeringWheelLeftGrip;

		// Token: 0x04001CAD RID: 7341
		public Transform steeringWheelRightGrip;

		// Token: 0x04001CAE RID: 7342
		public Transform accelPedalGrip;

		// Token: 0x04001CAF RID: 7343
		public Transform brakePedalGrip;

		// Token: 0x04001CB0 RID: 7344
		public global::VehicleModuleSeating.MountHotSpot[] mountHotSpots;

		// Token: 0x04001CB1 RID: 7345
		[Header("Dashboard")]
		public Transform speedometer;

		// Token: 0x04001CB2 RID: 7346
		public Transform fuelGauge;

		// Token: 0x04001CB3 RID: 7347
		public Renderer dashboardRenderer;

		// Token: 0x04001CB4 RID: 7348
		[Range(0f, 3f)]
		public int checkEngineLightMatIndex = 2;

		// Token: 0x04001CB5 RID: 7349
		[ColorUsage(true, true)]
		public Color checkEngineLightEmission;

		// Token: 0x04001CB6 RID: 7350
		[Range(0f, 3f)]
		public int fuelLightMatIndex = 3;

		// Token: 0x04001CB7 RID: 7351
		[ColorUsage(true, true)]
		public Color fuelLightEmission;
	}
}
