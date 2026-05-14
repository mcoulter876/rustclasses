using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002AA RID: 682
public class SiegeTower : global::BaseSiegeWeapon
{
	// Token: 0x06002C9C RID: 11420 RVA: 0x0011B2A0 File Offset: 0x001194A0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("SiegeTower.OnRpcMessage", 0))
		{
			if (rpc == 886085783U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_RequestRaise ");
				}
				using (TimeWarning.New("SV_RequestRaise", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(886085783U, "SV_RequestRaise", this, player, 3f, false))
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
							this.SV_RequestRaise(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_RequestRaise", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002C9D RID: 11421 RVA: 0x0011B454 File Offset: 0x00119654
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.siegeTower != null && base.isServer)
		{
			this.drawBridgeRef.uid = info.msg.siegeTower.drawBridgeID;
			this.drawBridge2Ref.uid = info.msg.siegeTower.drawBridge2ID;
			this.drawBridge3Ref.uid = info.msg.siegeTower.drawBridge3ID;
		}
	}

	// Token: 0x06002C9E RID: 11422 RVA: 0x0011B4D0 File Offset: 0x001196D0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.siegeTower = Facepunch.Pool.Get<ProtoBuf.SiegeTower>();
		info.msg.siegeTower.drawBridgeID = this.drawBridgeRef.uid;
		info.msg.siegeTower.drawBridge2ID = this.drawBridge2Ref.uid;
		info.msg.siegeTower.drawBridge3ID = this.drawBridge3Ref.uid;
	}

