using System;
using UnityEngine;

// Token: 0x02000448 RID: 1096
public class ch47Animator : MonoBehaviour
{
	// Token: 0x06003843 RID: 14403 RVA: 0x00160DCC File Offset: 0x0015EFCC
	private void Start()
	{
		this.EnableBlurredRotorBlades(false);
		this.animator.SetBool("rotorblade_stop", false);
	}

	// Token: 0x06003844 RID: 14404 RVA: 0x00160DE8 File Offset: 0x0015EFE8
	public void SetDropDoorOpen(bool isOpen)
	{
		this.bottomDoorOpen = isOpen;
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x00160DF4 File Offset: 0x0015EFF4
	private void Update()
	{
		this.animator.SetBool("bottomdoor", this.bottomDoorOpen);
		this.animator.SetBool("landinggear", this.landingGearDown);
		this.animator.SetBool("leftdoor", this.leftDoorOpen);
		this.animator.SetBool("rightdoor", this.rightDoorOpen);
		this.animator.SetBool("reardoor", this.rearDoorOpen);
		this.animator.SetBool("reardoor_extension", this.rearDoorExtensionOpen);
		if (this.rotorBladeSpeed >= this.blurSpeedThreshold && !this.blurredRotorBladesEnabled)
		{
			this.EnableBlurredRotorBlades(true);
		}
		else if (this.rotorBladeSpeed < this.blurSpeedThreshold && this.blurredRotorBladesEnabled)
		{
			this.EnableBlurredRotorBlades(false);
		}
		if (this.rotorBladeSpeed <= 0f)
		{
			this.animator.SetBool("rotorblade_stop", true);
			return;
		}
		this.animator.SetBool("rotorblade_stop", false);
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x00160EF4 File Offset: 0x0015F0F4
	private void LateUpdate()
	{
		float num = Time.deltaTime * this.rotorBladeSpeed * 15f;
		Vector3 localEulerAngles = this.frontRotorBlade.localEulerAngles;
		this.frontRotorBlade.localEulerAngles = new Vector3(localEulerAngles.x, localEulerAngles.y + num, localEulerAngles.z);
		localEulerAngles = this.rearRotorBlade.localEulerAngles;
		this.rearRotorBlade.localEulerAngles = new Vector3(localEulerAngles.x, localEulerAngles.y - num, localEulerAngles.z);
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x00160F74 File Offset: 0x0015F174
	private void EnableBlurredRotorBlades(bool enabled)
	{
		this.blurredRotorBladesEnabled = enabled;
		SkinnedMeshRenderer[] rotorBlades = this.blurredRotorBlades;
		for (int i = 0; i < rotorBlades.Length; i++)
		{
			rotorBlades[i].enabled = enabled;
		}
		rotorBlades = this.RotorBlades;
		for (int i = 0; i < rotorBlades.Length; i++)
		{
			rotorBlades[i].enabled = !enabled;
		}
	}

	// Token: 0x04002418 RID: 9240
	public Animator animator;

	// Token: 0x04002419 RID: 9241
	public bool bottomDoorOpen;

	// Token: 0x0400241A RID: 9242
	public bool landingGearDown;

	// Token: 0x0400241B RID: 9243
	public bool leftDoorOpen;

	// Token: 0x0400241C RID: 9244
	public bool rightDoorOpen;

	// Token: 0x0400241D RID: 9245
	public bool rearDoorOpen;

	// Token: 0x0400241E RID: 9246
	public bool rearDoorExtensionOpen;

	// Token: 0x0400241F RID: 9247
	public Transform rearRotorBlade;

	// Token: 0x04002420 RID: 9248
	public Transform frontRotorBlade;

	// Token: 0x04002421 RID: 9249
	public float rotorBladeSpeed;

	// Token: 0x04002422 RID: 9250
	public float wheelTurnSpeed;

	// Token: 0x04002423 RID: 9251
	public float wheelTurnAngle;

	// Token: 0x04002424 RID: 9252
	public SkinnedMeshRenderer[] blurredRotorBlades;

	// Token: 0x04002425 RID: 9253
	public SkinnedMeshRenderer[] RotorBlades;

	// Token: 0x04002426 RID: 9254
	private bool blurredRotorBladesEnabled;

	// Token: 0x04002427 RID: 9255
	public float blurSpeedThreshold = 100f;
}
