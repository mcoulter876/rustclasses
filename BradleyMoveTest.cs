using System;
using UnityEngine;

// Token: 0x0200044E RID: 1102
public class BradleyMoveTest : MonoBehaviour
{
	// Token: 0x0600386A RID: 14442 RVA: 0x00161E7C File Offset: 0x0016007C
	public void Awake()
	{
		this.Initialize();
	}

	// Token: 0x0600386B RID: 14443 RVA: 0x00161E84 File Offset: 0x00160084
	public void Initialize()
	{
		this.myRigidBody.centerOfMass = this.centerOfMass.localPosition;
		this.destination = base.transform.position;
	}

	// Token: 0x0600386C RID: 14444 RVA: 0x00161EB0 File Offset: 0x001600B0
	public void SetDestination(Vector3 dest)
	{
		this.destination = dest;
	}

	// Token: 0x0600386D RID: 14445 RVA: 0x00161EBC File Offset: 0x001600BC
	public void FixedUpdate()
	{
		Vector3 velocity = this.myRigidBody.velocity;
		this.SetDestination(this.followTest.transform.position);
		float num = Vector3.Distance(base.transform.position, this.destination);
		if (num > this.stoppingDist)
		{
			Vector3 zero = Vector3.zero;
			float num2 = Vector3.Dot(zero, base.transform.right);
			float num3 = Vector3.Dot(zero, -base.transform.right);
			float num4 = Vector3.Dot(zero, base.transform.right);
			if (Vector3.Dot(zero, -base.transform.forward) > num4)
			{
				if (num2 >= num3)
				{
					this.turning = 1f;
				}
				else
				{
					this.turning = -1f;
				}
			}
			else
			{
				this.turning = num4;
			}
			this.throttle = Mathf.InverseLerp(this.stoppingDist, 30f, num);
		}
		this.throttle = Mathf.Clamp(this.throttle, -1f, 1f);
		float num5 = this.throttle;
		float num6 = this.throttle;
		if (this.turning > 0f)
		{
			num6 = -this.turning;
			num5 = this.turning;
		}
		else if (this.turning < 0f)
		{
			num5 = this.turning;
			num6 = this.turning * -1f;
		}
		this.ApplyBrakes(this.brake ? 1f : 0f);
		float num7 = this.throttle;
		num5 = Mathf.Clamp(num5 + num7, -1f, 1f);
		num6 = Mathf.Clamp(num6 + num7, -1f, 1f);
		this.AdjustFriction();
		float t = Mathf.InverseLerp(3f, 1f, velocity.magnitude * Mathf.Abs(Vector3.Dot(velocity.normalized, base.transform.forward)));
		float torqueAmount = Mathf.Lerp(this.moveForceMax, this.turnForce, t);
		this.SetMotorTorque(num5, false, torqueAmount);
		this.SetMotorTorque(num6, true, torqueAmount);
	}

	// Token: 0x0600386E RID: 14446 RVA: 0x001620C0 File Offset: 0x001602C0
	public void ApplyBrakes(float amount)
	{
		this.ApplyBrakeTorque(amount, true);
		this.ApplyBrakeTorque(amount, false);
	}

	// Token: 0x0600386F RID: 14447 RVA: 0x001620D4 File Offset: 0x001602D4
	public float GetMotorTorque(bool rightSide)
	{
		float num = 0f;
		foreach (WheelCollider wheelCollider in rightSide ? this.rightWheels : this.leftWheels)
		{
			num += wheelCollider.motorTorque;
		}
		return num / (float)this.rightWheels.Length;
	}

	// Token: 0x06003870 RID: 14448 RVA: 0x00162124 File Offset: 0x00160324
	public void SetMotorTorque(float newThrottle, bool rightSide, float torqueAmount)
	{
		newThrottle = Mathf.Clamp(newThrottle, -1f, 1f);
		float motorTorque = torqueAmount * newThrottle;
		WheelCollider[] array = rightSide ? this.rightWheels : this.leftWheels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].motorTorque = motorTorque;
		}
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x00162170 File Offset: 0x00160370
	public void ApplyBrakeTorque(float amount, bool rightSide)
	{
		WheelCollider[] array = rightSide ? this.rightWheels : this.leftWheels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].brakeTorque = this.brakeForce * amount;
		}
	}

	// Token: 0x06003872 RID: 14450 RVA: 0x001621B0 File Offset: 0x001603B0
	public void AdjustFriction()
	{
	}

	// Token: 0x04002441 RID: 9281
	public WheelCollider[] leftWheels;

	// Token: 0x04002442 RID: 9282
	public WheelCollider[] rightWheels;

	// Token: 0x04002443 RID: 9283
	public float moveForceMax = 2000f;

	// Token: 0x04002444 RID: 9284
	public float brakeForce = 100f;

	// Token: 0x04002445 RID: 9285
	public float throttle = 1f;

	// Token: 0x04002446 RID: 9286
	public float turnForce = 2000f;

	// Token: 0x04002447 RID: 9287
	public float sideStiffnessMax = 1f;

	// Token: 0x04002448 RID: 9288
	public float sideStiffnessMin = 0.5f;

	// Token: 0x04002449 RID: 9289
	public Transform centerOfMass;

	// Token: 0x0400244A RID: 9290
	public float turning;

	// Token: 0x0400244B RID: 9291
	public bool brake;

	// Token: 0x0400244C RID: 9292
	public Rigidbody myRigidBody;

	// Token: 0x0400244D RID: 9293
	public Vector3 destination;

	// Token: 0x0400244E RID: 9294
	public float stoppingDist = 5f;

	// Token: 0x0400244F RID: 9295
	public GameObject followTest;
}
