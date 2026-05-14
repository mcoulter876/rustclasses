using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002DE RID: 734
public class TinCanAlarm : global::DecayEntity, global::IDetector
{
	// Token: 0x06002F60 RID: 12128 RVA: 0x0012EE68 File Offset: 0x0012D068
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TinCanAlarm.OnRpcMessage", 0))
		{
			if (rpc == 3384266798U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetEndPoint ");
				}
				using (TimeWarning.New("RPC_SetEndPoint", 0))
				{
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
							this.RPC_SetEndPoint(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetEndPoint", true);
					}
				}
				return true;
			}
			if (rpc == 3516830045U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StartArming ");
				}
				using (TimeWarning.New("SERVER_StartArming", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(3516830045U, "SERVER_StartArming", this, player, 3f, false))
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
							this.SERVER_StartArming(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_StartArming", true);
					}
				}
				return true;
			}
			if (rpc == 3508772935U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StopArming ");
				}
				using (TimeWarning.New("SERVER_StopArming", 0))
				{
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
							this.SERVER_StopArming(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_StopArming", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x06002F61 RID: 12129 RVA: 0x0012F250 File Offset: 0x0012D450
	public Transform WireOrigin
	{
		get
		{
			bool isServer = base.isServer;
			return this.wireOrigin;
		}
	}

	// Token: 0x06002F62 RID: 12130 RVA: 0x0012F260 File Offset: 0x0012D460
	public bool IsUsed()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x06002F63 RID: 12131 RVA: 0x0012F270 File Offset: 0x0012D470
	private bool IsArmed()
	{
		return this.endPoint != Vector3.zero;
	}

	// Token: 0x06002F64 RID: 12132 RVA: 0x0012F284 File Offset: 0x0012D484
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && player.GetBuildingPrivilege() != null;
	}

	// Token: 0x06002F65 RID: 12133 RVA: 0x0012F2A0 File Offset: 0x0012D4A0
	public bool ShouldTrigger()
	{
		return this.IsArmed();
	}

	// Token: 0x06002F66 RID: 12134 RVA: 0x0012F2A8 File Offset: 0x0012D4A8
	public void OnObjects()
	{
	}

	// Token: 0x06002F67 RID: 12135 RVA: 0x0012F2AC File Offset: 0x0012D4AC
	public void OnObjectAdded(GameObject obj, Collider col)
	{
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity != null)
		{
			if (baseEntity is global::BuildingBlock && this.IsGoingThroughWalls(this.endPoint))
			{
				this.CutWire();
				return;
			}
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && basePlayer.isMounted)
			{
				baseEntity = basePlayer.GetMounted();
			}
			else
			{
				global::BaseEntity parentEntity = baseEntity.GetParentEntity();
				if (parentEntity != null)
				{
					baseEntity = parentEntity;
				}
			}
			if (UnityEngine.Time.realtimeSinceStartup - this.lastTriggerTime < 1f && baseEntity == this.lastTriggerEntity)
			{
				return;
			}
			if (!(baseEntity is global::BasePlayer) && !(baseEntity is global::Door) && !(baseEntity is global::BaseNpc) && !(baseEntity is global::BaseVehicle) && !(baseEntity is global::Elevator) && !(baseEntity is global::Lift))
			{
				return;
			}
			this.lastTriggerTime = UnityEngine.Time.realtimeSinceStartup;
			this.lastTriggerEntity = baseEntity;
			this.TriggerAlarm();
		}
	}

	// Token: 0x06002F68 RID: 12136 RVA: 0x0012F384 File Offset: 0x0012D584
	public void OnEmpty()
	{
	}

	// Token: 0x06002F69 RID: 12137 RVA: 0x0012F388 File Offset: 0x0012D588
	public void TriggerAlarm()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPC_TriggerAlarm"));
	}

	// Token: 0x06002F6A RID: 12138 RVA: 0x0012F39C File Offset: 0x0012D59C
	public void ServerOnWireDeploying()
	{
		if (!this.usingPlayer.IsValid() || !this.usingPlayer.IsConnected)
		{
			this.PlayerStopsArming(this.usingPlayer);
		}
	}

	// Token: 0x06002F6B RID: 12139 RVA: 0x0012F3C4 File Offset: 0x0012D5C4
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_StartArming(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.IsUsed() || !player.CanBuild())
		{
			return;
		}
		this.PlayerStartsArming(player);
	}

	// Token: 0x06002F6C RID: 12140 RVA: 0x0012F3F0 File Offset: 0x0012D5F0
	[global::BaseEntity.RPC_Server]
	public void SERVER_StopArming(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.CanBuild())
		{
			return;
		}
		this.PlayerStopsArming(player);
	}

	// Token: 0x06002F6D RID: 12141 RVA: 0x0012F414 File Offset: 0x0012D614
	public void PlayerStartsArming(global::BasePlayer player)
	{
		if (this.IsUsed() || player == null)
		{
			return;
		}
		this.usingPlayer = player;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		if (base.IsInvoking(new Action(this.ServerOnWireDeploying)))
		{
			base.CancelInvoke(new Action(this.ServerOnWireDeploying));
		}
		base.InvokeRepeating(new Action(this.ServerOnWireDeploying), 0f, 0f);
		base.ClientRPC(global::RpcTarget.Player("CLIENT_StartArming", player));
	}

	// Token: 0x06002F6E RID: 12142 RVA: 0x0012F49C File Offset: 0x0012D69C
	public void PlayerStopsArming(global::BasePlayer player)
	{
		this.usingPlayer = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		base.CancelInvoke(new Action(this.ServerOnWireDeploying));
		base.ClientRPC(global::RpcTarget.Player("CLIENT_StopArming", player));
	}

	// Token: 0x06002F6F RID: 12143 RVA: 0x0012F4D8 File Offset: 0x0012D6D8
	public void CutWire()
	{
		this.TriggerAlarm();
		this.endPoint = Vector3.zero;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x0012F4F4 File Offset: 0x0012D6F4
	private void UpdateWireTip()
	{
		if (!base.isServer)
		{
			return;
		}
		if (!this.IsArmed())
		{
			this.wireEndCollider.SetActive(false);
			return;
		}
		this.wireEndCollider.position = this.endPoint;
		this.wireEndCollider.SetActive(true);
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x0012F534 File Offset: 0x0012D734
	private void OnGroundMissing()
	{
		if (base.IsDestroyed)
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		if (!this.groundWatch.OnGround())
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
			return;
		}
		if (!this.wireGroundWatch.OnGround())
		{
			this.CutWire();
		}
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x0012F570 File Offset: 0x0012D770
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (base.isServer)
		{
			this.PlayerStartsArming(deployedBy);
		}
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x0012F58C File Offset: 0x0012D78C
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (!info.hasDamage || info.damageTypes.Has(Rust.DamageType.Heat))
		{
			return;
		}
		this.TriggerAlarm();
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x0012F5B4 File Offset: 0x0012D7B4
	private void UpdateTrigger()
	{
		if (!this.IsArmed())
		{
			this.trigger.SetActive(false);
			return;
		}
		this.trigger.SetActive(true);
		Vector3 position = this.wireOrigin.position;
		Vector3 vector = this.endPoint;
		Vector3 position2 = (position + vector) / 2f;
		Vector3 forward = vector - position;
		float magnitude = forward.magnitude;
		this.trigger.transform.position = position2;
		Vector3 localScale = this.trigger.transform.localScale;
		localScale.z = magnitude;
		this.trigger.transform.rotation = Quaternion.LookRotation(forward);
		this.trigger.transform.localScale = new Vector3(0.15f, 0.15f, localScale.z);
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x0012F680 File Offset: 0x0012D880
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.tinCanAlarm = Facepunch.Pool.Get<ProtoBuf.TinCanAlarm>();
		info.msg.tinCanAlarm.endPoint = this.endPoint;
		this.UpdateTrigger();
		this.UpdateWireTip();
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x0012F6BC File Offset: 0x0012D8BC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.tinCanAlarm != null)
		{
			this.endPoint = info.msg.tinCanAlarm.endPoint;
			this.UpdateTrigger();
			if (info.fromDisk && !this.usingPlayer.IsValid())
			{
				this.PlayerStopsArming(this.usingPlayer);
			}
		}
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x0012F71C File Offset: 0x0012D91C
	[global::BaseEntity.RPC_Server]
	public void RPC_SetEndPoint(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		Vector3 vector = msg.read.Vector3();
		if (!player.CanBuild())
		{
			return;
		}
		if (!player.IsVisibleAndCanSee(vector))
		{
			return;
		}
		if (this.IsGoingThroughWalls(vector))
		{
			return;
		}
		if (!this.IsInValidVolume(vector))
		{
			return;
		}
		if (!this.IsOnValidEntities(vector))
		{
			return;
		}
		if (Vector3.Distance(this.wireOrigin.position, vector) > this.maxWireLength)
		{
			return;
		}
		this.endPoint = vector;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.PlayerStopsArming(player);
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x0012F79C File Offset: 0x0012D99C
	private bool IsGoingThroughWalls(Vector3 position)
	{
		float maxDistance = Vector3.Distance(this.wireOrigin.position, position);
		Vector3 vector = position - this.wireOrigin.position;
		RaycastHit raycastHit;
		bool flag = global::GamePhysics.Trace(new Ray(this.wireOrigin.position, vector), 0f, out raycastHit, maxDistance, 1218519297, QueryTriggerInteraction.Ignore, this);
		if (!flag)
		{
			RaycastHit raycastHit2;
			flag = global::GamePhysics.Trace(new Ray(position, -vector), 0f, out raycastHit2, maxDistance, 1218519297, QueryTriggerInteraction.Ignore, this);
		}
		return flag;
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x0012F818 File Offset: 0x0012DA18
	private bool IsInValidVolume(Vector3 position)
	{
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(position, 0.1f, list, 536870912, QueryTriggerInteraction.Collide);
		bool result = true;
		foreach (Collider collider in list)
		{
			if (collider.gameObject.HasCustomTag(global::GameObjectTag.BlockPlacement))
			{
				result = false;
				break;
			}
			if (!(collider.GetMonument(true) != null))
			{
				global::ColliderInfo component = collider.GetComponent<global::ColliderInfo>();
				if (!(component != null) || !component.HasFlag(global::ColliderInfo.Flags.Tunnels))
				{
					result = false;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x0012F8C4 File Offset: 0x0012DAC4
	private bool IsOnValidEntities(Vector3 position)
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, 0.1f, list, 1084293377, QueryTriggerInteraction.Collide);
		bool result = true;
		foreach (global::BaseEntity baseEntity in list)
		{
			if (baseEntity is global::AnimatedBuildingBlock || baseEntity is global::ElevatorLift || baseEntity is global::Elevator)
			{
				result = false;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return result;
	}

	// Token: 0x04001ADF RID: 6879
	[Space]
	public LineRenderer lineRenderer;

	// Token: 0x04001AE0 RID: 6880
	public Transform wireOrigin;

	// Token: 0x04001AE1 RID: 6881
	public Transform wireOriginClient;

	// Token: 0x04001AE2 RID: 6882
	public global::PlayerDetectionTrigger trigger;

	// Token: 0x04001AE3 RID: 6883
	public Transform wireEndCollider;

	// Token: 0x04001AE4 RID: 6884
	public global::GroundWatch groundWatch;

	// Token: 0x04001AE5 RID: 6885
	public global::GroundWatch wireGroundWatch;

	// Token: 0x04001AE6 RID: 6886
	public Animator animator;

	// Token: 0x04001AE7 RID: 6887
	[Space]
	public global::SoundDefinition alarmSoundDef;

	// Token: 0x04001AE8 RID: 6888
	public global::SoundDefinition armSoundDef;

	// Token: 0x04001AE9 RID: 6889
	public Vector3 endPoint;

	// Token: 0x04001AEA RID: 6890
	private const global::BaseEntity.Flags Flag_Used = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001AEB RID: 6891
	public global::BaseEntity lastTriggerEntity;

	// Token: 0x04001AEC RID: 6892
	public float lastTriggerTime;

	// Token: 0x04001AED RID: 6893
	private global::BasePlayer usingPlayer;

	// Token: 0x04001AEE RID: 6894
	[Space]
	public float maxWireLength = 10f;

	// Token: 0x04001AEF RID: 6895
	private const int WIRE_PLACEMENT_LAYER = 1084293377;
}
