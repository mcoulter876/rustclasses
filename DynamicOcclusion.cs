using System;
using UnityEngine;

namespace VLB
{
	// Token: 0x02001391 RID: 5009
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[RequireComponent(typeof(VolumetricLightBeam))]
	[HelpURL("http://saladgamer.com/vlb-doc/comp-dynocclusion/")]
	public class DynamicOcclusion : MonoBehaviour
	{
		// Token: 0x06007329 RID: 29481 RVA: 0x0028B1A8 File Offset: 0x002893A8
		private void OnValidate()
		{
			this.minOccluderArea = Mathf.Max(this.minOccluderArea, 0f);
			this.waitFrameCount = Mathf.Clamp(this.waitFrameCount, 1, 60);
		}

		// Token: 0x0600732A RID: 29482 RVA: 0x0028B1D4 File Offset: 0x002893D4
		private void OnEnable()
		{
			this.m_Master = base.GetComponent<VolumetricLightBeam>();
			Debug.Assert(this.m_Master);
		}

		// Token: 0x0600732B RID: 29483 RVA: 0x0028B1F4 File Offset: 0x002893F4
		private void OnDisable()
		{
			this.SetHitNull();
		}

		// Token: 0x0600732C RID: 29484 RVA: 0x0028B1FC File Offset: 0x002893FC
		private void Start()
		{
			if (Application.isPlaying)
			{
				TriggerZone component = base.GetComponent<TriggerZone>();
				if (component)
				{
					this.m_RangeMultiplier = Mathf.Max(1f, component.rangeMultiplier);
				}
			}
		}

		// Token: 0x0600732D RID: 29485 RVA: 0x0028B238 File Offset: 0x00289438
		private void LateUpdate()
		{
			if (this.m_FrameCountToWait <= 0)
			{
				this.ProcessRaycasts();
				this.m_FrameCountToWait = this.waitFrameCount;
			}
			this.m_FrameCountToWait--;
		}

		// Token: 0x0600732E RID: 29486 RVA: 0x0028B264 File Offset: 0x00289464
		private Vector3 GetRandomVectorAround(Vector3 direction, float angleDiff)
		{
			float num = angleDiff * 0.5f;
			return Quaternion.Euler(UnityEngine.Random.Range(-num, num), UnityEngine.Random.Range(-num, num), UnityEngine.Random.Range(-num, num)) * direction;
		}

