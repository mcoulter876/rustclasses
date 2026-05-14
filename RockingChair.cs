using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020003CA RID: 970
public class RockingChair : global::BaseChair
{
	// Token: 0x06003605 RID: 13829 RVA: 0x00155F3C File Offset: 0x0015413C
	public override void ServerInit()
	{
		base.ServerInit();
		this.SaveBaseLocalPos();
		this.ResetChair();
	}

	// Token: 0x06003606 RID: 13830 RVA: 0x00155F50 File Offset: 0x00154150
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.Invoke(new Action(this.SaveBaseLocalPos), 0f);
	}

	// Token: 0x06003607 RID: 13831 RVA: 0x00155F6C File Offset: 0x0015416C
	private void SaveBaseLocalPos()
	{
		this.initLocalRot = base.transform.localRotation.eulerAngles;
		this.initLocalY = base.transform.localPosition.y;
		this.max = Quaternion.Euler(this.initLocalRot) * Quaternion.AngleAxis(this.MaxRockingAngle, Vector3.right);
		this.min = Quaternion.Euler(this.initLocalRot) * Quaternion.AngleAxis(-this.MaxRockingAngle, Vector3.right);
	}

	// Token: 0x06003608 RID: 13832 RVA: 0x00155FF8 File Offset: 0x001541F8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.rockingChair = Pool.Get<ProtoBuf.RockingChair>();
		info.msg.rockingChair.initEuler = this.initLocalRot;
		info.msg.rockingChair.initY = this.initLocalY;
	}

	// Token: 0x06003609 RID: 13833 RVA: 0x00156048 File Offset: 0x00154248
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.rockingChair != null && base.isServer)
		{
			this.initLocalRot = info.msg.rockingChair.initEuler;
			base.transform.localRotation = Quaternion.Euler(this.initLocalRot);
			this.initLocalY = info.msg.rockingChair.initY;
			if (this.initLocalY == 0f)
			{
				this.initLocalY = base.transform.localPosition.y;
			}
		}
	}

	// Token: 0x0600360A RID: 13834 RVA: 0x001560D8 File Offset: 0x001542D8
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		float timeSinceLastTick = player.timeSinceLastTick;
		Vector2 inputVector = this.GetInputVector(inputState);
		this.CalculateVelocity(inputVector);
		bool flag = !Mathf.Approximately(inputVector.y, 0f);
		if (flag)
		{
			this.timeSinceInput = 0f;
			this.sineTime = 0f;
		}
		else if (this.timeSinceInput > this.timeUntilStartSine)
		{
			this.angle = Mathf.Lerp(-this.MaxRockingAngle, this.MaxRockingAngle, this.t);
		}
		this.sineTime += player.timeSinceLastTick * 180f;
		this.PreventClipping(flag);
		this.ApplyVelocity(timeSinceLastTick, flag);
	}

	// Token: 0x0600360B RID: 13835 RVA: 0x00156188 File Offset: 0x00154388
	public override void OnWeaponFired(global::BaseProjectile weapon)
	{
		if (weapon == null)
		{
			return;
		}
		if (weapon.recoil != null)
		{
			this.velocity += weapon.recoil.recoilPitchMax * this.WeaponFireImpact;
		}
		this.timeSinceInput = 0f;
		this.sineTime = 0f;
	}

	// Token: 0x0600360C RID: 13836 RVA: 0x001561E8 File Offset: 0x001543E8
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		this.ResetChair();
	}

	// Token: 0x0600360D RID: 13837 RVA: 0x001561F8 File Offset: 0x001543F8
	private void PreventClipping(bool hasInput)
	{
		float y = this.initLocalY + 0.06f;
		float num = Mathx.RemapValClamped(Mathf.Abs(this.angle), 0f, this.MaxRockingAngle, 0f, 1f);
		if (num > 0.7f)
		{
			base.transform.localPosition = Mathx.Lerp(new Vector3(base.transform.localPosition.x, this.initLocalY, base.transform.localPosition.z), new Vector3(base.transform.localPosition.x, y, base.transform.localPosition.z), 1.5f, num);
			return;
		}
		base.transform.localPosition = Mathx.Lerp(base.transform.localPosition, new Vector3(base.transform.localPosition.x, this.initLocalY, base.transform.localPosition.z), 1.5f, Time.deltaTime);
	}

	// Token: 0x0600360E RID: 13838 RVA: 0x001562F8 File Offset: 0x001544F8
	private void CalculateVelocity(Vector2 currentInput)
	{
		this.velocity += currentInput.y * this.Acceleration;
		this.velocity = Mathf.Clamp(this.velocity, -this.MaxRockVelocity, this.MaxRockVelocity);
		this.oppositePotentialVelocity = -this.velocity * this.AppliedVelocity;
		int signZero = Mathx.GetSignZero(currentInput.y, true);
		int signZero2 = Mathx.GetSignZero(this.velocity, true);
		if (this.ApplyVelocityBetweenSwings && Mathf.Abs(this.velocity) > 0.3f && Mathx.HasSignFlipped(signZero, signZero2))
		{
			this.velocity += this.oppositePotentialVelocity;
		}
	}

	// Token: 0x0600360F RID: 13839 RVA: 0x001563A4 File Offset: 0x001545A4
	private void ApplyVelocity(float delta, bool hasInput)
	{
		this.t = Mathf.Sin(this.sineTime * 0.017453292f);
		this.t = Mathx.RemapValClamped(this.t, -1f, 1f, 0f, 1f);
		this.t = this.EaseOutCubicOvershoot(this.t, 0.2f);
		this.t = Mathf.Lerp(this.t, 0.5f, Mathf.Clamp01(this.timeSinceInput / 10f));
		this.angle += this.velocity;
		this.angle = Mathf.Clamp(this.angle, -this.MaxRockingAngle, this.MaxRockingAngle);
		Quaternion a = Quaternion.Euler(this.initLocalRot) * Quaternion.AngleAxis(this.angle, Vector3.right);
		Quaternion b = Quaternion.Slerp(this.min, this.max, this.t);
		float num = (float)((!hasInput && this.timeSinceInput > this.timeUntilStartSine) ? 1 : 0);
		Quaternion b2 = Quaternion.Slerp(a, b, num);
		base.transform.localRotation = Quaternion.Slerp(base.transform.localRotation, b2, delta * 3f);
	}

	// Token: 0x06003610 RID: 13840 RVA: 0x001564E0 File Offset: 0x001546E0
	private void ResetChair()
	{
		base.transform.localRotation = Quaternion.Euler(this.initLocalRot);
		base.transform.localPosition = new Vector3(base.transform.localPosition.x, this.initLocalY, base.transform.localPosition.z);
	}

	// Token: 0x06003611 RID: 13841 RVA: 0x0015653C File Offset: 0x0015473C
	private Vector2 GetInputVector(global::InputState inputState)
	{
		bool leftDown = false;
		bool rightDown = false;
		bool forwardDown = inputState.IsDown(global::BUTTON.FORWARD);
		bool backDown = inputState.IsDown(global::BUTTON.BACKWARD);
		return global::RockingChair.ProcessInputVector(leftDown, rightDown, forwardDown, backDown);
	}

	// Token: 0x06003612 RID: 13842 RVA: 0x00156564 File Offset: 0x00154764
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

	// Token: 0x06003613 RID: 13843 RVA: 0x001565D0 File Offset: 0x001547D0
	private float EaseOutCubic(float value)
	{
		return 1f - Mathf.Pow(1f - Mathf.Clamp01(value), 3f);
	}

	// Token: 0x06003614 RID: 13844 RVA: 0x001565F0 File Offset: 0x001547F0
	private float EaseOutCubicOvershoot(float value, float overshoot)
	{
		return 1f - Mathf.Pow(1f - Mathf.Clamp01(value), 3f) * (1f + overshoot * (Mathf.Clamp01(value) - 1f));
	}

	// Token: 0x04002181 RID: 8577
	[Header("Rocking Settings")]
	public float Acceleration = 0.8f;

	// Token: 0x04002182 RID: 8578
	public float MaxRockingAngle = 9f;

	// Token: 0x04002183 RID: 8579
	public float MaxRockVelocity = 4f;

	// Token: 0x04002184 RID: 8580
	[Tooltip("Preserve and apply some existing velocity when swinging back and forth.")]
	public bool ApplyVelocityBetweenSwings = true;

	// Token: 0x04002185 RID: 8581
	[Range(0f, 2f)]
	public float AppliedVelocity = 1f;

	// Token: 0x04002186 RID: 8582
	[Range(0f, 2f)]
	public float WeaponFireImpact = 3f;

	// Token: 0x04002187 RID: 8583
	[Header("Audio")]
	public global::SoundDefinition creakForwardSoundDef;

	// Token: 0x04002188 RID: 8584
	public global::SoundDefinition creakBackwardSoundDef;

	// Token: 0x04002189 RID: 8585
	public float creakForwardAngle = 0.1f;

	// Token: 0x0400218A RID: 8586
	public float creakBackwardAngle = -0.1f;

	// Token: 0x0400218B RID: 8587
	public float creakVelocityThreshold = 0.02f;

	// Token: 0x0400218C RID: 8588
	public AnimationCurve creakGainCurve;

	// Token: 0x0400218D RID: 8589
	private float initLocalY;

	// Token: 0x0400218E RID: 8590
	private Vector3 initLocalRot;

	// Token: 0x0400218F RID: 8591
	private float velocity;

	// Token: 0x04002190 RID: 8592
	private float oppositePotentialVelocity;

	// Token: 0x04002191 RID: 8593
	private TimeSince timeSinceInput;

	// Token: 0x04002192 RID: 8594
	private float sineTime;

	// Token: 0x04002193 RID: 8595
	private float timeUntilStartSine = 0.4f;

	// Token: 0x04002194 RID: 8596
	private float t;

	// Token: 0x04002195 RID: 8597
	private float angle;

	// Token: 0x04002196 RID: 8598
	private Quaternion max;

	// Token: 0x04002197 RID: 8599
	private Quaternion min;
}
