using System;
using UnityEngine;

// Token: 0x0200041C RID: 1052
public class Sled : global::BaseVehicle, global::INotifyTrigger
{
	// Token: 0x06003746 RID: 14150 RVA: 0x0015C56C File Offset: 0x0015A76C
	public override void ServerInit()
	{
		base.ServerInit();
		this.terrainHandler = new global::VehicleTerrainHandler(this);
		this.terrainHandler.RayLength = 0.6f;
		this.rigidBody.centerOfMass = this.CentreOfMassTransform.localPosition;
		base.InvokeRandomized(new Action(this.DecayOverTime), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x0015C5DC File Offset: 0x0015A7DC
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
		this.UpdateGroundedFlag();
		this.UpdatePhysicsMaterial();
	}

	// Token: 0x06003748 RID: 14152 RVA: 0x0015C604 File Offset: 0x0015A804
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Sled.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.AnyMounted())
			{
				this.terrainHandler.FixedUpdate();
				if (!this.terrainHandler.IsGrounded)
				{
					Quaternion b = Quaternion.FromToRotation(base.transform.up, Vector3.up) * this.rigidBody.rotation;
					if (Quaternion.Angle(this.rigidBody.rotation, b) > this.VerticalAdjustmentAngleThreshold)
					{
						this.rigidBody.MoveRotation(Quaternion.Slerp(this.rigidBody.rotation, b, Time.fixedDeltaTime * this.VerticalAdjustmentForce));
					}
				}
			}
		}
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x0015C6C8 File Offset: 0x0015A8C8
	public void UpdatePhysicsMaterial()
	{
		this.cachedMaterial = this.GetPhysicMaterial();
		Collider[] physicsMaterialTargets = this.PhysicsMaterialTargets;
		for (int i = 0; i < physicsMaterialTargets.Length; i++)
		{
			physicsMaterialTargets[i].sharedMaterial = this.cachedMaterial;
		}
		if (!this.AnyMounted() && this.rigidBody.IsSleeping())
		{
			base.CancelInvoke(new Action(this.UpdatePhysicsMaterial));
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved2, this.terrainHandler.IsOnSnowOrIce, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved4, this.terrainHandler.OnSurface == global::VehicleTerrainHandler.Surface.Sand, false, true);
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x0015C760 File Offset: 0x0015A960
	public void UpdateGroundedFlag()
	{
		if (!this.AnyMounted() && this.rigidBody.IsSleeping())
		{
			base.CancelInvoke(new Action(this.UpdateGroundedFlag));
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, this.terrainHandler.IsGrounded, false, true);
	}

	// Token: 0x0600374B RID: 14155 RVA: 0x0015C7AC File Offset: 0x0015A9AC
	public PhysicMaterial GetPhysicMaterial()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1) || !this.AnyMounted())
		{
			return this.BrakeMaterial;
		}
		bool flag = this.terrainHandler.IsOnSnowOrIce || this.terrainHandler.OnSurface == global::VehicleTerrainHandler.Surface.Sand;
		if (flag)
		{
			this.leftIce = 0f;
		}
		else if (this.leftIce < 2f)
		{
			flag = true;
		}
		if (!flag)
		{
			return this.NonSnowMaterial;
		}
		return this.SnowMaterial;
	}

	// Token: 0x0600374C RID: 14156 RVA: 0x0015C830 File Offset: 0x0015AA30
	public override void PlayerMounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerMounted(player, seat);
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.initialForceScale = 0f;
			base.InvokeRepeating(new Action(this.ApplyInitialForce), 0f, 0.1f);
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		}
		if (!base.IsInvoking(new Action(this.UpdatePhysicsMaterial)))
		{
			base.InvokeRepeating(new Action(this.UpdatePhysicsMaterial), 0f, 0.5f);
		}
		if (!base.IsInvoking(new Action(this.UpdateGroundedFlag)))
		{
			base.InvokeRepeating(new Action(this.UpdateGroundedFlag), 0f, 0.1f);
		}
		if (this.rigidBody.IsSleeping())
		{
			this.rigidBody.WakeUp();
		}
	}

	// Token: 0x0600374D RID: 14157 RVA: 0x0015C900 File Offset: 0x0015AB00
	public void ApplyInitialForce()
	{
		Vector3 forward = base.transform.forward;
		Vector3 a = (Vector3.Dot(forward, -Vector3.up) > Vector3.Dot(-forward, -Vector3.up)) ? forward : (-forward);
		this.rigidBody.AddForce(a * this.initialForceScale * (this.terrainHandler.IsOnSnowOrIce ? 1f : 0.25f), ForceMode.Acceleration);
		this.initialForceScale += this.InitialForceIncreaseRate;
		if (this.initialForceScale >= this.InitialForceCutoff && (this.rigidBody.velocity.magnitude > 1f || !this.terrainHandler.IsOnSnowOrIce))
		{
			base.CancelInvoke(new Action(this.ApplyInitialForce));
		}
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x0015C9DC File Offset: 0x0015ABDC
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (Vector3.Dot(base.transform.up, Vector3.up) < 0.1f || this.WaterFactor() > 0.25f)
		{
			this.DismountAllPlayers();
			return;
		}
		float num = inputState.IsDown(global::BUTTON.LEFT) ? -1f : 0f;
		num += (inputState.IsDown(global::BUTTON.RIGHT) ? 1f : 0f);
		if (inputState.IsDown(global::BUTTON.FORWARD) && this.lastNudge > this.NudgeCooldown && this.rigidBody.velocity.magnitude < this.MaxNudgeVelocity)
		{
			this.rigidBody.WakeUp();
			this.rigidBody.AddForce(base.transform.forward * this.NudgeForce, ForceMode.Impulse);
			this.rigidBody.AddForce(base.transform.up * this.NudgeForce * 0.5f, ForceMode.Impulse);
			this.lastNudge = 0f;
		}
		num *= this.TurnForce;
		Vector3 velocity = this.rigidBody.velocity;
		if (num != 0f)
		{
			base.transform.Rotate(Vector3.up * num * Time.deltaTime * velocity.magnitude, Space.Self);
		}
		if (this.terrainHandler.IsGrounded && Vector3.Dot(this.rigidBody.velocity.normalized, base.transform.forward) >= 0.5f)
		{
			this.rigidBody.velocity = Vector3.Lerp(this.rigidBody.velocity, base.transform.forward * velocity.magnitude, Time.deltaTime * this.DirectionMatchForce);
		}
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x0015CBB8 File Offset: 0x0015ADB8
	public void DecayOverTime()
	{
		if (this.AnyMounted())
		{
			return;
		}
		base.Hurt(this.DecayAmount);
	}

	// Token: 0x06003750 RID: 14160 RVA: 0x0015CBD0 File Offset: 0x0015ADD0
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !player.isMounted;
	}

	// Token: 0x06003751 RID: 14161 RVA: 0x0015CBE8 File Offset: 0x0015ADE8
	public void OnObjects(global::TriggerNotify trigger)
	{
		foreach (global::BaseEntity baseEntity in trigger.entityContents)
		{
			if (!(baseEntity is global::Sled))
			{
				global::BaseVehicleModule baseVehicleModule = baseEntity as global::BaseVehicleModule;
				if (baseVehicleModule != null && baseVehicleModule.Vehicle != null && (baseVehicleModule.Vehicle.IsOn() || !baseVehicleModule.Vehicle.IsStationary()))
				{
					base.Kill(global::BaseNetworkable.DestroyMode.Gib);
					break;
				}
				global::BaseVehicle baseVehicle = baseEntity as global::BaseVehicle;
				if (baseVehicle != null && baseVehicle.HasDriver() && (baseVehicle.IsMoving() || baseVehicle.HasFlag(global::BaseEntity.Flags.On)))
				{
					base.Kill(global::BaseNetworkable.DestroyMode.Gib);
					break;
				}
			}
		}
	}

	// Token: 0x06003752 RID: 14162 RVA: 0x0015CCA4 File Offset: 0x0015AEA4
	public void OnEmpty()
	{
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x06003753 RID: 14163 RVA: 0x0015CCA8 File Offset: 0x0015AEA8
	public override bool BlocksDoors
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04002325 RID: 8997
	public const global::BaseEntity.Flags BrakeOn = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04002326 RID: 8998
	public const global::BaseEntity.Flags OnSnow = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04002327 RID: 8999
	public const global::BaseEntity.Flags IsGrounded = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04002328 RID: 9000
	public const global::BaseEntity.Flags OnSand = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04002329 RID: 9001
	public PhysicMaterial BrakeMaterial;

	// Token: 0x0400232A RID: 9002
	public PhysicMaterial SnowMaterial;

	// Token: 0x0400232B RID: 9003
	public PhysicMaterial NonSnowMaterial;

	// Token: 0x0400232C RID: 9004
	public Transform CentreOfMassTransform;

	// Token: 0x0400232D RID: 9005
	public Collider[] PhysicsMaterialTargets;

	// Token: 0x0400232E RID: 9006
	public float InitialForceCutoff = 3f;

	// Token: 0x0400232F RID: 9007
	public float InitialForceIncreaseRate = 0.05f;

	// Token: 0x04002330 RID: 9008
	public float TurnForce = 1f;

	// Token: 0x04002331 RID: 9009
	public float DirectionMatchForce = 1f;

	// Token: 0x04002332 RID: 9010
	public float VerticalAdjustmentForce = 1f;

	// Token: 0x04002333 RID: 9011
	public float VerticalAdjustmentAngleThreshold = 15f;

	// Token: 0x04002334 RID: 9012
	public float NudgeCooldown = 3f;

	// Token: 0x04002335 RID: 9013
	public float NudgeForce = 2f;

	// Token: 0x04002336 RID: 9014
	public float MaxNudgeVelocity = 2f;

	// Token: 0x04002337 RID: 9015
	public const float DecayFrequency = 60f;

	// Token: 0x04002338 RID: 9016
	public float DecayAmount = 10f;

	// Token: 0x04002339 RID: 9017
	public global::ParticleSystemContainer TrailEffects;

	// Token: 0x0400233A RID: 9018
	public global::SoundDefinition enterSnowSoundDef;

	// Token: 0x0400233B RID: 9019
	public global::SoundDefinition snowSlideLoopSoundDef;

	// Token: 0x0400233C RID: 9020
	public global::SoundDefinition dirtSlideLoopSoundDef;

	// Token: 0x0400233D RID: 9021
	public AnimationCurve movementLoopGainCurve;

	// Token: 0x0400233E RID: 9022
	public AnimationCurve movementLoopPitchCurve;

	// Token: 0x0400233F RID: 9023
	public global::VehicleTerrainHandler terrainHandler;

	// Token: 0x04002340 RID: 9024
	public PhysicMaterial cachedMaterial;

	// Token: 0x04002341 RID: 9025
	public float initialForceScale;

	// Token: 0x04002342 RID: 9026
	public TimeSince leftIce;

	// Token: 0x04002343 RID: 9027
	public TimeSince lastNudge;
}
