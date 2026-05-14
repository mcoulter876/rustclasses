using System;
using Network;
using UnityEngine;

// Token: 0x0200030E RID: 782
public class WaterInflatable : global::BaseMountable, global::IPoolVehicle, global::INotifyTrigger
{
	// Token: 0x06003240 RID: 12864 RVA: 0x001423A0 File Offset: 0x001405A0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WaterInflatable.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x001423E0 File Offset: 0x001405E0
	public override void ServerInit()
	{
		base.ServerInit();
		this.rigidBody.centerOfMass = this.centerOfMass.localPosition;
		this.prevSleeping = false;
		base.InvokeRandomized(new Action(this.LowPriorityCheck), 0f, 5f, 2.5f);
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x00142434 File Offset: 0x00140634
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (deployedBy != null)
		{
			Vector3 estimatedVelocity = deployedBy.estimatedVelocity;
			float value = Vector3.Dot(base.transform.forward, estimatedVelocity.normalized);
			Vector3 vector = Vector3.Lerp(Vector3.zero, estimatedVelocity, Mathf.Clamp(value, 0f, 1f));
			vector *= this.inheritVelocityMultiplier;
			this.rigidBody.AddForce(vector, ForceMode.VelocityChange);
		}
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x001424A8 File Offset: 0x001406A8
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("WaterInflatable.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			bool flag = this.rigidBody.IsSleeping();
			if (this.prevSleeping && !flag && this.buoyancy != null)
			{
				this.buoyancy.Wake();
			}
			this.prevSleeping = flag;
			if (this.rigidBody.velocity.magnitude > this.maxSpeed)
			{
				this.rigidBody.velocity = Vector3.ClampMagnitude(this.rigidBody.velocity, this.maxSpeed);
			}
			if (this.AnyMounted() && this.headSpaceCheckPosition != null)
			{
				Vector3 position = base.transform.position;
				if (this.forceClippingCheck || Vector3.Distance(position, this.lastClipCheckPosition) > this.headSpaceCheckRadius * 0.5f)
				{
					this.forceClippingCheck = false;
					if (global::GamePhysics.CheckSphere(this.headSpaceCheckPosition.position, this.headSpaceCheckRadius, 1218511105, QueryTriggerInteraction.Ignore))
					{
						Vector3 vector;
						if (!this.GetDismountPosition(this.GetMounted(), out vector, false))
						{
							base.transform.position = this.lastClipCheckPosition;
						}
						this.DismountAllPlayers();
					}
					this.lastClipCheckPosition = position;
				}
			}
		}
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x00142600 File Offset: 0x00140800
	private void LowPriorityCheck()
	{
		this.buoyancy.LowPriorityCheck(this.AnyMounted());
	}

	// Token: 0x06003245 RID: 12869 RVA: 0x00142614 File Offset: 0x00140814
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		this.lastPos = base.transform.position;
		this.forceClippingCheck = true;
	}

