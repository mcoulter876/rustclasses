using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x02001685 RID: 5765
	[DefaultExecutionOrder(1000)]
	public class FBasic_TPPCameraBehaviour : MonoBehaviour
	{
		// Token: 0x0600825E RID: 33374 RVA: 0x002DF45C File Offset: 0x002DD65C
		private void Start()
		{
			this.targetDistance = (this.DistanceRanges.x + this.DistanceRanges.y) / 2f;
			this.animatedDistance = this.DistanceRanges.y;
			this.targetSphericRotation = new Vector2(base.transform.eulerAngles.y, base.transform.eulerAngles.x);
			this.animatedSphericRotation = this.targetSphericRotation;
		}

		// Token: 0x0600825F RID: 33375 RVA: 0x002DF4D4 File Offset: 0x002DD6D4
		private void UpdateMethods()
		{
			this.InputCalculations();
			this.ZoomCalculations();
			this.FollowCalculations();
			this.RaycastCalculations();
			this.SwitchCalculations();
		}

		// Token: 0x06008260 RID: 33376 RVA: 0x002DF4F4 File Offset: 0x002DD6F4
		private void LateUpdate()
		{
			if (this.UpdateClock != EFUpdateClock.LateUpdate)
			{
				return;
			}
			this.UpdateMethods();
		}

		// Token: 0x06008261 RID: 33377 RVA: 0x002DF508 File Offset: 0x002DD708
		private void Update()
		{
			if (Input.GetMouseButtonDown(1) && Cursor.lockState != CursorLockMode.Locked)
			{
				this.HelperSwitchCursor();
			}
			if ((Input.GetKey(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Tab)) && Cursor.lockState == CursorLockMode.Locked)
			{
				this.HelperSwitchCursor();
			}
			if (this.UpdateClock != EFUpdateClock.Update)
			{
				return;
			}
			this.UpdateMethods();
		}

		// Token: 0x06008262 RID: 33378 RVA: 0x002DF55C File Offset: 0x002DD75C
		private void FixedUpdate()
		{
			if (this.UpdateClock != EFUpdateClock.FixedUpdate)
			{
				return;
			}
			this.UpdateMethods();
		}

		// Token: 0x06008263 RID: 33379 RVA: 0x002DF570 File Offset: 0x002DD770
		private void InputCalculations()
		{
			this.targetDistance -= Input.GetAxis("Mouse ScrollWheel") * 5f;
			if (!this.rotateCamera)
			{
				return;
			}
			if (Cursor.lockState == CursorLockMode.Locked)
			{
				this.targetSphericRotation.x = this.targetSphericRotation.x + Input.GetAxis("Mouse X") * this.RotationSensitivity;
				this.targetSphericRotation.y = this.targetSphericRotation.y - Input.GetAxis("Mouse Y") * this.RotationSensitivity;
			}
		}

		// Token: 0x06008264 RID: 33380 RVA: 0x002DF5EC File Offset: 0x002DD7EC
		private void ZoomCalculations()
		{
			if (!this.sightObstacleHit.transform)
			{
				this.targetDistance = Mathf.Clamp(this.targetDistance, this.DistanceRanges.x, this.DistanceRanges.y);
			}
			this.animatedDistance = Mathf.Lerp(this.animatedDistance, this.targetDistance, Time.deltaTime * 8f);
		}

		// Token: 0x06008265 RID: 33381 RVA: 0x002DF654 File Offset: 0x002DD854
		private void FollowCalculations()
		{
			this.targetSphericRotation.y = this.HelperClampAngle(this.targetSphericRotation.y, this.RotationRanges.x, this.RotationRanges.y);
			if (this.RotationSpeed < 1f)
			{
				this.animatedSphericRotation = new Vector2(Mathf.LerpAngle(this.animatedSphericRotation.x, this.targetSphericRotation.x, Time.deltaTime * 30f * this.RotationSpeed), Mathf.LerpAngle(this.animatedSphericRotation.y, this.targetSphericRotation.y, Time.deltaTime * 30f * this.RotationSpeed));
			}
			else
			{
				this.animatedSphericRotation = this.targetSphericRotation;
			}
			Quaternion rotation = Quaternion.Euler(this.animatedSphericRotation.y, this.animatedSphericRotation.x, 0f);
			base.transform.rotation = rotation;
			Vector3 b = this.ToFollow.transform.position + this.FollowingOffset;
			if (this.HardFollowValue < 1f)
			{
				float num = Mathf.Lerp(0.5f, 40f, this.HardFollowValue);
				b = Vector3.Lerp(this.targetPosition, b, Time.deltaTime * num);
			}
			this.targetPosition = b;
		}

		// Token: 0x06008266 RID: 33382 RVA: 0x002DF79C File Offset: 0x002DD99C
		private void RaycastCalculations()
		{
			Vector3 origin = this.ToFollow.transform.position + this.FollowingOffset + base.transform.TransformVector(this.FollowingOffsetDirection);
			Quaternion rotation = Quaternion.Euler(this.targetSphericRotation.y, this.targetSphericRotation.x, 0f);
			Ray ray = new Ray(origin, rotation * -Vector3.forward);
			if (Physics.Raycast(ray, out this.sightObstacleHit, this.targetDistance + this.CollisionOffset, this.SightLayerMask, QueryTriggerInteraction.Ignore))
			{
				base.transform.position = this.sightObstacleHit.point - ray.direction * this.CollisionOffset;
				return;
			}
			Vector3 b = base.transform.rotation * -Vector3.forward * this.animatedDistance;
			base.transform.position = this.targetPosition + b + base.transform.TransformVector(this.FollowingOffsetDirection);
		}

		// Token: 0x06008267 RID: 33383 RVA: 0x002DF8BC File Offset: 0x002DDABC
		private void SwitchCalculations()
		{
			if (this.LockCursor && Input.GetKeyDown(KeyCode.Tab))
			{
				this.HelperSwitchCursor();
				if (Cursor.visible)
				{
					this.rotateCamera = false;
					return;
				}
				this.rotateCamera = true;
			}
		}

		// Token: 0x06008268 RID: 33384 RVA: 0x002DF8EC File Offset: 0x002DDAEC
		private float HelperClampAngle(float angle, float min, float max)
		{
			if (angle < -360f)
			{
				angle += 360f;
			}
			if (angle > 360f)
			{
				angle -= 360f;
			}
			return Mathf.Clamp(angle, min, max);
		}

		// Token: 0x06008269 RID: 33385 RVA: 0x002DF918 File Offset: 0x002DDB18
		private void HelperSwitchCursor()
		{
			if (Cursor.visible)
			{
				if (Application.isFocused)
				{
					Cursor.lockState = CursorLockMode.Locked;
					Cursor.visible = false;
					return;
				}
			}
			else
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}

		// Token: 0x04007BE1 RID: 31713
		[Header("Transform to be followed by camera")]
		public Transform ToFollow;

		// Token: 0x04007BE2 RID: 31714
		[Header("Offset in position in reference to target transform (focus point)")]
		public Vector3 FollowingOffset = new Vector3(0f, 1.5f, 0f);

		// Token: 0x04007BE3 RID: 31715
		[Header("Offset in position in reference to camera orientation")]
		public Vector3 FollowingOffsetDirection = new Vector3(0f, 0f, 0f);

		// Token: 0x04007BE4 RID: 31716
		[Header("Clamp values for zoom of camera")]
		public Vector2 DistanceRanges = new Vector2(5f, 10f);

		// Token: 0x04007BE5 RID: 31717
		private float targetDistance;

		// Token: 0x04007BE6 RID: 31718
		private float animatedDistance;

		// Token: 0x04007BE7 RID: 31719
		public Vector2 RotationRanges = new Vector2(-5f, 60f);

		// Token: 0x04007BE8 RID: 31720
		private Vector2 targetSphericRotation = new Vector2(0f, 0f);

		// Token: 0x04007BE9 RID: 31721
		private Vector2 animatedSphericRotation = new Vector2(0f, 0f);

		// Token: 0x04007BEA RID: 31722
		[Tooltip("Sensitivity value for rotating camera around following object")]
		[Space(10f)]
		public float RotationSensitivity = 10f;

		// Token: 0x04007BEB RID: 31723
		[Range(0.1f, 1f)]
		[Header("If you want camera rotation to be smooth")]
		public float RotationSpeed = 1f;

		// Token: 0x04007BEC RID: 31724
		[Range(0f, 1f)]
		[Header("If you want camera to follow target with some smoothness")]
		public float HardFollowValue = 1f;

		// Token: 0x04007BED RID: 31725
		[Header("If you want to hold cursor (cursor switch on TAB)")]
		public bool LockCursor = true;

		// Token: 0x04007BEE RID: 31726
		private bool rotateCamera = true;

		// Token: 0x04007BEF RID: 31727
		private RaycastHit sightObstacleHit;

		// Token: 0x04007BF0 RID: 31728
		[Header("Layer mask to check obstacles in sight ray")]
		public LayerMask SightLayerMask;

		// Token: 0x04007BF1 RID: 31729
		private Vector3 targetPosition;

		// Token: 0x04007BF2 RID: 31730
		[Header("How far forward raycast should check collision for camera")]
		public float CollisionOffset = 1f;

		// Token: 0x04007BF3 RID: 31731
		public EFUpdateClock UpdateClock;
	}
}
