using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002FF RID: 767
public class VehicleModuleTaxi : global::VehicleModuleStorage
{
	// Token: 0x06003162 RID: 12642 RVA: 0x0013B548 File Offset: 0x00139748
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VehicleModuleTaxi.OnRpcMessage", 0))
		{
			if (rpc == 2714639811U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_KickPassengers ");
				}
				using (TimeWarning.New("RPC_KickPassengers", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2714639811U, "RPC_KickPassengers", this, player, 3f, false))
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
							this.RPC_KickPassengers(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_KickPassengers", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06003163 RID: 12643 RVA: 0x0013B6FC File Offset: 0x001398FC
	private Vector3 KickButtonPos
	{
		get
		{
			return this.kickButtonCollider.transform.position + this.kickButtonCollider.transform.rotation * this.kickButtonCollider.center;
		}
	}

	// Token: 0x06003164 RID: 12644 RVA: 0x0013B734 File Offset: 0x00139934
	private bool CanKickPassengers(global::BasePlayer player)
	{
		if (!base.IsOnAVehicle)
		{
			return false;
		}
		if (base.Vehicle.GetSpeed() > this.maxKickVelocity)
		{
			return false;
		}
		if (player == null)
		{
			return false;
		}
		if (!base.Vehicle.PlayerIsMounted(player))
		{
			return false;
		}
		Vector3 lhs = this.KickButtonPos - player.transform.position;
		return Vector3.Dot(lhs, player.transform.forward) < 0f && lhs.sqrMagnitude < 4f;
	}

	// Token: 0x06003165 RID: 12645 RVA: 0x0013B7BC File Offset: 0x001399BC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_KickPassengers(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.CanKickPassengers(player))
		{
			return;
		}
		this.KickPassengers();
	}

	// Token: 0x06003166 RID: 12646 RVA: 0x0013B7EC File Offset: 0x001399EC
	private void KickPassengers()
	{
		if (!base.IsOnAVehicle)
		{
			return;
		}
		foreach (global::BaseVehicle.MountPointInfo mountPointInfo in this.mountPoints)
		{
			global::BaseMountable mountable = mountPointInfo.mountable;
			global::BasePlayer mounted = mountable.GetMounted();
			if (mounted != null && mountable.HasValidDismountPosition(mounted))
			{
				mountable.AttemptDismount(mounted);
			}
		}
	}

	// Token: 0x04001CBD RID: 7357
	[Header("Taxi")]
	[SerializeField]
	private global::SoundDefinition kickButtonSound;

	// Token: 0x04001CBE RID: 7358
	[SerializeField]
	private SphereCollider kickButtonCollider;

	// Token: 0x04001CBF RID: 7359
	[SerializeField]
	private float maxKickVelocity = 4f;
}
