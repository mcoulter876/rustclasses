using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x02001684 RID: 5764
	public class FBasic_FreeCameraBehaviour : MonoBehaviour
	{
		// Token: 0x0600825A RID: 33370 RVA: 0x002DF0D0 File Offset: 0x002DD2D0
		private void Start()
		{
			this.speeds = Vector3.zero;
			this.ySpeed = 0f;
			this.rotation = base.transform.rotation.eulerAngles;
		}

		// Token: 0x0600825B RID: 33371 RVA: 0x002DF10C File Offset: 0x002DD30C
		private void Update()
		{
			float axis = Input.GetAxis("Vertical");
			float axis2 = Input.GetAxis("Horizontal");
			float num = axis * Time.smoothDeltaTime * this.SpeedMultiplier;
			float num2 = axis2 * Time.smoothDeltaTime * this.SpeedMultiplier;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				this.turbo = Mathf.Lerp(this.turbo, this.turboModeMultiply, Time.smoothDeltaTime * 5f);
			}
			else
			{
				this.turbo = Mathf.Lerp(this.turbo, 1f, Time.smoothDeltaTime * 5f);
			}
			num *= this.turbo;
			num2 *= this.turbo;
			if (Input.GetMouseButton(1))
			{
				this.rotation.x = this.rotation.x - Input.GetAxis("Mouse Y") * 1f * this.MouseSensitivity;
				this.rotation.y = this.rotation.y + Input.GetAxis("Mouse X") * 1f * this.MouseSensitivity;
			}
			this.speeds.z = Mathf.Lerp(this.speeds.z, num, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
			this.speeds.x = Mathf.Lerp(this.speeds.x, num2, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
			base.transform.position += base.transform.forward * this.speeds.z;
			base.transform.position += base.transform.right * this.speeds.x;
			base.transform.position += base.transform.up * this.speeds.y;
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.Euler(this.rotation), Time.smoothDeltaTime * this.RotationSmothnessValue);
			if (Input.GetKey(KeyCode.LeftControl))
			{
				this.ySpeed = Mathf.Lerp(this.ySpeed, 1f, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
			}
			else if (Input.GetButton("Jump"))
			{
				this.ySpeed = Mathf.Lerp(this.ySpeed, -1f, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
			}
			else
			{
				this.ySpeed = Mathf.Lerp(this.ySpeed, 0f, Time.smoothDeltaTime * this.AccelerationSmothnessValue);
			}
			base.transform.position += Vector3.down * this.ySpeed * this.turbo * Time.smoothDeltaTime * this.SpeedMultiplier;
		}

		// Token: 0x0600825C RID: 33372 RVA: 0x002DF3E0 File Offset: 0x002DD5E0
		public void FixedUpdate()
		{
			if (Input.GetMouseButton(1))
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				return;
			}
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}

		// Token: 0x04007BD8 RID: 31704
		[Header("> Hold right mouse button to rotate camera <")]
		[Tooltip("How fast camera should fly")]
		public float SpeedMultiplier = 10f;

		// Token: 0x04007BD9 RID: 31705
		[Tooltip("Value of acceleration smoothness")]
		public float AccelerationSmothnessValue = 10f;

		// Token: 0x04007BDA RID: 31706
		[Tooltip("Value of rotation smoothness")]
		public float RotationSmothnessValue = 10f;

		// Token: 0x04007BDB RID: 31707
		public float MouseSensitivity = 5f;

		// Token: 0x04007BDC RID: 31708
		private float turboModeMultiply = 5f;

		// Token: 0x04007BDD RID: 31709
		private Vector3 speeds;

		// Token: 0x04007BDE RID: 31710
		private float ySpeed;

		// Token: 0x04007BDF RID: 31711
		private Vector3 rotation;

		// Token: 0x04007BE0 RID: 31712
		private float turbo = 1f;
	}
}