	// Token: 0x06003246 RID: 12870 RVA: 0x00142634 File Offset: 0x00140834
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		if (Vector3.Dot(base.transform.up, Vector3.up) < 0.1f)
		{
			this.DismountAllPlayers();
			return;
		}
		if (this.lastPaddle < this.maxPaddleFrequency)
		{
			return;
		}
		if (this.buoyancy != null && this.IsOutOfWaterServer())
		{
			return;
		}
		if (player.GetHeldEntity() == null)
		{
			if (inputState.IsDown(global::BUTTON.FORWARD))
			{
				if (this.rigidBody.velocity.magnitude < this.maxSpeed)
				{
					this.rigidBody.AddForce(base.transform.forward * this.forwardPushForce, ForceMode.Impulse);
				}
				this.rigidBody.angularVelocity = Vector3.Lerp(this.rigidBody.angularVelocity, base.transform.forward, 0.5f);
				this.lastPaddle = 0f;
				base.ClientRPC(global::RpcTarget.NetworkGroup("OnPaddled"), 0);
			}
			if (inputState.IsDown(global::BUTTON.BACKWARD))
			{
				this.rigidBody.AddForce(-base.transform.forward * this.rearPushForce, ForceMode.Impulse);
				this.rigidBody.angularVelocity = Vector3.Lerp(this.rigidBody.angularVelocity, -base.transform.forward, 0.5f);
				this.lastPaddle = 0f;
				base.ClientRPC(global::RpcTarget.NetworkGroup("OnPaddled"), 3);
			}
			if (inputState.IsDown(global::BUTTON.LEFT))
			{
				this.PaddleTurn(global::WaterInflatable.PaddleDirection.Left);
			}
			if (inputState.IsDown(global::BUTTON.RIGHT))
			{
				this.PaddleTurn(global::WaterInflatable.PaddleDirection.Right);
			}
		}
		if (this.inPoolCheck > 2f)
		{
			bool flag;
			this.isInPool = (base.IsInWaterVolume(base.transform.position, out flag) && !flag);
			this.inPoolCheck = 0f;
		}
		if (this.additiveDownhillVelocity > 0f && !this.isInPool)
		{
			Vector3 vector = base.transform.TransformPoint(Vector3.forward);
			Vector3 position = base.transform.position;
			if (vector.y + 0.05f < position.y)
			{
				float num = this.additiveDownhillVelocity * (position.y - vector.y);
				this.rigidBody.AddForce(num * Time.fixedDeltaTime * base.transform.forward, ForceMode.Acceleration);
			}
			Vector3 velocity = this.rigidBody.velocity;
			this.rigidBody.velocity = Vector3.Lerp(velocity, base.transform.forward * velocity.magnitude, 0.4f);
		}
		if (this.driftTowardsIsland && this.landFacingCheck > 2f && !this.isInPool)
		{
			this.isFacingLand = false;
			this.landFacingCheck = 0f;
			Vector3 position2 = base.transform.position;
			if (!global::WaterResource.IsFreshWater(position2))
			{
				int num2 = 5;
				Vector3 forward = base.transform.forward;
				forward.y = 0f;
				for (int i = 1; i <= num2; i++)
				{
					int mask = 128;
					if (!global::TerrainMeta.TopologyMap.GetTopology(position2 + (float)i * 15f * forward, mask))
					{
						this.isFacingLand = true;
						break;
					}
				}
			}
		}
		if (this.driftTowardsIsland && this.isFacingLand && !this.isInPool)
		{
			this.landPushAcceleration = Mathf.Clamp(this.landPushAcceleration + Time.deltaTime, 0f, 3f);
			this.rigidBody.AddForce(base.transform.forward * (Time.deltaTime * this.landPushAcceleration), ForceMode.VelocityChange);
		}
		else
		{
			this.landPushAcceleration = 0f;
		}
		this.lastPos = base.transform.position;
	}

	// Token: 0x06003247 RID: 12871 RVA: 0x00142A20 File Offset: 0x00140C20
	private void PaddleTurn(global::WaterInflatable.PaddleDirection direction)
	{
		if (direction == global::WaterInflatable.PaddleDirection.Forward || direction == global::WaterInflatable.PaddleDirection.Back)
		{
			return;
		}
		this.rigidBody.AddRelativeTorque(this.rotationForce * ((direction == global::WaterInflatable.PaddleDirection.Left) ? (-Vector3.up) : Vector3.up), ForceMode.Impulse);
		this.lastPaddle = 0f;
		base.ClientRPC(global::RpcTarget.NetworkGroup("OnPaddled"), (int)direction);
	}

	// Token: 0x06003248 RID: 12872 RVA: 0x00142A84 File Offset: 0x00140C84
	public override float WaterFactorForPlayer(global::BasePlayer player, out global::WaterLevel.WaterInfo info)
	{
		info = default(global::WaterLevel.WaterInfo);
		return 0f;
	}

	// Token: 0x06003249 RID: 12873 RVA: 0x00142A94 File Offset: 0x00140C94
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		global::BaseVehicle baseVehicle = hitEntity as global::BaseVehicle;
		if (baseVehicle != null && (baseVehicle.HasDriver() || baseVehicle.IsMoving() || baseVehicle.HasFlag(global::BaseEntity.Flags.On)))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.Gib);
		}
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x00142ACC File Offset: 0x00140CCC
	private bool IsOutOfWaterServer()
	{
		return this.buoyancy.timeOutOfWater > 0.2f;
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00142AE0 File Offset: 0x00140CE0
	public void OnPoolDestroyed()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x0600324C RID: 12876 RVA: 0x00142AEC File Offset: 0x00140CEC
	public void WakeUp()
	{
		if (this.rigidBody != null)
		{
			this.rigidBody.WakeUp();
			this.rigidBody.AddForce(Vector3.up * 0.1f, ForceMode.Impulse);
		}
		if (this.buoyancy != null)
		{
			this.buoyancy.Wake();
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x0600324D RID: 12877 RVA: 0x00142B48 File Offset: 0x00140D48
	public override bool IsSummerDlcVehicle
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x00142B4C File Offset: 0x00140D4C
	public void OnObjects(global::TriggerNotify trigger)
	{
		if (base.isClient)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in trigger.entityContents)
		{
			global::BaseVehicle baseVehicle = baseEntity as global::BaseVehicle;
			if (baseVehicle != null && (baseVehicle.HasDriver() || baseVehicle.IsMoving() || baseVehicle.HasFlag(global::BaseEntity.Flags.On)))
			{
				base.Kill(global::BaseNetworkable.DestroyMode.Gib);
				break;
			}
		}
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x00142BCC File Offset: 0x00140DCC
	public void OnEmpty()
	{
	}

	// Token: 0x04001D40 RID: 7488
	public Transform centerOfMass;

	// Token: 0x04001D41 RID: 7489
	public float forwardPushForce = 5f;

	// Token: 0x04001D42 RID: 7490
	public float rearPushForce = 5f;

	// Token: 0x04001D43 RID: 7491
	public float rotationForce = 5f;

	// Token: 0x04001D44 RID: 7492
	public float maxSpeed = 3f;

	// Token: 0x04001D45 RID: 7493
	public float maxPaddleFrequency = 0.5f;

	// Token: 0x04001D46 RID: 7494
	public global::SoundDefinition paddleSfx;

	// Token: 0x04001D47 RID: 7495
	public global::SoundDefinition smallPlayerMovementSound;

	// Token: 0x04001D48 RID: 7496
	public global::SoundDefinition largePlayerMovementSound;

	// Token: 0x04001D49 RID: 7497
	public global::BlendedSoundLoops waterLoops;

	// Token: 0x04001D4A RID: 7498
	public float waterSoundSpeedDivisor = 1f;

	// Token: 0x04001D4B RID: 7499
	public float additiveDownhillVelocity;

	// Token: 0x04001D4C RID: 7500
	public global::GameObjectRef handSplashForwardEffect;

	// Token: 0x04001D4D RID: 7501
	public global::GameObjectRef handSplashBackEffect;

	// Token: 0x04001D4E RID: 7502
	public global::GameObjectRef footSplashEffect;

	// Token: 0x04001D4F RID: 7503
	public float animationLerpSpeed = 1f;

	// Token: 0x04001D50 RID: 7504
	public Transform smoothedEyePosition;

	// Token: 0x04001D51 RID: 7505
	public float smoothedEyeSpeed = 1f;

	// Token: 0x04001D52 RID: 7506
	public global::Buoyancy buoyancy;

	// Token: 0x04001D53 RID: 7507
	public bool driftTowardsIsland;

	// Token: 0x04001D54 RID: 7508
	public global::GameObjectRef mountEffect;

	// Token: 0x04001D55 RID: 7509
	[Range(0f, 1f)]
	public float handSplashOffset = 1f;

	// Token: 0x04001D56 RID: 7510
	public float velocitySplashMultiplier = 4f;

	// Token: 0x04001D57 RID: 7511
	public Vector3 modifyEyeOffset = Vector3.zero;

	// Token: 0x04001D58 RID: 7512
	[Range(0f, 1f)]
	public float inheritVelocityMultiplier;

	// Token: 0x04001D59 RID: 7513
	private TimeSince lastPaddle;

	// Token: 0x04001D5A RID: 7514
	public ParticleSystem[] movingParticleSystems;

	// Token: 0x04001D5B RID: 7515
	public float movingParticlesThreshold = 0.0005f;

	// Token: 0x04001D5C RID: 7516
	public Transform headSpaceCheckPosition;

	// Token: 0x04001D5D RID: 7517
	public float headSpaceCheckRadius = 0.4f;

	// Token: 0x04001D5E RID: 7518
	private TimeSince landFacingCheck;

	// Token: 0x04001D5F RID: 7519
	private bool isFacingLand;

	// Token: 0x04001D60 RID: 7520
	private float landPushAcceleration;

	// Token: 0x04001D61 RID: 7521
	private TimeSince inPoolCheck;

	// Token: 0x04001D62 RID: 7522
	private bool isInPool;

	// Token: 0x04001D63 RID: 7523
	private Vector3 lastPos = Vector3.zero;

	// Token: 0x04001D64 RID: 7524
	private Vector3 lastClipCheckPosition;

	// Token: 0x04001D65 RID: 7525
	private bool forceClippingCheck;

	// Token: 0x04001D66 RID: 7526
	private bool prevSleeping;

	// Token: 0x0200030F RID: 783
	private enum PaddleDirection
	{
		// Token: 0x04001D68 RID: 7528
		Forward,
		// Token: 0x04001D69 RID: 7529
		Left,
		// Token: 0x04001D6A RID: 7530
		Right,
		// Token: 0x04001D6B RID: 7531
		Back
	}
}
