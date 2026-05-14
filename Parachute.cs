using System;
using Facepunch.Rust;
using Rust;
using UnityEngine;

// Token: 0x020003FC RID: 1020
public class Parachute : global::BaseVehicle, global::SamSite.ISamSiteTarget
{
	// Token: 0x170003D4 RID: 980
	// (get) Token: 0x060036CF RID: 14031 RVA: 0x00159DFC File Offset: 0x00157FFC
	protected override bool BypassClothingMountBlocks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060036D0 RID: 14032 RVA: 0x00159E00 File Offset: 0x00158000
	public override void PlayerMounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerMounted(player, seat);
		this.rigidBody.velocity = player.estimatedVelocity;
		this.mountTime = 0f;
		this.startHeight = base.transform.position.y;
		this.distanceTravelled = 0f;
		this.canTriggerParent = false;
	}

	// Token: 0x060036D1 RID: 14033 RVA: 0x00159E60 File Offset: 0x00158060
	public override bool GetDismountPosition(global::BasePlayer player, out Vector3 res, bool silent = false)
	{
		this.ParachuteCollider.enabled = false;
		bool dismountPosition = base.GetDismountPosition(player, out res, silent);
		this.ParachuteCollider.enabled = true;
		return dismountPosition;
	}

	// Token: 0x060036D2 RID: 14034 RVA: 0x00159E84 File Offset: 0x00158084
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		player.PlayHeavyLandingAnimation = true;
		Vector3 position = base.transform.position;
		float num = Vector3.Distance(this.lastPosition, position);
		this.distanceTravelled += num;
		this.lastPosition = position;
		if (global::WaterLevel.Test(base.transform.position, true, true, this))
		{
			this.DismountAllPlayers();
			return;
		}
		if (this.mountTime < this.DeployAnimationLength)
		{
			return;
		}
		Vector2 b = this.ProcessInputVector(inputState, player);
		this.lerpedInput = Vector2.Lerp(this.lerpedInput, b, Time.deltaTime * 5f);
		this.ColliderAnimator.SetFloat(global::Parachute.AnimatorInputXParameter, this.lerpedInput.x);
		this.ColliderAnimator.SetFloat(global::Parachute.AnimatorInputYParameter, this.lerpedInput.y);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, inputState.IsDown(global::BUTTON.FORWARD), false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, inputState.IsDown(global::BUTTON.BACKWARD), false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, inputState.IsDown(global::BUTTON.LEFT), false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, inputState.IsDown(global::BUTTON.RIGHT), false, true);
	}

	// Token: 0x060036D3 RID: 14035 RVA: 0x00159FAC File Offset: 0x001581AC
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Parachute.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			float num = base.healthFraction * this.DamageTester;
			float t = this.DragCurve.Evaluate(this.mountTime);
			float num2 = this.DragDamageCurve.Evaluate(num);
			float mass = this.MassDamageCurve.Evaluate(num);
			this.rigidBody.mass = mass;
			this.rigidBody.drag = Mathf.Lerp(0f, this.TargetDrag * num2, t);
			this.rigidBody.angularDrag = Mathf.Lerp(0f, this.TargetAngularDrag * num2, t);
			float d = Mathf.Clamp01(this.mountTime / 1f);
			Vector3 forward = base.transform.forward;
			Vector3 vector = (forward * this.ConstantForwardForce + forward * (this.ForwardTiltAcceleration * Mathf.Clamp(this.lerpedInput.y, 0f, 1f))) * Time.fixedDeltaTime * d;
			if (this.lerpedInput.y < -0.1f)
			{
				vector *= 1f - this.BackInputForceMultiplier * Mathf.Abs(this.lerpedInput.y);
			}
			vector *= num;
			this.rigidBody.AddForce(vector, this.ForwardForceMode);
			if (this.lerpedInput.x != 0f)
			{
				Quaternion b = Quaternion.Euler(this.rigidBody.rotation.eulerAngles.WithZ(Mathx.RemapValClamped(this.lerpedInput.x, -1f, 1f, 40f, -40f)));
				this.rigidBody.MoveRotation(Quaternion.Lerp(this.rigidBody.rotation, b, Time.fixedDeltaTime * 30f));
				this.rigidBody.AddTorque(base.transform.TransformDirection(Vector3.up * (this.TurnForce * num * 0.2f * this.lerpedInput.x)), this.TurnForceMode);
			}
			if (this.lerpedInput.y > 0f)
			{
				Quaternion b2 = Quaternion.Euler(this.rigidBody.rotation.eulerAngles.WithX(Mathx.RemapValClamped(this.lerpedInput.y, -1f, 1f, -50f, 60f)));
				this.rigidBody.MoveRotation(Quaternion.Lerp(this.rigidBody.rotation, b2, Time.fixedDeltaTime * 60f));
			}
			Quaternion b3 = Quaternion.Euler(this.rigidBody.rotation.eulerAngles.WithX(0f).WithZ(0f));
			this.rigidBody.rotation = Quaternion.Lerp(this.rigidBody.rotation, b3, Time.fixedDeltaTime * this.UprightLerpForce);
			float num3 = this.DamageHorizontalVelocityCurve.Evaluate(num);
			Vector3 velocity = this.rigidBody.velocity;
			velocity.x = Mathf.Clamp(velocity.x, -num3, num3);
			velocity.z = Mathf.Clamp(velocity.z, -num3, num3);
			this.rigidBody.velocity = velocity;
		}
	}

	// Token: 0x060036D4 RID: 14036 RVA: 0x0015A334 File Offset: 0x00158534
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		if (this.collisionDeath)
		{
			if (this.mountTime < this.HurtDeployTime)
			{
				float num = 1f - Mathf.Clamp01(this.mountTime / this.HurtDeployTime);
				player.Hurt(this.HurtAmount * num, Rust.DamageType.Fall, null, true);
			}
			else
			{
				float magnitude = this.collisionImpulse.magnitude;
				if (magnitude > 50f)
				{
					float amount = Mathx.RemapValClamped(magnitude, 50f, 400f, 5f, 50f);
					player.Hurt(amount, Rust.DamageType.Fall, null, true);
				}
			}
		}
		if (global::Parachute.BypassRepack)
		{
			global::Item item = global::ItemManager.Create(this.PackedParachute, 1, this.skinID, true);
			item.RepairCondition(item.maxCondition);
			player.inventory.containerWear.GiveItem(item, null, global::GiveItemOptions.None);
		}
		Facepunch.Rust.Analytics.Azure.OnParachuteUsed(player, this.distanceTravelled, this.startHeight, this.mountTime);
		if (this.collisionDeath && global::Parachute.LandingAnimations)
		{
			global::Effect.server.Run(this.ParachuteLandScreenBounce.resourcePath, player, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			if (this.collisionLocalPos.y < 0.15f)
			{
				player.Server_StartGesture(global::GestureCollection.HeavyLandingId);
				player.PlayHeavyLandingAnimation = false;
			}
		}
		this.ProcessDeath();
		this.collisionDeath = false;
	}

	// Token: 0x060036D5 RID: 14037 RVA: 0x0015A48C File Offset: 0x0015868C
	public void ProcessDeath()
	{
		float num = base.healthFraction;
		num -= this.ConditionLossPerUse;
		bool flag = num > 0f;
		if (flag && !global::Parachute.BypassRepack)
		{
			global::ParachuteUnpacked parachuteUnpacked = global::GameManager.server.CreateEntity(this.DetachedParachute.resourcePath, this.DetachedSpawnPoint.position, this.DetachedSpawnPoint.rotation, true) as global::ParachuteUnpacked;
			if (parachuteUnpacked != null)
			{
				parachuteUnpacked.skinID = this.skinID;
				parachuteUnpacked.Spawn();
				parachuteUnpacked.Hurt(parachuteUnpacked.MaxHealth() * (1f - num), Rust.DamageType.Generic, null, false);
				Rigidbody rigidbody;
				if (parachuteUnpacked.TryGetComponent<Rigidbody>(out rigidbody))
				{
					rigidbody.velocity = this.rigidBody.velocity;
				}
			}
		}
		global::BaseNetworkable.DestroyMode mode = global::BaseNetworkable.DestroyMode.None;
		if (!flag)
		{
			mode = global::BaseNetworkable.DestroyMode.Gib;
		}
		base.Kill(mode);
	}

	// Token: 0x060036D6 RID: 14038 RVA: 0x0015A54C File Offset: 0x0015874C
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (hitEntity == null)
		{
			hitEntity = collision.collider.ToBaseEntity(false);
		}
		if (hitEntity == this || (hitEntity != null && hitEntity.isServer != base.isServer))
		{
			return;
		}
		if (!base.isServer)
		{
			return;
		}
		if (hitEntity is global::TimedExplosive)
		{
			return;
		}
		if (this.collisionDeath)
		{
			return;
		}
		this.collisionImpulse = collision.impulse;
		this.collisionLocalPos = base.transform.InverseTransformPoint(collision.GetContact(0).point);
		this.collisionWorldNormal = collision.GetContact(0).normal;
		this.collisionDeath = true;
		base.Invoke(new Action(this.DelayedDismount), 0f);
	}

	// Token: 0x060036D7 RID: 14039 RVA: 0x0015A60C File Offset: 0x0015880C
	public void DelayedDismount()
	{
		Vector3 vector;
		if (this.collisionDeath && this.distanceTravelled > 0f && (!(this.mountPoints[0].mountable != null) || !this.GetDismountPosition(this.mountPoints[0].mountable.GetMounted(), out vector, false)))
		{
			base.transform.position += this.collisionWorldNormal * 0.35f;
		}
		this.DismountAllPlayers();
	}

	// Token: 0x060036D8 RID: 14040 RVA: 0x0015A698 File Offset: 0x00158898
	public override float AntiHackVelocity()
	{
		return 13.5f;
	}

	// Token: 0x060036D9 RID: 14041 RVA: 0x0015A6A0 File Offset: 0x001588A0
	public override bool AllowPlayerInstigatedDismount(global::BasePlayer player)
	{
		return this.mountTime >= 1.5f && base.AllowPlayerInstigatedDismount(player);
	}

	// Token: 0x170003D5 RID: 981
	// (get) Token: 0x060036DA RID: 14042 RVA: 0x0015A6C0 File Offset: 0x001588C0
	public global::SamSite.SamTargetType SAMTargetType
	{
		get
		{
			return global::SamSite.targetTypeVehicle;
		}
	}

	// Token: 0x060036DB RID: 14043 RVA: 0x0015A6C8 File Offset: 0x001588C8
	public bool IsValidSAMTarget(bool staticRespawn)
	{
		return this.mountTime > 1f && !this.InSafeZone();
	}

	// Token: 0x060036DC RID: 14044 RVA: 0x0015A6E8 File Offset: 0x001588E8
	private Vector2 ProcessInputVector(global::InputState inputState, global::BasePlayer player)
	{
		if (player.GetHeldEntity() != null)
		{
			return Vector2.zero;
		}
		bool leftDown = inputState.IsDown(global::BUTTON.LEFT);
		bool rightDown = inputState.IsDown(global::BUTTON.RIGHT);
		bool forwardDown = inputState.IsDown(global::BUTTON.FORWARD);
		bool backDown = inputState.IsDown(global::BUTTON.BACKWARD);
		return global::Parachute.ProcessInputVector(leftDown, rightDown, forwardDown, backDown);
	}

	// Token: 0x060036DD RID: 14045 RVA: 0x0015A734 File Offset: 0x00158934
	private Vector2 ProcessInputVectorFromFlags(global::BasePlayer player)
	{
		if (player.GetHeldEntity() != null)
		{
			return Vector2.zero;
		}
		bool leftDown = base.HasFlag(global::BaseEntity.Flags.Reserved3);
		bool rightDown = base.HasFlag(global::BaseEntity.Flags.Reserved4);
		bool forwardDown = base.HasFlag(global::BaseEntity.Flags.Reserved1);
		bool backDown = base.HasFlag(global::BaseEntity.Flags.Reserved2);
		return global::Parachute.ProcessInputVector(leftDown, rightDown, forwardDown, backDown);
	}

	// Token: 0x060036DE RID: 14046 RVA: 0x0015A78C File Offset: 0x0015898C
	private static Vector2 ProcessInputVector(bool leftDown, bool rightDown, bool forwardDown, bool backDown)
	{
		Vector2 zero = Vector2.zero;
		if (leftDown && rightDown)
		{
			rightDown = (leftDown = false);
		}
		if (forwardDown && backDown)
		{
			backDown = (forwardDown = false);
		}
		if (forwardDown)
		{
			zero.y = 1f;
		}
		else if (backDown)
		{
			zero.y = -1f;
		}
		if (rightDown)
		{
			zero.x = 1f;
		}
		else if (leftDown)
		{
			zero.x = -1f;
		}
		return zero;
	}

	// Token: 0x04002282 RID: 8834
	public Collider ParachuteCollider;

	// Token: 0x04002283 RID: 8835
	public global::ItemDefinition PackedParachute;

	// Token: 0x04002284 RID: 8836
	public global::GameObjectRef DetachedParachute;

	// Token: 0x04002285 RID: 8837
	public Transform DetachedSpawnPoint;

	// Token: 0x04002286 RID: 8838
	public float ConditionLossPerUse = 0.2f;

	// Token: 0x04002287 RID: 8839
	public float HurtDeployTime = 1f;

	// Token: 0x04002288 RID: 8840
	public float HurtAmount = 80f;

	// Token: 0x04002289 RID: 8841
	public Animator ColliderAnimator;

	// Token: 0x0400228A RID: 8842
	public Animator ColliderWorldAnimator;

	// Token: 0x0400228B RID: 8843
	public float UprightLerpForce = 5f;

	// Token: 0x0400228C RID: 8844
	public float ConstantForwardForce = 2f;

	// Token: 0x0400228D RID: 8845
	public ForceMode ForwardForceMode = ForceMode.Acceleration;

	// Token: 0x0400228E RID: 8846
	public float TurnForce = 2f;

	// Token: 0x0400228F RID: 8847
	public ForceMode TurnForceMode = ForceMode.Acceleration;

	// Token: 0x04002290 RID: 8848
	public float ForwardTiltAcceleration = 2f;

	// Token: 0x04002291 RID: 8849
	public float BackInputForceMultiplier = 0.2f;

	// Token: 0x04002292 RID: 8850
	public float DeployAnimationLength = 3f;

	// Token: 0x04002293 RID: 8851
	public float TargetDrag = 1f;

	// Token: 0x04002294 RID: 8852
	public float TargetAngularDrag = 1f;

	// Token: 0x04002295 RID: 8853
	public AnimationCurve DragCurve = new AnimationCurve();

	// Token: 0x04002296 RID: 8854
	public AnimationCurve DragDamageCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

	// Token: 0x04002297 RID: 8855
	public AnimationCurve MassDamageCurve = AnimationCurve.Linear(0f, 30f, 1f, 1f);

	// Token: 0x04002298 RID: 8856
	public AnimationCurve DamageHorizontalVelocityCurve = AnimationCurve.Linear(0f, 5f, 1f, 20f);

	// Token: 0x04002299 RID: 8857
	[Range(0f, 1f)]
	public float DamageTester = 1f;

	// Token: 0x0400229A RID: 8858
	public float AnimationInputSmoothness = 1f;

	// Token: 0x0400229B RID: 8859
	public Vector2 AnimationInputScale = new Vector2(0.5f, 0.5f);

	// Token: 0x0400229C RID: 8860
	public global::ParachuteWearable FirstPersonCanopy;

	// Token: 0x0400229D RID: 8861
	public global::GameObjectRef ParachuteLandScreenBounce;

	// Token: 0x0400229E RID: 8862
	private static readonly int AnimatorInputXParameter = Animator.StringToHash("InputX");

	// Token: 0x0400229F RID: 8863
	private static readonly int AnimatorInputYParameter = Animator.StringToHash("InputY");

	// Token: 0x040022A0 RID: 8864
	private TimeSince mountTime;

	// Token: 0x040022A1 RID: 8865
	public const global::BaseEntity.Flags Flag_InputForward = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040022A2 RID: 8866
	public const global::BaseEntity.Flags Flag_InputBack = global::BaseEntity.Flags.Reserved2;

	// Token: 0x040022A3 RID: 8867
	public const global::BaseEntity.Flags Flag_InputLeft = global::BaseEntity.Flags.Reserved3;

	// Token: 0x040022A4 RID: 8868
	public const global::BaseEntity.Flags Flag_InputRight = global::BaseEntity.Flags.Reserved4;

	// Token: 0x040022A5 RID: 8869
	public global::SoundDefinition deploySoundDef;

	// Token: 0x040022A6 RID: 8870
	public global::SoundDefinition releaseSoundDef;

	// Token: 0x040022A7 RID: 8871
	public global::SoundDefinition flightLoopSoundDef;

	// Token: 0x040022A8 RID: 8872
	public global::SoundDefinition steerSoundDef;

	// Token: 0x040022A9 RID: 8873
	public AnimationCurve flightLoopPitchCurve;

	// Token: 0x040022AA RID: 8874
	public AnimationCurve flightLoopGainCurve;

	// Token: 0x040022AB RID: 8875
	[ServerVar(Saved = true)]
	public static bool BypassRepack = false;

	// Token: 0x040022AC RID: 8876
	[ServerVar(Saved = true)]
	public static bool LandingAnimations = false;

	// Token: 0x040022AD RID: 8877
	public bool collisionDeath;

	// Token: 0x040022AE RID: 8878
	public Vector3 collisionImpulse = Vector3.zero;

	// Token: 0x040022AF RID: 8879
	private float startHeight;

	// Token: 0x040022B0 RID: 8880
	private float distanceTravelled;

	// Token: 0x040022B1 RID: 8881
	private Vector3 lastPosition = Vector3.zero;

	// Token: 0x040022B2 RID: 8882
	private Vector2 lerpedInput = Vector2.zero;

	// Token: 0x040022B3 RID: 8883
	public Vector3 collisionLocalPos;

	// Token: 0x040022B4 RID: 8884
	public Vector3 collisionWorldNormal;
}
