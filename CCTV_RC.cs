using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200017C RID: 380
[ConsoleSystem.Factory("cctv")]
public class CCTV_RC : global::PoweredRemoteControlEntity, global::IRemoteControllableClientCallbacks, global::IRemoteControllable
{
	// Token: 0x06001CD3 RID: 7379 RVA: 0x000AEEBC File Offset: 0x000AD0BC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CCTV_RC.OnRpcMessage", 0))
		{
			if (rpc == 3353964129U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_SetDir ");
				}
				using (TimeWarning.New("Server_SetDir", 0))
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
							this.Server_SetDir(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_SetDir", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001CD4 RID: 7380 RVA: 0x000AEFF0 File Offset: 0x000AD1F0
	public override int ConsumptionAmount()
	{
		return 3;
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x000AEFF4 File Offset: 0x000AD1F4
	public override bool RequiresMouse
	{
		get
		{
			return this.hasPTZ;
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06001CD6 RID: 7382 RVA: 0x000AEFFC File Offset: 0x000AD1FC
	protected override bool EntityCanPing
	{
		get
		{
			return true;
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x000AF000 File Offset: 0x000AD200
	private bool skipMoveUpdate
	{
		get
		{
			return this.rcControls == global::RemoteControllableControls.None;
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x000AF00C File Offset: 0x000AD20C
	public override bool CanAcceptInput
	{
		get
		{
			return this.hasPTZ;
		}
	}

	// Token: 0x06001CD9 RID: 7385 RVA: 0x000AF014 File Offset: 0x000AD214
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		if (base.IsStatic())
		{
			this.pitchAmount = this.pitch.localEulerAngles.x;
			this.yawAmount = this.yaw.localEulerAngles.y;
			base.UpdateRCAccess(true);
		}
		this.timeSinceLastServerTick = 0.0;
		if (!this.skipMoveUpdate)
		{
			global::CCTV_RC.WorkQueue.Add(this);
		}
	}

	// Token: 0x06001CDA RID: 7386 RVA: 0x000AF094 File Offset: 0x000AD294
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (!this.skipMoveUpdate)
		{
			global::CCTV_RC.WorkQueue.Remove(this);
		}
	}

	// Token: 0x06001CDB RID: 7387 RVA: 0x000AF0B0 File Offset: 0x000AD2B0
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.UpdateRotation(10000f);
	}

	// Token: 0x06001CDC RID: 7388 RVA: 0x000AF0C4 File Offset: 0x000AD2C4
	public override bool ShouldInheritNetworkGroup()
	{
		return !(base.GetComponentInParent<global::CargoShip>() != null) && base.ShouldInheritNetworkGroup();
	}

	// Token: 0x06001CDD RID: 7389 RVA: 0x000AF0DC File Offset: 0x000AD2DC
	public override void UserInput(global::InputState inputState, global::CameraViewerId viewerID)
	{
		if (this.UpdateManualAim(inputState))
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06001CDE RID: 7390 RVA: 0x000AF0F0 File Offset: 0x000AD2F0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.rcEntity == null)
		{
			info.msg.rcEntity = Facepunch.Pool.Get<RCEntity>();
		}
		info.msg.rcEntity.aim.x = this.pitchAmount;
		info.msg.rcEntity.aim.y = this.yawAmount;
		info.msg.rcEntity.aim.z = 0f;
		info.msg.rcEntity.zoom = (float)this.fovScaleIndex;
	}

	// Token: 0x06001CDF RID: 7391 RVA: 0x000AF188 File Offset: 0x000AD388
	public override void Hurt(global::HitInfo info)
	{
		Rust.DamageType majorityDamageType = info.damageTypes.GetMajorityDamageType();
		if (majorityDamageType - Rust.DamageType.Bullet <= 2 || majorityDamageType - Rust.DamageType.Stab <= 1)
		{
			this.TryDisableCamera();
		}
		base.Hurt(info);
	}

	// Token: 0x06001CE0 RID: 7392 RVA: 0x000AF1BC File Offset: 0x000AD3BC
	private void TryDisableCamera()
	{
		base.CancelInvoke(new Action(this.EndCameraDisable));
		if (this.disableWhenShot)
		{
			base.SetFlag(global::BaseEntity.Flags.OnFire, true, false, true);
			base.Invoke(new Action(this.EndCameraDisable), global::CCTV_RC.CameraDisableSeconds);
		}
	}

	// Token: 0x06001CE1 RID: 7393 RVA: 0x000AF1FC File Offset: 0x000AD3FC
	private void EndCameraDisable()
	{
		base.SetFlag(global::BaseEntity.Flags.OnFire, false, false, true);
	}

	// Token: 0x06001CE2 RID: 7394 RVA: 0x000AF208 File Offset: 0x000AD408
	[global::BaseEntity.RPC_Server]
	public void Server_SetDir(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsStatic())
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (!player.CanBuild() || !player.IsBuildingAuthed())
		{
			return;
		}
		if (Interface.CallHook("OnCCTVDirectionChange", this, player) != null)
		{
			return;
		}
		Vector3 vector = Vector3Ex.Direction(player.eyes.position, this.yaw.transform.position);
		vector = base.transform.InverseTransformDirection(vector);
		Vector3 vector2 = global::BaseMountable.ConvertVector(Quaternion.LookRotation(vector).eulerAngles);
		this.pitchAmount = Mathf.Clamp(vector2.x, this.pitchClamp.x, this.pitchClamp.y);
		this.yawAmount = Mathf.Clamp(vector2.y, this.yawClamp.x, this.yawClamp.y);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001CE3 RID: 7395 RVA: 0x000AF2E0 File Offset: 0x000AD4E0
	public void SetLookingAtPoint(Vector3 point)
	{
		Vector3 vector = Vector3Ex.Direction(point, this.yaw.transform.position);
		vector = base.transform.InverseTransformDirection(vector);
		Vector3 vector2 = global::BaseMountable.ConvertVector(Quaternion.LookRotation(vector).eulerAngles);
		this.pitchAmount = Mathf.Clamp(vector2.x, this.pitchClamp.x, this.pitchClamp.y);
		this.yawAmount = Mathf.Clamp(vector2.y, this.yawClamp.x, this.yawClamp.y);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001CE4 RID: 7396 RVA: 0x000AF37C File Offset: 0x000AD57C
	public override bool InitializeControl(global::CameraViewerId viewerID)
	{
		bool result = base.InitializeControl(viewerID);
		this.UpdateViewers();
		return result;
	}

	// Token: 0x06001CE5 RID: 7397 RVA: 0x000AF38C File Offset: 0x000AD58C
	public override void StopControl(global::CameraViewerId viewerID)
	{
		base.StopControl(viewerID);
		this.UpdateViewers();
	}

	// Token: 0x06001CE6 RID: 7398 RVA: 0x000AF39C File Offset: 0x000AD59C
	public void UpdateViewers()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, base.ViewerCount > 0, false, true);
	}

	// Token: 0x06001CE7 RID: 7399 RVA: 0x000AF3B4 File Offset: 0x000AD5B4
	public void ServerTick()
	{
		if (base.isClient)
		{
			return;
		}
		if (base.IsDestroyed)
		{
			return;
		}
		if (this.timeSinceLastServerTick < 0.014999999664723873)
		{
			return;
		}
		float delta = (float)this.timeSinceLastServerTick;
		this.timeSinceLastServerTick = 0.0;
		using (TimeWarning.New("UpdateRotation", 0))
		{
			this.UpdateRotation(delta);
		}
		if (base.HasFlag(global::BaseEntity.Flags.Reserved5) && !this.isStatic)
		{
			bool b = this.IsObstructedByGeometry();
			base.SetFlag(global::BaseEntity.Flags.Locked, b, false, true);
		}
	}

	// Token: 0x06001CE8 RID: 7400 RVA: 0x000AF464 File Offset: 0x000AD664
	private bool IsObstructedByGeometry()
	{
		Vector3 vector = this.viewEyes.position - this.viewEyes.forward * 0.1f;
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(vector, 0.17f, list, 2162688, QueryTriggerInteraction.Ignore);
		bool flag = false;
		foreach (Collider collider in list)
		{
			global::BaseEntity x = collider.ToBaseEntity(false);
			if (!(x != null) || !(x == this))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			RaycastHit raycastHit;
			flag = global::GamePhysics.Trace(new Ray(vector, this.viewEyes.forward), 0f, out raycastHit, 0.2f, 2162688, QueryTriggerInteraction.UseGlobal, null);
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return flag;
	}

	// Token: 0x06001CE9 RID: 7401 RVA: 0x000AF540 File Offset: 0x000AD740
	public bool UpdateManualAim(global::InputState inputState)
	{
		if (!this.hasPTZ)
		{
			return false;
		}
		float num = -inputState.current.mouseDelta.y;
		float x = inputState.current.mouseDelta.x;
		bool flag = inputState.WasJustPressed(global::BUTTON.FIRE_PRIMARY);
		this.pitchAmount = Mathf.Clamp(this.pitchAmount + num * this.turnSpeed, this.pitchClamp.x, this.pitchClamp.y);
		this.yawAmount = Mathf.Clamp(this.yawAmount + x * this.turnSpeed, this.yawClamp.x, this.yawClamp.y) % 360f;
		if (flag)
		{
			this.fovScaleIndex = (this.fovScaleIndex + 1) % this.fovScales.Length;
		}
		return num != 0f || x != 0f || flag;
	}

	// Token: 0x06001CEA RID: 7402 RVA: 0x000AF620 File Offset: 0x000AD820
	public void UpdateRotation(float delta)
	{
		Quaternion to = Quaternion.Euler(this.pitchAmount, 0f, 0f);
		Quaternion to2 = Quaternion.Euler(0f, this.yawAmount, 0f);
		float speed = (base.isServer && !base.IsBeingControlled) ? this.serverLerpSpeed : this.clientLerpSpeed;
		this.pitch.localRotation = Mathx.Lerp(this.pitch.localRotation, to, speed, delta);
		this.yaw.localRotation = Mathx.Lerp(this.yaw.localRotation, to2, speed, delta);
		if (this.fovScales == null || this.fovScales.Length == 0)
		{
			this.fovScaleLerped = 1f;
			return;
		}
		if (this.fovScales.Length > 1)
		{
			this.fovScaleLerped = Mathx.Lerp(this.fovScaleLerped, this.fovScales[this.fovScaleIndex], this.zoomLerpSpeed, delta);
			return;
		}
		this.fovScaleLerped = this.fovScales[0];
	}

	// Token: 0x06001CEB RID: 7403 RVA: 0x000AF710 File Offset: 0x000AD910
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.rcEntity != null)
		{
			int num = Mathf.Clamp((int)info.msg.rcEntity.zoom, 0, this.fovScales.Length - 1);
			if (base.isServer)
			{
				this.pitchAmount = info.msg.rcEntity.aim.x;
				this.yawAmount = info.msg.rcEntity.aim.y;
				this.fovScaleIndex = num;
			}
		}
	}

	// Token: 0x06001CEC RID: 7404 RVA: 0x000AF798 File Offset: 0x000AD998
	public override float GetFovScale()
	{
		return this.fovScaleLerped;
	}

	// Token: 0x04000D14 RID: 3348
	public Transform pivotOrigin;

	// Token: 0x04000D15 RID: 3349
	public Transform yaw;

	// Token: 0x04000D16 RID: 3350
	public Transform pitch;

	// Token: 0x04000D17 RID: 3351
	public Vector2 pitchClamp = new Vector2(-50f, 50f);

	// Token: 0x04000D18 RID: 3352
	public Vector2 yawClamp = new Vector2(-50f, 50f);

	// Token: 0x04000D19 RID: 3353
	public float turnSpeed = 25f;

	// Token: 0x04000D1A RID: 3354
	public float serverLerpSpeed = 15f;

	// Token: 0x04000D1B RID: 3355
	public float clientLerpSpeed = 10f;

	// Token: 0x04000D1C RID: 3356
	public float zoomLerpSpeed = 10f;

	// Token: 0x04000D1D RID: 3357
	public float[] fovScales;

	// Token: 0x04000D1E RID: 3358
	public float pitchAmount;

	// Token: 0x04000D1F RID: 3359
	public float yawAmount;

	// Token: 0x04000D20 RID: 3360
	public int fovScaleIndex;

	// Token: 0x04000D21 RID: 3361
	public float fovScaleLerped = 1f;

	// Token: 0x04000D22 RID: 3362
	public bool hasPTZ = true;

	// Token: 0x04000D23 RID: 3363
	public AnimationCurve dofCurve = AnimationCurve.Constant(0f, 1f, 0f);

	// Token: 0x04000D24 RID: 3364
	public float dofApertureMax = 10f;

	// Token: 0x04000D25 RID: 3365
	public const global::BaseEntity.Flags Flag_HasViewer = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000D26 RID: 3366
	public bool disableWhenShot = true;

	// Token: 0x04000D27 RID: 3367
	[ServerVar(Name = "camera_disable_seconds")]
	public static float CameraDisableSeconds = 300f;

	// Token: 0x04000D28 RID: 3368
	public global::SoundDefinition movementLoopSoundDef;

	// Token: 0x04000D29 RID: 3369
	public AnimationCurve movementLoopGainCurve;

	// Token: 0x04000D2A RID: 3370
	public float movementLoopSmoothing = 1f;

	// Token: 0x04000D2B RID: 3371
	public float movementLoopReference = 50f;

	// Token: 0x04000D2C RID: 3372
	private global::Sound movementLoop;

	// Token: 0x04000D2D RID: 3373
	private global::SoundModulation.Modulator movementLoopGainModulator;

	// Token: 0x04000D2E RID: 3374
	public global::SoundDefinition zoomInSoundDef;

	// Token: 0x04000D2F RID: 3375
	public global::SoundDefinition zoomOutSoundDef;

	// Token: 0x04000D30 RID: 3376
	public global::RealTimeSinceEx timeSinceLastServerTick;

	// Token: 0x04000D31 RID: 3377
	[ServerVar(Saved = true)]
	public static float inputBudgetMs = 0.05f;

	// Token: 0x04000D32 RID: 3378
	public static global::CCTV_RC.CCTVWorkQueue WorkQueue = new global::CCTV_RC.CCTVWorkQueue();

	// Token: 0x0200017D RID: 381
	public class CCTVWorkQueue : PersistentObjectWorkQueue<global::CCTV_RC>
	{
		// Token: 0x06001CEF RID: 7407 RVA: 0x000AF880 File Offset: 0x000ADA80
		protected override void RunJob(global::CCTV_RC entity)
		{
			entity.ServerTick();
		}
	}
}