		// Token: 0x0600732F RID: 29487 RVA: 0x0028B29C File Offset: 0x0028949C
		private RaycastHit GetBestHit(Vector3 rayPos, Vector3 rayDir)
		{
			RaycastHit[] array = Physics.RaycastAll(rayPos, rayDir, this.m_Master.fadeEnd * this.m_RangeMultiplier, this.layerMask.value);
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].collider.isTrigger && array[i].collider.bounds.GetMaxArea2D() >= this.minOccluderArea && array[i].distance < num2)
				{
					num2 = array[i].distance;
					num = i;
				}
			}
			if (num != -1)
			{
				return array[num];
			}
			return default(RaycastHit);
		}

		// Token: 0x06007330 RID: 29488 RVA: 0x0028B34C File Offset: 0x0028954C
		private Vector3 GetDirection(uint dirInt)
		{
			dirInt %= (uint)Enum.GetValues(typeof(DynamicOcclusion.Direction)).Length;
			switch (dirInt)
			{
			case 0U:
				return base.transform.up;
			case 1U:
				return base.transform.right;
			case 2U:
				return -base.transform.up;
			case 3U:
				return -base.transform.right;
			default:
				return Vector3.zero;
			}
		}

		// Token: 0x06007331 RID: 29489 RVA: 0x0028B3C8 File Offset: 0x002895C8
		private bool IsHitValid(RaycastHit hit)
		{
			return hit.collider && Vector3.Dot(hit.normal, -base.transform.forward) >= this.maxSurfaceDot;
		}

		// Token: 0x06007332 RID: 29490 RVA: 0x0028B404 File Offset: 0x00289604
		private void ProcessRaycasts()
		{
			RaycastHit hit = this.GetBestHit(base.transform.position, base.transform.forward);
			if (this.IsHitValid(hit))
			{
				if (this.minSurfaceRatio > 0.5f)
				{
					for (uint num = 0U; num < (uint)Enum.GetValues(typeof(DynamicOcclusion.Direction)).Length; num += 1U)
					{
						Vector3 direction = this.GetDirection(num + this.m_PrevNonSubHitDirectionId);
						Vector3 vector = base.transform.position + direction * this.m_Master.coneRadiusStart * (this.minSurfaceRatio * 2f - 1f);
						Vector3 a = base.transform.position + base.transform.forward * this.m_Master.fadeEnd + direction * this.m_Master.coneRadiusEnd * (this.minSurfaceRatio * 2f - 1f);
						RaycastHit bestHit = this.GetBestHit(vector, a - vector);
						if (!this.IsHitValid(bestHit))
						{
							this.m_PrevNonSubHitDirectionId = num;
							this.SetHitNull();
							return;
						}
						if (bestHit.distance > hit.distance)
						{
							hit = bestHit;
						}
					}
				}
				this.SetHit(hit);
				return;
			}
			this.SetHitNull();
		}

		// Token: 0x06007333 RID: 29491 RVA: 0x0028B560 File Offset: 0x00289760
		private void SetHit(RaycastHit hit)
		{
			PlaneAlignment planeAlignment = this.planeAlignment;
			if (planeAlignment != PlaneAlignment.Surface && planeAlignment == PlaneAlignment.Beam)
			{
				this.SetClippingPlane(new Plane(-base.transform.forward, hit.point));
				return;
			}
			this.SetClippingPlane(new Plane(hit.normal, hit.point));
		}

		// Token: 0x06007334 RID: 29492 RVA: 0x0028B5B8 File Offset: 0x002897B8
		private void SetHitNull()
		{
			this.SetClippingPlaneOff();
		}

		// Token: 0x06007335 RID: 29493 RVA: 0x0028B5C0 File Offset: 0x002897C0
		private void SetClippingPlane(Plane planeWS)
		{
			planeWS = planeWS.TranslateCustom(planeWS.normal * this.planeOffset);
			this.m_Master.SetClippingPlane(planeWS);
		}

		// Token: 0x06007336 RID: 29494 RVA: 0x0028B5E8 File Offset: 0x002897E8
		private void SetClippingPlaneOff()
		{
			this.m_Master.SetClippingPlaneOff();
		}

		// Token: 0x04006CF0 RID: 27888
		public LayerMask layerMask = -1;

		// Token: 0x04006CF1 RID: 27889
		public float minOccluderArea;

		// Token: 0x04006CF2 RID: 27890
		public int waitFrameCount = 3;

		// Token: 0x04006CF3 RID: 27891
		public float minSurfaceRatio = 0.5f;

		// Token: 0x04006CF4 RID: 27892
		public float maxSurfaceDot = 0.25f;

		// Token: 0x04006CF5 RID: 27893
		public PlaneAlignment planeAlignment;

		// Token: 0x04006CF6 RID: 27894
		public float planeOffset = 0.1f;

		// Token: 0x04006CF7 RID: 27895
		private VolumetricLightBeam m_Master;

		// Token: 0x04006CF8 RID: 27896
		private int m_FrameCountToWait;

		// Token: 0x04006CF9 RID: 27897
		private float m_RangeMultiplier = 1f;

		// Token: 0x04006CFA RID: 27898
		private uint m_PrevNonSubHitDirectionId;

		// Token: 0x02001392 RID: 5010
		private enum Direction
		{
			// Token: 0x04006CFC RID: 27900
			Up,
			// Token: 0x04006CFD RID: 27901
			Right,
			// Token: 0x04006CFE RID: 27902
			Down,
			// Token: 0x04006CFF RID: 27903
			Left
		}
	}
}