	// Token: 0x06002C9F RID: 11423 RVA: 0x0011B548 File Offset: 0x00119748
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (!base.isServer)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (child.prefabID == this.drawBridgePrefab.GetEntity().prefabID)
		{
			global::SiegeTowerDoor siegeTowerDoor = (global::SiegeTowerDoor)child;
			this.drawBridgeRef.Set(siegeTowerDoor);
			this.SetupDoor(siegeTowerDoor);
		}
		if (child.prefabID == this.drawBridge2Prefab.GetEntity().prefabID)
		{
			global::SiegeTowerDoor siegeTowerDoor2 = (global::SiegeTowerDoor)child;
			this.drawBridge2Ref.Set(siegeTowerDoor2);
			this.SetupDoor(siegeTowerDoor2);
		}
		if (child.prefabID == this.drawBridge3Prefab.GetEntity().prefabID)
		{
			global::SiegeTowerDoor siegeTowerDoor3 = (global::SiegeTowerDoor)child;
			this.drawBridge3Ref.Set(siegeTowerDoor3);
			this.SetupDoor(siegeTowerDoor3);
		}
		this.UpdateDoorHp();
	}

	// Token: 0x06002CA0 RID: 11424 RVA: 0x0011B60C File Offset: 0x0011980C
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved16))
		{
			return false;
		}
		if (base.isServer)
		{
			global::BaseEntity baseEntity = pusher.parentEntity.Get(true);
			if (baseEntity.IsValid())
			{
				global::BaseEntity baseEntity2 = baseEntity.parentEntity.Get(true);
				if (baseEntity2.IsValid() && baseEntity2 == this)
				{
					return false;
				}
			}
			if (!this.IsYValid(pusher))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06002CA1 RID: 11425 RVA: 0x0011B674 File Offset: 0x00119874
	private bool IsYValid(global::BasePlayer pusher)
	{
		return Mathf.Abs(base.transform.position.y - pusher.transform.position.y) <= 2f;
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06002CA2 RID: 11426 RVA: 0x0011B6A8 File Offset: 0x001198A8
	public override float DriveWheelVelocity { get; }

	// Token: 0x06002CA3 RID: 11427 RVA: 0x0011B6B0 File Offset: 0x001198B0
	protected override void CreateEngineController()
	{
	}

	// Token: 0x06002CA4 RID: 11428 RVA: 0x0011B6B4 File Offset: 0x001198B4
	public override bool SupportsChildDeployables()
	{
		return true;
	}

	// Token: 0x06002CA5 RID: 11429 RVA: 0x0011B6B8 File Offset: 0x001198B8
	public override bool ForceDeployableSetParent()
	{
		return true;
	}

	// Token: 0x06002CA6 RID: 11430 RVA: 0x0011B6BC File Offset: 0x001198BC
	public override void ServerInit()
	{
		base.ServerInit();
		base.DisablePhysics();
		base.Invoke(new Action(base.EnablePhysics), 1f);
		base.InvokeRepeating(new Action(this.CheckIfTipped), 0f, 2f);
	}

	// Token: 0x06002CA7 RID: 11431 RVA: 0x0011B708 File Offset: 0x00119908
	public void GetDoors(List<global::SiegeTowerDoor> doors)
	{
		global::SiegeTowerDoor siegeTowerDoor = this.drawBridgeRef.Get(base.isServer);
		if (siegeTowerDoor.IsValid())
		{
			doors.Add(siegeTowerDoor);
		}
		siegeTowerDoor = this.drawBridge2Ref.Get(base.isServer);
		if (siegeTowerDoor.IsValid())
		{
			doors.Add(siegeTowerDoor);
		}
		siegeTowerDoor = this.drawBridge3Ref.Get(base.isServer);
		if (siegeTowerDoor.IsValid())
		{
			doors.Add(siegeTowerDoor);
		}
	}

	// Token: 0x06002CA8 RID: 11432 RVA: 0x0011B778 File Offset: 0x00119978
	public override void Hurt(global::HitInfo info)
	{
		base.Hurt(info);
		List<global::SiegeTowerDoor> list = Facepunch.Pool.Get<List<global::SiegeTowerDoor>>();
		this.GetDoors(list);
		foreach (global::SiegeTowerDoor siegeTowerDoor in list)
		{
			if (siegeTowerDoor != null)
			{
				siegeTowerDoor.ProtectedHurt(info);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::SiegeTowerDoor>(ref list);
	}

	// Token: 0x06002CA9 RID: 11433 RVA: 0x0011B7EC File Offset: 0x001199EC
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		List<global::SiegeTowerDoor> list = Facepunch.Pool.Get<List<global::SiegeTowerDoor>>();
		this.GetDoors(list);
		foreach (global::SiegeTowerDoor siegeTowerDoor in list)
		{
			if (!siegeTowerDoor.IsDead())
			{
				siegeTowerDoor.Die(null);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::SiegeTowerDoor>(ref list);
	}

	// Token: 0x06002CAA RID: 11434 RVA: 0x0011B860 File Offset: 0x00119A60
	public override void OnRepair()
	{
		base.OnRepair();
		this.UpdateDoorHp();
	}

	// Token: 0x06002CAB RID: 11435 RVA: 0x0011B870 File Offset: 0x00119A70
	public override void OnRepairFinished(global::BasePlayer player)
	{
		base.OnRepairFinished(player);
		this.UpdateDoorHp();
	}

	// Token: 0x06002CAC RID: 11436 RVA: 0x0011B880 File Offset: 0x00119A80
	private void UpdateDoorHp()
	{
		List<global::SiegeTowerDoor> list = Facepunch.Pool.Get<List<global::SiegeTowerDoor>>();
		this.GetDoors(list);
		foreach (global::SiegeTowerDoor siegeTowerDoor in list)
		{
			siegeTowerDoor.SetMaxHealth(this.MaxHealth());
			siegeTowerDoor.SetHealth(base.health);
		}
		Facepunch.Pool.FreeUnmanaged<global::SiegeTowerDoor>(ref list);
	}

	// Token: 0x06002CAD RID: 11437 RVA: 0x0011B8F4 File Offset: 0x00119AF4
	public void ProtectedHurt(global::HitInfo info)
	{
		info.HitEntity = this;
		base.Hurt(info);
	}

	// Token: 0x06002CAE RID: 11438 RVA: 0x0011B904 File Offset: 0x00119B04
	public void ProtectedSetHealth(float health)
	{
		base.SetHealth(health);
		this.UpdateDoorHp();
	}

	// Token: 0x06002CAF RID: 11439 RVA: 0x0011B914 File Offset: 0x00119B14
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		List<global::SiegeTowerDoor> list = Facepunch.Pool.Get<List<global::SiegeTowerDoor>>();
		this.GetDoors(list);
		foreach (global::SiegeTowerDoor door in list)
		{
			this.SetupDoor(door);
		}
		Facepunch.Pool.FreeUnmanaged<global::SiegeTowerDoor>(ref list);
		this.UpdateDoorHp();
	}

	// Token: 0x06002CB0 RID: 11440 RVA: 0x0011B984 File Offset: 0x00119B84
	private void SetupDoor(global::SiegeTowerDoor door)
	{
		door.SetupDoor(this);
		door.SetMaxHealth(this.MaxHealth());
		door.SetHealth(this.MaxHealth());
		door.OwnerID = base.OwnerID;
		door.startHealth = this.MaxHealth();
	}

	// Token: 0x06002CB1 RID: 11441 RVA: 0x0011B9C0 File Offset: 0x00119BC0
	private void CheckIfTipped()
	{
		bool flag = base.IsFlipping();
		if (base.HasFlag(global::BaseEntity.Flags.Reserved18) != flag)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved18, flag, false, true);
		}
		bool flag2 = base.IsFlipped();
		if (base.HasFlag(global::BaseEntity.Flags.Reserved16) != flag2)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved16, flag2, false, true);
		}
	}

	// Token: 0x06002CB2 RID: 11442 RVA: 0x0011BA14 File Offset: 0x00119C14
	public override bool CheckTowingAllowed()
	{
		return base.CheckTowingAllowed() && !base.HasFlag(global::BaseEntity.Flags.Reserved18) && !base.HasFlag(global::BaseEntity.Flags.Reserved16);
	}

	// Token: 0x06002CB3 RID: 11443 RVA: 0x0011BA40 File Offset: 0x00119C40
	private void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		if (this.rigidBody.isKinematic)
		{
			return;
		}
		this.UprightIfRaise();
	}

	// Token: 0x06002CB4 RID: 11444 RVA: 0x0011BA60 File Offset: 0x00119C60
	private void UprightIfRaise()
	{
		if (!this.shouldRaise)
		{
			return;
		}
		if (Mathf.Abs(base.transform.up.y) > this.uprightAngle || this.raiseTimer > 5f)
		{
			this.rigidBody.angularDrag = 0.95f;
		}
		else if (Mathf.Abs(base.transform.up.y) > 1f || this.raiseTimer > 15f)
		{
			this.shouldRaise = false;
			this.rigidBody.angularDrag = 0.05f;
		}
		Vector3 lhs = Quaternion.AngleAxis(this.rigidBody.angularVelocity.magnitude * 57.29578f * 100f / 350f, this.rigidBody.angularVelocity) * base.transform.up;
		Vector3 up = Vector3.up;
		Vector3 a = Vector3.Cross(lhs, up);
		float num = Vector3.Dot(lhs.normalized, up);
		num = Mathf.Clamp01((num + 1f) / 2f);
		Vector3 torque = a * (1f - num) * 350f * 350f;
		this.rigidBody.AddTorque(torque);
		this.raiseTimer += UnityEngine.Time.fixedDeltaTime;
	}

	// Token: 0x06002CB5 RID: 11445 RVA: 0x0011BBA8 File Offset: 0x00119DA8
	private void AlignRotationToZero()
	{
		if (this.rigidBody == null || !base.HasFlag(global::BaseEntity.Flags.Reserved16))
		{
			if (base.IsInvoking(new Action(this.AlignRotationToZero)))
			{
				base.CancelInvoke(new Action(this.AlignRotationToZero));
			}
			if (this.rigidBody != null && !base.HasFlag(global::BaseEntity.Flags.Reserved16))
			{
				this.rigidBody.angularVelocity = Vector3.zero;
			}
			return;
		}
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x0011BC24 File Offset: 0x00119E24
	public override void OnEngineStartFailed()
	{
	}

	// Token: 0x06002CB7 RID: 11447 RVA: 0x0011BC28 File Offset: 0x00119E28
	public override bool MeetsEngineRequirements()
	{
		return false;
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x0011BC2C File Offset: 0x00119E2C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void SV_RequestRaise(global::BaseEntity.RPCMessage msg)
	{
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved16))
		{
			return;
		}
		if (base.IsInvoking(new Action(this.AlignRotationToZero)))
		{
			return;
		}
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
		this.raiseTimer = 0f;
		this.shouldRaise = true;
	}

	// Token: 0x040018EF RID: 6383
	[Header("Siege Tower")]
	[SerializeField]
	private global::SiegeTowerDoor drawBridgePrefab;

	// Token: 0x040018F0 RID: 6384
	[SerializeField]
	private global::SiegeTowerDoor drawBridge2Prefab;

	// Token: 0x040018F1 RID: 6385
	[SerializeField]
	private global::SiegeTowerDoor drawBridge3Prefab;

	// Token: 0x040018F2 RID: 6386
	private global::EntityRef<global::SiegeTowerDoor> drawBridgeRef;

	// Token: 0x040018F3 RID: 6387
	private global::EntityRef<global::SiegeTowerDoor> drawBridge2Ref;

	// Token: 0x040018F4 RID: 6388
	private global::EntityRef<global::SiegeTowerDoor> drawBridge3Ref;

	// Token: 0x040018F5 RID: 6389
	private const global::BaseEntity.Flags Flag_IsTipping = global::BaseEntity.Flags.Reserved18;

	// Token: 0x040018F6 RID: 6390
	private const global::BaseEntity.Flags Flag_IsTipped = global::BaseEntity.Flags.Reserved16;

	// Token: 0x040018F7 RID: 6391
	[Header("Raise Command")]
	public float torqueForce = 10f;

	// Token: 0x040018F8 RID: 6392
	public float uprightAngle = 10f;

	// Token: 0x040018FA RID: 6394
	private bool shouldRaise;

	// Token: 0x040018FB RID: 6395
	private float raiseTimer;
}
