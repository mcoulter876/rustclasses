using System;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using Rust.Safety;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000251 RID: 593
public class MountedWeapon : global::StorageContainer
{
	// Token: 0x060026DD RID: 9949 RVA: 0x000F4998 File Offset: 0x000F2B98
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("MountedWeapon.OnRpcMessage", 0))
		{
			if (rpc == 2998965234U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_ReceiveClientAim ");
				}
				using (TimeWarning.New("SV_ReceiveClientAim", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2998965234U, "SV_ReceiveClientAim", this, player, 100UL))
						{
							return true;
						}
						long position = msg.read.Position;
						using (ServersideMountedWeaponSnapshot serversideMountedWeaponSnapshot = msg.read.Proto<ServersideMountedWeaponSnapshot>(null))
						{
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(serversideMountedWeaponSnapshot.time))
							{
								return true;
							}
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(serversideMountedWeaponSnapshot.pitch))
							{
								return true;
							}
							if (!global::BaseEntity.RPC_Server.InputValidation.Test(serversideMountedWeaponSnapshot.yaw))
							{
								return true;
							}
							msg.read.Position = position;
							if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2998965234U, "SV_ReceiveClientAim", this, player, 3f, false))
							{
								return true;
							}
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
							this.SV_ReceiveClientAim(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_ReceiveClientAim", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x060026DE RID: 9950 RVA: 0x000F4BF8 File Offset: 0x000F2DF8
	[SerializeField]
	private GameObject _worldModel
	{
		get
		{
			return base.GetComponentInChildren<global::BaseProjectile>(true).gameObject;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x060026DF RID: 9951 RVA: 0x000F4C08 File Offset: 0x000F2E08
	// (set) Token: 0x060026E0 RID: 9952 RVA: 0x000F4C10 File Offset: 0x000F2E10
	[global::Sync(RequireChange = false, Pack = false)]
	private ServersideMountedWeaponSnapshot Snapshot
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_Snapshot;
		}
		[CompilerGenerated]
		set
		{
			this.__sync_Snapshot = value;
			byte nameID = this.__GetWeaverID("Snapshot");
			base.SV_SyncVarSend(nameID);
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x060026E1 RID: 9953 RVA: 0x000F4C40 File Offset: 0x000F2E40
	// (set) Token: 0x060026E2 RID: 9954 RVA: 0x000F4C48 File Offset: 0x000F2E48
	[global::Sync(Autosave = true)]
	private NetworkableId GunId
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_GunId;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<NetworkableId>(this.__sync_GunId, value))
			{
				return;
			}
			this.__sync_GunId = value;
			byte nameID = this.__GetWeaverID("GunId");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x060026E3 RID: 9955 RVA: 0x000F4C8C File Offset: 0x000F2E8C
	// (set) Token: 0x060026E4 RID: 9956 RVA: 0x000F4C94 File Offset: 0x000F2E94
	[global::Sync(Autosave = true)]
	private NetworkableId Gun2Id
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_Gun2Id;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<NetworkableId>(this.__sync_Gun2Id, value))
			{
				return;
			}
			this.__sync_Gun2Id = value;
			byte nameID = this.__GetWeaverID("Gun2Id");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x1700029A RID: 666
	// (get) Token: 0x060026E5 RID: 9957 RVA: 0x000F4CD8 File Offset: 0x000F2ED8
	// (set) Token: 0x060026E6 RID: 9958 RVA: 0x000F4CE0 File Offset: 0x000F2EE0
	[global::Sync(Pack = false)]
	public bool IsReloading
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_IsReloading;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<bool>(this.__sync_IsReloading, value))
			{
				return;
			}
			this.__sync_IsReloading = value;
			byte nameID = this.__GetWeaverID("IsReloading");
			base.SV_SyncVarSend(nameID);
		}
	}

	// Token: 0x1700029B RID: 667
	// (get) Token: 0x060026E7 RID: 9959 RVA: 0x000F4D24 File Offset: 0x000F2F24
	// (set) Token: 0x060026E8 RID: 9960 RVA: 0x000F4D2C File Offset: 0x000F2F2C
	[global::Sync(Autosave = true)]
	public bool IsEmpty
	{
		[CompilerGenerated]
		get
		{
			return this.__sync_IsEmpty;
		}
		[CompilerGenerated]
		set
		{
			if (this.IsSyncVarEqual<bool>(this.__sync_IsEmpty, value))
			{
				return;
			}
			this.__sync_IsEmpty = value;
			byte nameID = this.__GetWeaverID("IsEmpty");
			base.QueueSyncVar(nameID);
		}
	}

	// Token: 0x060026E9 RID: 9961 RVA: 0x000F4D70 File Offset: 0x000F2F70
	public global::BaseEntity GetOwnerEntity()
	{
		return this;
	}

	// Token: 0x060026EA RID: 9962 RVA: 0x000F4D74 File Offset: 0x000F2F74
	public global::MountedWeaponSeat GetSeat()
	{
		return this._seat;
	}

	// Token: 0x1700029C RID: 668
	// (get) Token: 0x060026EB RID: 9963 RVA: 0x000F4D7C File Offset: 0x000F2F7C
	private bool HasSecondWeapon
	{
		get
		{
			return this._attachPoint2 != null && this._weapon2 != null;
		}
	}

	// Token: 0x1700029D RID: 669
	// (get) Token: 0x060026EC RID: 9964 RVA: 0x000F4D9C File Offset: 0x000F2F9C
	public Transform PitchPivot
	{
		get
		{
			return this._pitchPivot;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x060026ED RID: 9965 RVA: 0x000F4DA4 File Offset: 0x000F2FA4
	public bool PilotedByAi
	{
		get
		{
			return this._seat != null && this._seat.GetMounted() is global::HumanNPC;
		}
	}

	// Token: 0x060026EE RID: 9966 RVA: 0x000F4DCC File Offset: 0x000F2FCC
	public void AssignSeat(global::MountedWeaponSeat seat)
	{
		this._seat = seat;
		this._seatRelativePosition = base.transform.InverseTransformPoint(seat.transform.position);
	}

	// Token: 0x060026EF RID: 9967 RVA: 0x000F4DF4 File Offset: 0x000F2FF4
	public Quaternion EyeRotationForPlayer(global::BasePlayer player, Quaternion baseEyeRot)
	{
		if (this.IsReloading && this._cameraAnimation != null)
		{
			return baseEyeRot * this._cameraAnimation.localRotation;
		}
		return baseEyeRot;
	}

	// Token: 0x060026F0 RID: 9968 RVA: 0x000F4E20 File Offset: 0x000F3020
	public Transform GetCustomEyes()
	{
		return this._eyes;
	}

	// Token: 0x060026F1 RID: 9969 RVA: 0x000F4E28 File Offset: 0x000F3028
	private void ShowDebug()
	{
		if (!global::MountedWeapon.DEBUG)
		{
			return;
		}
		if (base.isServer)
		{
			Vector3 vector = base.transform.position + Vector3.up * 3.5f;
			UnityEngine.DDraw.BroadcastText(vector, string.Concat(new string[]
			{
				"SERVER\n",
				string.Format("WorldYaw:   {0:F1}\n", this._worldYaw),
				string.Format("WorldPitch: {0:F1}\n", this._worldPitch),
				string.Format("TargetYaw:  {0:F1}\n", this._targetWorldYaw),
				string.Format("TargetPitch:{0:F1}", this._targetWorldPitch)
			}), Color.yellow, 0f, true, false);
			float num;
			float num2;
			this.WorldAngleToTurretAngle(this._worldYaw, this._worldPitch, out num, out num2);
			UnityEngine.DDraw.BroadcastText(vector + Vector3.up * 1.2f, string.Format("Server Local\nYaw: {0:F1}\nPitch: {1:F1}", num, num2), Color.white, 0f, true, false);
		}
	}

	// Token: 0x060026F2 RID: 9970 RVA: 0x000F4F40 File Offset: 0x000F3140
	public Vector3 EyePositionForPlayer(global::BasePlayer player, Quaternion lookRot, Vector3 baseEyePos)
	{
		if (this.IsReloading && this._cameraAnimation != null)
		{
			return baseEyePos + this._cameraAnimation.localPosition;
		}
		return baseEyePos;
	}

	// Token: 0x060026F3 RID: 9971 RVA: 0x000F4F6C File Offset: 0x000F316C
	private void Tick()
	{
		this._clientAuthority = global::MountedWeapon.ENABLE_CLIENT_AUTHORITY;
		this.ShowDebug();
		if (!this._seat)
		{
			return;
		}
		if (!this._seat.AnyMounted())
		{
			return;
		}
		if (this.IsReloading)
		{
			this.LerpToZero();
		}
		Vector3 gunForward = this.GetGunForward();
		this._seat.transform.forward = gunForward;
		if (this._walkAroundTurret || this._forceSeatPositionUpdates)
		{
			using (TimeWarning.New("MountedWeapon.Update.SeatPosition", 0))
			{
				this._seatRelativePosition = base.transform.InverseTransformPoint(this._seat.transform.position);
				float d = this._walkAroundDistance;
				if (!this.IsReloading)
				{
					Vector2 pitchClamp = this._seat.GetPitchClamp();
					float value = 0f;
					if (base.isServer)
					{
						value = this._worldPitch;
					}
					if (true)
					{
						float time = Mathf.InverseLerp(pitchClamp.x, pitchClamp.y, value);
						float num = this._walkAroundDistanceCurve.Evaluate(time);
						num = Mathf.Clamp01(num);
						d = Mathf.Lerp(this._minWalkAroundDistance, this._walkAroundDistance, num);
					}
				}
				else
				{
					d = this._reloadWalkAroundDistance;
				}
				Vector3 position = base.transform.position + -this.GetGunForward() * d;
				position.y = base.transform.TransformPoint(this._seatRelativePosition).y;
				this._seat.transform.position = position;
			}
		}
		float num2 = 65f;
		if (this._usingSights)
		{
			num2 = 110f;
		}
		if (base.isServer)
		{
			using (TimeWarning.New("MountedWeapon.Tick.Server", 0))
			{
				if (!this._clientAuthority || (this._seat != null && this._seat.GetMounted() is global::HumanNPC))
				{
					this._worldYaw = Mathf.LerpAngle(this._worldYaw, this._targetWorldYaw, UnityEngine.Time.deltaTime * num2);
					this._worldPitch = Mathf.LerpAngle(this._worldPitch, this._targetWorldPitch, UnityEngine.Time.deltaTime * num2);
					float num3;
					float num4;
					this.WorldAngleToTurretAngle(this._worldYaw, this._worldPitch, out num3, out num4);
					Vector2 yawClamp = this.GetSeat().GetYawClamp();
					Vector2 pitchClamp2 = this.GetSeat().GetPitchClamp();
					num3 = Mathf.Clamp(num3, yawClamp.x, yawClamp.y);
					num4 = Mathf.Clamp(num4, pitchClamp2.x, pitchClamp2.y);
					this._yawPivot.localRotation = Quaternion.Euler(0f, num3, 0f);
					this._pitchPivot.localRotation = Quaternion.Euler(num4, 0f, 0f);
				}
			}
		}
	}

	// Token: 0x060026F4 RID: 9972 RVA: 0x000F525C File Offset: 0x000F345C
	private void Update()
	{
		this.Tick();
	}

	// Token: 0x060026F5 RID: 9973 RVA: 0x000F5264 File Offset: 0x000F3464
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this._attachedEntity.uid = this.GunId;
		this._attachedEntity2.uid = this.Gun2Id;
		this.CalculateReloadTime();
		if (info.fromDisk)
		{
			if (base.isServer)
			{
				this.UpdateClient(true);
				if (info.msg.mountedWeapon != null)
				{
					this._loadDataCache = new global::MountedWeapon.LoadDataCache?(new global::MountedWeapon.LoadDataCache
					{
						ammoId = info.msg.mountedWeapon.ammoItemID,
						ammoCount = info.msg.mountedWeapon.ammoStackSize
					});
					this.SetupTurretsWithLoadData();
				}
			}
			float worldYaw;
			float worldPitch;
			this.GetZeroInWorldAngles(out worldYaw, out worldPitch);
			this.SetTargetAngles(worldYaw, worldPitch, true);
		}
	}

	// Token: 0x060026F6 RID: 9974 RVA: 0x000F5320 File Offset: 0x000F3520
	private void SetTargetAngles(float worldYaw, float worldPitch, bool set = false)
	{
		if (this.GetOwnerEntity() == null)
		{
			return;
		}
		if (this.GetSeat() == null)
		{
			return;
		}
		this._targetWorldYaw = worldYaw;
		this._targetWorldPitch = worldPitch;
		if (set)
		{
			if (base.isServer)
			{
				this._worldYaw = worldYaw;
				this._worldPitch = worldPitch;
			}
			this._targetWorldYaw = worldYaw;
			this._targetWorldPitch = worldPitch;
			float num;
			float num2;
			this.WorldAngleToTurretAngle(this._targetWorldYaw, this._targetWorldPitch, out num, out num2);
			Vector2 yawClamp = this.GetSeat().GetYawClamp();
			Vector2 pitchClamp = this.GetSeat().GetPitchClamp();
			num = Mathf.Clamp(num, yawClamp.x, yawClamp.y);
			num2 = Mathf.Clamp(num2, pitchClamp.x, pitchClamp.y);
			this._yawPivot.localRotation = Quaternion.Euler(0f, num, 0f);
			this._pitchPivot.localRotation = Quaternion.Euler(num2, 0f, 0f);
		}
		base.transform.rotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f);
	}

	// Token: 0x060026F7 RID: 9975 RVA: 0x000F5440 File Offset: 0x000F3640
	private void GetZeroInWorldAngles(out float worldYaw, out float worldPitch)
	{
		this.TurretAngleToWorldAngle(0f, 0f, out worldYaw, out worldPitch);
	}

	// Token: 0x060026F8 RID: 9976 RVA: 0x000F5454 File Offset: 0x000F3654
	private Vector3 GetGunForward()
	{
		if (this.PitchPivot == null)
		{
			return Vector3.forward;
		}
		Vector3 vector = this.PitchPivot.forward;
		if (this._invertForward)
		{
			vector = -vector;
		}
		return vector;
	}

	// Token: 0x060026F9 RID: 9977 RVA: 0x000F5494 File Offset: 0x000F3694
	private void CalculateReloadTime()
	{
		this._reloadTime = 0f;
		global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
		if (baseProjectile != null)
		{
			this._reloadTime = baseProjectile.reloadTime;
		}
		global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
		if (baseProjectile2 != null)
		{
			this._reloadTime = Mathf.Max(this._reloadTime, baseProjectile2.reloadTime);
		}
	}

	// Token: 0x060026FA RID: 9978 RVA: 0x000F54FC File Offset: 0x000F36FC
	private static float NormalizeAngle(float angle)
	{
		angle %= 360f;
		if (angle > 180f)
		{
			angle -= 360f;
		}
		if (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	// Token: 0x060026FB RID: 9979 RVA: 0x000F552C File Offset: 0x000F372C
	private global::HeldEntity GetWeaponEntity()
	{
		global::HeldEntity heldEntity = this._attachedEntity.Get(base.isServer);
		if (heldEntity.IsValid())
		{
			return heldEntity;
		}
		return null;
	}

	// Token: 0x060026FC RID: 9980 RVA: 0x000F5558 File Offset: 0x000F3758
	private global::HeldEntity GetWeaponEntity2()
	{
		global::HeldEntity heldEntity = this._attachedEntity2.Get(base.isServer);
		if (heldEntity.IsValid())
		{
			return heldEntity;
		}
		return null;
	}

	// Token: 0x060026FD RID: 9981 RVA: 0x000F5584 File Offset: 0x000F3784
	private void TurretAngleToWorldAngle(float turretYaw, float turretPitch, out float worldYaw, out float worldPitch)
	{
		float num = this._flipPitch ? -1f : 1f;
		Vector3 direction = Quaternion.Euler(-turretPitch * num, turretYaw, 0f) * Vector3.forward;
		Vector3 normalized = base.transform.TransformDirection(direction).normalized;
		worldYaw = Mathf.Atan2(normalized.x, normalized.z) * 57.29578f;
		worldPitch = -Mathf.Asin(normalized.y) * 57.29578f;
	}

	// Token: 0x060026FE RID: 9982 RVA: 0x000F5604 File Offset: 0x000F3804
	private void WorldAngleToTurretAngle(float worldYaw, float worldPitch, out float turretYaw, out float turretPitch)
	{
		Vector3 direction = Quaternion.Euler(new Vector3(worldPitch, worldYaw, 0f)) * Vector3.forward;
		base.transform.rotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f);
		Vector3 eulerAngles = Quaternion.LookRotation(base.transform.InverseTransformDirection(direction).normalized, base.transform.up).eulerAngles;
		turretYaw = eulerAngles.y;
		turretPitch = -eulerAngles.x * (this._flipPitch ? -1f : 1f);
		turretYaw = global::MountedWeapon.NormalizeAngle(turretYaw);
		turretPitch = global::MountedWeapon.NormalizeAngle(turretPitch);
	}

	// Token: 0x060026FF RID: 9983 RVA: 0x000F56C8 File Offset: 0x000F38C8
	private void LerpToZero()
	{
		float num = 25f;
		float target;
		float target2;
		this.TurretAngleToWorldAngle(0f, 0f, out target, out target2);
		if (base.isServer)
		{
			this._worldYaw = Mathf.MoveTowardsAngle(this._worldYaw, target, UnityEngine.Time.deltaTime * num);
			this._worldPitch = Mathf.MoveTowardsAngle(this._worldPitch, target2, UnityEngine.Time.deltaTime * num);
			this.SetTargetAngles(this._worldYaw, this._worldPitch, false);
			this.UpdateClient(true);
		}
	}

	// Token: 0x06002700 RID: 9984 RVA: 0x000F5744 File Offset: 0x000F3944
	private void HandleAiming(global::InputState inputState, global::BasePlayer player, bool asClient, float currentPitch, float currentYaw)
	{
		float num = 1.5f;
		bool flag = false;
		if (base.isServer)
		{
			flag = (this.HasServerAuthority && !asClient);
		}
		if (this._seat == null)
		{
			return;
		}
		if (!this._seat.AnyMounted())
		{
			return;
		}
		if (this.IsReloading)
		{
			return;
		}
		if (player == null)
		{
			return;
		}
		if (player.eyes == null)
		{
			return;
		}
		if (this.Snapshot == null)
		{
			return;
		}
		bool flag2 = false;
		if (flag)
		{
			if (this._usingSights)
			{
				float num2 = -inputState.current.mouseDelta.y * num;
				float num3 = inputState.current.mouseDelta.x * num;
				float num4;
				float num5;
				this.WorldAngleToTurretAngle(currentYaw, currentPitch, out num4, out num5);
				num4 += num3;
				num5 -= num2;
				Vector2 yawClamp = this._seat.GetYawClamp();
				Vector2 pitchClamp = this._seat.GetPitchClamp();
				num4 = Mathf.Clamp(num4, yawClamp.x, yawClamp.y);
				num5 = Mathf.Clamp(num5, pitchClamp.x, pitchClamp.y);
				float num6;
				float num7;
				this.TurretAngleToWorldAngle(num4, num5, out num6, out num7);
				this.SetTargetAngles(num6, num7, false);
				float num8 = 0.15f;
				if (Mathf.Abs(Mathf.DeltaAngle(num6, currentYaw)) > num8 || Mathf.Abs(Mathf.DeltaAngle(num7, currentPitch)) > num8)
				{
					flag2 = true;
				}
			}
			else
			{
				Quaternion quaternion = Quaternion.LookRotation(global::Ballistics.GetBulletHitPoint(new Ray(player.eyes.position + player.eyes.HeadForward() * 0.5f, player.eyes.HeadForward()), this) - base.transform.position);
				Quaternion.Euler(currentPitch, currentYaw, 0f);
				Vector3 eulerAngles = quaternion.eulerAngles;
				float y = eulerAngles.y;
				float x = eulerAngles.x;
				float num9;
				float num10;
				this.WorldAngleToTurretAngle(y, x, out num9, out num10);
				Vector2 yawClamp2 = this._seat.GetYawClamp();
				Vector2 pitchClamp2 = this._seat.GetPitchClamp();
				num9 = Mathf.Clamp(num9, yawClamp2.x, yawClamp2.y);
				num10 = Mathf.Clamp(num10, pitchClamp2.x, pitchClamp2.y);
				float num11;
				float num12;
				this.TurretAngleToWorldAngle(num9, num10, out num11, out num12);
				if (Mathf.Abs(Mathf.DeltaAngle(num11, currentYaw)) > 0.05f || Mathf.Abs(Mathf.DeltaAngle(num12, currentPitch)) > 0.05f)
				{
					this.SetTargetAngles(num11, num12, false);
				}
				float num13 = 1f;
				if (Mathf.Abs(Mathf.DeltaAngle(num11, currentYaw)) > num13 || Mathf.Abs(Mathf.DeltaAngle(num12, currentPitch)) > num13)
				{
					flag2 = true;
				}
			}
			if (flag2 && !base.isClient)
			{
				this.UpdateClient(false);
			}
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x06002701 RID: 9985 RVA: 0x000F59FC File Offset: 0x000F3BFC
	private bool HasServerAuthority
	{
		get
		{
			return !this._clientAuthority || (this._seat != null && this._seat.GetMounted() is global::HumanNPC);
		}
	}

	// Token: 0x06002702 RID: 9986 RVA: 0x000F5A2C File Offset: 0x000F3C2C
	public void OnPlayerMounted()
	{
		this.UpdateClient(true);
	}

	// Token: 0x06002703 RID: 9987 RVA: 0x000F5A38 File Offset: 0x000F3C38
	public override void ServerInit()
	{
		base.ServerInit();
		global::ItemContainer inventory = base.inventory;
		inventory.canAcceptItem = (Func<global::Item, int, bool>)Delegate.Combine(inventory.canAcceptItem, new Func<global::Item, int, bool>(this.CanAcceptItem));
		base.Invoke(delegate()
		{
			this.UpdateAttachedWeapon(this._weapon, this._attachPoint, false);
			if (this.HasSecondWeapon)
			{
				this.UpdateAttachedWeapon(this._weapon, this._attachPoint2, true);
			}
		}, 0.5f);
		this._startTime = UnityEngine.Time.realtimeSinceStartup;
		this._reloadServerTimer = 0f;
		float worldYaw;
		float worldPitch;
		this.GetZeroInWorldAngles(out worldYaw, out worldPitch);
		this._worldYaw = worldYaw;
		this._worldPitch = worldPitch;
		this.SetTargetAngles(this._worldYaw, this._worldPitch, false);
		base.Invoke(delegate()
		{
			this.UpdateClient(true);
		}, 1f);
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		this._lastAimRpcTime = UnityEngine.Time.realtimeSinceStartup;
		this._lastAimYaw = this._worldYaw;
		this._lastAimPitch = this._worldPitch;
	}

	// Token: 0x06002704 RID: 9988 RVA: 0x000F5B14 File Offset: 0x000F3D14
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.mountedWeapon = Facepunch.Pool.Get<ProtoBuf.MountedWeapon>();
			global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
			if (baseProjectile != null)
			{
				info.msg.mountedWeapon.ammoItemID = baseProjectile.primaryMagazine.ammoType.itemid;
				info.msg.mountedWeapon.ammoStackSize = baseProjectile.primaryMagazine.contents;
			}
		}
	}

	// Token: 0x06002705 RID: 9989 RVA: 0x000F5B90 File Offset: 0x000F3D90
	public void OnPlayerDismounted(global::BasePlayer player)
	{
		global::HeldEntity weaponEntity = this.GetWeaponEntity();
		global::HeldEntity weaponEntity2 = this.GetWeaponEntity2();
		bool isReloading = this.IsReloading;
		if (weaponEntity != null)
		{
			weaponEntity.forcedOwner = null;
			if (isReloading)
			{
				this.IsEmpty = true;
				this.IsReloading = false;
				this._reloadServerTimer = 0f;
				base.CancelInvoke(new Action(this.ProcessServerReloadTimer));
				global::BaseProjectile baseProjectile = weaponEntity as global::BaseProjectile;
				if (baseProjectile != null)
				{
					baseProjectile.primaryMagazine.contents = 0;
				}
			}
		}
		if (weaponEntity2 != null)
		{
			weaponEntity2.forcedOwner = null;
			if (isReloading)
			{
				global::BaseProjectile baseProjectile2 = weaponEntity2 as global::BaseProjectile;
				if (baseProjectile2 != null)
				{
					baseProjectile2.primaryMagazine.contents = 0;
				}
			}
		}
	}

	// Token: 0x06002706 RID: 9990 RVA: 0x000F5C34 File Offset: 0x000F3E34
	private void SetupTurretsWithLoadData()
	{
		if (this._loadDataCache == null)
		{
			return;
		}
		global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(this._loadDataCache.Value.ammoId);
		if (itemDefinition == null)
		{
			return;
		}
		if (baseProjectile != null)
		{
			baseProjectile.primaryMagazine.ammoType = itemDefinition;
			baseProjectile.primaryMagazine.contents = this._loadDataCache.Value.ammoCount;
		}
		global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
		if (baseProjectile2 != null)
		{
			baseProjectile2.primaryMagazine.ammoType = itemDefinition;
			baseProjectile2.primaryMagazine.contents = this._loadDataCache.Value.ammoCount;
		}
	}

	// Token: 0x06002707 RID: 9991 RVA: 0x000F5CE8 File Offset: 0x000F3EE8
	public void LightToggle(global::BasePlayer basePlayer)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, !base.HasFlag(global::BaseEntity.Flags.Reserved5), false, true);
	}

	// Token: 0x06002708 RID: 9992 RVA: 0x000F5D08 File Offset: 0x000F3F08
	public override void AdminKill()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null)
		{
			parentEntity.AdminKill();
		}
		base.AdminKill();
	}

	// Token: 0x06002709 RID: 9993 RVA: 0x000F5D34 File Offset: 0x000F3F34
	public override global::BasePlayer ToPlayer()
	{
		global::BaseEntity ownerEntity = this.GetOwnerEntity();
		if (ownerEntity != null)
		{
			global::BaseVehicleSeat baseVehicleSeat = ownerEntity as global::BaseVehicleSeat;
			if (baseVehicleSeat != null)
			{
				return baseVehicleSeat.GetMounted();
			}
		}
		return null;
	}

	// Token: 0x0600270A RID: 9994 RVA: 0x000F5D64 File Offset: 0x000F3F64
	public bool Fire(bool isAi = false)
	{
		if (this.IsReloading)
		{
			return false;
		}
		global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
		global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
		bool flag = false | this.TryFireWeapon(baseProjectile) | this.TryFireWeapon(baseProjectile2);
		if (baseProjectile != null)
		{
			this.IsEmpty = (baseProjectile.AmmoFraction() <= 0f && (baseProjectile2 == null || baseProjectile2.AmmoFraction() <= 0f));
		}
		if (flag && isAi)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_OnAttack"));
		}
		return flag;
	}

	// Token: 0x0600270B RID: 9995 RVA: 0x000F5DF4 File Offset: 0x000F3FF4
	public void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		using (TimeWarning.New("ServersideMountedWeapon.ServerInput", 0))
		{
			if (inputState.IsDown(global::BUTTON.FIRE_PRIMARY) && !this.IsReloading)
			{
				if (player.InSafeZone())
				{
					return;
				}
				if (this.Fire(false))
				{
					player.MarkHostileFor(60f);
					base.ClientRPC(global::RpcTarget.NetworkGroup("CL_OnAttack"));
				}
			}
			inputState.IsDown(global::BUTTON.FIRE_SECONDARY);
			if (inputState.IsDown(global::BUTTON.RELOAD) && !this.IsReloading)
			{
				if (player.inventory.HasAmmo(AmmoTypes.RIFLE_556MM))
				{
					global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
					global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
					if (baseProjectile != null && baseProjectile.AmmoFraction() >= 1f && (baseProjectile2 == null || baseProjectile2.AmmoFraction() >= 1f))
					{
						return;
					}
					if (this._reloadTime == 0f)
					{
						this.CalculateReloadTime();
					}
					this._reloadServerTimer = this._reloadTime;
					this.StartReload();
				}
				else
				{
					player.ShowToast(global::GameTip.Styles.Blue_Normal, global::MountedWeapon._ammoPhrase, false, Array.Empty<string>());
				}
			}
			if (!this.IsReloading)
			{
				this.HandleAiming(inputState, player, false, this._worldPitch, this._worldYaw);
			}
		}
	}

	// Token: 0x0600270C RID: 9996 RVA: 0x000F5F4C File Offset: 0x000F414C
	public void CheckAiReload()
	{
		bool isReloading = false;
		bool flag = false;
		global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
		if (baseProjectile != null)
		{
			if (baseProjectile.ServerIsReloading())
			{
				isReloading = true;
			}
			if (!baseProjectile.ServerIsReloading() && baseProjectile.primaryMagazine.contents <= 0)
			{
				flag = true;
				baseProjectile.ServerReload();
			}
		}
		global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
		if (baseProjectile2 != null)
		{
			if (baseProjectile2.ServerIsReloading())
			{
				isReloading = true;
			}
			if (!baseProjectile2.ServerIsReloading() && baseProjectile2.primaryMagazine.contents <= 0)
			{
				flag = true;
				baseProjectile2.ServerReload();
			}
		}
		this.IsReloading = isReloading;
		if (flag)
		{
			float time = UnityEngine.Time.time;
			float arg = time + this._reloadTime;
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_StartReloading"), time, arg);
		}
	}

	// Token: 0x0600270D RID: 9997 RVA: 0x000F5FFC File Offset: 0x000F41FC
	public void AimAt(Vector3 origin, Vector3 desiredGunForward, bool forceFlip)
	{
		float worldYaw = Mathf.Atan2(desiredGunForward.x, desiredGunForward.z) * 57.29578f;
		float worldPitch = -Mathf.Asin(desiredGunForward.y) * 57.29578f;
		float num;
		float num2;
		this.WorldAngleToTurretAngle(worldYaw, worldPitch, out num, out num2);
		if (forceFlip)
		{
			num2 = -num2;
		}
		num = global::MountedWeapon.NormalizeAngle(num);
		num2 = global::MountedWeapon.NormalizeAngle(num2);
		float target;
		float target2;
		this.TurretAngleToWorldAngle(num, num2, out target, out target2);
		this._worldYaw = Mathf.MoveTowardsAngle(this._worldYaw, target, UnityEngine.Time.deltaTime * 105f);
		this._worldPitch = Mathf.MoveTowardsAngle(this._worldPitch, target2, UnityEngine.Time.deltaTime * 105f);
		this.SetTargetAngles(this._worldYaw, this._worldPitch, true);
		if (this.Snapshot == null || Mathf.Abs(Mathf.DeltaAngle(this.Snapshot.yaw, this._worldYaw)) > 3f || Mathf.Abs(Mathf.DeltaAngle(this.Snapshot.pitch, this._worldPitch)) > 3f)
		{
			this.UpdateClient(true);
		}
	}

	// Token: 0x0600270E RID: 9998 RVA: 0x000F6104 File Offset: 0x000F4304
	private void UpdateClient(bool force = false)
	{
		this.Snapshot = new ServersideMountedWeaponSnapshot
		{
			time = UnityEngine.Time.realtimeSinceStartup - this._startTime,
			yaw = this._worldYaw,
			pitch = this._worldPitch,
			force = force
		};
	}

	// Token: 0x0600270F RID: 9999 RVA: 0x000F6144 File Offset: 0x000F4344
	private bool CanAcceptItem(global::Item item, int targetSlot)
	{
		return (Rust.Safety.Check.IsValidWeapon(item, true) && targetSlot == 0) || item.info.category == global::ItemCategory.Ammunition;
	}

	// Token: 0x06002710 RID: 10000 RVA: 0x000F6168 File Offset: 0x000F4368
	private bool TryFireWeapon(global::HeldEntity heldEntity)
	{
		if (heldEntity == null)
		{
			return false;
		}
		if (this._seat != null)
		{
			global::BasePlayer mounted = this._seat.GetMounted();
			if (mounted != null && !mounted.IsBot && !(mounted is global::HumanNPC))
			{
				heldEntity.forcedOwner = mounted;
				heldEntity.useOwnerForward = false;
			}
		}
		global::BaseProjectile baseProjectile = heldEntity as global::BaseProjectile;
		if (baseProjectile != null)
		{
			if (baseProjectile.NextAttackTime > UnityEngine.Time.time)
			{
				return false;
			}
			if (baseProjectile.primaryMagazine.contents <= 0)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("CL_OnDryFire"), this._mountedPlayer);
				baseProjectile.StartAttackCooldown(1f);
				return false;
			}
			global::ITurretNotify turretNotify = baseProjectile as global::ITurretNotify;
			if (turretNotify != null)
			{
				turretNotify.WarmupTick(true);
				if (!turretNotify.CanShoot())
				{
					return false;
				}
			}
		}
		heldEntity.ServerUse(1f, 1f, null, true);
		heldEntity.useOwnerForward = false;
		heldEntity.forcedOwner = null;
		return true;
	}

	// Token: 0x06002711 RID: 10001 RVA: 0x000F6250 File Offset: 0x000F4450
	private void UpdateAttachedWeapon(global::ItemDefinition weapon, Transform attachPoint, bool second = false)
	{
		global::HeldEntity heldEntity = global::AutoTurret.TryAddWeaponToTurret(global::ItemManager.Create(second ? this._weapon2 : weapon, 1, 0UL, true), attachPoint, this, -0.5f);
		heldEntity.transform.localPosition = Vector3.zero;
		if (this.HasSecondWeapon)
		{
			Quaternion rhs = Quaternion.LookRotation(((this._attachPoint.position + this._attachPoint2.position) / 2f + attachPoint.forward * 10f - attachPoint.position).normalized, base.transform.up);
			heldEntity.transform.localRotation = Quaternion.Inverse(attachPoint.rotation) * rhs;
		}
		bool flag = heldEntity != null;
		if (flag)
		{
			if (!second)
			{
				this._attachedEntity.Set(heldEntity);
				this.GunId = this._attachedEntity.uid;
			}
			else
			{
				this._attachedEntity2.Set(heldEntity);
				this.Gun2Id = this._attachedEntity2.uid;
			}
		}
		else
		{
			global::HeldEntity heldEntity2 = this.GetWeaponEntity();
			if (second)
			{
				heldEntity2 = this.GetWeaponEntity2();
			}
			if (heldEntity2 != null)
			{
				heldEntity2.SetGenericVisible(false);
				heldEntity2.SetLightsOn(false);
				global::ITurretNotify turretNotify = heldEntity2 as global::ITurretNotify;
				if (turretNotify != null)
				{
					turretNotify.WarmupTick(false);
				}
			}
			if (!second)
			{
				this._attachedEntity.Set(null);
				this.GunId = this._attachedEntity.uid;
			}
			else
			{
				this._attachedEntity2.Set(null);
				this.Gun2Id = this._attachedEntity2.uid;
			}
		}
		this.SetupTurretsWithLoadData();
		base.SetFlag(global::BaseEntity.Flags.Reserved15, flag, false, true);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002712 RID: 10002 RVA: 0x000F6400 File Offset: 0x000F4600
	private void StartReload()
	{
		if (this._seat == null)
		{
			return;
		}
		global::BasePlayer mounted = this._seat.GetMounted();
		if (mounted == null)
		{
			return;
		}
		this.CalculateReloadTime();
		global::BaseProjectile baseProjectile = this.GetWeaponEntity() as global::BaseProjectile;
		global::BaseProjectile baseProjectile2 = this.GetWeaponEntity2() as global::BaseProjectile;
		bool flag = baseProjectile != null && baseProjectile.ServerTryReload(mounted.inventory);
		bool flag2 = baseProjectile2 != null && baseProjectile2.ServerTryReload(mounted.inventory);
		bool flag3 = flag || flag2;
		if (this._reloadTime == 0f)
		{
			this.CalculateReloadTime();
		}
		float time = UnityEngine.Time.time;
		float arg = time + this._reloadTime;
		if (flag3)
		{
			this.IsEmpty = false;
			this.IsReloading = true;
			mounted.userID.Get();
			this._reloadServerTimer = 0f;
			base.ClientRPC(global::RpcTarget.NetworkGroup("CL_StartReloading"), time, arg);
			base.InvokeRepeating(new Action(this.ProcessServerReloadTimer), 0f, 0f);
		}
	}

	// Token: 0x06002713 RID: 10003 RVA: 0x000F6500 File Offset: 0x000F4700
	private void ProcessServerReloadTimer()
	{
		this._reloadServerTimer += UnityEngine.Time.deltaTime;
		if (this._reloadServerTimer >= this._reloadTime)
		{
			this.IsReloading = false;
			base.CancelInvoke(new Action(this.ProcessServerReloadTimer));
			this._reloadServerTimer = 0f;
		}
	}

	// Token: 0x06002714 RID: 10004 RVA: 0x000F6554 File Offset: 0x000F4754
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(ServersideMountedWeaponSnapshot)
	})]
	[global::BaseEntity.RPC_Server.CallsPerSecond(100UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void SV_ReceiveClientAim(global::BaseEntity.RPCMessage msg)
	{
		if (!this._clientAuthority)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (this._seat == null)
		{
			return;
		}
		global::BasePlayer mounted = this._seat.GetMounted();
		if (mounted == null || player == null || player != mounted)
		{
			return;
		}
		if (mounted != player)
		{
			return;
		}
		float realtimeSinceStartup = UnityEngine.Time.realtimeSinceStartup;
		float num = Mathf.Clamp(realtimeSinceStartup - this._lastAimRpcTime, 0.0001f, 0.2f);
		using (ServersideMountedWeaponSnapshot serversideMountedWeaponSnapshot = msg.read.Proto<ServersideMountedWeaponSnapshot>(null))
		{
			float yaw = serversideMountedWeaponSnapshot.yaw;
			float pitch = serversideMountedWeaponSnapshot.pitch;
			float num2;
			float num3;
			this.WorldAngleToTurretAngle(yaw, pitch, out num2, out num3);
			Vector2 yawClamp = this.GetSeat().GetYawClamp();
			Vector2 pitchClamp = this.GetSeat().GetPitchClamp();
			if (global::MountedWeapon.antihack_level >= 1 && (num2 < yawClamp.x || num2 > yawClamp.y || num3 < pitchClamp.x || num3 > pitchClamp.y))
			{
				num2 = Mathf.Clamp(num2, yawClamp.x, yawClamp.y);
				num3 = Mathf.Clamp(num3, pitchClamp.x, pitchClamp.y);
				this.TurretAngleToWorldAngle(num2, num3, out this._worldYaw, out this._worldPitch);
				this.UpdateClient(true);
			}
			else
			{
				float num4 = Mathf.Abs(Mathf.DeltaAngle(this._lastAimYaw, yaw));
				float num5 = Mathf.Abs(Mathf.DeltaAngle(this._lastAimPitch, pitch));
				if (global::MountedWeapon.antihack_level >= 2 && (num4 > global::MountedWeapon.antihack_max_snap_degrees || num5 > global::MountedWeapon.antihack_max_snap_degrees))
				{
					this.UpdateClient(true);
				}
				else
				{
					if (global::MountedWeapon.antihack_level >= 3)
					{
						float num6 = num4 / num;
						float num7 = num5 / num;
						if (num6 > global::MountedWeapon.antihack_max_degrees_per_second_yaw || num7 > global::MountedWeapon.antihack_max_degrees_per_second_pitch)
						{
							this.UpdateClient(true);
							return;
						}
					}
					this._worldYaw = yaw;
					this._worldPitch = pitch;
					this.SetTargetAngles(this._worldYaw, this._worldPitch, true);
					if (this.Snapshot == null || UnityEngine.Time.realtimeSinceStartup - this._startTime - this.Snapshot.time >= 0.05f)
					{
						this.UpdateClient(false);
					}
					this._lastAimRpcTime = realtimeSinceStartup;
					this._lastAimYaw = yaw;
					this._lastAimPitch = pitch;
				}
			}
		}
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x000F67B0 File Offset: 0x000F49B0
	protected override bool WriteSyncVar(byte id, NetWrite writer)
	{
		switch (id)
		{
		case 0:
			if (ConVar.Global.developer > 2)
			{
				string str = "SyncVar Writing: Snapshot for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str + id2.ToString());
			}
			using (TimeWarning.New("Objects", 0))
			{
				if (this.__sync_Snapshot == null)
				{
					this.__sync_Snapshot = Facepunch.Pool.Get<ServersideMountedWeaponSnapshot>();
				}
				base.SyncVarNetWrite<ServersideMountedWeaponSnapshot>(writer, this.__sync_Snapshot);
				return true;
			}
			break;
		case 1:
			break;
		case 2:
			if (ConVar.Global.developer > 2)
			{
				string str2 = "SyncVar Writing: Gun2Id for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str2 + id2.ToString());
			}
			base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_Gun2Id);
			return true;
		case 3:
			if (ConVar.Global.developer > 2)
			{
				string str3 = "SyncVar Writing: IsReloading for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str3 + id2.ToString());
			}
			base.SyncVarNetWrite<bool>(writer, this.__sync_IsReloading);
			return true;
		case 4:
			if (ConVar.Global.developer > 2)
			{
				string str4 = "SyncVar Writing: IsEmpty for ";
				NetworkableId id2 = this.net.ID;
				Debug.Log(str4 + id2.ToString());
			}
			base.SyncVarNetWrite<bool>(writer, this.__sync_IsEmpty);
			return true;
		default:
			return base.WriteSyncVar(id, writer);
		}
		if (ConVar.Global.developer > 2)
		{
			string str5 = "SyncVar Writing: GunId for ";
			NetworkableId id2 = this.net.ID;
			Debug.Log(str5 + id2.ToString());
		}
		base.SyncVarNetWrite<NetworkableId>(writer, this.__sync_GunId);
		return true;
	}

	// Token: 0x06002716 RID: 10006 RVA: 0x000F6960 File Offset: 0x000F4B60
	protected override bool OnSyncVar(byte id, NetRead reader, bool fromAutoSave = false)
	{
		switch (id)
		{
		case 0:
			try
			{
				ServersideMountedWeaponSnapshot _sync_Snapshot = this.__sync_Snapshot;
				ServersideMountedWeaponSnapshot _sync_Snapshot2 = reader.Proto<ServersideMountedWeaponSnapshot>(null);
				this.__sync_Snapshot = _sync_Snapshot2;
				if (_sync_Snapshot != null)
				{
					_sync_Snapshot.Dispose();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			return true;
		case 1:
			try
			{
				NetworkableId _sync_GunId = this.__sync_GunId;
				NetworkableId _sync_GunId2 = reader.EntityID();
				this.__sync_GunId = _sync_GunId2;
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
			return true;
		case 2:
			try
			{
				NetworkableId _sync_Gun2Id = this.__sync_Gun2Id;
				NetworkableId _sync_Gun2Id2 = reader.EntityID();
				this.__sync_Gun2Id = _sync_Gun2Id2;
			}
			catch (Exception exception3)
			{
				Debug.LogException(exception3);
			}
			return true;
		case 3:
			try
			{
				bool _sync_IsReloading = this.__sync_IsReloading;
				bool _sync_IsReloading2 = reader.Bool();
				this.__sync_IsReloading = _sync_IsReloading2;
			}
			catch (Exception exception4)
			{
				Debug.LogException(exception4);
			}
			return true;
		case 4:
			try
			{
				bool _sync_IsEmpty = this.__sync_IsEmpty;
				bool _sync_IsEmpty2 = reader.Bool();
				this.__sync_IsEmpty = _sync_IsEmpty2;
			}
			catch (Exception exception5)
			{
				Debug.LogException(exception5);
			}
			return true;
		default:
			return base.OnSyncVar(id, reader, fromAutoSave);
		}
	}

	// Token: 0x06002717 RID: 10007 RVA: 0x000F6A94 File Offset: 0x000F4C94
	private byte __GetWeaverID(string propertyName)
	{
		if (propertyName == "Snapshot")
		{
			return 0;
		}
		if (propertyName == "GunId")
		{
			return 1;
		}
		if (propertyName == "Gun2Id")
		{
			return 2;
		}
		if (propertyName == "IsReloading")
		{
			return 3;
		}
		if (!(propertyName == "IsEmpty"))
		{
			return byte.MaxValue;
		}
		return 4;
	}

	// Token: 0x06002718 RID: 10008 RVA: 0x000F6AF4 File Offset: 0x000F4CF4
	protected override void WriteAutoSaveSyncVars(NetWrite writer)
	{
		base.WriteAutoSaveSyncVars(writer);
		this.WriteSyncVar(1, writer);
		this.WriteSyncVar(2, writer);
		this.WriteSyncVar(4, writer);
	}

	// Token: 0x06002719 RID: 10009 RVA: 0x000F6B18 File Offset: 0x000F4D18
	protected override void ReadAutoSaveSyncVars(NetRead reader)
	{
		base.ReadAutoSaveSyncVars(reader);
		this.OnSyncVar(1, reader, true);
		this.OnSyncVar(2, reader, true);
		this.OnSyncVar(4, reader, true);
	}

	// Token: 0x0600271A RID: 10010 RVA: 0x000F6B40 File Offset: 0x000F4D40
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

	// Token: 0x0600271B RID: 10011 RVA: 0x000F6BEC File Offset: 0x000F4DEC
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

	// Token: 0x0600271C RID: 10012 RVA: 0x000F6C54 File Offset: 0x000F4E54
	protected override void ResetSyncVars()
	{
		base.ResetSyncVars();
		this.__sync_Snapshot = null;
		this.__sync_GunId = default(NetworkableId);
		this.__sync_Gun2Id = default(NetworkableId);
		this.__sync_IsReloading = false;
		this.__sync_IsEmpty = false;
	}

	// Token: 0x0600271D RID: 10013 RVA: 0x000F6C8C File Offset: 0x000F4E8C
	protected override bool ShouldInvalidateCache(byte id)
	{
		switch (id)
		{
		case 0:
			return true;
		case 1:
			return true;
		case 2:
			return true;
		case 3:
			return true;
		case 4:
			return true;
		default:
			return base.ShouldInvalidateCache(id);
		}
	}

	// Token: 0x040014EA RID: 5354
	[ServerVar]
	public static int antihack_level = 0;

	// Token: 0x040014EB RID: 5355
	[ServerVar]
	public static float antihack_max_snap_degrees = 35f;

	// Token: 0x040014EC RID: 5356
	[ServerVar]
	public static float antihack_max_degrees_per_second_yaw = 720f;

	// Token: 0x040014ED RID: 5357
	[ServerVar]
	public static float antihack_max_degrees_per_second_pitch = 720f;

	// Token: 0x040014EE RID: 5358
	[ReplicatedVar]
	public static bool ENABLE_CLIENT_AUTHORITY = true;

	// Token: 0x040014EF RID: 5359
	[ReplicatedVar]
	public static bool DEBUG = false;

	// Token: 0x040014F0 RID: 5360
	private static readonly int Up = Animator.StringToHash("up");

	// Token: 0x040014F1 RID: 5361
	[Header("Mounted Weapon")]
	[SerializeField]
	private Transform _eyes;

	// Token: 0x040014F2 RID: 5362
	[SerializeField]
	private bool _usingSights;

	// Token: 0x040014F3 RID: 5363
	[SerializeField]
	private bool _flipPitch;

	// Token: 0x040014F4 RID: 5364
	[SerializeField]
	private bool _invertForward;

	// Token: 0x040014F5 RID: 5365
	[SerializeField]
	private bool _clientAuthority;

	// Token: 0x040014F6 RID: 5366
	[Header("Mounted Weapon - Weapon")]
	[SerializeField]
	private global::ItemDefinition _weapon;

	// Token: 0x040014F7 RID: 5367
	[SerializeField]
	private Transform _attachPoint;

	// Token: 0x040014F8 RID: 5368
	[SerializeField]
	private Transform _yawPivot;

	// Token: 0x040014F9 RID: 5369
	[SerializeField]
	private Transform _pitchPivot;

	// Token: 0x040014FA RID: 5370
	[SerializeField]
	private global::GameObjectRef _screenshakeEffect;

	// Token: 0x040014FB RID: 5371
	[SerializeField]
	private global::GameObjectRef _dryFireEffect;

	// Token: 0x040014FC RID: 5372
	[Header("Mounted Weapon - Second Weapon")]
	[SerializeField]
	private global::ItemDefinition _weapon2;

	// Token: 0x040014FD RID: 5373
	[SerializeField]
	private Transform _attachPoint2;

	// Token: 0x040014FE RID: 5374
	[Header("Mounted Weapon - Player General Animation")]
	[SerializeField]
	private int _turretAnimationType;

	// Token: 0x040014FF RID: 5375
	[SerializeField]
	private Transform _leftHandIdleIKPosition;

	// Token: 0x04001500 RID: 5376
	[SerializeField]
	private Transform _rightHandIdleIKPosition;

	// Token: 0x04001501 RID: 5377
	[SerializeField]
	private bool _walkAroundTurret;

	// Token: 0x04001502 RID: 5378
	[SerializeField]
	private float _minWalkAroundDistance = 1.11f;

	// Token: 0x04001503 RID: 5379
	[SerializeField]
	private float _walkAroundDistance = 1.11f;

	// Token: 0x04001504 RID: 5380
	[SerializeField]
	private float _reloadWalkAroundDistance = 1.11f;

	// Token: 0x04001505 RID: 5381
	[SerializeField]
	private AnimationCurve _walkAroundDistanceCurve;

	// Token: 0x04001506 RID: 5382
	[SerializeField]
	private bool _forceSeatPositionUpdates;

	// Token: 0x04001507 RID: 5383
	[SerializeField]
	[Header("Mounted Weapon - Player Camera Animation")]
	private Transform _cameraAnimation;

	// Token: 0x04001508 RID: 5384
	[SerializeField]
	private Animator _cameraAnimationController;

	// Token: 0x04001509 RID: 5385
	[SerializeField]
	private float _fovMultiplier = 1f;

	// Token: 0x0400150A RID: 5386
	[Header("Mounted Weapon - Viewmodel")]
	[SerializeField]
	private bool _useViewmodel;

	// Token: 0x0400150B RID: 5387
	[SerializeField]
	private global::ViewModel _viewmodel;

	// Token: 0x0400150C RID: 5388
	[Header("Mounted Weapon - Aim Movement Sounds")]
	[SerializeField]
	private global::SoundDefinition aimMovementSoundDef;

	// Token: 0x0400150D RID: 5389
	[SerializeField]
	private global::SoundDefinition aimMovementYawSoundDef;

	// Token: 0x0400150E RID: 5390
	[SerializeField]
	private global::SoundDefinition aimMovementPitchSoundDef;

	// Token: 0x0400150F RID: 5391
	[SerializeField]
	private AnimationCurve aimMovementGainCurve;

	// Token: 0x04001510 RID: 5392
	[SerializeField]
	private float aimMovementSpeedDecayRate = 200f;

	// Token: 0x04001511 RID: 5393
	[SerializeField]
	private float aimMovementSpeedMax = 100f;

	// Token: 0x04001512 RID: 5394
	public const global::BaseEntity.Flags Flag_WeaponAttached = global::BaseEntity.Flags.Reserved15;

	// Token: 0x04001513 RID: 5395
	public const global::BaseEntity.Flags Flag_Lights = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001514 RID: 5396
	private static readonly Translate.Phrase _ammoPhrase = new Translate.Phrase("mountedweapon.reload.tip", "You need 5.56 ammo in your inventory to reload.");

	// Token: 0x04001517 RID: 5399
	private Vector3 _defaultEyePosition;

	// Token: 0x04001518 RID: 5400
	private Quaternion _defaultEyeRotation;

	// Token: 0x0400151B RID: 5403
	private global::EntityRef<global::HeldEntity> _attachedEntity;

	// Token: 0x0400151D RID: 5405
	private global::EntityRef<global::HeldEntity> _attachedEntity2;

	// Token: 0x0400151E RID: 5406
	private float _reloadTime;

	// Token: 0x0400151F RID: 5407
	private global::MountedWeaponSeat _seat;

	// Token: 0x04001520 RID: 5408
	private global::BasePlayer _mountedPlayer;

	// Token: 0x04001521 RID: 5409
	private Vector3 _seatRelativePosition;

	// Token: 0x04001522 RID: 5410
	private float _targetWorldYaw;

	// Token: 0x04001523 RID: 5411
	private float _targetWorldPitch;

	// Token: 0x04001524 RID: 5412
	private float _worldPitch;

	// Token: 0x04001525 RID: 5413
	private float _worldYaw;

	// Token: 0x04001526 RID: 5414
	private float _startTime;

	// Token: 0x04001527 RID: 5415
	private float _reloadServerTimer;

	// Token: 0x04001528 RID: 5416
	private float _lastAimRpcTime;

	// Token: 0x04001529 RID: 5417
	private float _lastAimYaw;

	// Token: 0x0400152A RID: 5418
	private float _lastAimPitch;

	// Token: 0x0400152B RID: 5419
	private global::MountedWeapon.LoadDataCache? _loadDataCache;

	// Token: 0x0400152C RID: 5420
	private ServersideMountedWeaponSnapshot __sync_Snapshot;

	// Token: 0x0400152D RID: 5421
	private NetworkableId __sync_GunId;

	// Token: 0x0400152E RID: 5422
	private NetworkableId __sync_Gun2Id;

	// Token: 0x0400152F RID: 5423
	private bool __sync_IsReloading;

	// Token: 0x04001530 RID: 5424
	private bool __sync_IsEmpty;

	// Token: 0x02000252 RID: 594
	private struct LoadDataCache
	{
		// Token: 0x04001531 RID: 5425
		public int ammoId;

		// Token: 0x04001532 RID: 5426
		public int ammoCount;
	}
}
