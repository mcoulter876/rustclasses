using System;
using UnityEngine;

// Token: 0x02000070 RID: 112
public class sedanAnimation : MonoBehaviour
{
	// Token: 0x06000230 RID: 560 RVA: 0x0000DE84 File Offset: 0x0000C084
	private void Start()
	{
		this.myRigidbody = base.GetComponent<Rigidbody>();
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000DE94 File Offset: 0x0000C094
	private void Update()
	{
		this.DoSteering();
		this.ApplyForceAtWheels();
		this.UpdateTireAnimation();
		this.InputPlayer();
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
	private void InputPlayer()
	{
		if (Input.GetKey(KeyCode.W))
		{
			this.gasPedal = Mathf.Clamp(this.gasPedal + Time.deltaTime * this.GasLerpTime, -100f, 100f);
			this.brakePedal = Mathf.Lerp(this.brakePedal, 0f, Time.deltaTime * this.GasLerpTime);
		}
		else if (Input.GetKey(KeyCode.S))
		{
			this.gasPedal = Mathf.Clamp(this.gasPedal - Time.deltaTime * this.GasLerpTime, -100f, 100f);
			this.brakePedal = Mathf.Lerp(this.brakePedal, 0f, Time.deltaTime * this.GasLerpTime);
		}
		else
		{
			this.gasPedal = Mathf.Lerp(this.gasPedal, 0f, Time.deltaTime * this.GasLerpTime);
			this.brakePedal = Mathf.Lerp(this.brakePedal, 100f, Time.deltaTime * this.GasLerpTime / 5f);
		}
		if (Input.GetKey(KeyCode.A))
		{
			this.steering = Mathf.Clamp(this.steering - Time.deltaTime * this.SteeringLerpTime, -60f, 60f);
			return;
		}
		if (Input.GetKey(KeyCode.D))
		{
			this.steering = Mathf.Clamp(this.steering + Time.deltaTime * this.SteeringLerpTime, -60f, 60f);
			return;
		}
		this.steering = Mathf.Lerp(this.steering, 0f, Time.deltaTime * this.SteeringLerpTime);
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000E03C File Offset: 0x0000C23C
	private void DoSteering()
	{
		this.FL_wheelCollider.steerAngle = this.steering;
		this.FR_wheelCollider.steerAngle = this.steering;
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000E060 File Offset: 0x0000C260
	private void ApplyForceAtWheels()
	{
		if (this.FL_wheelCollider.isGrounded)
		{
			this.FL_wheelCollider.motorTorque = this.gasPedal * this.motorForceConstant;
			this.FL_wheelCollider.brakeTorque = this.brakePedal * this.brakeForceConstant;
		}
		if (this.FR_wheelCollider.isGrounded)
		{
			this.FR_wheelCollider.motorTorque = this.gasPedal * this.motorForceConstant;
			this.FR_wheelCollider.brakeTorque = this.brakePedal * this.brakeForceConstant;
		}
		if (this.RL_wheelCollider.isGrounded)
		{
			this.RL_wheelCollider.motorTorque = this.gasPedal * this.motorForceConstant;
			this.RL_wheelCollider.brakeTorque = this.brakePedal * this.brakeForceConstant;
		}
		if (this.RR_wheelCollider.isGrounded)
		{
			this.RR_wheelCollider.motorTorque = this.gasPedal * this.motorForceConstant;
			this.RR_wheelCollider.brakeTorque = this.brakePedal * this.brakeForceConstant;
		}
	}

	// Token: 0x06000235 RID: 565 RVA: 0x0000E164 File Offset: 0x0000C364
	private void UpdateTireAnimation()
	{
		float num = Vector3.Dot(this.myRigidbody.velocity, this.myRigidbody.transform.forward);
		if (this.FL_wheelCollider.isGrounded)
		{
			this.FL_shock.localPosition = new Vector3(this.FL_shock.localPosition.x, this.shockRestingPosY + this.GetShockHeightDelta(this.FL_wheelCollider), this.FL_shock.localPosition.z);
			this.FL_wheel.localEulerAngles = new Vector3(this.FL_wheel.localEulerAngles.x, this.FL_wheel.localEulerAngles.y, this.FL_wheel.localEulerAngles.z - num * Time.deltaTime * this.wheelSpinConstant);
		}
		else
		{
			this.FL_shock.localPosition = Vector3.Lerp(this.FL_shock.localPosition, new Vector3(this.FL_shock.localPosition.x, this.shockRestingPosY, this.FL_shock.localPosition.z), Time.deltaTime * 2f);
		}
		if (this.FR_wheelCollider.isGrounded)
		{
			this.FR_shock.localPosition = new Vector3(this.FR_shock.localPosition.x, this.shockRestingPosY + this.GetShockHeightDelta(this.FR_wheelCollider), this.FR_shock.localPosition.z);
			this.FR_wheel.localEulerAngles = new Vector3(this.FR_wheel.localEulerAngles.x, this.FR_wheel.localEulerAngles.y, this.FR_wheel.localEulerAngles.z - num * Time.deltaTime * this.wheelSpinConstant);
		}
		else
		{
			this.FR_shock.localPosition = Vector3.Lerp(this.FR_shock.localPosition, new Vector3(this.FR_shock.localPosition.x, this.shockRestingPosY, this.FR_shock.localPosition.z), Time.deltaTime * 2f);
		}
		if (this.RL_wheelCollider.isGrounded)
		{
			this.RL_shock.localPosition = new Vector3(this.RL_shock.localPosition.x, this.shockRestingPosY + this.GetShockHeightDelta(this.RL_wheelCollider), this.RL_shock.localPosition.z);
			this.RL_wheel.localEulerAngles = new Vector3(this.RL_wheel.localEulerAngles.x, this.RL_wheel.localEulerAngles.y, this.RL_wheel.localEulerAngles.z - num * Time.deltaTime * this.wheelSpinConstant);
		}
		else
		{
			this.RL_shock.localPosition = Vector3.Lerp(this.RL_shock.localPosition, new Vector3(this.RL_shock.localPosition.x, this.shockRestingPosY, this.RL_shock.localPosition.z), Time.deltaTime * 2f);
		}
		if (this.RR_wheelCollider.isGrounded)
		{
			this.RR_shock.localPosition = new Vector3(this.RR_shock.localPosition.x, this.shockRestingPosY + this.GetShockHeightDelta(this.RR_wheelCollider), this.RR_shock.localPosition.z);
			this.RR_wheel.localEulerAngles = new Vector3(this.RR_wheel.localEulerAngles.x, this.RR_wheel.localEulerAngles.y, this.RR_wheel.localEulerAngles.z - num * Time.deltaTime * this.wheelSpinConstant);
		}
		else
		{
			this.RR_shock.localPosition = Vector3.Lerp(this.RR_shock.localPosition, new Vector3(this.RR_shock.localPosition.x, this.shockRestingPosY, this.RR_shock.localPosition.z), Time.deltaTime * 2f);
		}
		foreach (Transform transform in this.frontAxles)
		{
			transform.localEulerAngles = new Vector3(this.steering, transform.localEulerAngles.y, transform.localEulerAngles.z);
		}
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
	private float GetShockHeightDelta(WheelCollider wheel)
	{
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction"
		});
		RaycastHit raycastHit;
		Physics.Linecast(wheel.transform.position, wheel.transform.position - Vector3.up * 10f, out raycastHit, mask);
		return Mathx.RemapValClamped(raycastHit.distance, this.traceDistanceNeutralPoint - this.shockDistance, this.traceDistanceNeutralPoint + this.shockDistance, this.shockDistance * 0.75f, -0.75f * this.shockDistance);
	}

	// Token: 0x0400026A RID: 618
	public Transform[] frontAxles;

	// Token: 0x0400026B RID: 619
	public Transform FL_shock;

	// Token: 0x0400026C RID: 620
	public Transform FL_wheel;

	// Token: 0x0400026D RID: 621
	public Transform FR_shock;

	// Token: 0x0400026E RID: 622
	public Transform FR_wheel;

	// Token: 0x0400026F RID: 623
	public Transform RL_shock;

	// Token: 0x04000270 RID: 624
	public Transform RL_wheel;

	// Token: 0x04000271 RID: 625
	public Transform RR_shock;

	// Token: 0x04000272 RID: 626
	public Transform RR_wheel;

	// Token: 0x04000273 RID: 627
	public WheelCollider FL_wheelCollider;

	// Token: 0x04000274 RID: 628
	public WheelCollider FR_wheelCollider;

	// Token: 0x04000275 RID: 629
	public WheelCollider RL_wheelCollider;

	// Token: 0x04000276 RID: 630
	public WheelCollider RR_wheelCollider;

	// Token: 0x04000277 RID: 631
	public Transform steeringWheel;

	// Token: 0x04000278 RID: 632
	public float motorForceConstant = 150f;

	// Token: 0x04000279 RID: 633
	public float brakeForceConstant = 500f;

	// Token: 0x0400027A RID: 634
	public float brakePedal;

	// Token: 0x0400027B RID: 635
	public float gasPedal;

	// Token: 0x0400027C RID: 636
	public float steering;

	// Token: 0x0400027D RID: 637
	private Rigidbody myRigidbody;

	// Token: 0x0400027E RID: 638
	public float GasLerpTime = 20f;

	// Token: 0x0400027F RID: 639
	public float SteeringLerpTime = 20f;

	// Token: 0x04000280 RID: 640
	private float wheelSpinConstant = 120f;

	// Token: 0x04000281 RID: 641
	private float shockRestingPosY = -0.27f;

	// Token: 0x04000282 RID: 642
	private float shockDistance = 0.3f;

	// Token: 0x04000283 RID: 643
	private float traceDistanceNeutralPoint = 0.7f;
}
