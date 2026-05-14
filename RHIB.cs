using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000295 RID: 661
public class RHIB : global::MotorRowboat
{
	// Token: 0x06002B08 RID: 11016 RVA: 0x00110984 File Offset: 0x0010EB84
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RHIB.OnRpcMessage", 0))
		{
			if (rpc == 1382282393U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Release ");
				}
				using (TimeWarning.New("Server_Release", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1382282393U, "Server_Release", this, player, 6f))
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
							this.Server_Release(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_Release", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002B09 RID: 11017 RVA: 0x00110B38 File Offset: 0x0010ED38
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	public void Server_Release(global::BaseEntity.RPCMessage msg)
	{
		if (base.GetParentEntity() == null)
		{
			return;
		}
		base.SetParent(null, true, true);
		base.SetToNonKinematic();
	}

	// Token: 0x06002B0A RID: 11018 RVA: 0x00110B58 File Offset: 0x0010ED58
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("RHIB.VehicleFixedUpdate", 0))
		{
			this.gasPedal = Mathf.MoveTowards(this.gasPedal, this.targetGasPedal, UnityEngine.Time.fixedDeltaTime * 1f);
			base.VehicleFixedUpdate();
		}
	}

	// Token: 0x06002B0B RID: 11019 RVA: 0x00110BB8 File Offset: 0x0010EDB8
	public override bool EngineOn()
	{
		return base.EngineOn();
	}

	// Token: 0x06002B0C RID: 11020 RVA: 0x00110BC0 File Offset: 0x0010EDC0
	public override void LightToggle(global::BasePlayer player)
	{
		base.LightToggle(player);
		global::BasePlayer driver = base.GetDriver();
		if (driver == null)
		{
			return;
		}
		if (driver.userID.Get() != player.userID.Get())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !base.HasFlag(global::BaseEntity.Flags.Reserved5), false, true);
	}

	// Token: 0x06002B0D RID: 11021 RVA: 0x00110C1C File Offset: 0x0010EE1C
	public override void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		base.DriverInput(inputState, player);
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			this.targetGasPedal = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			this.targetGasPedal = -0.5f;
		}
		else
		{
			this.targetGasPedal = 0f;
		}
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			this.steering = 1f;
			return;
		}
		if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.steering = -1f;
			return;
		}
		this.steering = 0f;
	}

	// Token: 0x06002B0E RID: 11022 RVA: 0x00110CA0 File Offset: 0x0010EEA0
	public void AddFuel(int amount)
	{
		this.fuelSystem.AddFuel(amount);
	}

	// Token: 0x06002B0F RID: 11023 RVA: 0x00110CB0 File Offset: 0x0010EEB0
	public void AdminKillNoLoot(bool killMountedNPCs = true)
	{
		global::StorageContainer storageContainer = this.storageUnitInstance.Get(base.isServer);
		if (storageContainer != null)
		{
			storageContainer.dropsLoot = false;
		}
		if (killMountedNPCs)
		{
			for (int i = 0; i < this.mountPoints.Count; i++)
			{
				global::BaseMountable mountable = this.mountPoints[i].mountable;
				if (!(mountable == null))
				{
					global::BasePlayer mounted = mountable.GetMounted();
					if (mounted != null)
					{
						global::HumanNPC humanNPC = mounted as global::HumanNPC;
						if (humanNPC != null && humanNPC != null)
						{
							humanNPC.AdminKill();
						}
					}
				}
			}
		}
		this.AdminKill();
	}

	// Token: 0x06002B10 RID: 11024 RVA: 0x00110D48 File Offset: 0x0010EF48
	public void KillMountedNPCs()
	{
	}

	// Token: 0x0400176D RID: 5997
	[Header("IK")]
	public bool useLeftHand = true;

	// Token: 0x0400176E RID: 5998
	public Transform handLerpTarget;

	// Token: 0x0400176F RID: 5999
	public Transform steeringWheelLeftHandTarget;

	// Token: 0x04001770 RID: 6000
	public Transform steeringWheelRightHandTarget;

	// Token: 0x04001771 RID: 6001
	public Transform throttleHandTarget;

	// Token: 0x04001772 RID: 6002
	[Header("Throttle Animation")]
	public Transform throttleTransform;

	// Token: 0x04001773 RID: 6003
	public bool usePositionAnimation = true;

	// Token: 0x04001774 RID: 6004
	[Header("Throttle Animation - Position")]
	public Vector3 maxThrottle;

	// Token: 0x04001775 RID: 6005
	public Vector3 noThrottle;

	// Token: 0x04001776 RID: 6006
	public Vector3 minThrottle;

	// Token: 0x04001777 RID: 6007
	[Header("Throttle Animation - Rotation")]
	public Vector3 maxThrottleRotation;

	// Token: 0x04001778 RID: 6008
	public Vector3 noThrottleRotation;

	// Token: 0x04001779 RID: 6009
	public Vector3 minThrottleRotation;

	// Token: 0x0400177A RID: 6010
	[Header("Multi Propeller Animation")]
	public Transform[] multiPropellerRotate;

	// Token: 0x0400177B RID: 6011
	[ServerVar(Help = "Population active on the server", ShowInAdminUI = true)]
	public static float rhibpopulation;

	// Token: 0x0400177C RID: 6012
	private float targetGasPedal;
}
