using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001DC RID: 476
public class ElevatorLift : global::BaseCombatEntity
{
	// Token: 0x060020E0 RID: 8416 RVA: 0x000CB9FC File Offset: 0x000C9BFC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ElevatorLift.OnRpcMessage", 0))
		{
			if (rpc == 4061236510U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RaiseLowerFloor ");
				}
				using (TimeWarning.New("Server_RaiseLowerFloor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4061236510U, "Server_RaiseLowerFloor", this, player, 3f))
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
							this.Server_RaiseLowerFloor(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_RaiseLowerFloor", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000CBBB0 File Offset: 0x000C9DB0
	private global::Elevator owner
	{
		get
		{
			return this.ownerElevator.Get(base.isServer);
		}
	}

	// Token: 0x060020E2 RID: 8418 RVA: 0x000CBBC4 File Offset: 0x000C9DC4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.elevatorLift != null)
		{
			this.ownerElevator.uid = info.msg.elevatorLift.owner;
		}
	}

	// Token: 0x060020E3 RID: 8419 RVA: 0x000CBBF8 File Offset: 0x000C9DF8
	public void SetOwnerElevator(global::Elevator e)
	{
		this.ownerElevator.Set(e);
	}

	// Token: 0x060020E4 RID: 8420 RVA: 0x000CBC08 File Offset: 0x000C9E08
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.elevatorLift = Facepunch.Pool.Get<ProtoBuf.ElevatorLift>();
		if (this.owner != null)
		{
			info.msg.elevatorLift.owner = this.ownerElevator.uid;
			info.msg.elevatorLift.topElevatorHeight = this.owner.transform.position.y;
		}
	}

	// Token: 0x060020E5 RID: 8421 RVA: 0x000CBC7C File Offset: 0x000C9E7C
	public override void ServerInit()
	{
		base.ServerInit();
		this.FillVehicleWhitelist();
		this.ToggleHurtTrigger(false);
	}

	// Token: 0x060020E6 RID: 8422 RVA: 0x000CBC94 File Offset: 0x000C9E94
	public void ToggleHurtTrigger(bool state)
	{
		if (this.DescendingHurtTrigger != null)
		{
			this.DescendingHurtTrigger.SetActive(state);
		}
	}

	// Token: 0x060020E7 RID: 8423 RVA: 0x000CBCB0 File Offset: 0x000C9EB0
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	public void Server_RaiseLowerFloor(global::BaseEntity.RPCMessage msg)
	{
		global::Elevator.Direction direction = (global::Elevator.Direction)msg.read.Int32();
		bool flag = msg.read.Unread > 0 && msg.read.Bit();
		if (Interface.CallHook("OnElevatorButtonPress", this, msg.player, direction, flag) != null)
		{
			return;
		}
		base.SetFlag((direction == global::Elevator.Direction.Up) ? global::BaseEntity.Flags.Reserved1 : global::BaseEntity.Flags.Reserved2, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, flag, false, true);
		this.owner.Server_RaiseLowerElevator(direction, flag);
		base.Invoke(new Action(this.ClearDirection), 0.7f);
		if (this.liftButtonPressedEffect.isValid)
		{
			global::Effect.server.Run(this.liftButtonPressedEffect.resourcePath, base.transform.position, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x060020E8 RID: 8424 RVA: 0x000CBD84 File Offset: 0x000C9F84
	private void FillVehicleWhitelist()
	{
		foreach (global::BaseEntity baseEntity in this.vehicleWhitelist)
		{
			this.vehiclePrefabWhitelist.Add(baseEntity.prefabID);
		}
	}

	// Token: 0x060020E9 RID: 8425 RVA: 0x000CBDE4 File Offset: 0x000C9FE4
	private void ClearDirection()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
	}

	// Token: 0x060020EA RID: 8426 RVA: 0x000CBE10 File Offset: 0x000CA010
	public override void Hurt(global::HitInfo info)
	{
		if (this.owner != null)
		{
			this.owner.Hurt(info);
		}
	}

	// Token: 0x060020EB RID: 8427 RVA: 0x000CBE2C File Offset: 0x000CA02C
	public override void AdminKill()
	{
		if (this.owner != null)
		{
			this.owner.AdminKill();
			return;
		}
		base.AdminKill();
	}

	// Token: 0x060020EC RID: 8428 RVA: 0x000CBE50 File Offset: 0x000CA050
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.ClearDirection();
	}

	// Token: 0x060020ED RID: 8429 RVA: 0x000CBE60 File Offset: 0x000CA060
	public bool CanMove()
	{
		object obj = Interface.CallHook("CanElevatorLiftMove", this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (this.VehicleTrigger.HasContents && this.VehicleTrigger.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.VehicleTrigger.entityContents)
			{
				if (!this.vehiclePrefabWhitelist.Contains(baseEntity.prefabID))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	// Token: 0x060020EE RID: 8430 RVA: 0x000CBF04 File Offset: 0x000CA104
	public virtual void NotifyNewFloor(int newFloor, int totalFloors)
	{
	}

	// Token: 0x060020EF RID: 8431 RVA: 0x000CBF08 File Offset: 0x000CA108
	private void ToggleMovementCollider(bool state)
	{
		if (this.MovementCollider != null)
		{
			this.MovementCollider.SetActive(state);
		}
	}

	// Token: 0x060020F0 RID: 8432 RVA: 0x000CBF24 File Offset: 0x000CA124
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		this.ToggleMovementCollider(!next.HasFlag(global::BaseEntity.Flags.Busy));
	}

	// Token: 0x04001057 RID: 4183
	public GameObject DescendingHurtTrigger;

	// Token: 0x04001058 RID: 4184
	public GameObject MovementCollider;

	// Token: 0x04001059 RID: 4185
	public global::ElevatorButton[] Buttons;

	// Token: 0x0400105A RID: 4186
	public Transform UpButtonPoint;

	// Token: 0x0400105B RID: 4187
	public Transform DownButtonPoint;

	// Token: 0x0400105C RID: 4188
	public Transform GoTopButtonPoint;

	// Token: 0x0400105D RID: 4189
	public Transform GoBottomButtonPoint;

	// Token: 0x0400105E RID: 4190
	public global::TriggerNotify VehicleTrigger;

	// Token: 0x0400105F RID: 4191
	public global::GameObjectRef LiftArrivalScreenBounce;

	// Token: 0x04001060 RID: 4192
	public global::SoundDefinition liftMovementLoopDef;

	// Token: 0x04001061 RID: 4193
	public global::SoundDefinition liftMovementStartDef;

	// Token: 0x04001062 RID: 4194
	public global::SoundDefinition liftMovementStopDef;

	// Token: 0x04001063 RID: 4195
	public global::SoundDefinition liftMovementAccentSoundDef;

	// Token: 0x04001064 RID: 4196
	public global::GameObjectRef liftButtonPressedEffect;

	// Token: 0x04001065 RID: 4197
	public float movementAccentMinInterval = 0.75f;

	// Token: 0x04001066 RID: 4198
	public float movementAccentMaxInterval = 3f;

	// Token: 0x04001067 RID: 4199
	private global::Sound liftMovementLoopSound;

	// Token: 0x04001068 RID: 4200
	private float nextMovementAccent;

	// Token: 0x04001069 RID: 4201
	public Vector3 lastPosition;

	// Token: 0x0400106A RID: 4202
	public List<global::BaseEntity> vehicleWhitelist;

	// Token: 0x0400106B RID: 4203
	private global::EntityRef<global::Elevator> ownerElevator;

	// Token: 0x0400106C RID: 4204
	public const global::BaseEntity.Flags PressedUp = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400106D RID: 4205
	public const global::BaseEntity.Flags PressedDown = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400106E RID: 4206
	public const global::BaseEntity.Flags Express = global::BaseEntity.Flags.Reserved6;

	// Token: 0x0400106F RID: 4207
	public const global::BaseEntity.Flags FlagCanMove = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001070 RID: 4208
	private HashSet<uint> vehiclePrefabWhitelist = new HashSet<uint>();
}
