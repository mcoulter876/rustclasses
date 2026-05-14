using System;
using Network;
using Rust;
using UnityEngine;

// Token: 0x02000226 RID: 550
public class Kayak : global::BaseBoat, global::IPoolVehicle
{
	// Token: 0x06002469 RID: 9321 RVA: 0x000E2584 File Offset: 0x000E0784
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Kayak.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600246A RID: 9322 RVA: 0x000E25C4 File Offset: 0x000E07C4
	public override void ServerInit()
	{
		base.ServerInit();
		this.inCinematic = false;
		this.timeSinceLastUsed = 0f;
		base.InvokeRandomized(new Action(this.BoatDecay), UnityEngine.Random.Range(30f, 60f), 60f, 6f);
		base.InvokeRandomized(new Action(this.LowPriorityCheck), 0f, 5f, 2.5f);
	}

	// Token: 0x0600246B RID: 9323 RVA: 0x000E263C File Offset: 0x000E083C
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		this.buoyancy.wavesEffect = ((deployedBy != null && deployedBy.IsInTutorial) ? 0f : 1f);
	}

	// Token: 0x0600246C RID: 9324 RVA: 0x000E2670 File Offset: 0x000E0870
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		if (!base.IsInvoking(new Action(this.TravelDistanceUpdate)) && GameInfo.HasAchievements)
		{
			int num = 0;
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
			{
				if (mountPointInfo.mountable != null && mountPointInfo.mountable.AnyMounted())
				{
					num++;
				}
			}
			if (num == 2)
			{
				this.lastTravelPos = base.transform.position.WithY(0f);
				base.InvokeRandomized(new Action(this.TravelDistanceUpdate), 5f, 5f, 3f);
			}
		}
		this.buoyancy.LowPriorityCheck(true);
	}

	// Token: 0x0600246D RID: 9325 RVA: 0x000E2754 File Offset: 0x000E0954
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		if (base.IsInvoking(new Action(this.TravelDistanceUpdate)))
		{
			base.CancelInvoke(new Action(this.TravelDistanceUpdate));
		}
	}

	// Token: 0x0600246E RID: 9326 RVA: 0x000E2784 File Offset: 0x000E0984
	public override void DriverInput(global::InputState inputState, global::BasePlayer player)
	{
		this.timeSinceLastUsed = 0f;
		if (this.IsPlayerHoldingPaddle(player))
		{
			int playerSeat = base.GetPlayerSeat(player);
			if (this.playerPaddleCooldowns[playerSeat] > this.maxPaddleFrequency)
			{
				bool flag = inputState.IsDown(global::BUTTON.BACKWARD);
				bool flag2 = false;
				Vector3 a = base.transform.forward;
				if (flag)
				{
					a = -a;
				}
				float num = this.forwardPaddleForce;
				if (base.NumMounted() >= 2)
				{
					num *= this.multiDriverPaddleForceMultiplier;
				}
				if (inputState.IsDown(global::BUTTON.LEFT) || inputState.IsDown(global::BUTTON.FIRE_PRIMARY))
				{
					flag2 = true;
					this.rigidBody.AddForceAtPosition(a * num, this.GetPaddlePoint(playerSeat, global::Kayak.PaddleDirection.Left), ForceMode.Impulse);
					this.rigidBody.angularVelocity += -base.transform.up * this.rotatePaddleForce;
					base.ClientRPC(global::RpcTarget.NetworkGroup("OnPaddled"), flag ? 2 : 0, playerSeat);
				}
				else if (inputState.IsDown(global::BUTTON.RIGHT) || inputState.IsDown(global::BUTTON.FIRE_SECONDARY))
				{
					flag2 = true;
					this.rigidBody.AddForceAtPosition(a * num, this.GetPaddlePoint(playerSeat, global::Kayak.PaddleDirection.Right), ForceMode.Impulse);
					this.rigidBody.angularVelocity += base.transform.up * this.rotatePaddleForce;
					base.ClientRPC(global::RpcTarget.NetworkGroup("OnPaddled"), flag ? 3 : 1, playerSeat);
				}
				if (flag2)
				{
					this.playerPaddleCooldowns[playerSeat] = 0f;
					if (!flag)
					{
						Vector3 velocity = this.rigidBody.velocity;
						this.rigidBody.velocity = Vector3.Lerp(velocity, a * velocity.magnitude, 0.4f);
					}
				}
			}
		}
	}

	// Token: 0x0600246F RID: 9327 RVA: 0x000E2954 File Offset: 0x000E0B54
	private void TravelDistanceUpdate()
	{
		Vector3 b = base.transform.position.WithY(0f);
		if (GameInfo.HasAchievements)
		{
			float num = Vector3.Distance(this.lastTravelPos, b) + this.distanceRemainder;
			float num2 = Mathf.Max(Mathf.Floor(num), 0f);
			this.distanceRemainder = num - num2;
			foreach (global::BaseVehicle.MountPointInfo mountPointInfo in base.allMountPoints)
			{
				if (mountPointInfo.mountable != null && mountPointInfo.mountable.AnyMounted() && (int)num2 > 0)
				{
					mountPointInfo.mountable.GetMounted().stats.Add("kayak_distance_travelled", (int)num2, global::Stats.Steam);
					mountPointInfo.mountable.GetMounted().stats.Save(true);
				}
			}
		}
		this.lastTravelPos = b;
	}

	// Token: 0x06002470 RID: 9328 RVA: 0x000E2A54 File Offset: 0x000E0C54
	public override bool EngineOn()
	{
		return false;
	}

	// Token: 0x06002471 RID: 9329 RVA: 0x000E2A58 File Offset: 0x000E0C58
	public override void DoPushAction(global::BasePlayer player)
	{
		if (base.IsFlipped())
		{
			this.rigidBody.AddRelativeTorque(Vector3.forward * 8f, ForceMode.VelocityChange);
		}
		else
		{
			Vector3 vector = Vector3Ex.Direction2D(player.transform.position + player.eyes.BodyForward() * 3f, player.transform.position);
			vector = (Vector3.up * 0.1f + vector).normalized;
			Vector3 position = base.transform.position;
			float num = 5f;
			if (this.IsInWater())
			{
				num *= 0.75f;
			}
			this.rigidBody.AddForceAtPosition(vector * num, position, ForceMode.VelocityChange);
		}
		if (this.IsInWater())
		{
			if (this.pushWaterEffect.isValid)
			{
				global::Effect.server.Run(this.pushWaterEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
			}
		}
		else if (this.pushLandEffect.isValid)
		{
			global::Effect.server.Run(this.pushLandEffect.resourcePath, this, 0U, Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		}
		base.WakeUp();
	}

	// Token: 0x06002472 RID: 9330 RVA: 0x000E2B84 File Offset: 0x000E0D84
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("Kayak.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			if (this.fixedDragUpdate == null)
			{
				this.fixedDragUpdate = new global::TimeCachedValue<float>
				{
					refreshCooldown = 0.5f,
					refreshRandomRange = 0.2f,
					updateValue = new Func<float>(this.CalculateDesiredDrag)
				};
			}
			if (this.inCinematic)
			{
				if (!this.rigidBody.isKinematic)
				{
					Vector3 vector = this.rigidBody.velocity;
					vector = Vector3.MoveTowards(vector, vector.WithX(0f).WithZ(0f), Time.fixedDeltaTime);
					this.rigidBody.velocity = vector;
				}
				base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, this.cinematicWorldRotation, 180f * Time.fixedDeltaTime);
			}
			this.rigidBody.drag = this.fixedDragUpdate.Get(false);
		}
	}

	// Token: 0x06002473 RID: 9331 RVA: 0x000E2C8C File Offset: 0x000E0E8C
	public float CalculateDesiredDrag()
	{
		int num = base.NumMounted();
		if (num == 0)
		{
			return 1f;
		}
		if (num < 2)
		{
			return 0.05f;
		}
		return 0.1f;
	}

	// Token: 0x06002474 RID: 9332 RVA: 0x000E2CB8 File Offset: 0x000E0EB8
	public void BoatDecay()
	{
		global::BaseBoat.WaterVehicleDecay(this, 60f, this.timeSinceLastUsed, global::MotorRowboat.outsidedecayminutes, global::MotorRowboat.deepwaterdecayminutes, global::MotorRowboat.decaystartdelayminutes, this.preventDecayIndoors);
	}

	// Token: 0x06002475 RID: 9333 RVA: 0x000E2CE8 File Offset: 0x000E0EE8
	private void LowPriorityCheck()
	{
		this.buoyancy.LowPriorityCheck(this.AnyMounted());
	}

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x06002476 RID: 9334 RVA: 0x000E2CFC File Offset: 0x000E0EFC
	protected override bool SkipBoatForcedUpdate
	{
		get
		{
			return this.buoyancy.BuoyancyPriority == global::Buoyancy.Priority.Low;
		}
	}

	// Token: 0x06002477 RID: 9335 RVA: 0x000E2D0C File Offset: 0x000E0F0C
	public void PrepareForTutorialCinematic(Quaternion worldRotation)
	{
		this.inCinematic = true;
		this.cinematicWorldRotation = worldRotation;
	}

	// Token: 0x06002478 RID: 9336 RVA: 0x000E2D1C File Offset: 0x000E0F1C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved17) && base.ShouldDisplayPickupOption(player);
	}

	// Token: 0x06002479 RID: 9337 RVA: 0x000E2D34 File Offset: 0x000E0F34
	public bool IsPlayerHoldingPaddle(global::BasePlayer player)
	{
		return player.GetHeldEntity() != null && player.GetHeldEntity().GetItem().info == this.OarItem;
	}

	// Token: 0x0600247A RID: 9338 RVA: 0x000E2D64 File Offset: 0x000E0F64
	public Vector3 GetPaddlePoint(int index, global::Kayak.PaddleDirection direction)
	{
		index = Mathf.Clamp(index, 0, this.mountPoints.Count);
		Vector3 pos = this.mountPoints[index].pos;
		if (direction == global::Kayak.PaddleDirection.Left)
		{
			pos.x -= 1f;
		}
		else if (direction == global::Kayak.PaddleDirection.Right)
		{
			pos.x += 1f;
		}
		pos.y -= 0.2f;
		return base.transform.TransformPoint(pos);
	}

	// Token: 0x0600247B RID: 9339 RVA: 0x000E2DDC File Offset: 0x000E0FDC
	public bool IsInWater()
	{
		return base.isServer && this.buoyancy.timeOutOfWater < 0.1f;
	}

	// Token: 0x040012EA RID: 4842
	public global::ItemDefinition OarItem;

	// Token: 0x040012EB RID: 4843
	public float maxPaddleFrequency = 0.5f;

	// Token: 0x040012EC RID: 4844
	public float forwardPaddleForce = 5f;

	// Token: 0x040012ED RID: 4845
	public float multiDriverPaddleForceMultiplier = 0.75f;

	// Token: 0x040012EE RID: 4846
	public float rotatePaddleForce = 3f;

	// Token: 0x040012EF RID: 4847
	public global::GameObjectRef forwardSplashEffect;

	// Token: 0x040012F0 RID: 4848
	public global::GameObjectRef backSplashEffect;

	// Token: 0x040012F1 RID: 4849
	public ParticleSystem moveSplashEffect;

	// Token: 0x040012F2 RID: 4850
	public float animationLerpSpeed = 6f;

	// Token: 0x040012F3 RID: 4851
	[Header("Audio")]
	public global::BlendedSoundLoops waterLoops;

	// Token: 0x040012F4 RID: 4852
	public float waterSoundSpeedDivisor = 10f;

	// Token: 0x040012F5 RID: 4853
	public global::GameObjectRef pushLandEffect;

	// Token: 0x040012F6 RID: 4854
	public global::GameObjectRef pushWaterEffect;

	// Token: 0x040012F7 RID: 4855
	public global::PlayerModel.MountPoses noPaddlePose;

	// Token: 0x040012F8 RID: 4856
	public TimeSince[] playerPaddleCooldowns = new TimeSince[2];

	// Token: 0x040012F9 RID: 4857
	public global::TimeCachedValue<float> fixedDragUpdate;

	// Token: 0x040012FA RID: 4858
	public TimeSince timeSinceLastUsed;

	// Token: 0x040012FB RID: 4859
	private const float DECAY_TICK_TIME = 60f;

	// Token: 0x040012FC RID: 4860
	private Vector3 lastTravelPos;

	// Token: 0x040012FD RID: 4861
	private bool inCinematic;

	// Token: 0x040012FE RID: 4862
	private Quaternion cinematicWorldRotation;

	// Token: 0x040012FF RID: 4863
	private int lastDownhillUpdate;

	// Token: 0x04001300 RID: 4864
	private float distanceRemainder;

	// Token: 0x02000227 RID: 551
	private enum PaddleDirection
	{
		// Token: 0x04001302 RID: 4866
		Left,
		// Token: 0x04001303 RID: 4867
		Right,
		// Token: 0x04001304 RID: 4868
		LeftBack,
		// Token: 0x04001305 RID: 4869
		RightBack
	}
}
