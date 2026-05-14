using System;
using UnityEngine;

// Token: 0x02000463 RID: 1123
public class FishingBobber : global::BaseCombatEntity
{
	// Token: 0x17000406 RID: 1030
	// (get) Token: 0x060038CC RID: 14540 RVA: 0x00162D68 File Offset: 0x00160F68
	// (set) Token: 0x060038CD RID: 14541 RVA: 0x00162D70 File Offset: 0x00160F70
	public float TireAmount { get; private set; }

	// Token: 0x060038CE RID: 14542 RVA: 0x00162D7C File Offset: 0x00160F7C
	public override void ServerInit()
	{
		this.myRigidBody.centerOfMass = this.centerOfMass.localPosition;
		base.ServerInit();
	}

	// Token: 0x060038CF RID: 14543 RVA: 0x00162D9C File Offset: 0x00160F9C
	public void InitialiseBobber(global::BasePlayer forPlayer, global::WaterBody forBody, Vector3 targetPos, float maxDuration)
	{
		this.initialDirection = forPlayer.eyes.HeadForward().WithY(0f);
		this.spawnPosition = base.transform.position;
		this.initialTargetPosition = targetPos;
		this.initialCastTime = 0f;
		this.initialDistance = Vector3.Distance(targetPos, forPlayer.transform.position.WithY(targetPos.y));
		base.InvokeRepeating(new Action(this.ProcessInitialCast), 0f, 0f);
		base.Invoke(new Action(this.TimeOutBobber), maxDuration);
	}

	// Token: 0x060038D0 RID: 14544 RVA: 0x00162E40 File Offset: 0x00161040
	private void ProcessInitialCast()
	{
		float num = 0.8f;
		if (this.initialCastTime > num)
		{
			base.transform.position = this.initialTargetPosition;
			base.CancelInvoke(new Action(this.ProcessInitialCast));
			return;
		}
		float t = this.initialCastTime / num;
		Vector3 vector = Vector3.Lerp(this.spawnPosition, this.initialTargetPosition, 0.5f);
		vector.y += 1.5f;
		Vector3 position = Vector3.Lerp(Vector3.Lerp(this.spawnPosition, vector, t), Vector3.Lerp(vector, this.initialTargetPosition, t), t);
		base.transform.position = position;
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x00162EE8 File Offset: 0x001610E8
	public void ServerMovementUpdate(bool inputLeft, bool inputRight, bool inputBack, ref global::BaseFishingRod.FishState state, Vector3 playerPos, global::ItemModFishable fishableModifier, float playerStrengthModifier)
	{
		Vector3 normalized = (playerPos - base.transform.position).normalized;
		Vector3 vector = Vector3.zero;
		this.bobberForcePingPong = Mathf.Clamp(Mathf.PingPong(Time.time, 2f), 0.2f, 2f);
		if (state.Contains(global::BaseFishingRod.FishState.PullingLeft))
		{
			vector = base.transform.right * (Time.deltaTime * this.HorizontalMoveSpeed * this.bobberForcePingPong * fishableModifier.MoveMultiplier * (inputRight ? 0.5f : 1f));
		}
		if (state.Contains(global::BaseFishingRod.FishState.PullingRight))
		{
			vector = -base.transform.right * (Time.deltaTime * this.HorizontalMoveSpeed * this.bobberForcePingPong * fishableModifier.MoveMultiplier * (inputLeft ? 0.5f : 1f));
		}
		if (state.Contains(global::BaseFishingRod.FishState.PullingBack))
		{
			vector += -base.transform.forward * (Time.deltaTime * this.PullAwayMoveSpeed * this.bobberForcePingPong * fishableModifier.MoveMultiplier * (inputBack ? 0.5f : 1f));
		}
		if (inputLeft || inputRight)
		{
			float num = 0.8f;
			if ((inputLeft && state == global::BaseFishingRod.FishState.PullingRight) || (inputRight && state == global::BaseFishingRod.FishState.PullingLeft))
			{
				num = 1.25f;
			}
			this.TireAmount += Time.deltaTime * num;
		}
		else
		{
			this.TireAmount -= Time.deltaTime * 0.1f;
		}
		if (inputLeft && !state.Contains(global::BaseFishingRod.FishState.PullingLeft))
		{
			vector += base.transform.right * (Time.deltaTime * this.SidewaysInputForce * playerStrengthModifier);
		}
		else if (inputRight && !state.Contains(global::BaseFishingRod.FishState.PullingRight))
		{
			vector += -base.transform.right * (Time.deltaTime * this.SidewaysInputForce * playerStrengthModifier);
		}
		if (inputBack)
		{
			float num2 = Mathx.RemapValClamped(this.TireAmount, 0f, 5f, 1f, 3f);
			vector += normalized * (this.ReelInMoveSpeed * fishableModifier.ReelInSpeedMultiplier * num2 * Time.deltaTime * playerStrengthModifier);
		}
		base.transform.LookAt(playerPos.WithY(base.transform.position.y));
		Vector3 vector2 = base.transform.position + vector;
		if (!this.IsDirectionValid(vector2, vector.magnitude, playerPos))
		{
			state = state.FlipHorizontal();
			return;
		}
		base.transform.position = vector2;
	}

	// Token: 0x060038D2 RID: 14546 RVA: 0x0016318C File Offset: 0x0016138C
	private bool IsDirectionValid(Vector3 pos, float checkLength, Vector3 playerPos)
	{
		if (Vector3.Angle((pos - playerPos).normalized.WithY(0f), this.initialDirection) > 60f)
		{
			return false;
		}
		Vector3 position = base.transform.position;
		RaycastHit raycastHit;
		return !global::GamePhysics.Trace(new Ray(position, (pos - position).normalized), 0.1f, out raycastHit, checkLength, 1084293377, QueryTriggerInteraction.UseGlobal, null);
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x00163200 File Offset: 0x00161400
	private void TimeOutBobber()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x040024A4 RID: 9380
	public Transform centerOfMass;

	// Token: 0x040024A5 RID: 9381
	public Rigidbody myRigidBody;

	// Token: 0x040024A6 RID: 9382
	public Transform lineAttachPoint;

	// Token: 0x040024A7 RID: 9383
	public Transform bobberRoot;

	// Token: 0x040024A8 RID: 9384
	public const global::BaseEntity.Flags CaughtFish = global::BaseEntity.Flags.Reserved1;

	// Token: 0x040024A9 RID: 9385
	public float HorizontalMoveSpeed = 1f;

	// Token: 0x040024AA RID: 9386
	public float PullAwayMoveSpeed = 1f;

	// Token: 0x040024AB RID: 9387
	public float SidewaysInputForce = 1f;

	// Token: 0x040024AC RID: 9388
	public float ReelInMoveSpeed = 1f;

	// Token: 0x040024AD RID: 9389
	private float bobberForcePingPong;

	// Token: 0x040024AE RID: 9390
	private Vector3 initialDirection;

	// Token: 0x040024B0 RID: 9392
	private Vector3 initialTargetPosition;

	// Token: 0x040024B1 RID: 9393
	private Vector3 spawnPosition;

	// Token: 0x040024B2 RID: 9394
	private TimeSince initialCastTime;

	// Token: 0x040024B3 RID: 9395
	private float initialDistance;
}
