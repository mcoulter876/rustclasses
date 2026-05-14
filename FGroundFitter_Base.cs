using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E6 RID: 5862
	public abstract class FGroundFitter_Base : MonoBehaviour
	{
		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06008676 RID: 34422 RVA: 0x002F7990 File Offset: 0x002F5B90
		// (set) Token: 0x06008677 RID: 34423 RVA: 0x002F7998 File Offset: 0x002F5B98
		public RaycastHit LastRaycast { get; protected set; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06008678 RID: 34424 RVA: 0x002F79A4 File Offset: 0x002F5BA4
		// (set) Token: 0x06008679 RID: 34425 RVA: 0x002F79AC File Offset: 0x002F5BAC
		public Vector3 LastRaycastOrigin { get; protected set; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x0600867A RID: 34426 RVA: 0x002F79B8 File Offset: 0x002F5BB8
		// (set) Token: 0x0600867B RID: 34427 RVA: 0x002F79C0 File Offset: 0x002F5BC0
		public RaycastHit LastTransformRaycast { get; protected set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x0600867C RID: 34428 RVA: 0x002F79CC File Offset: 0x002F5BCC
		// (set) Token: 0x0600867D RID: 34429 RVA: 0x002F79D4 File Offset: 0x002F5BD4
		public Quaternion LastRotation { get; protected set; }

		// Token: 0x0600867E RID: 34430 RVA: 0x002F79E0 File Offset: 0x002F5BE0
		protected virtual void Start()
		{
			this.selfCollider = base.GetComponent<Collider>();
			if (this.TransformToRotate == null)
			{
				this.TransformToRotate = base.transform;
			}
			this.UpAxisRotation = base.transform.localEulerAngles.y;
		}

		// Token: 0x0600867F RID: 34431 RVA: 0x002F7A20 File Offset: 0x002F5C20
		protected virtual void Reset()
		{
			this.TransformToRotate = base.transform;
		}

		// Token: 0x06008680 RID: 34432 RVA: 0x002F7A30 File Offset: 0x002F5C30
		protected virtual void FitToGround()
		{
			if (this.selfCollider)
			{
				this.selfCollider.enabled = false;
			}
			RaycastHit raycastHit = default(RaycastHit);
			if (this.LookAheadRaycast != 0f)
			{
				Physics.Raycast(this.TransformToRotate.position + this.GetUpVector(this.RaycastHeightOffset) + this.TransformToRotate.forward * this.LookAheadRaycast, -this.GetUpVector(1f), out raycastHit, this.RaycastCheckRange, this.GroundLayerMask, QueryTriggerInteraction.Ignore);
			}
			this.RefreshLastRaycast();
			if (this.LastRaycast.transform)
			{
				Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, this.LastRaycast.normal);
				if (raycastHit.transform)
				{
					Quaternion b = Quaternion.FromToRotation(Vector3.up, raycastHit.normal);
					quaternion = Quaternion.Lerp(quaternion, b, this.AheadBlend);
				}
				this.helperRotation = Quaternion.Slerp(this.helperRotation, quaternion, this.deltaTime * this.FittingSpeed);
			}
			else
			{
				this.helperRotation = Quaternion.Slerp(this.helperRotation, Quaternion.identity, this.deltaTime * this.FittingSpeed);
			}
			this.RotationCalculations();
			if (this.GlueToGround && this.LastRaycast.transform)
			{
				this.TransformToRotate.position = this.LastRaycast.point + Vector3.up * this.UpOffset;
			}
			if (this.selfCollider)
			{
				this.selfCollider.enabled = true;
			}
		}

		// Token: 0x06008681 RID: 34433 RVA: 0x002F7BDC File Offset: 0x002F5DDC
		internal virtual void RotationCalculations()
		{
			Quaternion quaternion = this.helperRotation;
			quaternion = Quaternion.Euler(Mathf.Clamp(FLogicMethods.WrapAngle(quaternion.eulerAngles.x), -this.MaxForwardRotation, this.MaxForwardRotation) * (1f - this.MildForwardValue), quaternion.eulerAngles.y, Mathf.Clamp(FLogicMethods.WrapAngle(quaternion.eulerAngles.z), -this.MaxHorizontalRotation, this.MaxHorizontalRotation) * (1f - this.MildHorizontalValue));
			if (this.TotalSmoother == 0f)
			{
				this.targetRotationToApply = quaternion * Quaternion.AngleAxis(this.UpAxisRotation, Vector3.up);
			}
			else
			{
				Quaternion quaternion2 = Quaternion.AngleAxis(this.UpAxisRotation, Vector3.up);
				this.targetRotationToApply *= Quaternion.Inverse(quaternion2);
				this.targetRotationToApply = Quaternion.Slerp(this.targetRotationToApply, quaternion, this.deltaTime * Mathf.Lerp(50f, 1f, this.TotalSmoother));
				this.targetRotationToApply *= quaternion2;
			}
			if (this.ApplyRotation)
			{
				this.TransformToRotate.rotation = this.targetRotationToApply;
			}
			this.LastRotation = this.TransformToRotate.rotation;
		}

		// Token: 0x06008682 RID: 34434 RVA: 0x002F7D20 File Offset: 0x002F5F20
		internal virtual RaycastHit CastRay()
		{
			this.LastRaycastOrigin = this.GetRaycastOrigin() + this.castOffset;
			RaycastHit raycastHit;
			Physics.Raycast(this.LastRaycastOrigin, -this.GetUpVector(1f), out raycastHit, this.RaycastCheckRange + Mathf.Abs(this.UpOffset), this.GroundLayerMask, QueryTriggerInteraction.Ignore);
			if (this.ZoneCast)
			{
				Vector3 a = this.TransformToRotate.position + this.GetRotation() * this.ZoneCastOffset + this.GetUpVector(this.RaycastHeightOffset);
				Vector3 a2 = this.TransformToRotate.right * this.ZoneCastDimensions.x;
				Vector3 b = this.TransformToRotate.forward * this.ZoneCastDimensions.y;
				List<RaycastHit> list = new List<RaycastHit>();
				list.Add(raycastHit);
				int num = 0;
				float num2 = 1f;
				int num3 = 0;
				while ((float)num3 < Mathf.Lerp(4f, 24f, this.ZoneCastPrecision))
				{
					Vector3 a3 = Vector3.zero;
					if (num == 0)
					{
						a3 = a2 - b;
					}
					else if (num == 1)
					{
						a3 = a2 + b;
					}
					else if (num == 2)
					{
						a3 = -a2 + b;
					}
					else if (num == 3)
					{
						a3 = -a2 - b;
						num2 += 0.75f;
						num = -1;
					}
					RaycastHit item;
					Physics.Raycast(a + a3 / num2, -this.GetUpVector(1f) + a3 * this.ZoneCastBias + this.castOffset, out item, this.RaycastCheckRange + Mathf.Abs(this.UpOffset), this.GroundLayerMask, QueryTriggerInteraction.Ignore);
					if (item.transform)
					{
						list.Add(item);
					}
					num++;
					num3++;
				}
				Vector3 vector = Vector3.zero;
				Vector3 vector2 = Vector3.zero;
				for (int i = 0; i < list.Count; i++)
				{
					vector2 += list[i].normal;
					vector += list[i].point;
				}
				vector /= (float)list.Count;
				vector2 /= (float)list.Count;
				raycastHit.normal = vector2;
				if (!raycastHit.transform)
				{
					raycastHit.point = new Vector3(vector.x, this.TransformToRotate.position.y, vector.z);
				}
			}
			return raycastHit;
		}

		// Token: 0x06008683 RID: 34435 RVA: 0x002F7FD4 File Offset: 0x002F61D4
		internal Vector3 GetRaycastOrigin()
		{
			return this.TransformToRotate.position + this.GetUpVector(1f) * this.RaycastHeightOffset;
		}

		// Token: 0x06008684 RID: 34436 RVA: 0x002F7FFC File Offset: 0x002F61FC
		protected virtual Quaternion GetRotation()
		{
			return this.TransformToRotate.rotation;
		}

		// Token: 0x06008685 RID: 34437 RVA: 0x002F800C File Offset: 0x002F620C
		protected virtual Vector3 GetUpVector(float mulRange = 1f)
		{
			if (this.RelativeLookUp)
			{
				return Vector3.Lerp(this.WorldUp, this.TransformToRotate.TransformDirection(Vector3.up).normalized, this.RelativeLookUpBias) * mulRange;
			}
			return this.WorldUp * mulRange;
		}

		// Token: 0x06008686 RID: 34438 RVA: 0x002F8060 File Offset: 0x002F6260
		internal void RotateBack(float speed = 5f)
		{
			if (speed <= 0f)
			{
				return;
			}
			this.helperRotation = Quaternion.Slerp(this.helperRotation, Quaternion.identity, this.deltaTime * speed);
		}

		// Token: 0x06008687 RID: 34439 RVA: 0x002F808C File Offset: 0x002F628C
		internal void RefreshLastRaycast()
		{
			this.LastRaycast = this.CastRay();
			if (this.LastRaycast.transform)
			{
				this.LastTransformRaycast = this.LastRaycast;
			}
		}

		// Token: 0x06008688 RID: 34440 RVA: 0x002F80C8 File Offset: 0x002F62C8
		internal void BackRaycast()
		{
			this.LastRaycast = this.LastTransformRaycast;
		}

		// Token: 0x04007FD1 RID: 32721
		[Header("> Main Variables <", order = 0)]
		[Space(4f, order = 1)]
		[Tooltip("How quick rotation should be corrected to target")]
		[Range(1f, 30f)]
		public float FittingSpeed = 6f;

		// Token: 0x04007FD2 RID: 32722
		[Tooltip("Smoothing whole rotation motion")]
		[Range(0f, 1f)]
		public float TotalSmoother;

		// Token: 0x04007FD3 RID: 32723
		[Space(3f)]
		[Tooltip("Transform which will be rotated by script, usually it can be the same transform as component's")]
		[HideInInspector]
		public Transform TransformToRotate;

		// Token: 0x04007FD4 RID: 32724
		[Tooltip("If you want this script only to change your object's rotation and do nothing with position, untoggle this")]
		[Space(3f)]
		public bool GlueToGround;

		// Token: 0x04007FD5 RID: 32725
		[Header("> Tweaking Settings <", order = 0)]
		[Space(4f, order = 1)]
		[Range(0f, 1f)]
		[Tooltip("If forward/pitch rotation value should go in lighter value than real normal hit direction")]
		public float MildForwardValue;

		// Token: 0x04007FD6 RID: 32726
		[Tooltip("Maximum rotation angle in rotation of x/pitch axis, so rotating forward - degrees value of maximum rotation")]
		[Range(0f, 90f)]
		public float MaxForwardRotation = 90f;

		// Token: 0x04007FD7 RID: 32727
		[Space(5f)]
		[Range(0f, 1f)]
		[Tooltip("If side rotation value/roll should go in lighter value than real normal hit direction")]
		public float MildHorizontalValue;

		// Token: 0x04007FD8 RID: 32728
		[Range(0f, 90f)]
		[Tooltip("Max roll rotation. If rotation should work on also on x axis - good for spiders, can look wrong on quadropeds etc.")]
		public float MaxHorizontalRotation = 90f;

		// Token: 0x04007FD9 RID: 32729
		[Header("> Advanced settings <", order = 0)]
		[Space(4f, order = 1)]
		[Tooltip("We should cast raycast from position little higher than foots of your game object")]
		public float RaycastHeightOffset = 0.5f;

		// Token: 0x04007FDA RID: 32730
		[Tooltip("How far ray should cast to check if ground is under feet")]
		public float RaycastCheckRange = 5f;

		// Token: 0x04007FDB RID: 32731
		[Tooltip("If value is not equal 0 there will be casted second ray in front or back of gameObject")]
		public float LookAheadRaycast;

		// Token: 0x04007FDC RID: 32732
		[Tooltip("Blending with predicted forward raycast rotation")]
		public float AheadBlend = 0.5f;

		// Token: 0x04007FDD RID: 32733
		[Tooltip("Offset over ground")]
		[HideInInspector]
		public float UpOffset;

		// Token: 0x04007FDE RID: 32734
		[Tooltip("What collision layers should be included by algorithm")]
		[Space(8f)]
		public LayerMask GroundLayerMask = 1;

		// Token: 0x04007FDF RID: 32735
		[Tooltip("When casting down vector should adjust with transform's rotation")]
		public bool RelativeLookUp;

		// Token: 0x04007FE0 RID: 32736
		[Range(0f, 1f)]
		public float RelativeLookUpBias;

		// Token: 0x04007FE1 RID: 32737
		internal Vector3 WorldUp = Vector3.up;

		// Token: 0x04007FE2 RID: 32738
		[Tooltip("Casting more raycsts under object to detect ground more precisely, then we use average from all casts to set new rotation")]
		[Space(8f)]
		public bool ZoneCast;

		// Token: 0x04007FE3 RID: 32739
		public Vector2 ZoneCastDimensions = new Vector2(0.3f, 0.5f);

		// Token: 0x04007FE4 RID: 32740
		public Vector3 ZoneCastOffset = Vector3.zero;

		// Token: 0x04007FE5 RID: 32741
		[Range(0f, 10f)]
		public float ZoneCastBias;

		// Token: 0x04007FE6 RID: 32742
		[Range(0f, 1f)]
		[Tooltip("More precision = more raycasts = lower performance")]
		public float ZoneCastPrecision = 0.25f;

		// Token: 0x04007FEB RID: 32747
		[NonSerialized]
		public float UpAxisRotation;

		// Token: 0x04007FEC RID: 32748
		protected Quaternion helperRotation = Quaternion.identity;

		// Token: 0x04007FED RID: 32749
		protected Collider selfCollider;

		// Token: 0x04007FEE RID: 32750
		protected Vector3 castOffset = Vector3.zero;

		// Token: 0x04007FEF RID: 32751
		protected float deltaTime;

		// Token: 0x04007FF0 RID: 32752
		internal bool ApplyRotation = true;

		// Token: 0x04007FF1 RID: 32753
		internal Quaternion targetRotationToApply = Quaternion.identity;
	}
}
