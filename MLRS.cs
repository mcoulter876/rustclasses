using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000241 RID: 577
public class MLRS : global::BaseMountable
{
	// Token: 0x060025C4 RID: 9668 RVA: 0x000EC524 File Offset: 0x000EA724
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MLRS.OnRpcMessage", 0))
		{
			if (rpc == 455279877U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Fire_Rockets ");
				}
				using (TimeWarning.New("RPC_Fire_Rockets", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(455279877U, "RPC_Fire_Rockets", this, player, 3f, false))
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
							this.RPC_Fire_Rockets(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_Fire_Rockets", true);
					}
				}
				return true;
			}
			if (rpc == 751446792U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Open_Dashboard ");
				}
				using (TimeWarning.New("RPC_Open_Dashboard", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(751446792U, "RPC_Open_Dashboard", this, player, 3f, false))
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
							this.RPC_Open_Dashboard(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_Open_Dashboard", true);
					}
				}
				return true;
			}
			if (rpc == 1311007340U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_Open_Rockets ");
				}
				using (TimeWarning.New("RPC_Open_Rockets", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1311007340U, "RPC_Open_Rockets", this, player, 3f, false))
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
							this.RPC_Open_Rockets(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_Open_Rockets", true);
					}
				}
				return true;
			}
			if (rpc == 858951307U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetTargetHitPos ");
				}
				using (TimeWarning.New("RPC_SetTargetHitPos", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Position = position;
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(858951307U, "RPC_SetTargetHitPos", this, player, 3f, false))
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
							this.RPC_SetTargetHitPos(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RPC_SetTargetHitPos", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x060025C5 RID: 9669 RVA: 0x000ECB44 File Offset: 0x000EAD44
	// (set) Token: 0x060025C6 RID: 9670 RVA: 0x000ECB4C File Offset: 0x000EAD4C
	public Vector3 UserTargetHitPos { get; set; }

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x060025C7 RID: 9671 RVA: 0x000ECB58 File Offset: 0x000EAD58
	// (set) Token: 0x060025C8 RID: 9672 RVA: 0x000ECB60 File Offset: 0x000EAD60
	public Vector3 TrueHitPos { get; set; }

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x060025C9 RID: 9673 RVA: 0x000ECB6C File Offset: 0x000EAD6C
	public bool HasAimingModule
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved8);
		}
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x060025CA RID: 9674 RVA: 0x000ECB7C File Offset: 0x000EAD7C
	public bool CanBeUsed
	{
		get
		{
			return this.HasAimingModule && !base.IsBroken();
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x060025CB RID: 9675 RVA: 0x000ECB94 File Offset: 0x000EAD94
	public bool CanFire
	{
		get
		{
			return this.CanBeUsed && this.RocketAmmoCount > 0 && !this.IsFiringRockets && !this.IsRealigning;
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x060025CC RID: 9676 RVA: 0x000ECBBC File Offset: 0x000EADBC
	// (set) Token: 0x060025CD RID: 9677 RVA: 0x000ECBD0 File Offset: 0x000EADD0
	public float HRotation
	{
		get
		{
			return this.hRotator.eulerAngles.y;
		}
		set
		{
			Vector3 eulerAngles = this.hRotator.eulerAngles;
			eulerAngles.y = value;
			this.hRotator.eulerAngles = eulerAngles;
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x060025CE RID: 9678 RVA: 0x000ECC00 File Offset: 0x000EAE00
	// (set) Token: 0x060025CF RID: 9679 RVA: 0x000ECC14 File Offset: 0x000EAE14
	public float VRotation
	{
		get
		{
			return this.vRotator.localEulerAngles.x;
		}
		set
		{
			Vector3 localEulerAngles = this.vRotator.localEulerAngles;
			if (value < 0f)
			{
				localEulerAngles.x = Mathf.Clamp(value, -this.vRotMax, 0f);
			}
			else if (value > 0f)
			{
				localEulerAngles.x = Mathf.Clamp(value, 360f - this.vRotMax, 360f);
			}
			this.vRotator.localEulerAngles = localEulerAngles;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x060025D0 RID: 9680 RVA: 0x000ECC84 File Offset: 0x000EAE84
	// (set) Token: 0x060025D1 RID: 9681 RVA: 0x000ECC8C File Offset: 0x000EAE8C
	public float CurGravityMultiplier { get; set; }

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x060025D2 RID: 9682 RVA: 0x000ECC98 File Offset: 0x000EAE98
	// (set) Token: 0x060025D3 RID: 9683 RVA: 0x000ECCA0 File Offset: 0x000EAEA0
	public int RocketAmmoCount { get; set; }

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x060025D4 RID: 9684 RVA: 0x000ECCAC File Offset: 0x000EAEAC
	// (set) Token: 0x060025D5 RID: 9685 RVA: 0x000ECCB4 File Offset: 0x000EAEB4
	public bool IsRealigning { get; set; }

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x060025D6 RID: 9686 RVA: 0x000ECCC0 File Offset: 0x000EAEC0
	public bool IsFiringRockets
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved6);
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x060025D7 RID: 9687 RVA: 0x000ECCD0 File Offset: 0x000EAED0
	// (set) Token: 0x060025D8 RID: 9688 RVA: 0x000ECCD8 File Offset: 0x000EAED8
	public float RocketDamageRadius { get; private set; }

	// Token: 0x060025D9 RID: 9689 RVA: 0x000ECCE4 File Offset: 0x000EAEE4
	public override void InitShared()
	{
		base.InitShared();
		GameObject gameObject = this.mlrsRocket.Get();
		global::ServerProjectile component = gameObject.GetComponent<global::ServerProjectile>();
		this.rocketBaseGravity = -UnityEngine.Physics.gravity.y * component.gravityModifier;
		this.rocketSpeed = component.speed;
		global::TimedExplosive component2 = gameObject.GetComponent<global::TimedExplosive>();
		this.RocketDamageRadius = component2.explosionRadius;
	}

	// Token: 0x060025DA RID: 9690 RVA: 0x000ECD40 File Offset: 0x000EAF40
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.mlrs != null)
		{
			this.SetUserTargetHitPos(info.msg.mlrs.targetPos);
			this.TrueHitPos = info.msg.mlrs.curHitPos;
			float hrotation;
			float vrotation;
			float num;
			this.HitPosToRotation(this.TrueHitPos, out hrotation, out vrotation, out num);
			this.CurGravityMultiplier = num / -UnityEngine.Physics.gravity.y;
			if (base.isServer)
			{
				this.HRotation = hrotation;
				this.VRotation = vrotation;
			}
			this.rocketStorageInstance.uid = info.msg.mlrs.rocketStorageID;
			this.dashboardStorageInstance.uid = info.msg.mlrs.dashboardStorageID;
			this.RocketAmmoCount = (int)info.msg.mlrs.ammoCount;
		}
	}

	// Token: 0x060025DB RID: 9691 RVA: 0x000ECE18 File Offset: 0x000EB018
	public override bool CanBeLooted(global::BasePlayer player)
	{
		return !this.IsFiringRockets && base.CanBeLooted(player);
	}

	// Token: 0x060025DC RID: 9692 RVA: 0x000ECE2C File Offset: 0x000EB02C
	public void SetUserTargetHitPos(Vector3 worldPos)
	{
		if (this.UserTargetHitPos == worldPos)
		{
			return;
		}
		if (base.isServer)
		{
			Vector3 position = global::TerrainMeta.Position;
			Vector3 vector = position + global::TerrainMeta.Size;
			worldPos.x = Mathf.Clamp(worldPos.x, position.x, vector.x);
			worldPos.z = Mathf.Clamp(worldPos.z, position.z, vector.z);
			worldPos.y = this.GetSurfaceHeight(worldPos);
		}
		if (Interface.CallHook("OnMlrsTarget", this, worldPos, this._mounted) != null)
		{
			return;
		}
		this.UserTargetHitPos = worldPos;
		if (base.isServer)
		{
			this.trueTargetHitPos = this.UserTargetHitPos;
			foreach (global::TriggerSafeZone triggerSafeZone in global::TriggerSafeZone.allSafeZones)
			{
				Vector3 center = triggerSafeZone.triggerCollider.bounds.center;
				center.y = 0f;
				float num = triggerSafeZone.triggerCollider.GetRadius(triggerSafeZone.transform.localScale) + this.targetAreaRadius;
				this.trueTargetHitPos.y = 0f;
				if (Vector3.Distance(center, this.trueTargetHitPos) < num)
				{
					Vector3 vector2 = this.trueTargetHitPos - center;
					this.trueTargetHitPos = center + vector2.normalized * num;
					this.trueTargetHitPos.y = this.GetSurfaceHeight(this.trueTargetHitPos);
					break;
				}
			}
		}
		Interface.CallHook("OnMlrsTargetSet", this, this.trueTargetHitPos, this._mounted);
	}

	// Token: 0x060025DD RID: 9693 RVA: 0x000ECFEC File Offset: 0x000EB1EC
	public global::StorageContainer GetRocketContainer()
	{
		global::BaseEntity baseEntity = this.rocketStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x060025DE RID: 9694 RVA: 0x000ED024 File Offset: 0x000EB224
	public global::StorageContainer GetDashboardContainer()
	{
		global::BaseEntity baseEntity = this.dashboardStorageInstance.Get(base.isServer);
		if (baseEntity != null && baseEntity.IsValid())
		{
			return baseEntity as global::StorageContainer;
		}
		return null;
	}

	// Token: 0x060025DF RID: 9695 RVA: 0x000ED05C File Offset: 0x000EB25C
	public void HitPosToRotation(Vector3 hitPos, out float hRot, out float vRot, out float g)
	{
		Vector3 aimToTarget = global::Ballistics.GetAimToTarget(this.firingPoint.position, hitPos, this.rocketSpeed, this.vRotMax, this.rocketBaseGravity, this.minRange, out g);
		Vector3 eulerAngles = Quaternion.LookRotation(aimToTarget, Vector3.up).eulerAngles;
		vRot = eulerAngles.x - 360f;
		aimToTarget.y = 0f;
		hRot = eulerAngles.y;
	}

	// Token: 0x060025E0 RID: 9696 RVA: 0x000ED0CC File Offset: 0x000EB2CC
	public static float ProjectileDistToSpeed(float x, float y, float angle, float g, float fallbackV)
	{
		float num = angle * 0.017453292f;
		float num2 = Mathf.Sqrt(x * x * g / (x * Mathf.Sin(2f * num) - 2f * y * Mathf.Cos(num) * Mathf.Cos(num)));
		if (float.IsNaN(num2) || num2 < 1f)
		{
			num2 = fallbackV;
		}
		return num2;
	}

	// Token: 0x060025E1 RID: 9697 RVA: 0x000ED128 File Offset: 0x000EB328
	protected override void OnChildAdded(global::BaseEntity child)
	{
		base.OnChildAdded(child);
		if (base.isServer)
		{
			if (child.prefabID == this.rocketStoragePrefab.GetEntity().prefabID)
			{
				this.rocketStorageInstance.Set(child);
			}
			if (child.prefabID == this.dashboardStoragePrefab.GetEntity().prefabID)
			{
				this.dashboardStorageInstance.Set(child);
			}
		}
	}

	// Token: 0x060025E2 RID: 9698 RVA: 0x000ED18C File Offset: 0x000EB38C
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("MLRS.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (base.IsBroken())
			{
				if (this.timeSinceBroken < global::MLRS.brokenDownMinutes * 60f)
				{
					global::Item item;
					base.SetFlag(global::BaseEntity.Flags.Reserved8, this.TryGetAimingModule(out item), false, true);
					return;
				}
				this.SetRepaired();
			}
			int rocketAmmoCount = this.RocketAmmoCount;
			this.UpdateStorageState();
			if (this.CanBeUsed && this.AnyMounted())
			{
				Vector3 vector = this.UserTargetHitPos;
				vector += Vector3.forward * this.upDownInput * 75f * UnityEngine.Time.fixedDeltaTime;
				vector += Vector3.right * this.leftRightInput * 75f * UnityEngine.Time.fixedDeltaTime;
				this.SetUserTargetHitPos(vector);
			}
			if (!this.IsFiringRockets)
			{
				float num;
				float num2;
				float num3;
				this.HitPosToRotation(this.trueTargetHitPos, out num, out num2, out num3);
				float num4 = num3 / -UnityEngine.Physics.gravity.y;
				this.IsRealigning = (Mathf.Abs(Mathf.DeltaAngle(this.VRotation, num2)) > 0.001f || Mathf.Abs(Mathf.DeltaAngle(this.HRotation, num)) > 0.001f || !Mathf.Approximately(this.CurGravityMultiplier, num4));
				if (this.IsRealigning)
				{
					if (this.isInitialLoad)
					{
						this.VRotation = num2;
						this.HRotation = num;
						this.isInitialLoad = false;
					}
					else
					{
						this.VRotation = Mathf.MoveTowardsAngle(this.VRotation, num2, UnityEngine.Time.deltaTime * this.vRotSpeed);
						this.HRotation = Mathf.MoveTowardsAngle(this.HRotation, num, UnityEngine.Time.deltaTime * this.hRotSpeed);
					}
					this.CurGravityMultiplier = num4;
					Vector3 trueHitPos;
					global::Ballistics.TryGetPhysicsProjectileHitPos(this.firingPoint.position, this.firingPoint.forward, this.rocketSpeed, UnityEngine.Physics.gravity.y * this.CurGravityMultiplier, out trueHitPos, 2f, 0.66f, 128f, this);
					this.TrueHitPos = trueHitPos;
				}
			}
			if (this.UserTargetHitPos != this.lastSentTargetHitPos || this.TrueHitPos != this.lastSentTrueHitPos || this.RocketAmmoCount != rocketAmmoCount)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x060025E3 RID: 9699 RVA: 0x000ED404 File Offset: 0x000EB604
	public float GetSurfaceHeight(Vector3 pos)
	{
		return global::WaterLevel.GetWaterOrTerrainSurface(pos, false, false, null);
	}

	// Token: 0x060025E4 RID: 9700 RVA: 0x000ED410 File Offset: 0x000EB610
	public void SetRepaired()
	{
		base.SetFlag(global::BaseEntity.Flags.Broken, false, false, true);
	}

	// Token: 0x060025E5 RID: 9701 RVA: 0x000ED420 File Offset: 0x000EB620
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		if (inputState.IsDown(global::BUTTON.FORWARD))
		{
			this.upDownInput = 1f;
		}
		else if (inputState.IsDown(global::BUTTON.BACKWARD))
		{
			this.upDownInput = -1f;
		}
		else
		{
			this.upDownInput = 0f;
		}
		if (inputState.IsDown(global::BUTTON.LEFT))
		{
			this.leftRightInput = -1f;
			return;
		}
		if (inputState.IsDown(global::BUTTON.RIGHT))
		{
			this.leftRightInput = 1f;
			return;
		}
		this.leftRightInput = 0f;
	}

	// Token: 0x060025E6 RID: 9702 RVA: 0x000ED49C File Offset: 0x000EB69C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.mlrs = Facepunch.Pool.Get<ProtoBuf.MLRS>();
		info.msg.mlrs.targetPos = this.UserTargetHitPos;
		info.msg.mlrs.curHitPos = this.TrueHitPos;
		info.msg.mlrs.rocketStorageID = this.rocketStorageInstance.uid;
		info.msg.mlrs.dashboardStorageID = this.dashboardStorageInstance.uid;
		info.msg.mlrs.ammoCount = (uint)this.RocketAmmoCount;
		this.lastSentTargetHitPos = this.UserTargetHitPos;
		this.lastSentTrueHitPos = this.TrueHitPos;
	}

	// Token: 0x060025E7 RID: 9703 RVA: 0x000ED550 File Offset: 0x000EB750
	public bool AdminFixUp()
	{
		if (this.IsDead() || this.IsFiringRockets)
		{
			return false;
		}
		global::StorageContainer dashboardContainer = this.GetDashboardContainer();
		if (!this.HasAimingModule)
		{
			dashboardContainer.inventory.AddItem(global::ItemManager.FindItemDefinition("aiming.module.mlrs"), 1, 0UL, global::ItemContainer.LimitStack.Existing);
		}
		global::StorageContainer rocketContainer = this.GetRocketContainer();
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition("ammo.rocket.mlrs");
		int num = rocketContainer.inventory.capacity * itemDefinition.stackable;
		if (this.RocketAmmoCount < num)
		{
			int num2;
			for (int i = num - this.RocketAmmoCount; i > 0; i -= num2)
			{
				num2 = Mathf.Min(i, itemDefinition.stackable);
				rocketContainer.inventory.AddItem(itemDefinition, itemDefinition.stackable, 0UL, global::ItemContainer.LimitStack.Existing);
			}
		}
		this.SetRepaired();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		return true;
	}

	// Token: 0x060025E8 RID: 9704 RVA: 0x000ED610 File Offset: 0x000EB810
	public void Fire(global::BasePlayer owner)
	{
		this.UpdateStorageState();
		if (!this.CanFire)
		{
			return;
		}
		if (this.GetMounted() == null)
		{
			return;
		}
		if (Interface.CallHook("OnMlrsFire", this, owner) != null)
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		this.radiusModIndex = 0;
		this.nextRocketIndex = Mathf.Min(this.RocketAmmoCount - 1, this.rocketTubes.Length - 1);
		this.rocketOwnerRef.Set(owner);
		base.InvokeRepeating(new Action(this.FireNextRocket), 0f, 0.5f);
		Interface.CallHook("OnMlrsFired", this, owner);
	}

	// Token: 0x060025E9 RID: 9705 RVA: 0x000ED6B4 File Offset: 0x000EB8B4
	public void EndFiring()
	{
		base.CancelInvoke(new Action(this.FireNextRocket));
		this.rocketOwnerRef.Set(null);
		global::Item item;
		if (this.TryGetAimingModule(out item))
		{
			item.LoseCondition(1f);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, false);
		base.SetFlag(global::BaseEntity.Flags.Broken, true, false, false);
		base.SendNetworkUpdate_Flags();
		this.timeSinceBroken = 0f;
		Interface.CallHook("OnMlrsFiringEnded", this);
	}

	// Token: 0x060025EA RID: 9706 RVA: 0x000ED734 File Offset: 0x000EB934
	public void FireNextRocket()
	{
		this.RocketAmmoCount = this.GetRocketContainer().inventory.GetAmmoAmount(AmmoTypes.MLRS_ROCKET);
		if (this.nextRocketIndex < 0 || this.nextRocketIndex >= this.RocketAmmoCount || base.IsBroken())
		{
			this.EndFiring();
			return;
		}
		global::StorageContainer rocketContainer = this.GetRocketContainer();
		Vector3 firingPos = this.firingPoint.position + this.firingPoint.rotation * this.rocketTubes[this.nextRocketIndex].firingOffset;
		float d = 1f;
		if (this.radiusModIndex < this.radiusMods.Length)
		{
			d = this.radiusMods[this.radiusModIndex];
		}
		this.radiusModIndex++;
		Vector2 vector = UnityEngine.Random.insideUnitCircle * (this.targetAreaRadius - this.RocketDamageRadius) * d;
		Vector3 target = this.TrueHitPos + new Vector3(vector.x, 0f, vector.y);
		float num;
		Vector3 aimToTarget = global::Ballistics.GetAimToTarget(this.firingPoint.position, target, this.rocketSpeed, this.vRotMax, this.rocketBaseGravity, this.minRange, out num);
		global::ServerProjectile serverProjectile;
		if (base.TryFireProjectile(rocketContainer, AmmoTypes.MLRS_ROCKET, firingPos, aimToTarget, this.rocketOwnerRef.Get(true) as global::BasePlayer, 0f, 0f, out serverProjectile))
		{
			serverProjectile.gravityModifier = num / -UnityEngine.Physics.gravity.y;
			Interface.CallHook("OnMlrsRocketFired", this, serverProjectile);
			this.nextRocketIndex--;
			return;
		}
		this.EndFiring();
	}

	// Token: 0x060025EB RID: 9707 RVA: 0x000ED8C4 File Offset: 0x000EBAC4
	private void UpdateStorageState()
	{
		global::Item item;
		bool b = this.TryGetAimingModule(out item);
		base.SetFlag(global::BaseEntity.Flags.Reserved8, b, false, true);
		this.RocketAmmoCount = this.GetRocketContainer().inventory.GetAmmoAmount(AmmoTypes.MLRS_ROCKET);
	}

	// Token: 0x060025EC RID: 9708 RVA: 0x000ED904 File Offset: 0x000EBB04
	public bool TryGetAimingModule(out global::Item item)
	{
		if (this.GetDashboardContainer() == null)
		{
			item = null;
			return false;
		}
		global::ItemContainer inventory = this.GetDashboardContainer().inventory;
		if (!inventory.IsEmpty())
		{
			item = inventory.itemList[0];
			return true;
		}
		item = null;
		return false;
	}

	// Token: 0x060025ED RID: 9709 RVA: 0x000ED94C File Offset: 0x000EBB4C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3)
	})]
	public void RPC_SetTargetHitPos(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.PlayerIsMounted(player))
		{
			return;
		}
		this.SetUserTargetHitPos(msg.read.Vector3());
	}

	// Token: 0x060025EE RID: 9710 RVA: 0x000ED97C File Offset: 0x000EBB7C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_Fire_Rockets(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!this.PlayerIsMounted(player))
		{
			return;
		}
		this.Fire(player);
	}

	// Token: 0x060025EF RID: 9711 RVA: 0x000ED9A4 File Offset: 0x000EBBA4
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void RPC_Open_Rockets(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		global::IItemContainerEntity rocketContainer = this.GetRocketContainer();
		if (!rocketContainer.IsUnityNull<global::IItemContainerEntity>())
		{
			rocketContainer.PlayerOpenLoot(player, "", false);
			return;
		}
		Debug.LogError(base.GetType().Name + ": No container component found.");
	}

	// Token: 0x060025F0 RID: 9712 RVA: 0x000EDA04 File Offset: 0x000EBC04
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_Open_Dashboard(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.CanBeLooted(player))
		{
			return;
		}
		global::IItemContainerEntity dashboardContainer = this.GetDashboardContainer();
		if (!dashboardContainer.IsUnityNull<global::IItemContainerEntity>())
		{
			dashboardContainer.PlayerOpenLoot(player, "", true);
			return;
		}
		Debug.LogError(base.GetType().Name + ": No container component found.");
	}

	// Token: 0x0400140C RID: 5132
	[Header("MLRS Components")]
	[SerializeField]
	private global::GameObjectRef rocketStoragePrefab;

	// Token: 0x0400140D RID: 5133
	[SerializeField]
	private global::GameObjectRef dashboardStoragePrefab;

	// Token: 0x0400140E RID: 5134
	[SerializeField]
	[Header("MLRS Rotation")]
	private Transform hRotator;

	// Token: 0x0400140F RID: 5135
	[SerializeField]
	public float hRotSpeed = 25f;

	// Token: 0x04001410 RID: 5136
	[SerializeField]
	private Transform vRotator;

	// Token: 0x04001411 RID: 5137
	[SerializeField]
	public float vRotSpeed = 10f;

	// Token: 0x04001412 RID: 5138
	[SerializeField]
	[Range(50f, 90f)]
	public float vRotMax = 85f;

	// Token: 0x04001413 RID: 5139
	[SerializeField]
	private Transform hydraulics;

	// Token: 0x04001414 RID: 5140
	[SerializeField]
	[Tooltip("Minimum distance from the MLRS to a targeted hit point. In metres.")]
	[Header("MLRS Weaponry")]
	public float minRange = 200f;

	// Token: 0x04001415 RID: 5141
	[SerializeField]
	[Tooltip("The size of the area that the rockets may hit, minus rocket damage radius.")]
	public float targetAreaRadius = 30f;

	// Token: 0x04001416 RID: 5142
	[SerializeField]
	private global::GameObjectRef mlrsRocket;

	// Token: 0x04001417 RID: 5143
	[SerializeField]
	public Transform firingPoint;

	// Token: 0x04001418 RID: 5144
	[SerializeField]
	public global::MLRS.RocketTube[] rocketTubes;

	// Token: 0x04001419 RID: 5145
	[Header("MLRS Dashboard/FX")]
	[SerializeField]
	private GameObject screensChild;

	// Token: 0x0400141A RID: 5146
	[SerializeField]
	private Transform leftHandGrip;

	// Token: 0x0400141B RID: 5147
	[SerializeField]
	private Transform leftJoystick;

	// Token: 0x0400141C RID: 5148
	[SerializeField]
	private Transform rightHandGrip;

	// Token: 0x0400141D RID: 5149
	[SerializeField]
	private Transform rightJoystick;

	// Token: 0x0400141E RID: 5150
	[SerializeField]
	private Transform controlKnobHeight;

	// Token: 0x0400141F RID: 5151
	[SerializeField]
	private Transform controlKnobAngle;

	// Token: 0x04001420 RID: 5152
	[SerializeField]
	private global::GameObjectRef uiDialogPrefab;

	// Token: 0x04001421 RID: 5153
	[SerializeField]
	private Light fireButtonLight;

	// Token: 0x04001422 RID: 5154
	[SerializeField]
	private GameObject brokenDownEffect;

	// Token: 0x04001423 RID: 5155
	[SerializeField]
	private ParticleSystem topScreenShutdown;

	// Token: 0x04001424 RID: 5156
	[SerializeField]
	private ParticleSystem bottomScreenShutdown;

	// Token: 0x04001425 RID: 5157
	[ServerVar(Help = "How many minutes before the MLRS recovers from use and can be used again")]
	public static float brokenDownMinutes = 20f;

	// Token: 0x0400142B RID: 5163
	public const global::BaseEntity.Flags FLAG_FIRING_ROCKETS = global::BaseEntity.Flags.Reserved6;

	// Token: 0x0400142C RID: 5164
	public const global::BaseEntity.Flags FLAG_HAS_AIMING_MODULE = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400142D RID: 5165
	private global::EntityRef rocketStorageInstance;

	// Token: 0x0400142E RID: 5166
	private global::EntityRef dashboardStorageInstance;

	// Token: 0x04001430 RID: 5168
	public float rocketBaseGravity;

	// Token: 0x04001431 RID: 5169
	public float rocketSpeed;

	// Token: 0x04001432 RID: 5170
	private bool isInitialLoad = true;

	// Token: 0x04001433 RID: 5171
	public const string MLRS_PLAYER_KILL_STAT = "mlrs_kills";

	// Token: 0x04001434 RID: 5172
	private float leftRightInput;

	// Token: 0x04001435 RID: 5173
	private float upDownInput;

	// Token: 0x04001436 RID: 5174
	public Vector3 lastSentTargetHitPos;

	// Token: 0x04001437 RID: 5175
	public Vector3 lastSentTrueHitPos;

	// Token: 0x04001438 RID: 5176
	public int nextRocketIndex;

	// Token: 0x04001439 RID: 5177
	public global::EntityRef rocketOwnerRef;

	// Token: 0x0400143A RID: 5178
	public TimeSince timeSinceBroken;

	// Token: 0x0400143B RID: 5179
	public int radiusModIndex;

	// Token: 0x0400143C RID: 5180
	private float[] radiusMods = new float[]
	{
		0.1f,
		0.2f,
		0.33333334f,
		0.6666667f
	};

	// Token: 0x0400143D RID: 5181
	public Vector3 trueTargetHitPos;

	// Token: 0x02000242 RID: 578
	[Serializable]
	public class RocketTube
	{
		// Token: 0x0400143E RID: 5182
		public Vector3 firingOffset;

		// Token: 0x0400143F RID: 5183
		public Transform hinge;

		// Token: 0x04001440 RID: 5184
		public Renderer rocket;
	}
}
