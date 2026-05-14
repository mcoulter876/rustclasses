using System;
using UnityEngine;

// Token: 0x0200089E RID: 2206
public class AIHelicopterAnimation : MonoBehaviour
{
	// Token: 0x06004A80 RID: 19072 RVA: 0x001B3080 File Offset: 0x001B1280
	private void Awake()
	{
		this.lastPosition = base.transform.position;
	}

	// Token: 0x06004A81 RID: 19073 RVA: 0x001B3094 File Offset: 0x001B1294
	public void UpdateAnimation()
	{
		this.UpdateForwardBackTilting();
		this.UpdateStrafeTilting();
		this.ModifyHelicopterAngles();
		this.smoothedTime = Mathf.Lerp(this.smoothedTime, Time.time, this.swaySmoothingFactor * Time.deltaTime);
	}

	// Token: 0x06004A82 RID: 19074 RVA: 0x001B30CC File Offset: 0x001B12CC
	public void UpdateLastPosition()
	{
		this.lastPosition = base.transform.position;
	}

	// Token: 0x06004A83 RID: 19075 RVA: 0x001B30E0 File Offset: 0x001B12E0
	private void UpdateForwardBackTilting()
	{
		Vector3 currentMoveDirection = this.GetCurrentMoveDirection();
		float num = Vector3.Angle(currentMoveDirection, base.transform.forward);
		float num2 = Vector3.Angle(currentMoveDirection, -base.transform.forward);
		float num3 = 1f - Mathf.Clamp01(num / this.degreeMax);
		float num4 = 1f - Mathf.Clamp01(num2 / this.degreeMax);
		float b = num3 - num4;
		this.lastForwardBackScalar = Mathf.Lerp(this.lastForwardBackScalar, b, Time.deltaTime * 2f);
	}

	// Token: 0x06004A84 RID: 19076 RVA: 0x001B3164 File Offset: 0x001B1364
	private void UpdateStrafeTilting()
	{
		Vector3 currentMoveDirection = this.GetCurrentMoveDirection();
		float num = Vector3.Angle(currentMoveDirection, base.transform.right);
		float num2 = Vector3.Angle(currentMoveDirection, -base.transform.right);
		float num3 = 1f - Mathf.Clamp01(num / this.degreeMax);
		float num4 = 1f - Mathf.Clamp01(num2 / this.degreeMax);
		float b = num3 - num4;
		this.lastStrafeScalar = Mathf.Lerp(this.lastStrafeScalar, b, Time.deltaTime * 2f);
	}

	// Token: 0x06004A85 RID: 19077 RVA: 0x001B31E8 File Offset: 0x001B13E8
	private void ModifyHelicopterAngles()
	{
		Vector3 zero = Vector3.zero;
		zero.x += this.lastForwardBackScalar * this.impactSwayAmount;
		zero.z -= this.lastStrafeScalar * this.impactSwayAmount;
		zero.x += Mathf.Sin(this.smoothedTime) * this.swayAmount;
		zero.z -= Mathf.Cos(this.smoothedTime) * this.swayAmount / 2f;
		Quaternion localRotation = Quaternion.Euler(zero.x, zero.y, zero.z);
		this._ai.helicopterBase.rotorPivot.transform.localRotation = localRotation;
	}

	// Token: 0x06004A86 RID: 19078 RVA: 0x001B32A0 File Offset: 0x001B14A0
	private Vector3 GetCurrentMoveDirection()
	{
		return (base.transform.position - this.lastPosition).normalized;
	}

	// Token: 0x0400372E RID: 14126
	public global::PatrolHelicopterAI _ai;

	// Token: 0x0400372F RID: 14127
	public float swayAmount = 1f;

	// Token: 0x04003730 RID: 14128
	public float impactSwayAmount = 1f;

	// Token: 0x04003731 RID: 14129
	public float lastStrafeScalar;

	// Token: 0x04003732 RID: 14130
	public float lastForwardBackScalar;

	// Token: 0x04003733 RID: 14131
	public float degreeMax = 90f;

	// Token: 0x04003734 RID: 14132
	public Vector3 lastPosition = Vector3.zero;

	// Token: 0x04003735 RID: 14133
	public float oldMoveSpeed;

	// Token: 0x04003736 RID: 14134
	public float smoothRateOfChange;

	// Token: 0x04003737 RID: 14135
	public float flareAmount;

	// Token: 0x04003738 RID: 14136
	public float swaySmoothingFactor = 0.1f;

	// Token: 0x04003739 RID: 14137
	private float smoothedTime;
}
