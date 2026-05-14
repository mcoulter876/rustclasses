using System;
using UnityEngine;

// Token: 0x02000995 RID: 2453
public class AIHorseInputProvider : global::IHorseInputProvider
{
	// Token: 0x06004FD6 RID: 20438 RVA: 0x001CE7C8 File Offset: 0x001CC9C8
	public AIHorseInputProvider(global::RidableHorse horse, Transform playerTransform, float stoppingDistance)
	{
		this.horse = horse;
		this.playerTransform = playerTransform;
		this.stoppingDistance = stoppingDistance;
	}

	// Token: 0x06004FD7 RID: 20439 RVA: 0x001CE7F0 File Offset: 0x001CC9F0
	public float GetMoveInput()
	{
		Vector3 vector = this.playerTransform.position - this.horse.transform.position;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if (this.horse.GetSpeed() > 2f)
		{
			return -1f;
		}
		if (magnitude > this.stoppingDistance)
		{
			return Mathf.Clamp(this.horse.transform.InverseTransformDirection(vector.normalized).z, 0f, 1f);
		}
		return 0f;
	}

	// Token: 0x06004FD8 RID: 20440 RVA: 0x001CE884 File Offset: 0x001CCA84
	public float GetSteerInput()
	{
		Vector3 forward = this.playerTransform.position - this.horse.transform.position;
		forward.y = 0f;
		if (forward.magnitude > this.stoppingDistance - 2f)
		{
			Vector3 vector = Vector3.Cross(this.horse.transform.forward, forward.normalized);
			int num = 0;
			if (vector.y > 0.4f)
			{
				num = 1;
			}
			else if (vector.y < -0.4f)
			{
				num = -1;
			}
			Quaternion b = Quaternion.LookRotation(forward);
			float num2 = Quaternion.Angle(this.horse.transform.rotation, b);
			if (num2 > 160f && num2 < 180f)
			{
				num = -1;
			}
			if ((float)num != this.currentSteerInput && this.turnCooldownTimer <= 0f)
			{
				this.currentSteerInput = (float)num;
				this.turnCooldownTimer = this.turnChangeCooldown;
			}
		}
		else if (this.currentSteerInput != 0f && this.turnCooldownTimer <= 0f)
		{
			this.currentSteerInput = 0f;
			this.turnCooldownTimer = this.turnChangeCooldown;
		}
		if (this.turnCooldownTimer > 0f)
		{
			this.turnCooldownTimer -= Time.fixedDeltaTime;
		}
		return this.currentSteerInput;
	}

	// Token: 0x04003DA7 RID: 15783
	private Transform playerTransform;

	// Token: 0x04003DA8 RID: 15784
	private global::RidableHorse horse;

	// Token: 0x04003DA9 RID: 15785
	private float followSpeed;

	// Token: 0x04003DAA RID: 15786
	private float stoppingDistance;

	// Token: 0x04003DAB RID: 15787
	private float turnChangeCooldown = 0.3f;

	// Token: 0x04003DAC RID: 15788
	private float turnCooldownTimer;

	// Token: 0x04003DAD RID: 15789
	private float currentSteerInput;
}
