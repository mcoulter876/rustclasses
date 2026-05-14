using System;
using FIMSpace.Basics;
using UnityEngine;

namespace FIMSpace.GroundFitter
{
	// Token: 0x020016E0 RID: 5856
	public class FGroundFitter_Demo_Patrolling : MonoBehaviour
	{
		// Token: 0x06008649 RID: 34377 RVA: 0x002F6300 File Offset: 0x002F4500
		private void Start()
		{
			this.fitter = base.GetComponent<FGroundFitter>();
			this.animator = base.GetComponentInChildren<Animator>();
			this.timer = UnityEngine.Random.Range(1f, 5f);
			if (base.name.Contains("Fpider"))
			{
				this.bodyTransform = base.transform.GetChild(0).Find("BSkeleton").GetChild(0).Find("Body_Shield");
			}
			base.transform.rotation = Quaternion.Euler(0f, UnityEngine.Random.Range(-180f, 180f), 0f);
			this.fitter.UpAxisRotation = base.transform.rotation.eulerAngles.y;
			this.onDestination = true;
			base.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.5f, 1f);
			this.clips = new FIMSpace.Basics.FAnimationClips(this.animator);
			this.clips.AddClip("Idle", false);
			this.clips.AddClip("Move", false);
		}

		// Token: 0x0600864A RID: 34378 RVA: 0x002F6424 File Offset: 0x002F4624
		private void Update()
		{
			if (this.onDestination)
			{
				this.timer -= Time.deltaTime;
				if (this.timer < 0f)
				{
					this.ChooseNewDestination();
				}
				this.bodyRotateSpeed = Mathf.Lerp(this.bodyRotateSpeed, 50f, Time.deltaTime * 2f);
			}
			else
			{
				if (this.fitter.LastRaycast.transform)
				{
					base.transform.position = this.fitter.LastRaycast.point;
				}
				base.transform.position += base.transform.forward * this.speed * Time.deltaTime;
				if (Vector3.Distance(base.transform.position, this.targetPoint) < 2f)
				{
					this.ReachDestination();
				}
				Quaternion quaternion = Quaternion.LookRotation(this.targetPoint - base.transform.position);
				this.fitter.UpAxisRotation = Mathf.LerpAngle(this.fitter.UpAxisRotation, quaternion.eulerAngles.y, Time.deltaTime * 7f);
				this.bodyRotateSpeed = Mathf.Lerp(this.bodyRotateSpeed, -250f, Time.deltaTime * 3f);
			}
			if (this.bodyTransform)
			{
				this.bodyTransform.Rotate(0f, 0f, Time.deltaTime * this.bodyRotateSpeed);
			}
		}

		// Token: 0x0600864B RID: 34379 RVA: 0x002F65B4 File Offset: 0x002F47B4
		private void ChooseNewDestination()
		{
			this.targetPoint = new Vector3(UnityEngine.Random.Range(this.MovementRandomPointRange.x, this.MovementRandomPointRange.y), 0f, UnityEngine.Random.Range(this.MovementRandomPointRange.z, this.MovementRandomPointRange.w));
			RaycastHit raycastHit;
			Physics.Raycast(this.targetPoint + Vector3.up * 1000f, Vector3.down, out raycastHit, float.PositiveInfinity, this.fitter.GroundLayerMask, QueryTriggerInteraction.Ignore);
			if (raycastHit.transform)
			{
				this.targetPoint = raycastHit.point;
			}
			this.animator.CrossFadeInFixedTime(this.clips["Move"], 0.25f);
			this.onDestination = false;
		}

		// Token: 0x0600864C RID: 34380 RVA: 0x002F6688 File Offset: 0x002F4888
		private void ReachDestination()
		{
			this.timer = UnityEngine.Random.Range(1f, 5f);
			this.onDestination = true;
			this.animator.CrossFadeInFixedTime(this.clips["Idle"], 0.15f);
		}

		// Token: 0x04007F96 RID: 32662
		public Vector4 MovementRandomPointRange = new Vector4(25f, -25f, 25f, -25f);

		// Token: 0x04007F97 RID: 32663
		public float speed = 1f;

		// Token: 0x04007F98 RID: 32664
		private Transform bodyTransform;

		// Token: 0x04007F99 RID: 32665
		private float bodyRotateSpeed = 5f;

		// Token: 0x04007F9A RID: 32666
		private Animator animator;

		// Token: 0x04007F9B RID: 32667
		private FGroundFitter fitter;

		// Token: 0x04007F9C RID: 32668
		private float timer;

		// Token: 0x04007F9D RID: 32669
		private Vector3 targetPoint;

		// Token: 0x04007F9E RID: 32670
		private bool onDestination;

		// Token: 0x04007F9F RID: 32671
		private FIMSpace.Basics.FAnimationClips clips;
	}
}
