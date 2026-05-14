using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FIMSpace.FTools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FTail
{
	// Token: 0x020016EC RID: 5868
	[DefaultExecutionOrder(-4)]
	[AddComponentMenu("FImpossible Creations/Tail Animator 2")]
	[HelpURL("https://assetstore.unity.com/packages/tools/animation/tail-animator-121819")]
	public class TailAnimator2 : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon, IClientComponent
	{
		// Token: 0x0600869F RID: 34463 RVA: 0x002F87A8 File Offset: 0x002F69A8
		private void OnEnable()
		{
			TailAnimator2.components.TryAdd(this);
		}

		// Token: 0x060086A0 RID: 34464 RVA: 0x002F87B8 File Offset: 0x002F69B8
		private void OnDisable()
		{
			TailAnimator2.components.Remove(this);
		}

		// Token: 0x060086A1 RID: 34465 RVA: 0x002F87C8 File Offset: 0x002F69C8
		public static void TickAll()
		{
			for (int i = TailAnimator2.components.Count - 1; i >= 0; i--)
			{
				TailAnimator2 tailAnimator = TailAnimator2.components[i];
				if (tailAnimator.IsUnityNull<TailAnimator2>())
				{
					TailAnimator2.components.RemoveAt(i);
				}
				else
				{
					tailAnimator.Tick();
				}
			}
		}

		// Token: 0x060086A2 RID: 34466 RVA: 0x002F8814 File Offset: 0x002F6A14
		public static void LateTickAll()
		{
			for (int i = TailAnimator2.components.Count - 1; i >= 0; i--)
			{
				TailAnimator2 tailAnimator = TailAnimator2.components[i];
				if (tailAnimator.IsUnityNull<TailAnimator2>())
				{
					TailAnimator2.components.RemoveAt(i);
				}
				else
				{
					tailAnimator.LateTick();
				}
			}
		}

		// Token: 0x060086A3 RID: 34467 RVA: 0x002F8860 File Offset: 0x002F6A60
		public static void FixedTickAll()
		{
			for (int i = TailAnimator2.components.Count - 1; i >= 0; i--)
			{
				TailAnimator2 tailAnimator = TailAnimator2.components[i];
				if (tailAnimator.IsUnityNull<TailAnimator2>())
				{
					TailAnimator2.components.RemoveAt(i);
				}
				else
				{
					tailAnimator.FixedTick();
				}
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060086A4 RID: 34468 RVA: 0x002F88AC File Offset: 0x002F6AAC
		// (set) Token: 0x060086A5 RID: 34469 RVA: 0x002F88B4 File Offset: 0x002F6AB4
		public List<Component> DynamicAlwaysInclude { get; private set; }

		// Token: 0x060086A6 RID: 34470 RVA: 0x002F88C0 File Offset: 0x002F6AC0
		private void RefreshSegmentsColliders()
		{
			if (this.CollisionSpace == TailAnimator2.ECollisionSpace.Selective_Fast && this.TailSegments != null && this.TailSegments.Count > 1)
			{
				for (int i = 0; i < this.TailSegments.Count; i++)
				{
					this.TailSegments[i].ColliderRadius = this.GetColliderSphereRadiusFor(i);
				}
			}
		}

		// Token: 0x060086A7 RID: 34471 RVA: 0x002F891C File Offset: 0x002F6B1C
		private void BeginCollisionsUpdate()
		{
			if (this.CollisionSpace == TailAnimator2.ECollisionSpace.Selective_Fast)
			{
				this.RefreshIncludedCollidersDataList();
				this.CollidersDataToCheck.Clear();
				for (int i = 0; i < this.IncludedCollidersData.Count; i++)
				{
					if (this.IncludedCollidersData[i].Transform == null)
					{
						this.forceRefreshCollidersData = true;
						return;
					}
					if (this.IncludedCollidersData[i].Transform.gameObject.activeInHierarchy)
					{
						if (this.CollideWithDisabledColliders)
						{
							this.IncludedCollidersData[i].RefreshColliderData();
							this.CollidersDataToCheck.Add(this.IncludedCollidersData[i]);
						}
						else if (this.CollisionMode == TailAnimator2.ECollisionMode.m_3DCollision)
						{
							if (this.IncludedCollidersData[i].Collider == null)
							{
								this.forceRefreshCollidersData = true;
								return;
							}
							if (this.IncludedCollidersData[i].Collider.enabled)
							{
								this.IncludedCollidersData[i].RefreshColliderData();
								this.CollidersDataToCheck.Add(this.IncludedCollidersData[i]);
							}
						}
						else
						{
							if (this.IncludedCollidersData[i].Collider2D == null)
							{
								this.forceRefreshCollidersData = true;
								return;
							}
							if (this.IncludedCollidersData[i].Collider2D.enabled)
							{
								this.IncludedCollidersData[i].RefreshColliderData();
								this.CollidersDataToCheck.Add(this.IncludedCollidersData[i]);
							}
						}
					}
				}
			}
		}

		// Token: 0x060086A8 RID: 34472 RVA: 0x002F8AA8 File Offset: 0x002F6CA8
		private void SetupSphereColliders()
		{
			if (this.CollisionSpace == TailAnimator2.ECollisionSpace.World_Slow)
			{
				for (int i = 1; i < this._TransformsGhostChain.Count; i++)
				{
					if (this.CollidersSameLayer)
					{
						this._TransformsGhostChain[i].gameObject.layer = base.gameObject.layer;
					}
					else
					{
						this._TransformsGhostChain[i].gameObject.layer = this.CollidersLayer;
					}
				}
				if (this.CollidersType != 0)
				{
					for (int j = 1; j < this._TransformsGhostChain.Count - 1; j++)
					{
						CapsuleCollider capsuleCollider = this._TransformsGhostChain[j].gameObject.AddComponent<CapsuleCollider>();
						TailCollisionHelper tailCollisionHelper = this._TransformsGhostChain[j].gameObject.AddComponent<TailCollisionHelper>().Init(this.CollidersAddRigidbody, this.RigidbodyMass, false);
						tailCollisionHelper.TailCollider = capsuleCollider;
						tailCollisionHelper.Index = j;
						tailCollisionHelper.ParentTail = this;
						capsuleCollider.radius = this.GetColliderSphereRadiusFor(this._TransformsGhostChain, j);
						capsuleCollider.direction = 2;
						capsuleCollider.height = (this._TransformsGhostChain[j].position - this._TransformsGhostChain[j + 1].position).magnitude * 2f - capsuleCollider.radius;
						capsuleCollider.center = this._TransformsGhostChain[j].InverseTransformPoint(Vector3.Lerp(this._TransformsGhostChain[j].position, this._TransformsGhostChain[j + 1].position, 0.5f));
						this.TailSegments[j].ColliderRadius = capsuleCollider.radius;
						this.TailSegments[j].CollisionHelper = tailCollisionHelper;
					}
				}
				else
				{
					for (int k = 1; k < this._TransformsGhostChain.Count; k++)
					{
						SphereCollider sphereCollider = this._TransformsGhostChain[k].gameObject.AddComponent<SphereCollider>();
						TailCollisionHelper tailCollisionHelper2 = this._TransformsGhostChain[k].gameObject.AddComponent<TailCollisionHelper>().Init(this.CollidersAddRigidbody, this.RigidbodyMass, false);
						tailCollisionHelper2.TailCollider = sphereCollider;
						tailCollisionHelper2.Index = k;
						tailCollisionHelper2.ParentTail = this;
						sphereCollider.radius = this.GetColliderSphereRadiusFor(this._TransformsGhostChain, k);
						this.TailSegments[k].ColliderRadius = sphereCollider.radius;
						this.TailSegments[k].CollisionHelper = tailCollisionHelper2;
					}
				}
			}
			else
			{
				for (int l = 0; l < this._TransformsGhostChain.Count; l++)
				{
					this.TailSegments[l].ColliderRadius = this.GetColliderSphereRadiusFor(l);
				}
				this.IncludedCollidersData = new List<FImp_ColliderData_Base>();
				this.CollidersDataToCheck = new List<FImp_ColliderData_Base>();
				if (this.DynamicWorldCollidersInclusion)
				{
					if (this.CollisionMode == TailAnimator2.ECollisionMode.m_3DCollision)
					{
						for (int m = 0; m < this.IncludedColliders.Count; m++)
						{
							this.DynamicAlwaysInclude.Add(this.IncludedColliders[m]);
						}
					}
					else
					{
						for (int n = 0; n < this.IncludedColliders2D.Count; n++)
						{
							this.DynamicAlwaysInclude.Add(this.IncludedColliders2D[n]);
						}
					}
					Transform transform = this.TailSegments[this.TailSegments.Count / 2].transform;
					float num = Vector3.Distance(this._TransformsGhostChain[0].position, this._TransformsGhostChain[this._TransformsGhostChain.Count - 1].position);
					TailCollisionHelper tailCollisionHelper3 = transform.gameObject.AddComponent<TailCollisionHelper>();
					tailCollisionHelper3.ParentTail = this;
					SphereCollider sphereCollider2 = null;
					CircleCollider2D circleCollider2D = null;
					if (this.CollisionMode == TailAnimator2.ECollisionMode.m_3DCollision)
					{
						sphereCollider2 = transform.gameObject.AddComponent<SphereCollider>();
						sphereCollider2.isTrigger = true;
						tailCollisionHelper3.TailCollider = sphereCollider2;
					}
					else
					{
						circleCollider2D = transform.gameObject.AddComponent<CircleCollider2D>();
						circleCollider2D.isTrigger = true;
						tailCollisionHelper3.TailCollider2D = circleCollider2D;
					}
					tailCollisionHelper3.Init(true, 1f, true);
					float num2 = Mathf.Abs(transform.transform.lossyScale.z);
					if (num2 == 0f)
					{
						num2 = 1f;
					}
					if (sphereCollider2 != null)
					{
						sphereCollider2.radius = num / num2;
					}
					else
					{
						circleCollider2D.radius = num / num2;
					}
					if (this.CollidersSameLayer)
					{
						transform.gameObject.layer = base.gameObject.layer;
					}
					else
					{
						transform.gameObject.layer = this.CollidersLayer;
					}
				}
				this.RefreshIncludedCollidersDataList();
			}
			this.collisionInitialized = true;
		}

		// Token: 0x060086A9 RID: 34473 RVA: 0x002F8F48 File Offset: 0x002F7148
		internal void CollisionDetection(int index, Collision collision)
		{
			this.TailSegments[index].collisionContacts = collision;
		}

		// Token: 0x060086AA RID: 34474 RVA: 0x002F8F5C File Offset: 0x002F715C
		internal void ExitCollision(int index)
		{
			this.TailSegments[index].collisionContacts = null;
		}

		// Token: 0x060086AB RID: 34475 RVA: 0x002F8F70 File Offset: 0x002F7170
		protected bool UseCollisionContact(int index, ref Vector3 pos)
		{
			if (this.TailSegments[index].collisionContacts == null)
			{
				return false;
			}
			if (this.TailSegments[index].collisionContacts.contacts.Length == 0)
			{
				return false;
			}
			Collision collisionContacts = this.TailSegments[index].collisionContacts;
			float num = FImp_ColliderData_Sphere.CalculateTrueRadiusOfSphereCollider(this.TailSegments[index].transform, this.TailSegments[index].ColliderRadius) * 0.95f;
			if (collisionContacts.collider)
			{
				SphereCollider sphereCollider = collisionContacts.collider as SphereCollider;
				if (sphereCollider)
				{
					FImp_ColliderData_Sphere.PushOutFromSphereCollider(sphereCollider, num, ref pos, Vector3.zero);
				}
				else
				{
					CapsuleCollider capsuleCollider = collisionContacts.collider as CapsuleCollider;
					if (capsuleCollider)
					{
						FImp_ColliderData_Capsule.PushOutFromCapsuleCollider(capsuleCollider, num, ref pos, Vector3.zero);
					}
					else
					{
						BoxCollider boxCollider = collisionContacts.collider as BoxCollider;
						if (boxCollider)
						{
							if (this.TailSegments[index].CollisionHelper.RigBody)
							{
								if (boxCollider.attachedRigidbody)
								{
									if (this.TailSegments[index].CollisionHelper.RigBody.mass > 1f)
									{
										FImp_ColliderData_Box.PushOutFromBoxCollider(boxCollider, collisionContacts, num, ref pos, false);
										Vector3 b = pos;
										FImp_ColliderData_Box.PushOutFromBoxCollider(boxCollider, num, ref pos, false);
										pos = Vector3.Lerp(pos, b, this.TailSegments[index].CollisionHelper.RigBody.mass / 5f);
									}
									else
									{
										FImp_ColliderData_Box.PushOutFromBoxCollider(boxCollider, num, ref pos, false);
									}
								}
								else
								{
									FImp_ColliderData_Box.PushOutFromBoxCollider(boxCollider, num, ref pos, false);
								}
							}
							else
							{
								FImp_ColliderData_Box.PushOutFromBoxCollider(boxCollider, num, ref pos, false);
							}
						}
						else
						{
							MeshCollider meshCollider = collisionContacts.collider as MeshCollider;
							if (meshCollider)
							{
								FImp_ColliderData_Mesh.PushOutFromMeshCollider(meshCollider, collisionContacts, num, ref pos);
							}
							else
							{
								FImp_ColliderData_Terrain.PushOutFromTerrain(collisionContacts.collider as TerrainCollider, num, ref pos);
							}
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060086AC RID: 34476 RVA: 0x002F9164 File Offset: 0x002F7364
		public void RefreshIncludedCollidersDataList()
		{
			bool flag = false;
			if (this.CollisionMode == TailAnimator2.ECollisionMode.m_3DCollision)
			{
				if (this.IncludedColliders.Count != this.IncludedCollidersData.Count || this.forceRefreshCollidersData)
				{
					this.IncludedCollidersData.Clear();
					for (int i = this.IncludedColliders.Count - 1; i >= 0; i--)
					{
						if (this.IncludedColliders[i] == null)
						{
							this.IncludedColliders.RemoveAt(i);
						}
						else
						{
							FImp_ColliderData_Base colliderDataFor = FImp_ColliderData_Base.GetColliderDataFor(this.IncludedColliders[i]);
							this.IncludedCollidersData.Add(colliderDataFor);
						}
					}
					flag = true;
				}
			}
			else if (this.IncludedColliders2D.Count != this.IncludedCollidersData.Count || this.forceRefreshCollidersData)
			{
				this.IncludedCollidersData.Clear();
				for (int j = this.IncludedColliders2D.Count - 1; j >= 0; j--)
				{
					if (this.IncludedColliders2D[j] == null)
					{
						this.IncludedColliders2D.RemoveAt(j);
					}
					else
					{
						FImp_ColliderData_Base colliderDataFor2 = FImp_ColliderData_Base.GetColliderDataFor(this.IncludedColliders2D[j]);
						this.IncludedCollidersData.Add(colliderDataFor2);
					}
				}
				flag = true;
			}
			if (flag)
			{
				this.forceRefreshCollidersData = false;
			}
		}

		// Token: 0x060086AD RID: 34477 RVA: 0x002F929C File Offset: 0x002F749C
		public bool PushIfSegmentInsideCollider(TailAnimator2.TailSegment bone, ref Vector3 targetPoint)
		{
			bool flag = false;
			if (!this.CheapCollision)
			{
				for (int i = 0; i < this.CollidersDataToCheck.Count; i++)
				{
					bool flag2 = this.CollidersDataToCheck[i].PushIfInside(ref targetPoint, bone.GetRadiusScaled(), Vector3.zero);
					if (!flag && flag2)
					{
						flag = true;
						bone.LatestSelectiveCollision = this.CollidersDataToCheck[i];
					}
				}
			}
			else
			{
				for (int j = 0; j < this.CollidersDataToCheck.Count; j++)
				{
					if (this.CollidersDataToCheck[j].PushIfInside(ref targetPoint, bone.GetRadiusScaled(), Vector3.zero))
					{
						bone.LatestSelectiveCollision = this.CollidersDataToCheck[j];
						return true;
					}
				}
			}
			return flag;
		}

		// Token: 0x060086AE RID: 34478 RVA: 0x002F9350 File Offset: 0x002F7550
		protected float GetColliderSphereRadiusFor(int i)
		{
			TailAnimator2.TailSegment tailSegment = this.TailSegments[i];
			float num = 1f;
			if (i >= this._TransformsGhostChain.Count)
			{
				return num;
			}
			if (this._TransformsGhostChain.Count > 1)
			{
				num = Vector3.Distance(this._TransformsGhostChain[1].position, this._TransformsGhostChain[0].position);
			}
			float num2 = num;
			if (i != 0)
			{
				num2 = Mathf.Lerp(num, Vector3.Distance(this._TransformsGhostChain[i - 1].position, this._TransformsGhostChain[i].position) * 0.5f, this.CollisionsAutoCurve);
			}
			float num3 = (float)(this._TransformsGhostChain.Count - 1);
			if (num3 <= 0f)
			{
				num3 = 1f;
			}
			float num4 = 1f / num3;
			return 0.5f * num2 * this.CollidersScaleMul * this.CollidersScaleCurve.Evaluate(num4 * (float)i);
		}

		// Token: 0x060086AF RID: 34479 RVA: 0x002F943C File Offset: 0x002F763C
		protected float GetColliderSphereRadiusFor(List<Transform> transforms, int i)
		{
			float num = 1f;
			if (transforms.Count > 1)
			{
				num = Vector3.Distance(this._TransformsGhostChain[1].position, this._TransformsGhostChain[0].position);
			}
			float num2 = num;
			if (i != 0)
			{
				num2 = Vector3.Distance(this._TransformsGhostChain[i - 1].position, this._TransformsGhostChain[i].position);
			}
			float num3 = Mathf.Lerp(num, num2 * 0.5f, this.CollisionsAutoCurve);
			float num4 = 1f / (float)(transforms.Count - 1);
			return 0.5f * num3 * this.CollidersScaleMul * this.CollidersScaleCurve.Evaluate(num4 * (float)i);
		}

		// Token: 0x060086B0 RID: 34480 RVA: 0x002F94F4 File Offset: 0x002F76F4
		public void AddCollider(Collider collider)
		{
			if (this.IncludedColliders.Contains(collider))
			{
				return;
			}
			this.IncludedColliders.Add(collider);
		}

		// Token: 0x060086B1 RID: 34481 RVA: 0x002F9514 File Offset: 0x002F7714
		public void AddCollider(Collider2D collider)
		{
			if (this.IncludedColliders2D.Contains(collider))
			{
				return;
			}
			this.IncludedColliders2D.Add(collider);
		}

		// Token: 0x060086B2 RID: 34482 RVA: 0x002F9534 File Offset: 0x002F7734
		public void CheckForColliderDuplicatesAndNulls()
		{
			for (int i = 0; i < this.IncludedColliders.Count; i++)
			{
				Collider col = this.IncludedColliders[i];
				if (this.IncludedColliders.Count((Collider o) => o == col) > 1)
				{
					this.IncludedColliders.RemoveAll((Collider o) => o == col);
					this.IncludedColliders.Add(col);
				}
			}
			for (int j = this.IncludedColliders.Count - 1; j >= 0; j--)
			{
				if (this.IncludedColliders[j] == null)
				{
					this.IncludedColliders.RemoveAt(j);
				}
			}
		}

		// Token: 0x060086B3 RID: 34483 RVA: 0x002F95EC File Offset: 0x002F77EC
		public void CheckForColliderDuplicatesAndNulls2D()
		{
			for (int i = 0; i < this.IncludedColliders2D.Count; i++)
			{
				Collider2D col = this.IncludedColliders2D[i];
				if (this.IncludedColliders2D.Count((Collider2D o) => o == col) > 1)
				{
					this.IncludedColliders2D.RemoveAll((Collider2D o) => o == col);
					this.IncludedColliders2D.Add(col);
				}
			}
		}

		// Token: 0x060086B4 RID: 34484 RVA: 0x002F966C File Offset: 0x002F786C
		private void TailCalculations_ComputeSegmentCollisions(TailAnimator2.TailSegment bone, ref Vector3 position)
		{
			if (bone.CollisionContactFlag)
			{
				bone.CollisionContactFlag = false;
			}
			else if (bone.CollisionContactRelevancy > 0f)
			{
				bone.CollisionContactRelevancy -= this.justDelta;
			}
			if (this.CollisionSpace == TailAnimator2.ECollisionSpace.Selective_Fast)
			{
				if (this.PushIfSegmentInsideCollider(bone, ref position))
				{
					bone.CollisionContactFlag = true;
					bone.CollisionContactRelevancy = this.justDelta * 7f;
					bone.ChildBone.CollisionContactRelevancy = Mathf.Max(bone.ChildBone.CollisionContactRelevancy, this.justDelta * 3.5f);
					if (bone.ChildBone.ChildBone != null)
					{
						bone.ChildBone.ChildBone.CollisionContactRelevancy = Mathf.Max(bone.ChildBone.CollisionContactRelevancy, this.justDelta * 3f);
						return;
					}
				}
			}
			else if (this.UseCollisionContact(bone.Index, ref position))
			{
				bone.CollisionContactFlag = true;
				bone.CollisionContactRelevancy = this.justDelta * 7f;
				bone.ChildBone.CollisionContactRelevancy = Mathf.Max(bone.ChildBone.CollisionContactRelevancy, this.justDelta * 3.5f);
				if (bone.ChildBone.ChildBone != null)
				{
					bone.ChildBone.ChildBone.CollisionContactRelevancy = Mathf.Max(bone.ChildBone.CollisionContactRelevancy, this.justDelta * 3f);
				}
			}
		}

		// Token: 0x060086B5 RID: 34485 RVA: 0x002F97C8 File Offset: 0x002F79C8
		private void ExpertParamsUpdate()
		{
			this.Expert_UpdatePosSpeed();
			this.Expert_UpdateRotSpeed();
			this.Expert_UpdateSpringiness();
			this.Expert_UpdateSlithery();
			this.Expert_UpdateCurling();
			this.Expert_UpdateSlippery();
			this.Expert_UpdateBlending();
		}

		// Token: 0x060086B6 RID: 34486 RVA: 0x002F97F4 File Offset: 0x002F79F4
		private void ExpertCurvesEndUpdate()
		{
			this.lastPosSpeeds = this.ReactionSpeed;
			if (!this.UsePosSpeedCurve && this.lastPosCurvKeys != null)
			{
				this.lastPosCurvKeys = null;
				this.lastPosSpeeds += 0.001f;
			}
			this.lastRotSpeeds = this.RotationRelevancy;
			if (!this.UseRotSpeedCurve && this.lastRotCurvKeys != null)
			{
				this.lastRotCurvKeys = null;
				this.lastRotSpeeds += 0.001f;
			}
			this.lastSpringiness = this.Springiness;
			if (!this.UseSpringCurve && this.lastSpringCurvKeys != null)
			{
				this.lastSpringCurvKeys = null;
				this.lastSpringiness += 0.001f;
			}
			this.lastSlithery = this.Slithery;
			if (!this.UseSlitheryCurve && this.lastSlitheryCurvKeys != null)
			{
				this.lastSlitheryCurvKeys = null;
				this.lastSlithery += 0.001f;
			}
			this.lastCurling = this.Curling;
			if (!this.UseCurlingCurve && this.lastCurlingCurvKeys != null)
			{
				this.lastCurlingCurvKeys = null;
				this.lastCurling += 0.001f;
			}
			this.lastSlippery = this.CollisionSlippery;
			if (!this.UseSlipperyCurve && this.lastSlipperyCurvKeys != null)
			{
				this.lastSlipperyCurvKeys = null;
				this.lastSlippery += 0.001f;
			}
			this.lastTailAnimatorAmount = this.TailAnimatorAmount;
			if (!this.UsePartialBlend && this.lastBlendCurvKeys != null)
			{
				this.lastBlendCurvKeys = null;
				this.lastTailAnimatorAmount += 0.001f;
			}
		}

		// Token: 0x060086B7 RID: 34487 RVA: 0x002F9974 File Offset: 0x002F7B74
		private void Expert_UpdatePosSpeed()
		{
			if (this.UsePosSpeedCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.PositionSpeed = this.PosCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastPosSpeeds != this.ReactionSpeed)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.PositionSpeed = this.ReactionSpeed;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086B8 RID: 34488 RVA: 0x002F9A24 File Offset: 0x002F7C24
		private void Expert_UpdateRotSpeed()
		{
			if (this.UseRotSpeedCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.RotationSpeed = this.RotCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastRotSpeeds != this.RotationRelevancy)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.RotationSpeed = this.RotationRelevancy;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086B9 RID: 34489 RVA: 0x002F9AD4 File Offset: 0x002F7CD4
		private void Expert_UpdateSpringiness()
		{
			if (this.UseSpringCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Springiness = this.SpringCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastSpringiness != this.Springiness)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Springiness = this.Springiness;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086BA RID: 34490 RVA: 0x002F9B84 File Offset: 0x002F7D84
		private void Expert_UpdateSlithery()
		{
			if (this.UseSlitheryCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Slithery = this.SlitheryCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastSlithery != this.Slithery)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Slithery = this.Slithery;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086BB RID: 34491 RVA: 0x002F9C34 File Offset: 0x002F7E34
		private void Expert_UpdateCurling()
		{
			if (this.UseCurlingCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Curling = this.CurlingCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastCurling != this.Curling)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Curling = this.Curling;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086BC RID: 34492 RVA: 0x002F9CE4 File Offset: 0x002F7EE4
		private void Expert_UpdateSlippery()
		{
			if (this.UseSlipperyCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Slippery = this.SlipperyCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastSlippery != this.CollisionSlippery)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.Slippery = this.CollisionSlippery;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086BD RID: 34493 RVA: 0x002F9D94 File Offset: 0x002F7F94
		private void Expert_UpdateBlending()
		{
			if (this.UsePartialBlend)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.BlendValue = this.BlendCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastTailAnimatorAmount != this.TailAnimatorAmount)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.BlendValue = this.TailAnimatorAmount;
					this._ex_bone = this._ex_bone.ChildBone;
				}
			}
		}

		// Token: 0x060086BE RID: 34494 RVA: 0x002F9E44 File Offset: 0x002F8044
		private void InitIK()
		{
			if (!this.IKSelectiveChain)
			{
				this.IK = new FIMSpace.FTools.FIK_CCDProcessor(this._TransformsGhostChain.ToArray());
			}
			else
			{
				List<Transform> list = new List<Transform>();
				if (this.IKLimitSettings.Count != this._TransformsGhostChain.Count)
				{
					list = this._TransformsGhostChain;
				}
				else
				{
					for (int i = 0; i < this._TransformsGhostChain.Count; i++)
					{
						if (this.IKLimitSettings[i].UseInChain)
						{
							list.Add(this._TransformsGhostChain[i]);
						}
					}
				}
				this.IK = new FIMSpace.FTools.FIK_CCDProcessor(list.ToArray());
			}
			if (this.IKAutoWeights)
			{
				this.IK.AutoWeightBones(this.IKBaseReactionWeight);
			}
			else
			{
				this.IK.AutoWeightBones(this.IKReactionWeightCurve);
			}
			if (this.IKAutoAngleLimits)
			{
				this.IK.AutoLimitAngle(this.IKAutoAngleLimit, 4f + this.IKAutoAngleLimit / 15f);
			}
			if (!this.IKSelectiveChain)
			{
				this.IK.Init(this._TransformsGhostChain[0]);
			}
			else
			{
				this.IK.Init(this.IK.Bones[0].transform);
			}
			this.ikInitialized = true;
			this.IK_ApplyLimitBoneSettings();
		}

		// Token: 0x060086BF RID: 34495 RVA: 0x002F9F88 File Offset: 0x002F8188
		public void IKSetCustomPosition(Vector3? tgt)
		{
			this._IKCustomPos = tgt;
		}

		// Token: 0x060086C0 RID: 34496 RVA: 0x002F9F94 File Offset: 0x002F8194
		private void UpdateIK()
		{
			if (!this.ikInitialized)
			{
				this.InitIK();
			}
			if (this.IKBlend <= Mathf.Epsilon)
			{
				return;
			}
			if (this._IKCustomPos != null)
			{
				this.IK.IKTargetPosition = this._IKCustomPos.Value;
			}
			else if (this.IKTarget == null)
			{
				this.IK.IKTargetPosition = this.TailSegments[this.TailSegments.Count - 1].ProceduralPosition;
			}
			else
			{
				this.IK.IKTargetPosition = this.IKTarget.position;
			}
			this.IK.Invert = this.IkInvertOrder;
			this.IK.IKWeight = this.IKBlend;
			this.IK.SyncWithAnimator = this.IKAnimatorBlend;
			this.IK.ReactionQuality = this.IKReactionQuality;
			this.IK.Smoothing = this.IKSmoothing;
			this.IK.StretchToTarget = this.IKStretchToTarget;
			this.IK.StretchCurve = this.IKStretchCurve;
			this.IK.ContinousSolving = this.IKContinousSolve;
			if (this.IK.StretchToTarget > 0f)
			{
				this.IK.ContinousSolving = false;
			}
			if (this.Axis2D == 3)
			{
				this.IK.Use2D = true;
			}
			else
			{
				this.IK.Use2D = false;
			}
			this.IK.Update();
			if (this.DetachChildren)
			{
				TailAnimator2.TailSegment tailSegment = this.TailSegments[0];
				tailSegment = this.TailSegments[1];
				if (!this.IncludeParent)
				{
					tailSegment.RefreshKeyLocalPositionAndRotation(tailSegment.InitialLocalPosition, tailSegment.InitialLocalRotation);
					tailSegment = this.TailSegments[2];
				}
				while (tailSegment != this.GhostChild)
				{
					tailSegment.RefreshKeyLocalPositionAndRotation(tailSegment.InitialLocalPosition, tailSegment.InitialLocalRotation);
					tailSegment = tailSegment.ChildBone;
				}
				return;
			}
			for (TailAnimator2.TailSegment tailSegment2 = this.TailSegments[0]; tailSegment2 != this.GhostChild; tailSegment2 = tailSegment2.ChildBone)
			{
				tailSegment2.RefreshKeyLocalPositionAndRotation();
			}
		}

		// Token: 0x060086C1 RID: 34497 RVA: 0x002FA198 File Offset: 0x002F8398
		public void IK_ApplyLimitBoneSettings()
		{
			if (!this.IKAutoAngleLimits)
			{
				if (this.IKLimitSettings.Count != this._TransformsGhostChain.Count)
				{
					this.IK_RefreshLimitSettingsContainer();
				}
				if (this.IK.IKBones.Length != this.IKLimitSettings.Count)
				{
					Debug.Log("[TAIL ANIMATOR IK] Wrong IK bone count!");
					return;
				}
				if (!this.IKAutoAngleLimits)
				{
					for (int i = 0; i < this.IKLimitSettings.Count; i++)
					{
						this.IK.IKBones[i].AngleLimit = this.IKLimitSettings[i].AngleLimit;
						this.IK.IKBones[i].TwistAngleLimit = this.IKLimitSettings[i].TwistAngleLimit;
					}
				}
			}
			if (this.ikInitialized)
			{
				if (this.IKAutoWeights)
				{
					this.IK.AutoWeightBones(this.IKBaseReactionWeight);
				}
				else
				{
					this.IK.AutoWeightBones(this.IKReactionWeightCurve);
				}
			}
			if (this.IKAutoAngleLimits)
			{
				this.IK.AutoLimitAngle(this.IKAutoAngleLimit, 10f + this.IKAutoAngleLimit / 10f);
			}
		}

		// Token: 0x060086C2 RID: 34498 RVA: 0x002FA2B8 File Offset: 0x002F84B8
		public void IK_RefreshLimitSettingsContainer()
		{
			this.IKLimitSettings = new List<TailAnimator2.IKBoneSettings>();
			for (int i = 0; i < this._TransformsGhostChain.Count; i++)
			{
				this.IKLimitSettings.Add(new TailAnimator2.IKBoneSettings());
			}
		}

		// Token: 0x060086C3 RID: 34499 RVA: 0x002FA2F8 File Offset: 0x002F84F8
		private bool PostProcessingNeeded()
		{
			return this.Deflection > Mathf.Epsilon;
		}

		// Token: 0x060086C4 RID: 34500 RVA: 0x002FA30C File Offset: 0x002F850C
		private void PostProcessing_Begin()
		{
			this.TailSegments_UpdateCoordsForRootBone(this._pp_reference[this._tc_startI]);
			if (this.Deflection > Mathf.Epsilon)
			{
				this.Deflection_BeginUpdate();
			}
		}

		// Token: 0x060086C5 RID: 34501 RVA: 0x002FA338 File Offset: 0x002F8538
		private void PostProcessing_ReferenceUpdate()
		{
			TailAnimator2.TailSegment tailSegment;
			for (tailSegment = this._pp_reference[this._tc_startI]; tailSegment != this._pp_ref_lastChild; tailSegment = tailSegment.ChildBone)
			{
				tailSegment.ParamsFrom(this.TailSegments[tailSegment.Index]);
				this.TailSegment_PrepareVelocity(tailSegment);
			}
			this.TailSegment_PrepareMotionParameters(this._pp_ref_lastChild);
			this.TailSegment_PrepareVelocity(this._pp_ref_lastChild);
			tailSegment = this._pp_reference[this._tc_startII];
			if (!this.DetachChildren)
			{
				while (tailSegment != this._pp_ref_lastChild)
				{
					this.TailSegment_PrepareRotation(tailSegment);
					this.TailSegment_BaseSwingProcessing(tailSegment);
					this.TailCalculations_SegmentPreProcessingStack(tailSegment);
					this.TailSegment_PreRotationPositionBlend(tailSegment);
					tailSegment = tailSegment.ChildBone;
				}
			}
			else
			{
				while (tailSegment != this._pp_ref_lastChild)
				{
					this.TailSegment_PrepareRotationDetached(tailSegment);
					this.TailSegment_BaseSwingProcessing(tailSegment);
					this.TailCalculations_SegmentPreProcessingStack(tailSegment);
					this.TailSegment_PreRotationPositionBlend(tailSegment);
					tailSegment = tailSegment.ChildBone;
				}
			}
			this.TailCalculations_UpdateArtificialChildBone(this._pp_ref_lastChild);
			for (tailSegment = this._pp_reference[this._tc_startII]; tailSegment != this._pp_ref_lastChild; tailSegment = tailSegment.ChildBone)
			{
				this.TailCalculations_SegmentRotation(tailSegment, tailSegment.LastKeyframeLocalPosition);
			}
			this.TailCalculations_SegmentRotation(tailSegment, tailSegment.LastKeyframeLocalPosition);
			tailSegment.ParentBone.RefreshFinalRot(tailSegment.ParentBone.TrueTargetRotation);
		}

		// Token: 0x060086C6 RID: 34502 RVA: 0x002FA478 File Offset: 0x002F8678
		private void ShapingParamsUpdate()
		{
			this.Shaping_UpdateCurving();
			this.Shaping_UpdateGravity();
			this.Shaping_UpdateLengthMultiplier();
		}

		// Token: 0x060086C7 RID: 34503 RVA: 0x002FA48C File Offset: 0x002F868C
		private void Shaping_UpdateCurving()
		{
			if (!this.Curving.QIsZero())
			{
				if (this.UseCurvingCurve)
				{
					this._ex_bone = this.TailSegments[0];
					while (this._ex_bone != null)
					{
						this._ex_bone.Curving = Quaternion.LerpUnclamped(Quaternion.identity, this.Curving, this.CurvCurve.Evaluate(this._ex_bone.IndexOverlLength));
						this._ex_bone = this._ex_bone.ChildBone;
					}
					return;
				}
				if (!this.Curving.QIsSame(this.lastCurving))
				{
					for (int i = 0; i < this.TailSegments.Count; i++)
					{
						this.TailSegments[i].Curving = this.Curving;
					}
					return;
				}
			}
			else if (!this.Curving.QIsSame(this.lastCurving))
			{
				for (int j = 0; j < this.TailSegments.Count; j++)
				{
					this.TailSegments[j].Curving = Quaternion.identity;
				}
			}
		}

		// Token: 0x060086C8 RID: 34504 RVA: 0x002FA590 File Offset: 0x002F8790
		private void Shaping_UpdateGravity()
		{
			if (!this.Gravity.VIsZero())
			{
				if (this.UseGravityCurve)
				{
					this._ex_bone = this.TailSegments[0];
					while (this._ex_bone != null)
					{
						this._ex_bone.Gravity = this.Gravity * 40f * this.GravityCurve.Evaluate(this._ex_bone.IndexOverlLength);
						this._ex_bone = this._ex_bone.ChildBone;
					}
					return;
				}
				if (!this.Gravity.VIsSame(this.lastGravity))
				{
					for (int i = 0; i < this.TailSegments.Count; i++)
					{
						this.TailSegments[i].Gravity = this.Gravity / 40f;
						this.TailSegments[i].Gravity *= 1f + (float)this.TailSegments[i].Index / 2f * (1f - this.TailSegments[i].Slithery);
					}
					return;
				}
			}
			else if (!this.Gravity.VIsSame(this.lastGravity))
			{
				for (int j = 0; j < this.TailSegments.Count; j++)
				{
					this.TailSegments[j].Gravity = Vector3.zero;
					this.TailSegments[j].GravityLookOffset = Vector3.zero;
				}
			}
		}

		// Token: 0x060086C9 RID: 34505 RVA: 0x002FA714 File Offset: 0x002F8914
		private void Shaping_UpdateLengthMultiplier()
		{
			if (this.UseLengthMulCurve)
			{
				this._ex_bone = this.TailSegments[0];
				while (this._ex_bone != null)
				{
					this._ex_bone.LengthMultiplier = this.LengthMulCurve.Evaluate(this._ex_bone.IndexOverlLength);
					this._ex_bone = this._ex_bone.ChildBone;
				}
				return;
			}
			if (this.lastLengthMul != this.LengthMultiplier)
			{
				for (int i = 0; i < this.TailSegments.Count; i++)
				{
					this.TailSegments[i].LengthMultiplier = this.LengthMultiplier;
				}
			}
		}

		// Token: 0x060086CA RID: 34506 RVA: 0x002FA7B4 File Offset: 0x002F89B4
		private void ShapingEndUpdate()
		{
			this.lastCurving = this.Curving;
			if (!this.UseCurvingCurve && this.lastCurvingKeys != null)
			{
				this.lastCurvingKeys = null;
				this.lastCurving.x = this.lastCurving.x + 0.001f;
			}
			this.lastGravity = this.Gravity;
			if (!this.UseGravityCurve && this.lastGravityKeys != null)
			{
				this.lastGravityKeys = null;
				this.lastGravity.x = this.lastGravity.x + 0.001f;
			}
			this.lastLengthMul = this.LengthMultiplier;
			if (!this.UseLengthMulCurve && this.lastLengthKeys != null)
			{
				this.lastLengthKeys = null;
				this.lastLengthMul += 0.0001f;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060086CB RID: 34507 RVA: 0x002FA864 File Offset: 0x002F8A64
		// (set) Token: 0x060086CC RID: 34508 RVA: 0x002FA86C File Offset: 0x002F8A6C
		public Quaternion WavingRotationOffset { get; private set; }

		// Token: 0x060086CD RID: 34509 RVA: 0x002FA878 File Offset: 0x002F8A78
		private void Waving_Initialize()
		{
			if (this.FixedCycle == 0f)
			{
				this._waving_waveTime = UnityEngine.Random.Range(-3.1415927f, 3.1415927f) * 100f;
				this._waving_cosTime = UnityEngine.Random.Range(-3.1415927f, 3.1415927f) * 50f;
			}
			else
			{
				this._waving_waveTime = this.FixedCycle;
				this._waving_cosTime = this.FixedCycle;
			}
			this._waving_sustain = Vector3.zero;
		}

		// Token: 0x060086CE RID: 34510 RVA: 0x002FA8F0 File Offset: 0x002F8AF0
		private void Waving_AutoSwingUpdate()
		{
			this._waving_waveTime += this.justDelta * (2f * this.WavingSpeed);
			if (this.WavingType == TailAnimator2.FEWavingType.Simple)
			{
				float num = Mathf.Sin(this._waving_waveTime) * (30f * this.WavingRange);
				if (this.CosinusAdd)
				{
					this._waving_cosTime += this.justDelta * (2.535f * this.WavingSpeed);
					num += Mathf.Cos(this._waving_cosTime) * (27f * this.WavingRange);
				}
				this.WavingRotationOffset = Quaternion.Euler(num * this.WavingAxis * this.TailSegments[0].BlendValue);
				return;
			}
			float num2 = this._waving_waveTime * 0.23f;
			float y = this.AlternateWave * -5f;
			float num3 = this.AlternateWave * 100f;
			float x = this.AlternateWave * 20f;
			float x2 = Mathf.PerlinNoise(num2, y) * 2f - 1f;
			float y2 = Mathf.PerlinNoise(num3 + num2, num2 + num3) * 2f - 1f;
			float z = Mathf.PerlinNoise(x, num2) * 2f - 1f;
			this.WavingRotationOffset = Quaternion.Euler(Vector3.Scale(this.WavingAxis * this.WavingRange * 35f * this.TailSegments[0].BlendValue, new Vector3(x2, y2, z)));
		}

		// Token: 0x060086CF RID: 34511 RVA: 0x002FAA74 File Offset: 0x002F8C74
		private void Waving_SustainUpdate()
		{
			TailAnimator2.TailSegment tailSegment = this.TailSegments[0];
			float num = this._TC_TailLength / (float)this.TailSegments.Count;
			num = Mathf.Pow(num, 1.65f);
			num = this._sg_curly / num / 6f;
			if (num < 0.1f)
			{
				num = 0.1f;
			}
			else if (num > 1f)
			{
				num = 1f;
			}
			int num2 = (int)Mathf.LerpUnclamped((float)this.TailSegments.Count * 0.4f, (float)this.TailSegments.Count * 0.6f, this.Sustain);
			float end = global::FEasing.EaseOutExpo(1f, 0.09f, this.Sustain, 1f);
			float num3 = 1.5f;
			num3 *= 1f - this.TailSegments[0].Curling / 8f;
			num3 *= 1.5f - num / 1.65f;
			num3 *= Mathf.Lerp(0.7f, 1.2f, tailSegment.Slithery);
			num3 *= global::FEasing.EaseOutExpo(1f, end, tailSegment.Springiness, 1f);
			Vector3 a = this.TailSegments[num2].PreviousPush;
			if (num2 + 1 < this.TailSegments.Count)
			{
				a += this.TailSegments[num2 + 1].PreviousPush;
			}
			if (num2 - 1 > this.TailSegments.Count)
			{
				a += this.TailSegments[num2 - 1].PreviousPush;
			}
			this._waving_sustain = a * this.Sustain * num3 * 2f;
		}

		// Token: 0x060086D0 RID: 34512 RVA: 0x002FAC28 File Offset: 0x002F8E28
		private void WindEffectUpdate()
		{
			if (TailAnimatorWind.Instance)
			{
				TailAnimatorWind.Instance.AffectTailWithWind(this);
			}
		}

		// Token: 0x060086D1 RID: 34513 RVA: 0x002FAC44 File Offset: 0x002F8E44
		protected virtual void Init()
		{
			if (this.initialized)
			{
				return;
			}
			if (this._TransformsGhostChain == null || this._TransformsGhostChain.Count == 0)
			{
				this._TransformsGhostChain = new List<Transform>();
				this.GetGhostChain();
			}
			this.TailSegments = new List<TailAnimator2.TailSegment>();
			for (int i = 0; i < this._TransformsGhostChain.Count; i++)
			{
				if (this._TransformsGhostChain[i] == null)
				{
					Debug.Log("[Tail Animator] Null bones in " + base.name + " !");
				}
				else
				{
					TailAnimator2.TailSegment tailSegment = new TailAnimator2.TailSegment(this._TransformsGhostChain[i]);
					tailSegment.SetIndex(i, this._TransformsGhostChain.Count);
					this.TailSegments.Add(tailSegment);
				}
			}
			if (this.TailSegments.Count == 0)
			{
				Debug.Log("[Tail Animator] Could not create tail bones chain in " + base.name + " !");
				return;
			}
			this._TC_TailLength = 0f;
			this._baseTransform = this._TransformsGhostChain[0];
			for (int j = 0; j < this.TailSegments.Count; j++)
			{
				TailAnimator2.TailSegment tailSegment2 = this.TailSegments[j];
				TailAnimator2.TailSegment tailSegment3;
				if (j == 0)
				{
					if (tailSegment2.transform.parent)
					{
						tailSegment3 = new TailAnimator2.TailSegment(tailSegment2.transform.parent);
						tailSegment3.SetParentRef(new TailAnimator2.TailSegment(tailSegment3.transform.parent));
					}
					else
					{
						tailSegment3 = new TailAnimator2.TailSegment(tailSegment2.transform);
						Vector3 b;
						if (this._TransformsGhostChain.Count > 1)
						{
							b = this._TransformsGhostChain[0].position - this._TransformsGhostChain[1].position;
							if (b.magnitude == 0f)
							{
								b = base.transform.position - this._TransformsGhostChain[1].position;
							}
						}
						else
						{
							b = tailSegment2.transform.position - this._TransformsGhostChain[0].position;
						}
						if (b.magnitude == 0f)
						{
							b = base.transform.position - this._TransformsGhostChain[0].position;
						}
						if (b.magnitude == 0f)
						{
							b = base.transform.forward;
						}
						tailSegment3.LocalOffset = tailSegment3.transform.InverseTransformPoint(tailSegment3.transform.position + b);
						tailSegment3.SetParentRef(new TailAnimator2.TailSegment(tailSegment2.transform));
					}
					this.GhostParent = tailSegment3;
					this.GhostParent.Validate();
					tailSegment2.SetParentRef(this.GhostParent);
				}
				else
				{
					tailSegment3 = this.TailSegments[j - 1];
					tailSegment2.ReInitializeLocalPosRot(tailSegment3.transform.InverseTransformPoint(tailSegment2.transform.position), tailSegment2.transform.localRotation);
				}
				if (j == this.TailSegments.Count - 1)
				{
					Transform transform = null;
					if (tailSegment2.transform.childCount > 0)
					{
						transform = tailSegment2.transform.GetChild(0);
					}
					this.GhostChild = new TailAnimator2.TailSegment(transform);
					Vector3 b2;
					if (this.EndBoneJointOffset.VIsZero())
					{
						if (tailSegment2.transform.parent)
						{
							b2 = tailSegment2.transform.position - tailSegment2.transform.parent.position;
						}
						else if (tailSegment2.transform.childCount > 0)
						{
							b2 = tailSegment2.transform.GetChild(0).position - tailSegment2.transform.position;
						}
						else
						{
							b2 = tailSegment2.transform.TransformDirection(Vector3.forward) * 0.05f;
						}
					}
					else
					{
						b2 = tailSegment2.transform.TransformVector(this.EndBoneJointOffset);
					}
					this.GhostChild.ProceduralPosition = tailSegment2.transform.position + b2;
					this.GhostChild.ProceduralPositionWeightBlended = this.GhostChild.ProceduralPosition;
					this.GhostChild.PreviousPosition = this.GhostChild.ProceduralPosition;
					this.GhostChild.PosRefRotation = Quaternion.identity;
					this.GhostChild.PreviousPosReferenceRotation = Quaternion.identity;
					this.GhostChild.ReInitializeLocalPosRot(tailSegment2.transform.InverseTransformPoint(this.GhostChild.ProceduralPosition), Quaternion.identity);
					this.GhostChild.RefreshFinalPos(this.GhostChild.ProceduralPosition);
					this.GhostChild.RefreshFinalRot(this.GhostChild.PosRefRotation);
					this.GhostChild.TrueTargetRotation = this.GhostChild.PosRefRotation;
					tailSegment2.TrueTargetRotation = tailSegment2.transform.rotation;
					tailSegment2.SetChildRef(this.GhostChild);
					this.GhostChild.SetParentRef(tailSegment2);
				}
				else
				{
					tailSegment2.SetChildRef(this.TailSegments[j + 1]);
				}
				tailSegment2.SetParentRef(tailSegment3);
				this._TC_TailLength += Vector3.Distance(tailSegment2.ProceduralPosition, tailSegment3.ProceduralPosition);
				if (tailSegment2.transform != this._baseTransform)
				{
					tailSegment2.AssignDetachedRootCoords(this.BaseTransform);
				}
			}
			this.GhostParent.SetIndex(-1, this.TailSegments.Count);
			this.GhostChild.SetIndex(this.TailSegments.Count, this.TailSegments.Count);
			this.GhostParent.SetChildRef(this.TailSegments[0]);
			this.previousWorldPosition = this.BaseTransform.position;
			this.WavingRotationOffset = Quaternion.identity;
			if (this.CollidersDataToCheck == null)
			{
				this.CollidersDataToCheck = new List<FImp_ColliderData_Base>();
			}
			this.DynamicAlwaysInclude = new List<Component>();
			if (this.UseCollision)
			{
				this.SetupSphereColliders();
			}
			if (this._defl_source == null)
			{
				this._defl_source = new List<TailAnimator2.TailSegment>();
			}
			this.Waving_Initialize();
			if (this.DetachChildren)
			{
				this.DetachChildrenTransforms();
			}
			this.initialized = true;
			if (this.TailSegments.Count == 1 && this.TailSegments[0].transform.parent == null)
			{
				Debug.Log("[Tail Animator] Can't initialize one-bone length chain on bone which don't have any parent!");
				Debug.LogError("[Tail Animator] Can't initialize one-bone length chain on bone which don't have any parent!");
				this.TailAnimatorAmount = 0f;
				this.initialized = false;
				return;
			}
			if (this.UseWind)
			{
				TailAnimatorWind.Refresh();
			}
			if (this.PostProcessingNeeded() && !this._pp_initialized)
			{
				this.InitializePostProcessing();
			}
			if (this.Prewarm)
			{
				this.ShapingParamsUpdate();
				this.ExpertParamsUpdate();
				this.Tick();
				this.LateTick();
				this.justDelta = this.rateDelta;
				this.secPeriodDelta = 1f;
				this.deltaForLerps = this.secPeriodDelta;
				this.rateDelta = 0.016666668f;
				this.CheckIfTailAnimatorShouldBeUpdated();
				if (this.updateTailAnimator)
				{
					int num = 60 + this.TailSegments.Count / 2;
					for (int k = 0; k < num; k++)
					{
						this.PreCalibrateBones();
						this.LateTick();
					}
				}
			}
		}

		// Token: 0x060086D2 RID: 34514 RVA: 0x002FB338 File Offset: 0x002F9538
		public void DetachChildrenTransforms()
		{
			int num = this.IncludeParent ? 0 : 1;
			for (int i = this.TailSegments.Count - 1; i >= num; i--)
			{
				if (this.TailSegments[i].transform)
				{
					this.TailSegments[i].transform.DetachChildren();
				}
			}
		}

		// Token: 0x060086D3 RID: 34515 RVA: 0x002FB398 File Offset: 0x002F9598
		private void InitializePostProcessing()
		{
			this._pp_reference = new List<TailAnimator2.TailSegment>();
			this._pp_ref_rootParent = new TailAnimator2.TailSegment(this.GhostParent);
			for (int i = 0; i < this.TailSegments.Count; i++)
			{
				TailAnimator2.TailSegment item = new TailAnimator2.TailSegment(this.TailSegments[i]);
				this._pp_reference.Add(item);
			}
			this._pp_ref_lastChild = new TailAnimator2.TailSegment(this.GhostChild);
			this._pp_ref_rootParent.SetChildRef(this._pp_reference[0]);
			this._pp_ref_rootParent.SetParentRef(new TailAnimator2.TailSegment(this.GhostParent.ParentBone.transform));
			for (int j = 0; j < this._pp_reference.Count; j++)
			{
				TailAnimator2.TailSegment tailSegment = this._pp_reference[j];
				tailSegment.SetIndex(j, this.TailSegments.Count);
				if (j == 0)
				{
					tailSegment.SetParentRef(this._pp_ref_rootParent);
					tailSegment.SetChildRef(this._pp_reference[j + 1]);
				}
				else if (j == this._pp_reference.Count - 1)
				{
					tailSegment.SetParentRef(this._pp_reference[j - 1]);
					tailSegment.SetChildRef(this._pp_ref_lastChild);
				}
				else
				{
					tailSegment.SetParentRef(this._pp_reference[j - 1]);
					tailSegment.SetChildRef(this._pp_reference[j + 1]);
				}
			}
			this._pp_ref_lastChild.SetParentRef(this._pp_reference[this._pp_reference.Count - 1]);
			this._pp_initialized = true;
		}

		// Token: 0x060086D4 RID: 34516 RVA: 0x002FB524 File Offset: 0x002F9724
		protected void StretchingLimiting(TailAnimator2.TailSegment bone)
		{
			Vector3 a = bone.ParentBone.ProceduralPosition - bone.ProceduralPosition;
			float magnitude = a.magnitude;
			if (magnitude > 0f)
			{
				float num = bone.BoneLengthScaled + bone.BoneLengthScaled * 2.5f * this.MaxStretching;
				if (magnitude > num)
				{
					if (this.MaxStretching == 0f)
					{
						this._limiting_limitPosition = bone.ProceduralPosition + a * ((magnitude - bone.BoneLengthScaled) / magnitude);
						bone.ProceduralPosition = this._limiting_limitPosition;
						return;
					}
					this._limiting_limitPosition = bone.ParentBone.ProceduralPosition - a.normalized * num;
					float num2 = Mathf.InverseLerp(magnitude, 0f, num) + this._limiting_stretchingHelperTooLong;
					if (num2 > 0.999f)
					{
						num2 = 0.99f;
					}
					if (this.ReactionSpeed < 0.5f)
					{
						num2 *= this.deltaForLerps * (10f + this.ReactionSpeed * 30f);
					}
					bone.ProceduralPosition = Vector3.Lerp(bone.ProceduralPosition, this._limiting_limitPosition, num2);
					return;
				}
				else
				{
					num = bone.BoneLengthScaled + bone.BoneLengthScaled * 1.1f * this.MaxStretching;
					if (magnitude < num)
					{
						this._limiting_limitPosition = bone.ProceduralPosition + a * ((magnitude - bone.BoneLengthScaled) / magnitude);
						if (this.MaxStretching == 0f)
						{
							bone.ProceduralPosition = this._limiting_limitPosition;
							return;
						}
						bone.ProceduralPosition = Vector3.LerpUnclamped(bone.ProceduralPosition, this._limiting_limitPosition, Mathf.InverseLerp(magnitude, 0f, num) + this._limiting_stretchingHelperTooShort);
					}
				}
			}
		}

		// Token: 0x060086D5 RID: 34517 RVA: 0x002FB6C4 File Offset: 0x002F98C4
		protected Vector3 AngleLimiting(TailAnimator2.TailSegment child, Vector3 targetPos)
		{
			float num = 0f;
			this._limiting_limitPosition = targetPos;
			this._limiting_angle_ToTargetRot = Quaternion.FromToRotation(child.ParentBone.transform.TransformDirection(child.LastKeyframeLocalPosition), targetPos - child.ParentBone.ProceduralPosition) * child.ParentBone.transform.rotation;
			this._limiting_angle_targetInLocal = child.ParentBone.transform.rotation.QToLocal(this._limiting_angle_ToTargetRot);
			float num2;
			if (this.AngleLimitAxis.sqrMagnitude == 0f)
			{
				num2 = Quaternion.Angle(this._limiting_angle_targetInLocal, child.LastKeyframeLocalRotation);
			}
			else
			{
				this.AngleLimitAxis.Normalize();
				if (this.LimitAxisRange.x == this.LimitAxisRange.y)
				{
					num2 = Mathf.DeltaAngle(Vector3.Scale(child.InitialLocalRotation.eulerAngles, this.AngleLimitAxis).magnitude, Vector3.Scale(this._limiting_angle_targetInLocal.eulerAngles, this.AngleLimitAxis).magnitude);
					if (num2 < 0f)
					{
						num2 = -num2;
					}
				}
				else
				{
					num2 = Mathf.DeltaAngle(Vector3.Scale(child.InitialLocalRotation.eulerAngles, this.AngleLimitAxis).magnitude, Vector3.Scale(this._limiting_angle_targetInLocal.eulerAngles, this.AngleLimitAxis).magnitude);
					if (num2 > this.LimitAxisRange.x && num2 < this.LimitAxisRange.y)
					{
						num2 = 0f;
					}
					if (num2 < 0f)
					{
						num2 = -num2;
					}
				}
			}
			if (num2 > this.AngleLimit)
			{
				float value = Mathf.Abs(Mathf.DeltaAngle(num2, this.AngleLimit));
				num = Mathf.InverseLerp(0f, this.AngleLimit, value);
				if (this.LimitSmoothing > Mathf.Epsilon)
				{
					float num3 = Mathf.Lerp(55f, 15f, this.LimitSmoothing);
					this._limiting_angle_newLocal = Quaternion.SlerpUnclamped(this._limiting_angle_targetInLocal, child.LastKeyframeLocalRotation, this.deltaForLerps * num3 * num);
				}
				else
				{
					this._limiting_angle_newLocal = Quaternion.SlerpUnclamped(this._limiting_angle_targetInLocal, child.LastKeyframeLocalRotation, num);
				}
				this._limiting_angle_ToTargetRot = child.ParentBone.transform.rotation.QToWorld(this._limiting_angle_newLocal);
				this._limiting_limitPosition = child.ParentBone.ProceduralPosition + this._limiting_angle_ToTargetRot * Vector3.Scale(child.transform.lossyScale, child.LastKeyframeLocalPosition);
			}
			if (num > Mathf.Epsilon)
			{
				return this._limiting_limitPosition;
			}
			return targetPos;
		}

		// Token: 0x060086D6 RID: 34518 RVA: 0x002FB950 File Offset: 0x002F9B50
		private void MotionInfluenceLimiting()
		{
			if (this.MotionInfluence != 1f)
			{
				this._limiting_influenceOffset = (this.BaseTransform.position - this.previousWorldPosition) * (1f - this.MotionInfluence);
				if (this.MotionInfluenceInY < 1f)
				{
					this._limiting_influenceOffset.y = (this.BaseTransform.position.y - this.previousWorldPosition.y) * (1f - this.MotionInfluenceInY);
				}
				for (int i = 0; i < this.TailSegments.Count; i++)
				{
					this.TailSegments[i].ProceduralPosition += this._limiting_influenceOffset;
					this.TailSegments[i].PreviousPosition += this._limiting_influenceOffset;
				}
				this.GhostChild.ProceduralPosition += this._limiting_influenceOffset;
				this.GhostChild.PreviousPosition += this._limiting_influenceOffset;
			}
		}

		// Token: 0x060086D7 RID: 34519 RVA: 0x002FBA70 File Offset: 0x002F9C70
		private void CalculateGravityPositionOffsetForSegment(TailAnimator2.TailSegment bone)
		{
			this._tc_segmentGravityOffset = (bone.Gravity + this.WindEffect) * bone.BoneLengthScaled;
			this._tc_segmentGravityToParentDir = bone.ProceduralPosition - bone.ParentBone.ProceduralPosition;
			this._tc_preGravOff = (this._tc_segmentGravityToParentDir + this._tc_segmentGravityOffset).normalized * this._tc_segmentGravityToParentDir.magnitude;
			bone.ProceduralPosition = bone.ParentBone.ProceduralPosition + this._tc_preGravOff;
		}

		// Token: 0x060086D8 RID: 34520 RVA: 0x002FBB08 File Offset: 0x002F9D08
		private void Axis2DLimit(TailAnimator2.TailSegment child)
		{
			child.ProceduralPosition -= child.ParentBone.transform.VAxis2DLimit(child.ParentBone.ProceduralPosition, child.ProceduralPosition, this.Axis2D);
		}

		// Token: 0x060086D9 RID: 34521 RVA: 0x002FBB44 File Offset: 0x002F9D44
		public float GetDistanceMeasure(Vector3 targetPosition)
		{
			if (this.DistanceWithoutY)
			{
				Vector3 vector = this.BaseTransform.position + this.BaseTransform.TransformVector(this.DistanceMeasurePoint);
				return Vector2.Distance(new Vector2(vector.x, vector.z), new Vector2(targetPosition.x, targetPosition.z));
			}
			return Vector3.Distance(this.BaseTransform.position + this.BaseTransform.TransformVector(this.DistanceMeasurePoint), targetPosition);
		}

		// Token: 0x060086DA RID: 34522 RVA: 0x002FBBCC File Offset: 0x002F9DCC
		private void MaxDistanceCalculations()
		{
			if (this.DistanceFrom != null)
			{
				this.finalDistanceFrom = this.DistanceFrom;
			}
			else if (this.finalDistanceFrom == null)
			{
				if (this._distanceFrom_Auto == null)
				{
					Camera camera = Camera.main;
					if (camera)
					{
						this._distanceFrom_Auto = camera.transform;
					}
					else if (!this.wasCameraSearch)
					{
						camera = UnityEngine.Object.FindObjectOfType<Camera>();
						if (camera)
						{
							this._distanceFrom_Auto = camera.transform;
						}
						this.wasCameraSearch = true;
					}
				}
				this.finalDistanceFrom = this._distanceFrom_Auto;
			}
			if (this.MaximumDistance > 0f && this.finalDistanceFrom != null)
			{
				if (!this.maxDistanceExceed)
				{
					if (this.GetDistanceMeasure(this.finalDistanceFrom.position) > this.MaximumDistance + this.MaximumDistance * this.MaxOutDistanceFactor)
					{
						this.maxDistanceExceed = true;
					}
					this.distanceWeight += Time.unscaledDeltaTime * (1f / this.FadeDuration);
					if (this.distanceWeight > 1f)
					{
						this.distanceWeight = 1f;
						return;
					}
				}
				else
				{
					if (this.GetDistanceMeasure(this.finalDistanceFrom.position) <= this.MaximumDistance)
					{
						this.maxDistanceExceed = false;
					}
					this.distanceWeight -= Time.unscaledDeltaTime * (1f / this.FadeDuration);
					if (this.distanceWeight < 0f)
					{
						this.distanceWeight = 0f;
						return;
					}
				}
			}
			else
			{
				this.maxDistanceExceed = false;
				this.distanceWeight = 1f;
			}
		}

		// Token: 0x060086DB RID: 34523 RVA: 0x002FBD5C File Offset: 0x002F9F5C
		private Vector3 TailCalculations_SmoothPosition(Vector3 from, Vector3 to, TailAnimator2.TailSegment bone)
		{
			if (this.SmoothingStyle == TailAnimator2.EAnimationStyle.Accelerating)
			{
				return this.TailCalculations_SmoothPositionSmoothDamp(from, to, ref bone.VelocityHelper, bone.PositionSpeed);
			}
			if (this.SmoothingStyle == TailAnimator2.EAnimationStyle.Quick)
			{
				return this.TailCalculations_SmoothPositionLerp(from, to, bone.PositionSpeed);
			}
			return this.TailCalculations_SmoothPositionLinear(from, to, bone.PositionSpeed);
		}

		// Token: 0x060086DC RID: 34524 RVA: 0x002FBDAC File Offset: 0x002F9FAC
		private Vector3 TailCalculations_SmoothPositionLerp(Vector3 from, Vector3 to, float speed)
		{
			return Vector3.Lerp(from, to, this.secPeriodDelta * speed);
		}

		// Token: 0x060086DD RID: 34525 RVA: 0x002FBDC0 File Offset: 0x002F9FC0
		private Vector3 TailCalculations_SmoothPositionSmoothDamp(Vector3 from, Vector3 to, ref Vector3 velo, float speed)
		{
			return Vector3.SmoothDamp(from, to, ref velo, Mathf.LerpUnclamped(0.08f, 0.0001f, Mathf.Sqrt(Mathf.Sqrt(speed))), float.PositiveInfinity, this.rateDelta);
		}

		// Token: 0x060086DE RID: 34526 RVA: 0x002FBDF0 File Offset: 0x002F9FF0
		private Vector3 TailCalculations_SmoothPositionLinear(Vector3 from, Vector3 to, float speed)
		{
			return Vector3.MoveTowards(from, to, this.deltaForLerps * speed * 45f);
		}

		// Token: 0x060086DF RID: 34527 RVA: 0x002FBE08 File Offset: 0x002FA008
		private Quaternion TailCalculations_SmoothRotation(Quaternion from, Quaternion to, TailAnimator2.TailSegment bone)
		{
			if (this.SmoothingStyle == TailAnimator2.EAnimationStyle.Accelerating)
			{
				return this.TailCalculations_SmoothRotationSmoothDamp(from, to, ref bone.QVelocityHelper, bone.RotationSpeed);
			}
			if (this.SmoothingStyle == TailAnimator2.EAnimationStyle.Quick)
			{
				return this.TailCalculations_SmoothRotationLerp(from, to, bone.RotationSpeed);
			}
			return this.TailCalculations_SmoothRotationLinear(from, to, bone.RotationSpeed);
		}

		// Token: 0x060086E0 RID: 34528 RVA: 0x002FBE58 File Offset: 0x002FA058
		private Quaternion TailCalculations_SmoothRotationLerp(Quaternion from, Quaternion to, float speed)
		{
			return Quaternion.Lerp(from, to, this.secPeriodDelta * speed);
		}

		// Token: 0x060086E1 RID: 34529 RVA: 0x002FBE6C File Offset: 0x002FA06C
		private Quaternion TailCalculations_SmoothRotationSmoothDamp(Quaternion from, Quaternion to, ref Quaternion velo, float speed)
		{
			return from.SmoothDampRotation(to, ref velo, Mathf.LerpUnclamped(0.25f, 0.0001f, Mathf.Sqrt(Mathf.Sqrt(speed))), this.rateDelta);
		}

		// Token: 0x060086E2 RID: 34530 RVA: 0x002FBE98 File Offset: 0x002FA098
		private Quaternion TailCalculations_SmoothRotationLinear(Quaternion from, Quaternion to, float speed)
		{
			return Quaternion.RotateTowards(from, to, speed * this.deltaForLerps * 1600f);
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060086E3 RID: 34531 RVA: 0x002FBEB0 File Offset: 0x002FA0B0
		// (set) Token: 0x060086E4 RID: 34532 RVA: 0x002FBEB8 File Offset: 0x002FA0B8
		public float _TC_TailLength { get; private set; }

		// Token: 0x060086E5 RID: 34533 RVA: 0x002FBEC4 File Offset: 0x002FA0C4
		private void TailCalculations_Begin()
		{
			if (this.IncludeParent)
			{
				this._tc_startI = 0;
				this._tc_rootBone = this.TailSegments[0];
			}
			else
			{
				this._tc_startI = 1;
				if (this.TailSegments.Count > 1)
				{
					this._tc_rootBone = this.TailSegments[1];
				}
				else
				{
					this._tc_rootBone = this.TailSegments[0];
					this._tc_startI = -1;
				}
			}
			this._tc_startII = this._tc_startI + 1;
			if (this._tc_startII > this.TailSegments.Count - 1)
			{
				this._tc_startII = -1;
			}
			if (this.Deflection > Mathf.Epsilon && !this._pp_initialized)
			{
				this.InitializePostProcessing();
			}
			if (this.Tangle < 0f)
			{
				this._tc_tangle = Mathf.LerpUnclamped(1f, 1.5f, this.Tangle + 1f);
				return;
			}
			this._tc_tangle = Mathf.LerpUnclamped(1f, -4f, this.Tangle);
		}

		// Token: 0x060086E6 RID: 34534 RVA: 0x002FBFC8 File Offset: 0x002FA1C8
		private void TailSegments_UpdateRootFeatures()
		{
			if (this.UseWaving)
			{
				this.Waving_AutoSwingUpdate();
				this._tc_startBoneRotOffset = this.WavingRotationOffset * this.RotationOffset;
			}
			else
			{
				this._tc_startBoneRotOffset = this.RotationOffset;
			}
			if (this.Sustain > Mathf.Epsilon)
			{
				this.Waving_SustainUpdate();
			}
			if (this.PostProcessingNeeded())
			{
				this.PostProcessing_Begin();
			}
		}

		// Token: 0x060086E7 RID: 34535 RVA: 0x002FC02C File Offset: 0x002FA22C
		private void TailCalculations_SegmentPreProcessingStack(TailAnimator2.TailSegment child)
		{
			if (!this.UseCollision)
			{
				if (this.AngleLimit < 181f)
				{
					child.ProceduralPosition = this.AngleLimiting(child, child.ProceduralPosition);
				}
				if (child.PositionSpeed < 1f)
				{
					child.ProceduralPosition = this.TailCalculations_SmoothPosition(child.PreviousPosition, child.ProceduralPosition, child);
				}
			}
			else
			{
				if (child.PositionSpeed < 1f)
				{
					child.ProceduralPosition = this.TailCalculations_SmoothPosition(child.PreviousPosition, child.ProceduralPosition, child);
				}
				this.TailCalculations_ComputeSegmentCollisions(child, ref child.ProceduralPosition);
				if (this.AngleLimit < 181f)
				{
					child.ProceduralPosition = this.AngleLimiting(child, child.ProceduralPosition);
				}
			}
			if (this.MaxStretching < 1f)
			{
				this.StretchingLimiting(child);
			}
			if (!child.Gravity.VIsZero() || this.UseWind)
			{
				this.CalculateGravityPositionOffsetForSegment(child);
			}
			if (this.Axis2D > 0)
			{
				this.Axis2DLimit(child);
			}
		}

		// Token: 0x060086E8 RID: 34536 RVA: 0x002FC11C File Offset: 0x002FA31C
		private void TailCalculations_SegmentPostProcessing(TailAnimator2.TailSegment bone)
		{
			if (this.Deflection > Mathf.Epsilon)
			{
				this.Deflection_SegmentOffsetSimple(bone, ref bone.ProceduralPosition);
			}
		}

		// Token: 0x060086E9 RID: 34537 RVA: 0x002FC138 File Offset: 0x002FA338
		private void TailCalculations_SegmentRotation(TailAnimator2.TailSegment child, Vector3 localOffset)
		{
			this._tc_lookRot = Quaternion.FromToRotation(child.ParentBone.transform.TransformDirection(localOffset), child.ProceduralPositionWeightBlended - child.ParentBone.ProceduralPositionWeightBlended);
			this._tc_targetParentRot = this._tc_lookRot * child.ParentBone.transform.rotation;
			if (this.AnimateRoll)
			{
				this._tc_targetParentRot = Quaternion.Lerp(child.ParentBone.TrueTargetRotation, this._tc_targetParentRot, this.deltaForLerps * Mathf.LerpUnclamped(10f, 60f, child.RotationSpeed));
			}
			child.ParentBone.TrueTargetRotation = this._tc_targetParentRot;
			child.ParentBone.PreviousPosReferenceRotation = child.ParentBone.PosRefRotation;
			if (!this.AnimateRoll && child.RotationSpeed < 1f)
			{
				this._tc_targetParentRot = this.TailCalculations_SmoothRotation(child.ParentBone.PosRefRotation, this._tc_targetParentRot, child);
			}
			child.ParentBone.PosRefRotation = this._tc_targetParentRot;
		}

		// Token: 0x060086EA RID: 34538 RVA: 0x002FC244 File Offset: 0x002FA444
		private void TailCalculations_SegmentRotationDetached(TailAnimator2.TailSegment child, Vector3 localOffset)
		{
			this._tc_lookRot = Quaternion.FromToRotation(child.ParentBone.transform.TransformDirection(localOffset), child.ProceduralPositionWeightBlended - child.ParentBone.ProceduralPositionWeightBlended);
			this._tc_targetParentRot = this._tc_lookRot * child.transform.rotation;
			if (this.AnimateRoll)
			{
				this._tc_targetParentRot = Quaternion.Lerp(child.ParentBone.TrueTargetRotation, this._tc_targetParentRot, this.deltaForLerps * Mathf.LerpUnclamped(10f, 60f, child.RotationSpeed));
			}
			child.ParentBone.TrueTargetRotation = this._tc_targetParentRot;
			child.ParentBone.PreviousPosReferenceRotation = child.ParentBone.PosRefRotation;
			if (!this.AnimateRoll && child.RotationSpeed < 1f)
			{
				this._tc_targetParentRot = this.TailCalculations_SmoothRotation(child.ParentBone.PosRefRotation, this._tc_targetParentRot, child);
			}
			child.ParentBone.PosRefRotation = this._tc_targetParentRot;
		}

		// Token: 0x060086EB RID: 34539 RVA: 0x002FC34C File Offset: 0x002FA54C
		private void TailCalculations_ApplySegmentMotion(TailAnimator2.TailSegment child)
		{
			child.ParentBone.transform.rotation = child.ParentBone.TrueTargetRotation;
			child.transform.position = child.ProceduralPositionWeightBlended;
			child.RefreshFinalPos(child.ProceduralPositionWeightBlended);
			child.ParentBone.RefreshFinalRot(child.ParentBone.TrueTargetRotation);
		}

		// Token: 0x060086EC RID: 34540 RVA: 0x002FC3A8 File Offset: 0x002FA5A8
		private void TailSegment_PrepareBoneLength(TailAnimator2.TailSegment child)
		{
			child.BoneDimensionsScaled = Vector3.Scale(child.ParentBone.transform.lossyScale * child.LengthMultiplier, child.LastKeyframeLocalPosition);
			child.BoneLengthScaled = child.BoneDimensionsScaled.magnitude;
		}

		// Token: 0x060086ED RID: 34541 RVA: 0x002FC3E8 File Offset: 0x002FA5E8
		private void TailSegment_PrepareMotionParameters(TailAnimator2.TailSegment child)
		{
			this._sg_curly = Mathf.LerpUnclamped(0.5f, 0.125f, child.Curling);
			this._sg_springVelo = Mathf.LerpUnclamped(0.65f, 0.9f, child.Springiness);
			this._sg_curly = Mathf.Lerp(this._sg_curly, Mathf.LerpUnclamped(0.95f, 0.135f, child.Curling), child.Slithery);
			this._sg_springVelo = Mathf.Lerp(this._sg_springVelo, Mathf.LerpUnclamped(0.1f, 0.85f, child.Springiness), child.Slithery);
		}

		// Token: 0x060086EE RID: 34542 RVA: 0x002FC484 File Offset: 0x002FA684
		private void TailSegment_PrepareVelocity(TailAnimator2.TailSegment child)
		{
			this._sg_push = child.ProceduralPosition - child.PreviousPosition;
			child.PreviousPosition = child.ProceduralPosition;
			float num = this._sg_springVelo;
			if (child.CollisionContactFlag)
			{
				num *= child.Slippery;
			}
			child.ProceduralPosition += this._sg_push * num;
			child.PreviousPush = this._sg_push;
		}

		// Token: 0x060086EF RID: 34543 RVA: 0x002FC4F8 File Offset: 0x002FA6F8
		private void TailSegment_PrepareRotation(TailAnimator2.TailSegment child)
		{
			this._sg_targetChildWorldPosInParentFront = child.ParentBone.ProceduralPosition + this.TailSegment_GetSwingRotation(child, this._sg_slitFactor) * child.BoneDimensionsScaled;
		}

		// Token: 0x060086F0 RID: 34544 RVA: 0x002FC528 File Offset: 0x002FA728
		private void TailSegment_PrepareRotationDetached(TailAnimator2.TailSegment child)
		{
			this._sg_targetChildWorldPosInParentFront = child.ParentBone.ProceduralPosition + this.TailSegment_GetSwingRotationDetached(child, this._sg_slitFactor) * child.BoneDimensionsScaled;
		}

		// Token: 0x060086F1 RID: 34545 RVA: 0x002FC558 File Offset: 0x002FA758
		private void TailSegment_BaseSwingProcessing(TailAnimator2.TailSegment child)
		{
			this._sg_slitFactor = child.Slithery;
			if (child.CollisionContactRelevancy > 0f)
			{
				this._sg_slitFactor = this.ReflectCollision;
			}
			this._sg_dirToTargetParentFront = this._sg_targetChildWorldPosInParentFront - child.ProceduralPosition;
			if (this.UnifyBendiness > 0f)
			{
				child.ProceduralPosition += this._sg_dirToTargetParentFront * this.secPeriodDelta * this._sg_curly * this.TailSegment_GetUnifiedBendinessMultiplier(child);
			}
			else
			{
				child.ProceduralPosition += this._sg_dirToTargetParentFront * this._sg_curly * this.secPeriodDelta;
			}
			if (this.Tangle != 0f && child.Slithery >= 1f)
			{
				child.ProceduralPosition = Vector3.LerpUnclamped(child.ProceduralPosition, this._sg_targetChildWorldPosInParentFront, this._tc_tangle);
			}
		}

		// Token: 0x060086F2 RID: 34546 RVA: 0x002FC650 File Offset: 0x002FA850
		private void TailSegment_PreRotationPositionBlend(TailAnimator2.TailSegment child)
		{
			if (child.BlendValue * this.conditionalWeight < 1f)
			{
				child.ProceduralPositionWeightBlended = Vector3.LerpUnclamped(child.transform.position, child.ProceduralPosition, child.BlendValue * this.conditionalWeight);
				return;
			}
			child.ProceduralPositionWeightBlended = child.ProceduralPosition;
		}

		// Token: 0x060086F3 RID: 34547 RVA: 0x002FC6A8 File Offset: 0x002FA8A8
		private Quaternion TailSegment_RotationSlithery(TailAnimator2.TailSegment child)
		{
			if (!child.Curving.QIsZero())
			{
				return this.GetSlitheryReferenceRotation(child) * child.Curving * child.ParentBone.LastKeyframeLocalRotation;
			}
			return this.GetSlitheryReferenceRotation(child) * child.ParentBone.LastKeyframeLocalRotation;
		}

		// Token: 0x060086F4 RID: 34548 RVA: 0x002FC6FC File Offset: 0x002FA8FC
		private Quaternion TailSegment_RotationSlitheryDetached(TailAnimator2.TailSegment child)
		{
			if (!child.Curving.QIsZero())
			{
				return this.GetSlitheryReferenceRotation(child) * child.Curving * child.ParentBone.InitialLocalRotation;
			}
			return this.GetSlitheryReferenceRotation(child) * child.ParentBone.InitialLocalRotation;
		}

		// Token: 0x060086F5 RID: 34549 RVA: 0x002FC750 File Offset: 0x002FA950
		private Quaternion GetSlitheryReferenceRotation(TailAnimator2.TailSegment child)
		{
			if (child.Slithery <= 1f)
			{
				return child.ParentBone.ParentBone.PosRefRotation;
			}
			return Quaternion.LerpUnclamped(child.ParentBone.ParentBone.PosRefRotation, child.ParentBone.ParentBone.PreviousPosReferenceRotation, (child.Slithery - 1f) * 5f);
		}

		// Token: 0x060086F6 RID: 34550 RVA: 0x002FC7B4 File Offset: 0x002FA9B4
		private Quaternion TailSegment_RotationStiff(TailAnimator2.TailSegment child)
		{
			if (!child.Curving.QIsZero())
			{
				return child.ParentBone.transform.rotation * this.MultiplyQ(child.Curving, (float)child.Index * 2f);
			}
			return child.ParentBone.transform.rotation;
		}

		// Token: 0x060086F7 RID: 34551 RVA: 0x002FC810 File Offset: 0x002FAA10
		private Quaternion TailSegment_GetSwingRotation(TailAnimator2.TailSegment child, float curlFactor)
		{
			if (curlFactor >= 1f)
			{
				return this.TailSegment_RotationSlithery(child);
			}
			if (curlFactor > Mathf.Epsilon)
			{
				return Quaternion.LerpUnclamped(this.TailSegment_RotationStiff(child), this.TailSegment_RotationSlithery(child), curlFactor);
			}
			return this.TailSegment_RotationStiff(child);
		}

		// Token: 0x060086F8 RID: 34552 RVA: 0x002FC848 File Offset: 0x002FAA48
		private Quaternion TailSegment_GetSwingRotationDetached(TailAnimator2.TailSegment child, float curlFactor)
		{
			if (curlFactor >= 1f)
			{
				return this.TailSegment_RotationSlitheryDetached(child);
			}
			if (curlFactor > Mathf.Epsilon)
			{
				return Quaternion.LerpUnclamped(this.TailSegment_RotationStiff(child), this.TailSegment_RotationSlitheryDetached(child), curlFactor);
			}
			return this.TailSegment_RotationStiff(child);
		}

		// Token: 0x060086F9 RID: 34553 RVA: 0x002FC880 File Offset: 0x002FAA80
		private float TailSegment_GetUnifiedBendinessMultiplier(TailAnimator2.TailSegment child)
		{
			float num = child.BoneLength / this._TC_TailLength;
			num = Mathf.Pow(num, 0.5f);
			if (num == 0f)
			{
				num = 1f;
			}
			float num2 = this._sg_curly / num / 2f;
			num2 = Mathf.LerpUnclamped(this._sg_curly, num2, this.UnifyBendiness);
			if (num2 < 0.15f)
			{
				num2 = 0.15f;
			}
			else if (num2 > 1.4f)
			{
				num2 = 1.4f;
			}
			return num2;
		}

		// Token: 0x060086FA RID: 34554 RVA: 0x002FC8F8 File Offset: 0x002FAAF8
		public void TailSegments_UpdateCoordsForRootBone(TailAnimator2.TailSegment parent)
		{
			TailAnimator2.TailSegment tailSegment = this.TailSegments[0];
			tailSegment.transform.localRotation = tailSegment.LastKeyframeLocalRotation * this._tc_startBoneRotOffset;
			parent.PreviousPosReferenceRotation = parent.PosRefRotation;
			parent.PosRefRotation = parent.transform.rotation;
			parent.PreviousPosition = parent.ProceduralPosition;
			parent.ProceduralPosition = parent.transform.position;
			if (this.DetachChildren)
			{
				tailSegment.TrueTargetRotation = tailSegment.transform.rotation;
			}
			parent.RefreshFinalPos(parent.transform.position);
			parent.ProceduralPositionWeightBlended = parent.ProceduralPosition;
			if (parent.ParentBone.transform != null)
			{
				parent.ParentBone.PreviousPosReferenceRotation = parent.ParentBone.PosRefRotation;
				parent.ParentBone.PreviousPosition = parent.ParentBone.ProceduralPosition;
				parent.ParentBone.ProceduralPosition = parent.ParentBone.transform.position;
				parent.ParentBone.PosRefRotation = parent.ParentBone.transform.rotation;
				parent.ParentBone.ProceduralPositionWeightBlended = parent.ParentBone.ProceduralPosition;
			}
			this.TailSegments[this._tc_startI].ChildBone.PreviousPosition += this._waving_sustain;
			tailSegment.RefreshKeyLocalPosition();
		}

		// Token: 0x060086FB RID: 34555 RVA: 0x002FCA5C File Offset: 0x002FAC5C
		public void TailCalculations_UpdateArtificialChildBone(TailAnimator2.TailSegment child)
		{
			if (this.DetachChildren)
			{
				this.TailSegment_PrepareRotationDetached(child);
			}
			else
			{
				this.TailSegment_PrepareRotation(child);
			}
			this.TailSegment_BaseSwingProcessing(child);
			if (child.PositionSpeed < 1f)
			{
				child.ProceduralPosition = this.TailCalculations_SmoothPosition(child.PreviousPosition, child.ProceduralPosition, child);
			}
			if (this.MaxStretching < 1f)
			{
				this.StretchingLimiting(child);
			}
			if (!child.Gravity.VIsZero() || this.UseWind)
			{
				this.CalculateGravityPositionOffsetForSegment(child);
			}
			if (this.Axis2D > 0)
			{
				this.Axis2DLimit(child);
			}
			child.CollisionContactRelevancy = -1f;
			if (child.BlendValue * this.conditionalWeight < 1f)
			{
				child.ProceduralPositionWeightBlended = Vector3.LerpUnclamped(child.ParentBone.transform.TransformPoint(child.LastKeyframeLocalPosition), child.ProceduralPosition, child.BlendValue * this.conditionalWeight);
				return;
			}
			child.ProceduralPositionWeightBlended = child.ProceduralPosition;
		}

		// Token: 0x060086FC RID: 34556 RVA: 0x002FCB50 File Offset: 0x002FAD50
		public void Editor_TailCalculations_RefreshArtificialParentBone()
		{
			this.GhostParent.ProceduralPosition = this.GhostParent.transform.position + this.GhostParent.transform.rotation.TransformVector(this.GhostParent.transform.lossyScale, this.GhostParent.LocalOffset);
		}

		// Token: 0x060086FD RID: 34557 RVA: 0x002FCBB0 File Offset: 0x002FADB0
		private void SimulateTailMotionFrame(bool pp)
		{
			this.TailSegments_UpdateRootFeatures();
			this.TailSegments_UpdateCoordsForRootBone(this._tc_rootBone);
			if (pp)
			{
				this.PostProcessing_ReferenceUpdate();
			}
			if (this._tc_startI > -1)
			{
				TailAnimator2.TailSegment tailSegment = this.TailSegments[this._tc_startI];
				if (!this.DetachChildren)
				{
					while (tailSegment != this.GhostChild)
					{
						tailSegment.BoneDimensionsScaled = Vector3.Scale(tailSegment.ParentBone.transform.lossyScale * tailSegment.LengthMultiplier, tailSegment.LastKeyframeLocalPosition);
						tailSegment.BoneLengthScaled = tailSegment.BoneDimensionsScaled.magnitude;
						this.TailSegment_PrepareBoneLength(tailSegment);
						this.TailSegment_PrepareMotionParameters(tailSegment);
						this.TailSegment_PrepareVelocity(tailSegment);
						tailSegment = tailSegment.ChildBone;
					}
				}
				else
				{
					while (tailSegment != this.GhostChild)
					{
						tailSegment.BoneDimensionsScaled = Vector3.Scale(tailSegment.ParentBone.transform.lossyScale * tailSegment.LengthMultiplier, tailSegment.InitialLocalPosition);
						tailSegment.BoneLengthScaled = tailSegment.BoneDimensionsScaled.magnitude;
						this.TailSegment_PrepareMotionParameters(tailSegment);
						this.TailSegment_PrepareVelocity(tailSegment);
						tailSegment = tailSegment.ChildBone;
					}
				}
			}
			this.TailSegment_PrepareBoneLength(this.GhostChild);
			this.TailSegment_PrepareMotionParameters(this.GhostChild);
			this.TailSegment_PrepareVelocity(this.GhostChild);
			if (this._tc_startII > -1)
			{
				TailAnimator2.TailSegment tailSegment2 = this.TailSegments[this._tc_startII];
				if (!this.DetachChildren)
				{
					while (tailSegment2 != this.GhostChild)
					{
						this.TailSegment_PrepareRotation(tailSegment2);
						this.TailSegment_BaseSwingProcessing(tailSegment2);
						this.TailCalculations_SegmentPreProcessingStack(tailSegment2);
						if (pp)
						{
							this.TailCalculations_SegmentPostProcessing(tailSegment2);
						}
						this.TailSegment_PreRotationPositionBlend(tailSegment2);
						tailSegment2 = tailSegment2.ChildBone;
					}
				}
				else
				{
					while (tailSegment2 != this.GhostChild)
					{
						this.TailSegment_PrepareRotationDetached(tailSegment2);
						this.TailSegment_BaseSwingProcessing(tailSegment2);
						this.TailCalculations_SegmentPreProcessingStack(tailSegment2);
						if (pp)
						{
							this.TailCalculations_SegmentPostProcessing(tailSegment2);
						}
						this.TailSegment_PreRotationPositionBlend(tailSegment2);
						tailSegment2 = tailSegment2.ChildBone;
					}
				}
			}
			this.TailCalculations_UpdateArtificialChildBone(this.GhostChild);
		}

		// Token: 0x060086FE RID: 34558 RVA: 0x002FCD88 File Offset: 0x002FAF88
		private void UpdateTailAlgorithm()
		{
			this.TailCalculations_Begin();
			if (this.framesToSimulate != 0)
			{
				if (this.UseCollision)
				{
					this.BeginCollisionsUpdate();
				}
				bool pp = this.PostProcessingNeeded();
				this.MotionInfluenceLimiting();
				for (int i = 0; i < this.framesToSimulate; i++)
				{
					this.SimulateTailMotionFrame(pp);
				}
				this.TailSegments[this._tc_startI].transform.position = this.TailSegments[this._tc_startI].ProceduralPositionWeightBlended;
				this.TailSegments[this._tc_startI].RefreshFinalPos(this.TailSegments[this._tc_startI].ProceduralPositionWeightBlended);
				if (!this.DetachChildren)
				{
					if (this._tc_startII > -1)
					{
						for (TailAnimator2.TailSegment tailSegment = this.TailSegments[this._tc_startII]; tailSegment != this.GhostChild; tailSegment = tailSegment.ChildBone)
						{
							this.TailCalculations_SegmentRotation(tailSegment, tailSegment.LastKeyframeLocalPosition);
							this.TailCalculations_ApplySegmentMotion(tailSegment);
						}
					}
				}
				else if (this._tc_startII > -1)
				{
					for (TailAnimator2.TailSegment tailSegment2 = this.TailSegments[this._tc_startII]; tailSegment2 != this.GhostChild; tailSegment2 = tailSegment2.ChildBone)
					{
						this.TailCalculations_SegmentRotation(tailSegment2, tailSegment2.InitialLocalPosition);
						this.TailCalculations_ApplySegmentMotion(tailSegment2);
					}
				}
				this.TailCalculations_SegmentRotation(this.GhostChild, this.GhostChild.LastKeyframeLocalPosition);
				this.GhostChild.ParentBone.transform.rotation = this.GhostChild.ParentBone.TrueTargetRotation;
				this.GhostChild.ParentBone.RefreshFinalRot(this.GhostChild.ParentBone.TrueTargetRotation);
				if (this.GhostChild.transform)
				{
					this.GhostChild.RefreshFinalPos(this.GhostChild.transform.position);
					this.GhostChild.RefreshFinalRot(this.GhostChild.transform.rotation);
					return;
				}
			}
			else
			{
				if (this.InterpolateRate)
				{
					this.secPeriodDelta = this.rateDelta / 24f;
					this.deltaForLerps = this.secPeriodDelta;
					this.SimulateTailMotionFrame(this.PostProcessingNeeded());
					if (this._tc_startII > -1)
					{
						for (TailAnimator2.TailSegment tailSegment3 = this.TailSegments[this._tc_startII]; tailSegment3 != this.GhostChild; tailSegment3 = tailSegment3.ChildBone)
						{
							this.TailCalculations_SegmentRotation(tailSegment3, tailSegment3.LastKeyframeLocalPosition);
							this.TailCalculations_ApplySegmentMotion(tailSegment3);
						}
					}
					this.TailCalculations_SegmentRotation(this.GhostChild, this.GhostChild.LastKeyframeLocalPosition);
					this.GhostChild.ParentBone.transform.rotation = this.GhostChild.ParentBone.TrueTargetRotation;
					this.GhostChild.ParentBone.RefreshFinalRot(this.GhostChild.ParentBone.TrueTargetRotation);
					return;
				}
				if (this._tc_startI > -1)
				{
					TailAnimator2.TailSegment tailSegment4 = this.TailSegments[this._tc_startI];
					while (tailSegment4 != null && tailSegment4.transform)
					{
						tailSegment4.transform.position = tailSegment4.LastFinalPosition;
						tailSegment4.transform.rotation = tailSegment4.LastFinalRotation;
						tailSegment4 = tailSegment4.ChildBone;
					}
				}
			}
		}

		// Token: 0x060086FF RID: 34559 RVA: 0x002FD0A4 File Offset: 0x002FB2A4
		private void CheckIfTailAnimatorShouldBeUpdated()
		{
			if (!this.initialized)
			{
				if (this.StartAfterTPose)
				{
					this.startAfterTPoseCounter++;
					if (this.startAfterTPoseCounter > 6)
					{
						this.Init();
					}
				}
				this.updateTailAnimator = false;
				return;
			}
			if (this.UseMaxDistance)
			{
				this.MaxDistanceCalculations();
				this.conditionalWeight = this.OverrideWeight * this.distanceWeight;
			}
			else
			{
				this.conditionalWeight = this.OverrideWeight;
			}
			if (this._forceDisable)
			{
				if (this.FadeDuration > 0f)
				{
					this._forceDisableElapsed += Time.unscaledDeltaTime * (1f / this.FadeDuration);
					if (this._forceDisableElapsed > 1f)
					{
						this._forceDisableElapsed = 1f;
					}
				}
				else
				{
					this._forceDisableElapsed = 1f;
				}
				this.conditionalWeight *= 1f - this._forceDisableElapsed;
			}
			else if (this._forceDisableElapsed > 0f && this.FadeDuration > 0f)
			{
				this._forceDisableElapsed -= Time.unscaledDeltaTime * (1f / this.FadeDuration);
				if (this._forceDisableElapsed < 0f)
				{
					this._forceDisableElapsed = 0f;
				}
				this.conditionalWeight *= 1f - this._forceDisableElapsed;
			}
			if (this.DisabledByInvisibility())
			{
				return;
			}
			if (this.UseCollision && !this.collisionInitialized)
			{
				this.SetupSphereColliders();
			}
			if (this.TailSegments.Count == 0)
			{
				Debug.LogError("[TAIL ANIMATOR] No tail bones defined in " + base.name + " !");
				this.initialized = false;
				this.updateTailAnimator = false;
				return;
			}
			if (this.TailAnimatorAmount * this.conditionalWeight <= Mathf.Epsilon)
			{
				this.wasDisabled = true;
				this.updateTailAnimator = false;
				return;
			}
			if (this.wasDisabled)
			{
				this.User_ReposeTail();
				this.previousWorldPosition = base.transform.position;
				this.wasDisabled = false;
			}
			if (this.IncludeParent && this.TailSegments.Count > 0 && !this.TailSegments[0].transform.parent)
			{
				this.IncludeParent = false;
			}
			if (this.TailSegments.Count < 1)
			{
				this.updateTailAnimator = false;
				return;
			}
			this.updateTailAnimator = true;
		}

		// Token: 0x06008700 RID: 34560 RVA: 0x002FD2E8 File Offset: 0x002FB4E8
		public bool DisabledByInvisibility()
		{
			if (this.OptimizeWithAnimator != null && !this.OptimizeWithAnimator.enabled)
			{
				this.updateTailAnimator = false;
				return true;
			}
			return false;
		}

		// Token: 0x06008701 RID: 34561 RVA: 0x002FD310 File Offset: 0x002FB510
		private void DeltaTimeCalculations()
		{
			if (this.UpdateRate > 0)
			{
				switch (this.DeltaType)
				{
				case TailAnimator2.EFDeltaType.DeltaTime:
				case TailAnimator2.EFDeltaType.SafeDelta:
					this.justDelta = Time.deltaTime / Mathf.Clamp(Time.timeScale, 0.01f, 1f);
					break;
				case TailAnimator2.EFDeltaType.SmoothDeltaTime:
					this.justDelta = Time.smoothDeltaTime;
					break;
				case TailAnimator2.EFDeltaType.UnscaledDeltaTime:
					this.justDelta = Time.unscaledDeltaTime;
					break;
				case TailAnimator2.EFDeltaType.FixedDeltaTime:
					this.justDelta = Time.fixedDeltaTime;
					break;
				}
				this.justDelta *= this.TimeScale;
				this.secPeriodDelta = 1f;
				this.deltaForLerps = this.secPeriodDelta;
				this.rateDelta = 1f / (float)this.UpdateRate;
				this.StableUpdateRateCalculations();
				return;
			}
			switch (this.DeltaType)
			{
			case TailAnimator2.EFDeltaType.DeltaTime:
				this.justDelta = Time.deltaTime;
				break;
			case TailAnimator2.EFDeltaType.SmoothDeltaTime:
				this.justDelta = Time.smoothDeltaTime;
				break;
			case TailAnimator2.EFDeltaType.UnscaledDeltaTime:
				this.justDelta = Time.unscaledDeltaTime;
				break;
			case TailAnimator2.EFDeltaType.FixedDeltaTime:
				this.justDelta = Time.fixedDeltaTime;
				break;
			case TailAnimator2.EFDeltaType.SafeDelta:
				this.justDelta = Mathf.Lerp(this.justDelta, this.GetClampedSmoothDelta(), 0.075f);
				break;
			}
			this.rateDelta = this.justDelta;
			this.deltaForLerps = Mathf.Pow(this.secPeriodDelta, 0.1f) * 0.02f;
			this.justDelta *= this.TimeScale;
			this.secPeriodDelta = Mathf.Min(1f, this.justDelta * 60f);
			this.framesToSimulate = 1;
			this.previousframesToSimulate = 1;
		}

		// Token: 0x06008702 RID: 34562 RVA: 0x002FD4B0 File Offset: 0x002FB6B0
		private void StableUpdateRateCalculations()
		{
			this.previousframesToSimulate = this.framesToSimulate;
			this.collectedDelta += this.justDelta;
			this.framesToSimulate = 0;
			while (this.collectedDelta >= this.rateDelta)
			{
				this.collectedDelta -= this.rateDelta;
				this.framesToSimulate++;
				if (this.framesToSimulate >= 3)
				{
					this.collectedDelta = 0f;
					return;
				}
			}
		}

		// Token: 0x06008703 RID: 34563 RVA: 0x002FD52C File Offset: 0x002FB72C
		private void PreCalibrateBones()
		{
			for (TailAnimator2.TailSegment tailSegment = this.TailSegments[0]; tailSegment != this.GhostChild; tailSegment = tailSegment.ChildBone)
			{
				tailSegment.PreCalibrate();
			}
		}

		// Token: 0x06008704 RID: 34564 RVA: 0x002FD560 File Offset: 0x002FB760
		private void CalibrateBones()
		{
			if (this.UseIK && this.IKBlend > 0f)
			{
				this.UpdateIK();
			}
			this._limiting_stretchingHelperTooLong = Mathf.Lerp(0.4f, 0f, this.MaxStretching);
			this._limiting_stretchingHelperTooShort = this._limiting_stretchingHelperTooLong * 1.5f;
		}

		// Token: 0x06008705 RID: 34565 RVA: 0x002FD5B8 File Offset: 0x002FB7B8
		public void CheckForNullsInGhostChain()
		{
			if (this._TransformsGhostChain == null)
			{
				this._TransformsGhostChain = new List<Transform>();
			}
			for (int i = this._TransformsGhostChain.Count - 1; i >= 0; i--)
			{
				if (this._TransformsGhostChain[i] == null)
				{
					this._TransformsGhostChain.RemoveAt(i);
				}
			}
		}

		// Token: 0x06008706 RID: 34566 RVA: 0x002FD610 File Offset: 0x002FB810
		private float GetClampedSmoothDelta()
		{
			return Mathf.Clamp(Time.smoothDeltaTime, 0f, 0.25f);
		}

		// Token: 0x06008707 RID: 34567 RVA: 0x002FD628 File Offset: 0x002FB828
		private Quaternion MultiplyQ(Quaternion rotation, float times)
		{
			return Quaternion.AngleAxis(rotation.x * 57.29578f * times, Vector3.right) * Quaternion.AngleAxis(rotation.z * 57.29578f * times, Vector3.forward) * Quaternion.AngleAxis(rotation.y * 57.29578f * times, Vector3.up);
		}

		// Token: 0x06008708 RID: 34568 RVA: 0x002FD688 File Offset: 0x002FB888
		public float GetValueFromCurve(int i, AnimationCurve c)
		{
			if (!this.initialized)
			{
				return c.Evaluate((float)i / (float)this._TransformsGhostChain.Count);
			}
			return c.Evaluate(this.TailSegments[i].IndexOverlLength);
		}

		// Token: 0x06008709 RID: 34569 RVA: 0x002FD6C0 File Offset: 0x002FB8C0
		public AnimationCurve ClampCurve(AnimationCurve a, float timeStart, float timeEnd, float lowest, float highest)
		{
			Keyframe[] keys = a.keys;
			for (int i = 0; i < keys.Length; i++)
			{
				if (keys[i].time < timeStart)
				{
					keys[i].time = timeStart;
				}
				else if (keys[i].time > timeEnd)
				{
					keys[i].time = timeEnd;
				}
				if (keys[i].value < lowest)
				{
					keys[i].value = lowest;
				}
				else if (keys[i].value > highest)
				{
					keys[i].value = highest;
				}
			}
			a.keys = keys;
			return a;
		}

		// Token: 0x0600870A RID: 34570 RVA: 0x002FD768 File Offset: 0x002FB968
		public void RefreshTransformsList()
		{
			if (this._TransformsGhostChain == null)
			{
				this._TransformsGhostChain = new List<Transform>();
				return;
			}
			for (int i = this._TransformsGhostChain.Count - 1; i >= 0; i--)
			{
				if (this._TransformsGhostChain[0] == null)
				{
					this._TransformsGhostChain.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600870B RID: 34571 RVA: 0x002FD7C4 File Offset: 0x002FB9C4
		public TailAnimator2.TailSegment GetGhostChild()
		{
			return this.GhostChild;
		}

		// Token: 0x0600870C RID: 34572 RVA: 0x002FD7CC File Offset: 0x002FB9CC
		private IEnumerator LateFixed()
		{
			this.lateFixedIsRunning = true;
			for (;;)
			{
				yield return UnityEngine.CoroutineEx.waitForFixedUpdate;
				this.PreCalibrateBones();
				this.fixedAllow = true;
			}
			yield break;
		}

		// Token: 0x0600870D RID: 34573 RVA: 0x002FD7DC File Offset: 0x002FB9DC
		private void Deflection_BeginUpdate()
		{
			this._defl_treshold = this.DeflectionStartAngle / 90f;
			float smoothTime = this.DeflectionSmooth / 9f;
			for (int i = this._tc_startII; i < this.TailSegments.Count; i++)
			{
				TailAnimator2.TailSegment tailSegment = this._pp_reference[i];
				if (!tailSegment.CheckDeflectionState(this._defl_treshold, smoothTime, this.rateDelta))
				{
					bool flag = true;
					if (this.DeflectOnlyCollisions && tailSegment.CollisionContactRelevancy <= 0f)
					{
						flag = false;
					}
					if (flag)
					{
						this.Deflection_AddDeflectionSource(tailSegment);
					}
					else
					{
						this.Deflection_RemoveDeflectionSource(tailSegment);
					}
				}
				else
				{
					this.Deflection_RemoveDeflectionSource(tailSegment);
				}
			}
		}

		// Token: 0x0600870E RID: 34574 RVA: 0x002FD87C File Offset: 0x002FBA7C
		private void Deflection_RemoveDeflectionSource(TailAnimator2.TailSegment child)
		{
			if (child.DeflectionRestoreState() == null && this._defl_source.Contains(child))
			{
				this._defl_source.Remove(child);
			}
		}

		// Token: 0x0600870F RID: 34575 RVA: 0x002FD8B4 File Offset: 0x002FBAB4
		private void Deflection_AddDeflectionSource(TailAnimator2.TailSegment child)
		{
			if (child.DeflectionRelevant() && !this._defl_source.Contains(child))
			{
				this._defl_source.Add(child);
			}
		}

		// Token: 0x06008710 RID: 34576 RVA: 0x002FD8D8 File Offset: 0x002FBAD8
		private void Deflection_SegmentOffsetSimple(TailAnimator2.TailSegment child, ref Vector3 position)
		{
			if (child.Index == this._tc_startI)
			{
				return;
			}
			float num = 0f;
			for (int i = 0; i < this._defl_source.Count; i++)
			{
				if (child.Index <= this._defl_source[i].Index && child.Index != this._defl_source[i].Index && this._defl_source[i].DeflectionFactor >= num)
				{
					num = this._defl_source[i].DeflectionFactor;
					float a = 0f;
					if (i > 0)
					{
						a = (float)this._defl_source[i].Index;
					}
					float time = Mathf.InverseLerp(a, (float)this._defl_source[i].Index, (float)child.Index);
					Vector3 vector = this._defl_source[i].DeflectionWorldPosition - child.ParentBone.ProceduralPosition;
					Vector3 vector2 = child.ParentBone.ProceduralPosition;
					vector2 += vector.normalized * child.BoneLengthScaled;
					child.ProceduralPosition = Vector3.LerpUnclamped(child.ProceduralPosition, vector2, this.Deflection * this.DeflectionFalloff.Evaluate(time) * this._defl_source[i].DeflectionSmooth);
				}
			}
		}

		// Token: 0x06008711 RID: 34577 RVA: 0x002FDA38 File Offset: 0x002FBC38
		public void User_SetTailTransforms(List<Transform> list)
		{
			this.StartBone = list[0];
			this.EndBone = list[list.Count - 1];
			this._TransformsGhostChain = list;
			this.StartAfterTPose = false;
			this.initialized = false;
			this.Init();
		}

		// Token: 0x06008712 RID: 34578 RVA: 0x002FDA78 File Offset: 0x002FBC78
		public TailAnimator2.TailSegment User_AddTailTransform(Transform transform)
		{
			TailAnimator2.TailSegment tailSegment = new TailAnimator2.TailSegment(transform);
			TailAnimator2.TailSegment tailSegment2 = this.TailSegments[this.TailSegments.Count - 1];
			tailSegment.ParamsFromAll(tailSegment2);
			tailSegment.RefreshFinalPos(tailSegment.transform.position);
			tailSegment.RefreshFinalRot(tailSegment.transform.rotation);
			tailSegment.ProceduralPosition = tailSegment.transform.position;
			tailSegment.PosRefRotation = tailSegment.transform.rotation;
			this._TransformsGhostChain.Add(transform);
			this.TailSegments.Add(tailSegment);
			tailSegment2.SetChildRef(tailSegment);
			tailSegment.SetParentRef(tailSegment2);
			tailSegment.SetChildRef(this.GhostChild);
			this.GhostChild.SetParentRef(tailSegment);
			for (int i = 0; i < this.TailSegments.Count; i++)
			{
				this.TailSegments[i].SetIndex(i, this.TailSegments.Count);
			}
			return tailSegment;
		}

		// Token: 0x06008713 RID: 34579 RVA: 0x002FDB64 File Offset: 0x002FBD64
		public void User_CutEndSegmentsTo(int fromLastTo)
		{
			if (fromLastTo < this.TailSegments.Count)
			{
				this.GhostChild = this.TailSegments[fromLastTo];
				this.GhostChild.SetChildRef(null);
				for (int i = this.TailSegments.Count - 1; i >= fromLastTo; i--)
				{
					this.TailSegments.RemoveAt(i);
					this._TransformsGhostChain.RemoveAt(i);
				}
				return;
			}
			Debug.Log(string.Concat(new string[]
			{
				"[Tail Animator Cutting] Wrong index, you want cut from end to ",
				fromLastTo.ToString(),
				" segment but there are only ",
				this.TailSegments.Count.ToString(),
				" segments!"
			}));
		}

		// Token: 0x06008714 RID: 34580 RVA: 0x002FDC18 File Offset: 0x002FBE18
		public void User_ReposeTail()
		{
			this.GhostParent.Reset();
			for (int i = 0; i < this.TailSegments.Count; i++)
			{
				this.TailSegments[i].Reset();
			}
			this.GhostChild.Reset();
		}

		// Token: 0x06008715 RID: 34581 RVA: 0x002FDC64 File Offset: 0x002FBE64
		public void User_ForceDisabled(bool disable)
		{
			this._forceDisable = disable;
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06008716 RID: 34582 RVA: 0x002FDC70 File Offset: 0x002FBE70
		public string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Tail Animator/Tail Animator Icon Small";
			}
		}

		// Token: 0x06008717 RID: 34583 RVA: 0x002FDC8C File Offset: 0x002FBE8C
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06008718 RID: 34584 RVA: 0x002FDC90 File Offset: 0x002FBE90
		public bool IsInitialized
		{
			get
			{
				return this.initialized;
			}
		}

		// Token: 0x06008719 RID: 34585 RVA: 0x002FDC98 File Offset: 0x002FBE98
		private void OnValidate()
		{
			if (this.UpdateRate < 0)
			{
				this.UpdateRate = 0;
			}
			if (Application.isPlaying)
			{
				this.RefreshSegmentsColliders();
				if (this.UseIK)
				{
					this.IK_ApplyLimitBoneSettings();
				}
			}
			if (this.UsePartialBlend)
			{
				this.ClampCurve(this.BlendCurve, 0f, 1f, 0f, 1f);
			}
		}

		// Token: 0x0600871A RID: 34586 RVA: 0x002FDCFC File Offset: 0x002FBEFC
		public void GetGhostChain()
		{
			if (this._TransformsGhostChain == null)
			{
				this._TransformsGhostChain = new List<Transform>();
			}
			if (this.EndBone == null)
			{
				this._TransformsGhostChain.Clear();
				Transform transform = this.StartBone;
				if (transform == null)
				{
					transform = base.transform;
				}
				this._TransformsGhostChain.Add(transform);
				while (transform.childCount > 0)
				{
					transform = transform.GetChild(0);
					if (!this._TransformsGhostChain.Contains(transform))
					{
						this._TransformsGhostChain.Add(transform);
					}
				}
				this._GhostChainInitCount = this._TransformsGhostChain.Count;
				return;
			}
			List<Transform> list = new List<Transform>();
			Transform transform2 = this.StartBone;
			if (transform2 == null)
			{
				transform2 = base.transform;
			}
			Transform transform3 = this.EndBone;
			list.Add(transform3);
			while (transform3 != null && transform3 != this.StartBone)
			{
				transform3 = transform3.parent;
				if (!list.Contains(transform3))
				{
					list.Add(transform3);
				}
			}
			if (transform3 == null)
			{
				Debug.Log(string.Concat(new string[]
				{
					"[Tail Animator Editor] ",
					this.EndBone.name,
					" is not child of ",
					transform2.name,
					"!"
				}));
				Debug.LogError(string.Concat(new string[]
				{
					"[Tail Animator Editor] ",
					this.EndBone.name,
					" is not child of ",
					transform2.name,
					"!"
				}));
				return;
			}
			if (!list.Contains(transform3))
			{
				list.Add(transform3);
			}
			this._TransformsGhostChain.Clear();
			this._TransformsGhostChain = list;
			this._TransformsGhostChain.Reverse();
			this._GhostChainInitCount = this._TransformsGhostChain.Count;
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x0600871B RID: 34587 RVA: 0x002FDEB8 File Offset: 0x002FC0B8
		public Transform BaseTransform
		{
			get
			{
				if (this._baseTransform)
				{
					return this._baseTransform;
				}
				if (this._TransformsGhostChain != null && this._TransformsGhostChain.Count > 0)
				{
					this._baseTransform = this._TransformsGhostChain[0];
				}
				if (this._baseTransform != null)
				{
					return this._baseTransform;
				}
				return base.transform;
			}
		}

		// Token: 0x0600871C RID: 34588 RVA: 0x002FDF1C File Offset: 0x002FC11C
		private void Start()
		{
			if (this.UpdateAsLast)
			{
				base.enabled = false;
				base.enabled = true;
			}
			if (this.StartAfterTPose)
			{
				this.startAfterTPoseCounter = 6;
				return;
			}
			this.Init();
		}

		// Token: 0x0600871D RID: 34589 RVA: 0x002FDF4C File Offset: 0x002FC14C
		private void Reset()
		{
			Keyframe keyframe = new Keyframe(0f, 0f, 0.1f, 0.1f, 0f, 0.5f);
			Keyframe keyframe2 = new Keyframe(1f, 1f, 5f, 0f, 0.1f, 0f);
			this.DeflectionFalloff = new AnimationCurve(new Keyframe[]
			{
				keyframe,
				keyframe2
			});
		}

		// Token: 0x0600871E RID: 34590 RVA: 0x002FDFC4 File Offset: 0x002FC1C4
		private void Tick()
		{
			using (TimeWarning.New("TailAnimator2:Tick", 0))
			{
				this.CheckIfTailAnimatorShouldBeUpdated();
				this.DeltaTimeCalculations();
				if (this.UseWind)
				{
					this.WindEffectUpdate();
				}
				if (this.AnimatePhysics == TailAnimator2.EFixedMode.None)
				{
					if (this.updateTailAnimator)
					{
						if (this.DetachChildren)
						{
							if (this._tc_rootBone != null && this._tc_rootBone.transform)
							{
								this._tc_rootBone.PreCalibrate();
							}
						}
						else if (this.OverrideKeyframeAnimation < 1f)
						{
							this.PreCalibrateBones();
						}
					}
				}
			}
		}

		// Token: 0x0600871F RID: 34591 RVA: 0x002FE06C File Offset: 0x002FC26C
		private void FixedTick()
		{
			using (TimeWarning.New("TailAnimator2:FixedTick", 0))
			{
				if (this.AnimatePhysics == TailAnimator2.EFixedMode.Basic)
				{
					if (this.updateTailAnimator)
					{
						if (this.DetachChildren)
						{
							if (this._tc_rootBone != null && this._tc_rootBone.transform)
							{
								this._tc_rootBone.PreCalibrate();
							}
						}
						else
						{
							this.fixedUpdated = true;
							this.PreCalibrateBones();
						}
					}
				}
			}
		}

		// Token: 0x06008720 RID: 34592 RVA: 0x002FE0F4 File Offset: 0x002FC2F4
		private void LateTick()
		{
			using (TimeWarning.New("TailAnimator2:LateTick", 0))
			{
				if (this.updateTailAnimator)
				{
					if (this.AnimatePhysics == TailAnimator2.EFixedMode.Late)
					{
						if (!this.lateFixedIsRunning)
						{
							base.StartCoroutine(this.LateFixed());
						}
						if (!this.fixedAllow)
						{
							return;
						}
						this.fixedAllow = false;
					}
					else
					{
						if (this.lateFixedIsRunning)
						{
							base.StopCoroutine(this.LateFixed());
							this.lateFixedIsRunning = false;
						}
						if (this.AnimatePhysics == TailAnimator2.EFixedMode.Basic)
						{
							if (!this.fixedUpdated)
							{
								return;
							}
							this.fixedUpdated = false;
						}
					}
					if (this.DetachChildren)
					{
						TailAnimator2.TailSegment tailSegment = this.TailSegments[0];
						this.TailSegments[0].RefreshKeyLocalPositionAndRotation(tailSegment.InitialLocalPosition, tailSegment.InitialLocalRotation);
						this.TailSegments[0].PreCalibrate();
						tailSegment = this.TailSegments[1];
						if (!this.IncludeParent)
						{
							tailSegment.RefreshKeyLocalPositionAndRotation(tailSegment.InitialLocalPosition, tailSegment.InitialLocalRotation);
							tailSegment.PreCalibrate();
							tailSegment = this.TailSegments[2];
						}
						while (tailSegment != this.GhostChild)
						{
							tailSegment.RefreshKeyLocalPositionAndRotation(tailSegment.InitialLocalPosition, tailSegment.InitialLocalRotation);
							tailSegment.transform.position = this._baseTransform.TransformPoint(tailSegment.InitialLocalPositionInRoot);
							tailSegment.transform.rotation = this._baseTransform.rotation.QToWorld(tailSegment.InitialLocalRotationInRoot);
							tailSegment = tailSegment.ChildBone;
						}
					}
					else if (this.OverrideKeyframeAnimation > 0f)
					{
						if (this.OverrideKeyframeAnimation >= 1f)
						{
							this.PreCalibrateBones();
							for (TailAnimator2.TailSegment tailSegment2 = this.TailSegments[0]; tailSegment2 != this.GhostChild; tailSegment2 = tailSegment2.ChildBone)
							{
								tailSegment2.RefreshKeyLocalPositionAndRotation();
							}
						}
						else
						{
							for (TailAnimator2.TailSegment tailSegment3 = this.TailSegments[0]; tailSegment3 != this.GhostChild; tailSegment3 = tailSegment3.ChildBone)
							{
								tailSegment3.transform.localPosition = Vector3.LerpUnclamped(tailSegment3.transform.localPosition, tailSegment3.InitialLocalPosition, this.OverrideKeyframeAnimation);
								tailSegment3.transform.localRotation = Quaternion.LerpUnclamped(tailSegment3.transform.localRotation, tailSegment3.InitialLocalRotation, this.OverrideKeyframeAnimation);
								tailSegment3.RefreshKeyLocalPositionAndRotation();
							}
						}
					}
					else
					{
						for (TailAnimator2.TailSegment tailSegment4 = this.TailSegments[0]; tailSegment4 != this.GhostChild; tailSegment4 = tailSegment4.ChildBone)
						{
							tailSegment4.RefreshKeyLocalPositionAndRotation();
						}
					}
					this.ExpertParamsUpdate();
					this.ShapingParamsUpdate();
					this.CalibrateBones();
					this.UpdateTailAlgorithm();
					this.EndUpdate();
				}
			}
		}

		// Token: 0x06008721 RID: 34593 RVA: 0x002FE3A0 File Offset: 0x002FC5A0
		private void EndUpdate()
		{
			this.ShapingEndUpdate();
			this.ExpertCurvesEndUpdate();
			this.previousWorldPosition = this.BaseTransform.position;
		}

		// Token: 0x04008002 RID: 32770
		private static ListHashSet<TailAnimator2> components = new ListHashSet<TailAnimator2>();

		// Token: 0x04008003 RID: 32771
		[Tooltip("Using some simple calculations to make tail bend on colliders")]
		public bool UseCollision;

		// Token: 0x04008004 RID: 32772
		[Tooltip("How collision should be detected, world gives you collision on all world colliders but with more use of cpu (using unity's rigidbodies), 'Selective' gives you possibility to detect collision on selected colliders without using Rigidbodies, it also gives smoother motion (deactivated colliders will still detect collision, unless its game object is disabled)")]
		public TailAnimator2.ECollisionSpace CollisionSpace = TailAnimator2.ECollisionSpace.Selective_Fast;

		// Token: 0x04008005 RID: 32773
		public TailAnimator2.ECollisionMode CollisionMode;

		// Token: 0x04008006 RID: 32774
		[Tooltip("If you want to stop checking collision if segment collides with one collider\n\nSegment collision with two or more colliders in the same time with this option enabled can result in stuttery motion")]
		public bool CheapCollision;

		// Token: 0x04008007 RID: 32775
		[Tooltip("Using trigger collider to include encountered colliders into collide with list")]
		public bool DynamicWorldCollidersInclusion;

		// Token: 0x04008008 RID: 32776
		[Tooltip("Radius of trigger collider for dynamic inclusion of colliders")]
		public float InclusionRadius = 1f;

		// Token: 0x04008009 RID: 32777
		public bool IgnoreMeshColliders = true;

		// Token: 0x0400800A RID: 32778
		public List<Collider> IncludedColliders;

		// Token: 0x0400800B RID: 32779
		public List<Collider2D> IncludedColliders2D;

		// Token: 0x0400800D RID: 32781
		protected List<FImp_ColliderData_Base> IncludedCollidersData;

		// Token: 0x0400800E RID: 32782
		protected List<FImp_ColliderData_Base> CollidersDataToCheck;

		// Token: 0x0400800F RID: 32783
		[Tooltip("Capsules can give much more precise collision detection")]
		public int CollidersType;

		// Token: 0x04008010 RID: 32784
		public bool CollideWithOtherTails;

		// Token: 0x04008011 RID: 32785
		[Tooltip("Collision with colliders even if they're disabled (but game object must be enabled)\nHelpful to setup character limbs collisions without need to create new Layer")]
		public bool CollideWithDisabledColliders = true;

		// Token: 0x04008012 RID: 32786
		[Range(0f, 1f)]
		public float CollisionSlippery = 1f;

		// Token: 0x04008013 RID: 32787
		[Range(0f, 1f)]
		[Tooltip("If tail colliding objects should fit to colliders (0) or be reflect from them (Reflecting Only with 'Slithery' parameter greater than ~0.2)")]
		public float ReflectCollision;

		// Token: 0x04008014 RID: 32788
		public AnimationCurve CollidersScaleCurve = AnimationCurve.Linear(0f, 1f, 1f, 1f);

		// Token: 0x04008015 RID: 32789
		public float CollidersScaleMul = 6.5f;

		// Token: 0x04008016 RID: 32790
		[Range(0f, 1f)]
		public float CollisionsAutoCurve = 0.5f;

		// Token: 0x04008017 RID: 32791
		public List<Collider> IgnoredColliders;

		// Token: 0x04008018 RID: 32792
		public List<Collider2D> IgnoredColliders2D;

		// Token: 0x04008019 RID: 32793
		public bool CollidersSameLayer = true;

		// Token: 0x0400801A RID: 32794
		[Tooltip("If you add rigidbodies to each tail segment's collider, collision will work on everything but it will be less optimal, you don't have to add here rigidbodies but then you must have not kinematic rigidbodies on objects segments can collide")]
		public bool CollidersAddRigidbody = true;

		// Token: 0x0400801B RID: 32795
		public float RigidbodyMass = 1f;

		// Token: 0x0400801C RID: 32796
		[global::FPD_Layers]
		public int CollidersLayer;

		// Token: 0x0400801D RID: 32797
		public bool UseSlitheryCurve;

		// Token: 0x0400801E RID: 32798
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1.2f, 0.1f, 0.8f, 1f, 0.9f)]
		public AnimationCurve SlitheryCurve = AnimationCurve.EaseInOut(0f, 0.75f, 1f, 1f);

		// Token: 0x0400801F RID: 32799
		private float lastSlithery = -1f;

		// Token: 0x04008020 RID: 32800
		private Keyframe[] lastSlitheryCurvKeys;

		// Token: 0x04008021 RID: 32801
		public bool UseCurlingCurve;

		// Token: 0x04008022 RID: 32802
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.65f, 0.4f, 1f, 0.9f)]
		public AnimationCurve CurlingCurve = AnimationCurve.EaseInOut(0f, 0.7f, 1f, 0.3f);

		// Token: 0x04008023 RID: 32803
		private float lastCurling = -1f;

		// Token: 0x04008024 RID: 32804
		private Keyframe[] lastCurlingCurvKeys;

		// Token: 0x04008025 RID: 32805
		public bool UseSpringCurve;

		// Token: 0x04008026 RID: 32806
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.9f, 0.7f, 0.2f, 0.9f)]
		public AnimationCurve SpringCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 0f);

		// Token: 0x04008027 RID: 32807
		private float lastSpringiness = -1f;

		// Token: 0x04008028 RID: 32808
		private Keyframe[] lastSpringCurvKeys;

		// Token: 0x04008029 RID: 32809
		public bool UseSlipperyCurve;

		// Token: 0x0400802A RID: 32810
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.2f, 0.9f, 0.6f, 0.9f)]
		public AnimationCurve SlipperyCurve = AnimationCurve.EaseInOut(0f, 0.7f, 1f, 1f);

		// Token: 0x0400802B RID: 32811
		private float lastSlippery = -1f;

		// Token: 0x0400802C RID: 32812
		private Keyframe[] lastSlipperyCurvKeys;

		// Token: 0x0400802D RID: 32813
		public bool UsePosSpeedCurve;

		// Token: 0x0400802E RID: 32814
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.2f, 1f, 0.3f, 0.9f)]
		public AnimationCurve PosCurve = AnimationCurve.EaseInOut(0f, 0.7f, 1f, 1f);

		// Token: 0x0400802F RID: 32815
		private float lastPosSpeeds = -1f;

		// Token: 0x04008030 RID: 32816
		private Keyframe[] lastPosCurvKeys;

		// Token: 0x04008031 RID: 32817
		public bool UseRotSpeedCurve;

		// Token: 0x04008032 RID: 32818
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.7f, 0.7f, 0.7f, 0.9f)]
		public AnimationCurve RotCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.9f);

		// Token: 0x04008033 RID: 32819
		private float lastRotSpeeds = -1f;

		// Token: 0x04008034 RID: 32820
		private Keyframe[] lastRotCurvKeys;

		// Token: 0x04008035 RID: 32821
		[Tooltip("Spreading Tail Animator motion weight over bones")]
		public bool UsePartialBlend;

		// Token: 0x04008036 RID: 32822
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.2f, 0.5f, 0.85f, 1f)]
		public AnimationCurve BlendCurve = AnimationCurve.EaseInOut(0f, 0.95f, 1f, 0.45f);

		// Token: 0x04008037 RID: 32823
		private float lastTailAnimatorAmount = -1f;

		// Token: 0x04008038 RID: 32824
		private Keyframe[] lastBlendCurvKeys;

		// Token: 0x04008039 RID: 32825
		private TailAnimator2.TailSegment _ex_bone;

		// Token: 0x0400803A RID: 32826
		public bool UseIK;

		// Token: 0x0400803B RID: 32827
		private bool ikInitialized;

		// Token: 0x0400803C RID: 32828
		[SerializeField]
		private FIMSpace.FTools.FIK_CCDProcessor IK;

		// Token: 0x0400803D RID: 32829
		[Tooltip("Target object to follow by IK")]
		public Transform IKTarget;

		// Token: 0x0400803E RID: 32830
		public bool IKAutoWeights = true;

		// Token: 0x0400803F RID: 32831
		[Range(0f, 1f)]
		public float IKBaseReactionWeight = 0.65f;

		// Token: 0x04008040 RID: 32832
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.2f, 0.5f, 0.85f, 1f)]
		public AnimationCurve IKReactionWeightCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0.25f);

		// Token: 0x04008041 RID: 32833
		public bool IKAutoAngleLimits = true;

		// Token: 0x04008042 RID: 32834
		[global::FPD_Suffix(0f, 181f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float IKAutoAngleLimit = 40f;

		// Token: 0x04008043 RID: 32835
		[Tooltip("If ik process should work referencing to previously computed CCDIK pose (can be more precise but need more adjusting in weights and angle limits)")]
		public bool IKContinousSolve;

		// Token: 0x04008044 RID: 32836
		[Tooltip("Inverting ik iteration order to generate different pose results - more straight towards target")]
		public bool IkInvertOrder;

		// Token: 0x04008045 RID: 32837
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		[Tooltip("How much IK motion sohuld be used in tail animator motion -> 0: turned off")]
		public float IKBlend = 1f;

		// Token: 0x04008046 RID: 32838
		[Tooltip("If syncing with animator then applying motion of keyframe animation for IK")]
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		public float IKAnimatorBlend = 0.5f;

		// Token: 0x04008047 RID: 32839
		[Tooltip("How much iterations should do CCDIK algorithm in one frame")]
		[Range(1f, 32f)]
		public int IKReactionQuality = 2;

		// Token: 0x04008048 RID: 32840
		[Range(0f, 1f)]
		[Tooltip("Smoothing reactions in CCD IK algorithm")]
		public float IKSmoothing;

		// Token: 0x04008049 RID: 32841
		[Range(0f, 1.5f)]
		public float IKStretchToTarget;

		// Token: 0x0400804A RID: 32842
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.9f, 0.4f, 0.5f, 1f)]
		public AnimationCurve IKStretchCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x0400804B RID: 32843
		public List<TailAnimator2.IKBoneSettings> IKLimitSettings;

		// Token: 0x0400804C RID: 32844
		public bool IKSelectiveChain;

		// Token: 0x0400804D RID: 32845
		private Vector3? _IKCustomPos;

		// Token: 0x0400804E RID: 32846
		private List<TailAnimator2.TailSegment> _pp_reference;

		// Token: 0x0400804F RID: 32847
		private TailAnimator2.TailSegment _pp_ref_rootParent;

		// Token: 0x04008050 RID: 32848
		private TailAnimator2.TailSegment _pp_ref_lastChild;

		// Token: 0x04008051 RID: 32849
		private bool _pp_initialized;

		// Token: 0x04008052 RID: 32850
		[Tooltip("Rotation offset for tail (just first (root) bone is rotated)")]
		public Quaternion RotationOffset = Quaternion.identity;

		// Token: 0x04008053 RID: 32851
		[Tooltip("Rotate each segment a bit to create curving effect")]
		public Quaternion Curving = Quaternion.identity;

		// Token: 0x04008054 RID: 32852
		[Tooltip("Spread curving rotation offset weight over tail segments")]
		public bool UseCurvingCurve;

		// Token: 0x04008055 RID: 32853
		[global::FPD_FixedCurveWindow(0f, -1f, 1f, 1f, 0.75f, 0.75f, 0.75f, 0.85f)]
		public AnimationCurve CurvCurve = AnimationCurve.EaseInOut(0f, 0.75f, 1f, 1f);

		// Token: 0x04008056 RID: 32854
		private Quaternion lastCurving = Quaternion.identity;

		// Token: 0x04008057 RID: 32855
		private Keyframe[] lastCurvingKeys;

		// Token: 0x04008058 RID: 32856
		[Tooltip("Make tail longer or shorter")]
		public float LengthMultiplier = 1f;

		// Token: 0x04008059 RID: 32857
		[Tooltip("Spread length multiplier weight over tail segments")]
		public bool UseLengthMulCurve;

		// Token: 0x0400805A RID: 32858
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 3f, 0f, 1f, 1f, 1f)]
		public AnimationCurve LengthMulCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 1f);

		// Token: 0x0400805B RID: 32859
		private float lastLengthMul = 1f;

		// Token: 0x0400805C RID: 32860
		private Keyframe[] lastLengthKeys;

		// Token: 0x0400805D RID: 32861
		[Tooltip("Spread gravity weight over tail segments")]
		public bool UseGravityCurve;

		// Token: 0x0400805E RID: 32862
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.85f, 0.35f, 0.25f, 0.85f)]
		[Tooltip("Spread gravity weight over tail segments")]
		public AnimationCurve GravityCurve = AnimationCurve.EaseInOut(0f, 0.65f, 1f, 1f);

		// Token: 0x0400805F RID: 32863
		[Tooltip("Simulate gravity weight for tail logics")]
		public Vector3 Gravity = Vector3.zero;

		// Token: 0x04008060 RID: 32864
		private Vector3 lastGravity = Vector3.zero;

		// Token: 0x04008061 RID: 32865
		private Keyframe[] lastGravityKeys;

		// Token: 0x04008062 RID: 32866
		[Tooltip("Using auto waving option to give floating effect")]
		public bool UseWaving = true;

		// Token: 0x04008063 RID: 32867
		[Tooltip("Adding some variation to waving animation")]
		public bool CosinusAdd;

		// Token: 0x04008064 RID: 32868
		[Tooltip("If you want few tails to wave in the same way you can set this sinus period cycle value")]
		public float FixedCycle;

		// Token: 0x04008065 RID: 32869
		[Tooltip("How frequent swings should be")]
		public float WavingSpeed = 3f;

		// Token: 0x04008066 RID: 32870
		[Tooltip("How big swings should be")]
		public float WavingRange = 0.8f;

		// Token: 0x04008067 RID: 32871
		[Tooltip("What rotation axis should be used in auto waving")]
		public Vector3 WavingAxis = new Vector3(1f, 1f, 1f);

		// Token: 0x04008069 RID: 32873
		[Tooltip("Type of waving animation algorithm, it can be simple trigonometric wave or animation based on noises (advanced)")]
		public TailAnimator2.FEWavingType WavingType = TailAnimator2.FEWavingType.Advanced;

		// Token: 0x0400806A RID: 32874
		[Tooltip("Offsetting perlin noise to generate different variation of tail rotations")]
		public float AlternateWave = 1f;

		// Token: 0x0400806B RID: 32875
		private float _waving_waveTime;

		// Token: 0x0400806C RID: 32876
		private float _waving_cosTime;

		// Token: 0x0400806D RID: 32877
		private Vector3 _waving_sustain = Vector3.zero;

		// Token: 0x0400806E RID: 32878
		public bool UseWind;

		// Token: 0x0400806F RID: 32879
		[global::FPD_Suffix(0f, 2.5f, global::FPD_SuffixAttribute.SuffixMode.PercentageUnclamped, "%", true, 0)]
		public float WindEffectPower = 1f;

		// Token: 0x04008070 RID: 32880
		[global::FPD_Suffix(0f, 2.5f, global::FPD_SuffixAttribute.SuffixMode.PercentageUnclamped, "%", true, 0)]
		public float WindTurbulencePower = 1f;

		// Token: 0x04008071 RID: 32881
		[global::FPD_Suffix(0f, 1.5f, global::FPD_SuffixAttribute.SuffixMode.PercentageUnclamped, "%", true, 0)]
		public float WindWorldNoisePower = 0.5f;

		// Token: 0x04008072 RID: 32882
		public Vector3 WindEffect = Vector3.zero;

		// Token: 0x04008073 RID: 32883
		public List<TailAnimator2.TailSegment> TailSegments;

		// Token: 0x04008074 RID: 32884
		[SerializeField]
		private TailAnimator2.TailSegment GhostParent;

		// Token: 0x04008075 RID: 32885
		[SerializeField]
		private TailAnimator2.TailSegment GhostChild;

		// Token: 0x04008076 RID: 32886
		private Vector3 _limiting_limitPosition = Vector3.zero;

		// Token: 0x04008077 RID: 32887
		private Vector3 _limiting_influenceOffset = Vector3.zero;

		// Token: 0x04008078 RID: 32888
		private float _limiting_stretchingHelperTooLong;

		// Token: 0x04008079 RID: 32889
		private float _limiting_stretchingHelperTooShort;

		// Token: 0x0400807A RID: 32890
		private Quaternion _limiting_angle_ToTargetRot;

		// Token: 0x0400807B RID: 32891
		private Quaternion _limiting_angle_targetInLocal;

		// Token: 0x0400807C RID: 32892
		private Quaternion _limiting_angle_newLocal;

		// Token: 0x0400807D RID: 32893
		private Vector3 _tc_segmentGravityOffset = Vector3.zero;

		// Token: 0x0400807E RID: 32894
		private Vector3 _tc_segmentGravityToParentDir = Vector3.zero;

		// Token: 0x0400807F RID: 32895
		private Vector3 _tc_preGravOff = Vector3.zero;

		// Token: 0x04008080 RID: 32896
		[Tooltip("If you want to use max distance fade option to smoothly disable tail animator when object is going far away from camera")]
		public bool UseMaxDistance;

		// Token: 0x04008081 RID: 32897
		[Tooltip("(By default camera transform) Measuring distance from this object to define if object is too far and not need to update tail animator")]
		public Transform DistanceFrom;

		// Token: 0x04008082 RID: 32898
		[HideInInspector]
		public Transform _distanceFrom_Auto;

		// Token: 0x04008083 RID: 32899
		[Tooltip("Max distance to main camera / target object to smoothly turn off tail animator.")]
		public float MaximumDistance = 35f;

		// Token: 0x04008084 RID: 32900
		[Tooltip("If object in range should be detected only when is nearer than 'MaxDistance' to avoid stuttery enabled - disable switching")]
		[Range(0f, 1f)]
		public float MaxOutDistanceFactor;

		// Token: 0x04008085 RID: 32901
		[Tooltip("If distance should be measured not using Up (y) axis")]
		public bool DistanceWithoutY;

		// Token: 0x04008086 RID: 32902
		[Tooltip("Offsetting point from which we want to measure distance to target")]
		public Vector3 DistanceMeasurePoint;

		// Token: 0x04008087 RID: 32903
		[Range(0.25f, 2f)]
		[Tooltip("Disable fade duration in seconds")]
		public float FadeDuration = 0.75f;

		// Token: 0x04008088 RID: 32904
		private bool maxDistanceExceed;

		// Token: 0x04008089 RID: 32905
		private Transform finalDistanceFrom;

		// Token: 0x0400808A RID: 32906
		private bool wasCameraSearch;

		// Token: 0x0400808B RID: 32907
		private float distanceWeight = 1f;

		// Token: 0x0400808C RID: 32908
		private int _tc_startI;

		// Token: 0x0400808D RID: 32909
		private int _tc_startII = 1;

		// Token: 0x0400808F RID: 32911
		private TailAnimator2.TailSegment _tc_rootBone;

		// Token: 0x04008090 RID: 32912
		private Quaternion _tc_lookRot = Quaternion.identity;

		// Token: 0x04008091 RID: 32913
		private Quaternion _tc_targetParentRot = Quaternion.identity;

		// Token: 0x04008092 RID: 32914
		private Quaternion _tc_startBoneRotOffset = Quaternion.identity;

		// Token: 0x04008093 RID: 32915
		private float _tc_tangle = 1f;

		// Token: 0x04008094 RID: 32916
		private float _sg_springVelo = 0.5f;

		// Token: 0x04008095 RID: 32917
		private float _sg_curly = 0.5f;

		// Token: 0x04008096 RID: 32918
		private Vector3 _sg_push;

		// Token: 0x04008097 RID: 32919
		private Vector3 _sg_targetPos;

		// Token: 0x04008098 RID: 32920
		private Vector3 _sg_targetChildWorldPosInParentFront;

		// Token: 0x04008099 RID: 32921
		private Vector3 _sg_dirToTargetParentFront;

		// Token: 0x0400809A RID: 32922
		private Quaternion _sg_orientation;

		// Token: 0x0400809B RID: 32923
		private float _sg_slitFactor = 0.5f;

		// Token: 0x0400809C RID: 32924
		private bool wasDisabled = true;

		// Token: 0x0400809D RID: 32925
		private float justDelta = 0.016f;

		// Token: 0x0400809E RID: 32926
		private float secPeriodDelta = 0.5f;

		// Token: 0x0400809F RID: 32927
		private float deltaForLerps = 0.016f;

		// Token: 0x040080A0 RID: 32928
		private float rateDelta = 0.016f;

		// Token: 0x040080A1 RID: 32929
		protected float collectedDelta;

		// Token: 0x040080A2 RID: 32930
		protected int framesToSimulate = 1;

		// Token: 0x040080A3 RID: 32931
		protected int previousframesToSimulate = 1;

		// Token: 0x040080A4 RID: 32932
		private bool updateTailAnimator;

		// Token: 0x040080A5 RID: 32933
		private int startAfterTPoseCounter;

		// Token: 0x040080A6 RID: 32934
		private bool fixedUpdated;

		// Token: 0x040080A7 RID: 32935
		private bool lateFixedIsRunning;

		// Token: 0x040080A8 RID: 32936
		private bool fixedAllow = true;

		// Token: 0x040080A9 RID: 32937
		[Tooltip("Making tail segment deflection influence back segments")]
		[Range(0f, 1f)]
		public float Deflection;

		// Token: 0x040080AA RID: 32938
		[global::FPD_Suffix(1f, 89f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float DeflectionStartAngle = 10f;

		// Token: 0x040080AB RID: 32939
		[Range(0f, 1f)]
		public float DeflectionSmooth;

		// Token: 0x040080AC RID: 32940
		[global::FPD_FixedCurveWindow(0f, 0f, 1f, 1f, 0.65f, 0.4f, 1f, 0.9f)]
		public AnimationCurve DeflectionFalloff = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

		// Token: 0x040080AD RID: 32941
		[Tooltip("Deflection can be triggered every time tail is waving but you not always would want this feature be enabled (different behaviour of tail motion)")]
		public bool DeflectOnlyCollisions = true;

		// Token: 0x040080AE RID: 32942
		private List<TailAnimator2.TailSegment> _defl_source;

		// Token: 0x040080AF RID: 32943
		private float _defl_treshold = 0.01f;

		// Token: 0x040080B0 RID: 32944
		private bool _forceDisable;

		// Token: 0x040080B1 RID: 32945
		private float _forceDisableElapsed;

		// Token: 0x040080B2 RID: 32946
		public TailAnimator2.ETailCategory _Editor_Category;

		// Token: 0x040080B3 RID: 32947
		public TailAnimator2.ETailFeaturesCategory _Editor_FeaturesCategory;

		// Token: 0x040080B4 RID: 32948
		public bool DrawGizmos = true;

		// Token: 0x040080B5 RID: 32949
		[Tooltip("First bone of tail motion chain")]
		public Transform StartBone;

		// Token: 0x040080B6 RID: 32950
		[Tooltip("Finish bone of tail motion chain")]
		public Transform EndBone;

		// Token: 0x040080B7 RID: 32951
		[Tooltip("Adjusting end point for end tail bone motion")]
		public Vector3 EndBoneJointOffset = Vector3.zero;

		// Token: 0x040080B8 RID: 32952
		public List<Transform> _TransformsGhostChain;

		// Token: 0x040080B9 RID: 32953
		public int _GhostChainInitCount = -1;

		// Token: 0x040080BA RID: 32954
		protected bool initialized;

		// Token: 0x040080BB RID: 32955
		[Tooltip("Target FPS update rate for Tail Animator.\n\nIf you want Tail Animator to behave the same in low/high fps, set this value for example to 60.\nIt also can help optimizing if your game have more than 60 fps.")]
		public int UpdateRate;

		// Token: 0x040080BC RID: 32956
		[Tooltip("If your character Unity's Animator have update mode set to 'Animate Physics' you should enable it here too")]
		public TailAnimator2.EFixedMode AnimatePhysics;

		// Token: 0x040080BD RID: 32957
		[Tooltip("When using target fps rate you can interpolate coordinates for smoother effect when object with tail is moving a lot")]
		public bool InterpolateRate;

		// Token: 0x040080BE RID: 32958
		[Tooltip("Simulating tail motion at initiation to prevent jiggle start")]
		public bool Prewarm;

		// Token: 0x040080BF RID: 32959
		internal float OverrideWeight = 1f;

		// Token: 0x040080C0 RID: 32960
		protected float conditionalWeight = 1f;

		// Token: 0x040080C1 RID: 32961
		protected bool collisionInitialized;

		// Token: 0x040080C2 RID: 32962
		protected bool forceRefreshCollidersData;

		// Token: 0x040080C3 RID: 32963
		private Vector3 previousWorldPosition;

		// Token: 0x040080C4 RID: 32964
		protected Transform rootTransform;

		// Token: 0x040080C5 RID: 32965
		protected bool preAutoCorrect;

		// Token: 0x040080C6 RID: 32966
		[Range(0f, 1.2f)]
		[Tooltip("Blending Slithery - smooth & soft tentacle like movement (value = 1)\nwith more stiff & springy motion (value = 0)\n\n0: Stiff somewhat like tree branch\n1: Soft like squid tentacle / Animal tail")]
		public float Slithery = 1f;

		// Token: 0x040080C7 RID: 32967
		[Range(0f, 1f)]
		[Tooltip("How curly motion should be applied to tail segments")]
		public float Curling = 0.5f;

		// Token: 0x040080C8 RID: 32968
		[Range(0f, 1f)]
		[Tooltip("Elastic spring effect making motion more 'meaty'")]
		public float Springiness;

		// Token: 0x040080C9 RID: 32969
		[Range(0f, 1f)]
		[Tooltip("If you want to limit stretching/gumminess of position motion when object moves fast. Recommended adjust to go with it under 0.3 value.\nValue = 1: Unlimited stretching")]
		public float MaxStretching = 0.375f;

		// Token: 0x040080CA RID: 32970
		[Tooltip("Limiting max rotation angle for each tail segment")]
		[global::FPD_Suffix(1f, 181f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float AngleLimit = 181f;

		// Token: 0x040080CB RID: 32971
		[Tooltip("If you need specific axis to be limited.\nLeave unchanged to limit all axes.")]
		public Vector3 AngleLimitAxis = Vector3.zero;

		// Token: 0x040080CC RID: 32972
		[Tooltip("If you want limit axes symmetrically leave this parameter unchanged, if you want limit one direction of axis more than reversed, tweak this parameter")]
		public Vector2 LimitAxisRange = Vector2.zero;

		// Token: 0x040080CD RID: 32973
		[Range(0f, 1f)]
		[Tooltip("If limiting shouldn't be too rapidly performed")]
		public float LimitSmoothing = 0.5f;

		// Token: 0x040080CE RID: 32974
		[global::FPD_Suffix(0f, 1.5f, global::FPD_SuffixAttribute.SuffixMode.PercentageUnclamped, "%", true, 0)]
		[Tooltip("If your object moves very fast making tail influenced by speed too much then you can controll it with this parameter")]
		public float MotionInfluence = 1f;

		// Token: 0x040080CF RID: 32975
		[Tooltip("Additional Y influence controll useful when your character is jumping (works only when MotionInfluence value is other than 100%)")]
		[Range(0f, 1f)]
		public float MotionInfluenceInY = 1f;

		// Token: 0x040080D0 RID: 32976
		[Tooltip("If first bone of chain should also be affected with whole chain")]
		public bool IncludeParent = true;

		// Token: 0x040080D1 RID: 32977
		[Tooltip("By basic algorithm of Tail Animator different sized tails with different number of bones would animate with different bending thanks to this toggle every setup bends in very similar amount.\n\nShort tails will bend more and longer oner with bigger amount of bones less with this option enabled.")]
		[Range(0f, 1f)]
		public float UnifyBendiness;

		// Token: 0x040080D2 RID: 32978
		[Tooltip("Reaction Speed is defining how fast tail segments will return to target position, it gives animation more underwater/floaty feeling if it's lower")]
		[Range(0f, 1f)]
		public float ReactionSpeed = 0.9f;

		// Token: 0x040080D3 RID: 32979
		[Range(0f, 1f)]
		[Tooltip("Sustain is similar to reaction speed in reverse, but providing sustain motion effect when increased")]
		public float Sustain;

		// Token: 0x040080D4 RID: 32980
		[Range(0f, 1f)]
		[Tooltip("Rotation speed is defining how fast tail segments will return to target rotation, it gives animation more lazy feeling if it's lower")]
		public float RotationRelevancy = 1f;

		// Token: 0x040080D5 RID: 32981
		[Tooltip("Smoothing motion values change over time style to be applied for 'Reaction Speed' and 'Rotation Relevancy' parameters")]
		public TailAnimator2.EAnimationStyle SmoothingStyle = TailAnimator2.EAnimationStyle.Accelerating;

		// Token: 0x040080D6 RID: 32982
		[Tooltip("Slowmo or speedup tail animation reaction")]
		public float TimeScale = 1f;

		// Token: 0x040080D7 RID: 32983
		[Tooltip("Delta time type to be used by algorithm")]
		public TailAnimator2.EFDeltaType DeltaType = TailAnimator2.EFDeltaType.SafeDelta;

		// Token: 0x040080D8 RID: 32984
		[Tooltip("Useful when you use other components to affect bones hierarchy and you want this component to follow other component's changes\n\nIt can be really useful when working with 'Spine Animator'")]
		public bool UpdateAsLast = true;

		// Token: 0x040080D9 RID: 32985
		[Tooltip("Checking if keyframed animation has some empty keyframes which could cause unwanted twisting errors")]
		public bool DetectZeroKeyframes = true;

		// Token: 0x040080DA RID: 32986
		[Tooltip("Initializing Tail Animator after first frames of game to not initialize with model's T-Pose but after playing some other animation")]
		public bool StartAfterTPose = true;

		// Token: 0x040080DB RID: 32987
		[Tooltip("If you want Tail Animator to stop computing when choosed animator is not enabled")]
		public Animator OptimizeWithAnimator;

		// Token: 0x040080DC RID: 32988
		[global::FPD_Suffix(0f, 1f, global::FPD_SuffixAttribute.SuffixMode.From0to100, "%", true, 0)]
		[Tooltip("Blend Source Animation (keyframed / unanimated) and Tail Animator")]
		public float TailAnimatorAmount = 1f;

		// Token: 0x040080DD RID: 32989
		[Tooltip("Removing transforms hierachy structure to optimize Unity's calculations on Matrixes.\nIt can give very big boost in performance for long tails but it can't work with animated models!")]
		public bool DetachChildren;

		// Token: 0x040080DE RID: 32990
		[Tooltip("If tail movement should not move in depth you can use this parameter")]
		public int Axis2D;

		// Token: 0x040080DF RID: 32991
		[Range(-1f, 1f)]
		[Tooltip("[Experimental: Works only with Slithery Blend set to >= 1] Making each segment go to target pose in front of parent segment creating new animation effect")]
		public float Tangle;

		// Token: 0x040080E0 RID: 32992
		[Tooltip("Making tail animate also roll rotation like it was done in Tail Animator V1 ! Use Rotation Relevancy Parameter (set lower than 0.5) !")]
		public bool AnimateRoll;

		// Token: 0x040080E1 RID: 32993
		[Range(0f, 1f)]
		[Tooltip("Overriding keyframe animation with just Tail Animator option (keyframe animation treated as t-pose bones rotations)")]
		public float OverrideKeyframeAnimation;

		// Token: 0x040080E2 RID: 32994
		private Transform _baseTransform;

		// Token: 0x020016ED RID: 5869
		[Serializable]
		public class TailSegment
		{
			// Token: 0x17000C46 RID: 3142
			// (get) Token: 0x06008724 RID: 34596 RVA: 0x002FE940 File Offset: 0x002FCB40
			// (set) Token: 0x06008725 RID: 34597 RVA: 0x002FE948 File Offset: 0x002FCB48
			public TailAnimator2.TailSegment ParentBone { get; private set; }

			// Token: 0x17000C47 RID: 3143
			// (get) Token: 0x06008726 RID: 34598 RVA: 0x002FE954 File Offset: 0x002FCB54
			// (set) Token: 0x06008727 RID: 34599 RVA: 0x002FE95C File Offset: 0x002FCB5C
			public TailAnimator2.TailSegment ChildBone { get; private set; }

			// Token: 0x17000C48 RID: 3144
			// (get) Token: 0x06008728 RID: 34600 RVA: 0x002FE968 File Offset: 0x002FCB68
			// (set) Token: 0x06008729 RID: 34601 RVA: 0x002FE970 File Offset: 0x002FCB70
			public Transform transform { get; private set; }

			// Token: 0x17000C49 RID: 3145
			// (get) Token: 0x0600872A RID: 34602 RVA: 0x002FE97C File Offset: 0x002FCB7C
			// (set) Token: 0x0600872B RID: 34603 RVA: 0x002FE984 File Offset: 0x002FCB84
			public int Index { get; private set; }

			// Token: 0x17000C4A RID: 3146
			// (get) Token: 0x0600872C RID: 34604 RVA: 0x002FE990 File Offset: 0x002FCB90
			// (set) Token: 0x0600872D RID: 34605 RVA: 0x002FE998 File Offset: 0x002FCB98
			public float IndexOverlLength { get; private set; }

			// Token: 0x17000C4B RID: 3147
			// (get) Token: 0x0600872E RID: 34606 RVA: 0x002FE9A4 File Offset: 0x002FCBA4
			// (set) Token: 0x0600872F RID: 34607 RVA: 0x002FE9AC File Offset: 0x002FCBAC
			public float BoneLength { get; private set; }

			// Token: 0x17000C4C RID: 3148
			// (get) Token: 0x06008730 RID: 34608 RVA: 0x002FE9B8 File Offset: 0x002FCBB8
			// (set) Token: 0x06008731 RID: 34609 RVA: 0x002FE9C0 File Offset: 0x002FCBC0
			public TailCollisionHelper CollisionHelper { get; internal set; }

			// Token: 0x06008732 RID: 34610 RVA: 0x002FE9CC File Offset: 0x002FCBCC
			public TailSegment()
			{
				this.Index = -1;
				this.Curving = Quaternion.identity;
				this.Gravity = Vector3.zero;
				this.LengthMultiplier = 1f;
				this.Deflection = Vector3.zero;
				this.DeflectionFactor = 0f;
				this.DeflectionRelevancy = -1;
				this.deflectionSmoothVelo = 0f;
			}

			// Token: 0x06008733 RID: 34611 RVA: 0x002FEB44 File Offset: 0x002FCD44
			public TailSegment(Transform transform) : this()
			{
				if (transform == null)
				{
					return;
				}
				this.transform = transform;
				this.ProceduralPosition = transform.position;
				this.PreviousPosition = transform.position;
				this.PosRefRotation = transform.rotation;
				this.PreviousPosReferenceRotation = this.PosRefRotation;
				this.TrueTargetRotation = this.PosRefRotation;
				this.ReInitializeLocalPosRot(transform.localPosition, transform.localRotation);
				this.BoneLength = 0.1f;
			}

			// Token: 0x06008734 RID: 34612 RVA: 0x002FEBC4 File Offset: 0x002FCDC4
			public TailSegment(TailAnimator2.TailSegment copyFrom) : this(copyFrom.transform)
			{
				this.transform = copyFrom.transform;
				this.Index = copyFrom.Index;
				this.IndexOverlLength = copyFrom.IndexOverlLength;
				this.ProceduralPosition = copyFrom.ProceduralPosition;
				this.PreviousPosition = copyFrom.PreviousPosition;
				this.ProceduralPositionWeightBlended = copyFrom.ProceduralPosition;
				this.PosRefRotation = copyFrom.PosRefRotation;
				this.PreviousPosReferenceRotation = this.PosRefRotation;
				this.TrueTargetRotation = copyFrom.TrueTargetRotation;
				this.ReInitializeLocalPosRot(copyFrom.InitialLocalPosition, copyFrom.InitialLocalRotation);
			}

			// Token: 0x06008735 RID: 34613 RVA: 0x002FEC5C File Offset: 0x002FCE5C
			public void ReInitializeLocalPosRot(Vector3 initLocalPos, Quaternion initLocalRot)
			{
				this.InitialLocalPosition = initLocalPos;
				this.InitialLocalRotation = initLocalRot;
			}

			// Token: 0x06008736 RID: 34614 RVA: 0x002FEC6C File Offset: 0x002FCE6C
			public void SetIndex(int i, int tailSegments)
			{
				this.Index = i;
				if (i < 0)
				{
					this.IndexOverlLength = 0f;
					return;
				}
				this.IndexOverlLength = (float)i / (float)tailSegments;
			}

			// Token: 0x06008737 RID: 34615 RVA: 0x002FEC90 File Offset: 0x002FCE90
			public void SetParentRef(TailAnimator2.TailSegment parent)
			{
				this.ParentBone = parent;
				this.BoneLength = (this.ProceduralPosition - this.ParentBone.ProceduralPosition).magnitude;
			}

			// Token: 0x06008738 RID: 34616 RVA: 0x002FECC8 File Offset: 0x002FCEC8
			public void SetChildRef(TailAnimator2.TailSegment child)
			{
				this.ChildBone = child;
			}

			// Token: 0x06008739 RID: 34617 RVA: 0x002FECD4 File Offset: 0x002FCED4
			public float GetRadiusScaled()
			{
				return this.ColliderRadius * this.transform.lossyScale.x;
			}

			// Token: 0x17000C4D RID: 3149
			// (get) Token: 0x0600873A RID: 34618 RVA: 0x002FECF0 File Offset: 0x002FCEF0
			// (set) Token: 0x0600873B RID: 34619 RVA: 0x002FECF8 File Offset: 0x002FCEF8
			public bool IsDetachable { get; private set; }

			// Token: 0x0600873C RID: 34620 RVA: 0x002FED04 File Offset: 0x002FCF04
			public void AssignDetachedRootCoords(Transform root)
			{
				this.InitialLocalPositionInRoot = root.InverseTransformPoint(this.transform.position);
				this.InitialLocalRotationInRoot = root.rotation.QToLocal(this.transform.rotation);
				this.IsDetachable = true;
			}

			// Token: 0x0600873D RID: 34621 RVA: 0x002FED40 File Offset: 0x002FCF40
			internal Vector3 BlendMotionWeight(Vector3 newPosition)
			{
				return Vector3.LerpUnclamped(this.ParentBone.ProceduralPosition + this.ParentBone.LastKeyframeLocalRotation.TransformVector(this.ParentBone.transform.lossyScale, this.LastKeyframeLocalPosition), newPosition, this.BlendValue);
			}

			// Token: 0x0600873E RID: 34622 RVA: 0x002FED90 File Offset: 0x002FCF90
			internal void PreCalibrate()
			{
				this.transform.localPosition = this.InitialLocalPosition;
				this.transform.localRotation = this.InitialLocalRotation;
			}

			// Token: 0x0600873F RID: 34623 RVA: 0x002FEDB4 File Offset: 0x002FCFB4
			internal void Validate()
			{
				if (this.BoneLength == 0f)
				{
					this.BoneLength = 0.001f;
				}
			}

			// Token: 0x06008740 RID: 34624 RVA: 0x002FEDD0 File Offset: 0x002FCFD0
			public void RefreshKeyLocalPosition()
			{
				if (this.transform)
				{
					this.LastKeyframeLocalRotation = this.transform.localRotation;
					return;
				}
				this.LastKeyframeLocalRotation = this.InitialLocalRotation;
			}

			// Token: 0x06008741 RID: 34625 RVA: 0x002FEE00 File Offset: 0x002FD000
			public void RefreshKeyLocalPositionAndRotation()
			{
				if (this.transform)
				{
					this.RefreshKeyLocalPositionAndRotation(this.transform.localPosition, this.transform.localRotation);
					return;
				}
				this.RefreshKeyLocalPositionAndRotation(this.InitialLocalPosition, this.InitialLocalRotation);
			}

			// Token: 0x06008742 RID: 34626 RVA: 0x002FEE40 File Offset: 0x002FD040
			public void RefreshKeyLocalPositionAndRotation(Vector3 p, Quaternion r)
			{
				this.LastKeyframeLocalPosition = p;
				this.LastKeyframeLocalRotation = r;
			}

			// Token: 0x17000C4E RID: 3150
			// (get) Token: 0x06008743 RID: 34627 RVA: 0x002FEE50 File Offset: 0x002FD050
			// (set) Token: 0x06008744 RID: 34628 RVA: 0x002FEE58 File Offset: 0x002FD058
			public Vector3 LastFinalPosition { get; private set; }

			// Token: 0x17000C4F RID: 3151
			// (get) Token: 0x06008745 RID: 34629 RVA: 0x002FEE64 File Offset: 0x002FD064
			// (set) Token: 0x06008746 RID: 34630 RVA: 0x002FEE6C File Offset: 0x002FD06C
			public Quaternion LastFinalRotation { get; private set; }

			// Token: 0x06008747 RID: 34631 RVA: 0x002FEE78 File Offset: 0x002FD078
			internal Vector3 ParentToFrontOffset()
			{
				return this.ParentBone.LastKeyframeLocalRotation.TransformVector(this.ParentBone.transform.lossyScale, this.LastKeyframeLocalPosition);
			}

			// Token: 0x06008748 RID: 34632 RVA: 0x002FEEA0 File Offset: 0x002FD0A0
			public void RefreshFinalPos(Vector3 pos)
			{
				this.LastFinalPosition = pos;
			}

			// Token: 0x06008749 RID: 34633 RVA: 0x002FEEAC File Offset: 0x002FD0AC
			public void RefreshFinalRot(Quaternion rot)
			{
				this.LastFinalRotation = rot;
			}

			// Token: 0x17000C50 RID: 3152
			// (get) Token: 0x0600874A RID: 34634 RVA: 0x002FEEB8 File Offset: 0x002FD0B8
			// (set) Token: 0x0600874B RID: 34635 RVA: 0x002FEEC0 File Offset: 0x002FD0C0
			public float DeflectionFactor { get; private set; }

			// Token: 0x17000C51 RID: 3153
			// (get) Token: 0x0600874C RID: 34636 RVA: 0x002FEECC File Offset: 0x002FD0CC
			// (set) Token: 0x0600874D RID: 34637 RVA: 0x002FEED4 File Offset: 0x002FD0D4
			public Vector3 Deflection { get; private set; }

			// Token: 0x17000C52 RID: 3154
			// (get) Token: 0x0600874E RID: 34638 RVA: 0x002FEEE0 File Offset: 0x002FD0E0
			// (set) Token: 0x0600874F RID: 34639 RVA: 0x002FEEE8 File Offset: 0x002FD0E8
			public float DeflectionSmooth { get; private set; }

			// Token: 0x17000C53 RID: 3155
			// (get) Token: 0x06008750 RID: 34640 RVA: 0x002FEEF4 File Offset: 0x002FD0F4
			// (set) Token: 0x06008751 RID: 34641 RVA: 0x002FEEFC File Offset: 0x002FD0FC
			public Vector3 DeflectionWorldPosition { get; private set; }

			// Token: 0x17000C54 RID: 3156
			// (get) Token: 0x06008752 RID: 34642 RVA: 0x002FEF08 File Offset: 0x002FD108
			// (set) Token: 0x06008753 RID: 34643 RVA: 0x002FEF10 File Offset: 0x002FD110
			public int DeflectionRelevancy { get; private set; }

			// Token: 0x17000C55 RID: 3157
			// (get) Token: 0x06008754 RID: 34644 RVA: 0x002FEF1C File Offset: 0x002FD11C
			// (set) Token: 0x06008755 RID: 34645 RVA: 0x002FEF24 File Offset: 0x002FD124
			public FImp_ColliderData_Base LatestSelectiveCollision { get; internal set; }

			// Token: 0x06008756 RID: 34646 RVA: 0x002FEF30 File Offset: 0x002FD130
			public bool CheckDeflectionState(float zeroWhenLower, float smoothTime, float delta)
			{
				Vector3 vector = this.LastKeyframeLocalPosition - this.ParentBone.transform.InverseTransformVector(this.ProceduralPosition - this.ParentBone.ProceduralPosition);
				this.DeflectionFactor = Vector3.Dot(this.LastKeyframeLocalPosition.normalized, vector.normalized);
				if (this.DeflectionFactor < zeroWhenLower)
				{
					if (smoothTime <= Mathf.Epsilon)
					{
						this.DeflectionSmooth = 0f;
					}
					else
					{
						this.DeflectionSmooth = Mathf.SmoothDamp(this.DeflectionSmooth, -Mathf.Epsilon, ref this.deflectionSmoothVelo, smoothTime / 1.5f, float.PositiveInfinity, delta);
					}
				}
				else if (smoothTime <= Mathf.Epsilon)
				{
					this.DeflectionSmooth = 1f;
				}
				else
				{
					this.DeflectionSmooth = Mathf.SmoothDamp(this.DeflectionSmooth, 1f, ref this.deflectionSmoothVelo, smoothTime, float.PositiveInfinity, delta);
				}
				if (this.DeflectionSmooth <= Mathf.Epsilon)
				{
					return true;
				}
				if (this.ChildBone.ChildBone != null)
				{
					this.DeflectionWorldPosition = this.ChildBone.ChildBone.ProceduralPosition;
				}
				else
				{
					this.DeflectionWorldPosition = this.ChildBone.ProceduralPosition;
				}
				return false;
			}

			// Token: 0x06008757 RID: 34647 RVA: 0x002FF054 File Offset: 0x002FD254
			public bool DeflectionRelevant()
			{
				if (this.DeflectionRelevancy == -1)
				{
					this.DeflectionRelevancy = 3;
					return true;
				}
				this.DeflectionRelevancy = 3;
				return false;
			}

			// Token: 0x06008758 RID: 34648 RVA: 0x002FF070 File Offset: 0x002FD270
			public bool? DeflectionRestoreState()
			{
				if (this.DeflectionRelevancy <= 0)
				{
					return new bool?(false);
				}
				int deflectionRelevancy = this.DeflectionRelevancy;
				this.DeflectionRelevancy = deflectionRelevancy - 1;
				if (this.DeflectionRelevancy == 0)
				{
					this.DeflectionRelevancy = -1;
					return null;
				}
				return new bool?(true);
			}

			// Token: 0x06008759 RID: 34649 RVA: 0x002FF0BC File Offset: 0x002FD2BC
			internal void ParamsFrom(TailAnimator2.TailSegment other)
			{
				this.BlendValue = other.BlendValue;
				this.ColliderRadius = other.ColliderRadius;
				this.Gravity = other.Gravity;
				this.LengthMultiplier = other.LengthMultiplier;
				this.BoneLength = other.BoneLength;
				this.BoneLengthScaled = other.BoneLengthScaled;
				this.BoneDimensionsScaled = other.BoneDimensionsScaled;
				this.collisionContacts = other.collisionContacts;
				this.CollisionHelper = other.CollisionHelper;
				this.PositionSpeed = other.PositionSpeed;
				this.RotationSpeed = other.RotationSpeed;
				this.Springiness = other.Springiness;
				this.Slithery = other.Slithery;
				this.Curling = other.Curling;
				this.Slippery = other.Slippery;
			}

			// Token: 0x0600875A RID: 34650 RVA: 0x002FF180 File Offset: 0x002FD380
			internal void ParamsFromAll(TailAnimator2.TailSegment other)
			{
				this.ParamsFrom(other);
				this.InitialLocalPosition = other.InitialLocalPosition;
				this.InitialLocalRotation = other.InitialLocalRotation;
				this.LastFinalPosition = other.LastFinalPosition;
				this.LastFinalRotation = other.LastFinalRotation;
				this.ProceduralPosition = other.ProceduralPosition;
				this.ProceduralPositionWeightBlended = other.ProceduralPositionWeightBlended;
				this.TrueTargetRotation = other.TrueTargetRotation;
				this.PosRefRotation = other.PosRefRotation;
				this.PreviousPosReferenceRotation = other.PreviousPosReferenceRotation;
				this.PreviousPosition = other.PreviousPosition;
				this.BoneLength = other.BoneLength;
				this.BoneDimensionsScaled = other.BoneDimensionsScaled;
				this.BoneLengthScaled = other.BoneLengthScaled;
				this.LocalOffset = other.LocalOffset;
				this.ColliderRadius = other.ColliderRadius;
				this.VelocityHelper = other.VelocityHelper;
				this.QVelocityHelper = other.QVelocityHelper;
				this.PreviousPush = other.PreviousPush;
			}

			// Token: 0x0600875B RID: 34651 RVA: 0x002FF26C File Offset: 0x002FD46C
			internal void User_ReassignTransform(Transform t)
			{
				this.transform = t;
			}

			// Token: 0x0600875C RID: 34652 RVA: 0x002FF278 File Offset: 0x002FD478
			public void Reset()
			{
				this.PreviousPush = Vector3.zero;
				this.VelocityHelper = Vector3.zero;
				this.QVelocityHelper = Quaternion.identity;
				if (this.transform)
				{
					this.ProceduralPosition = this.transform.position;
					this.PosRefRotation = this.transform.rotation;
					this.PreviousPosReferenceRotation = this.transform.rotation;
				}
				else if (this.ParentBone.transform)
				{
					this.ProceduralPosition = this.ParentBone.transform.position + this.ParentToFrontOffset();
				}
				this.PreviousPosition = this.ProceduralPosition;
				this.ProceduralPositionWeightBlended = this.ProceduralPosition;
			}

			// Token: 0x040080E8 RID: 33000
			public Vector3 ProceduralPosition = Vector3.zero;

			// Token: 0x040080E9 RID: 33001
			public Vector3 ProceduralPositionWeightBlended = Vector3.zero;

			// Token: 0x040080EA RID: 33002
			public Quaternion TrueTargetRotation = Quaternion.identity;

			// Token: 0x040080EB RID: 33003
			public Quaternion PosRefRotation = Quaternion.identity;

			// Token: 0x040080EC RID: 33004
			public Quaternion PreviousPosReferenceRotation = Quaternion.identity;

			// Token: 0x040080ED RID: 33005
			public Vector3 PreviousPosition;

			// Token: 0x040080EE RID: 33006
			public float BlendValue = 1f;

			// Token: 0x040080F0 RID: 33008
			public Vector3 BoneDimensionsScaled;

			// Token: 0x040080F1 RID: 33009
			public float BoneLengthScaled;

			// Token: 0x040080F2 RID: 33010
			public Vector3 InitialLocalPosition = Vector3.zero;

			// Token: 0x040080F3 RID: 33011
			public Vector3 InitialLocalPositionInRoot = Vector3.zero;

			// Token: 0x040080F4 RID: 33012
			public Quaternion InitialLocalRotationInRoot = Quaternion.identity;

			// Token: 0x040080F5 RID: 33013
			public Vector3 LocalOffset = Vector3.zero;

			// Token: 0x040080F6 RID: 33014
			public Quaternion InitialLocalRotation = Quaternion.identity;

			// Token: 0x040080F7 RID: 33015
			public float ColliderRadius = 1f;

			// Token: 0x040080F8 RID: 33016
			public bool CollisionContactFlag;

			// Token: 0x040080F9 RID: 33017
			public float CollisionContactRelevancy = -1f;

			// Token: 0x040080FA RID: 33018
			public Collision collisionContacts;

			// Token: 0x040080FB RID: 33019
			public Vector3 VelocityHelper = Vector3.zero;

			// Token: 0x040080FC RID: 33020
			public Quaternion QVelocityHelper = Quaternion.identity;

			// Token: 0x040080FD RID: 33021
			public Vector3 PreviousPush = Vector3.zero;

			// Token: 0x040080FE RID: 33022
			public Quaternion Curving = Quaternion.identity;

			// Token: 0x040080FF RID: 33023
			public Vector3 Gravity = Vector3.zero;

			// Token: 0x04008100 RID: 33024
			public Vector3 GravityLookOffset = Vector3.zero;

			// Token: 0x04008101 RID: 33025
			public float LengthMultiplier = 1f;

			// Token: 0x04008102 RID: 33026
			public float PositionSpeed = 1f;

			// Token: 0x04008103 RID: 33027
			public float RotationSpeed = 1f;

			// Token: 0x04008104 RID: 33028
			public float Springiness;

			// Token: 0x04008105 RID: 33029
			public float Slithery = 1f;

			// Token: 0x04008106 RID: 33030
			public float Curling = 0.5f;

			// Token: 0x04008107 RID: 33031
			public float Slippery = 1f;

			// Token: 0x0400810A RID: 33034
			public Quaternion LastKeyframeLocalRotation;

			// Token: 0x0400810B RID: 33035
			public Vector3 LastKeyframeLocalPosition;

			// Token: 0x04008111 RID: 33041
			private float deflectionSmoothVelo;
		}

		// Token: 0x020016EE RID: 5870
		public enum ECollisionSpace
		{
			// Token: 0x04008116 RID: 33046
			World_Slow,
			// Token: 0x04008117 RID: 33047
			Selective_Fast
		}

		// Token: 0x020016EF RID: 5871
		public enum ECollisionMode
		{
			// Token: 0x04008119 RID: 33049
			m_3DCollision,
			// Token: 0x0400811A RID: 33050
			m_2DCollision
		}

		// Token: 0x020016F0 RID: 5872
		[Serializable]
		public class IKBoneSettings
		{
			// Token: 0x0400811B RID: 33051
			[Range(0f, 181f)]
			public float AngleLimit = 45f;

			// Token: 0x0400811C RID: 33052
			[Range(0f, 181f)]
			public float TwistAngleLimit = 5f;

			// Token: 0x0400811D RID: 33053
			public bool UseInChain = true;
		}

		// Token: 0x020016F1 RID: 5873
		public enum FEWavingType
		{
			// Token: 0x0400811F RID: 33055
			Simple,
			// Token: 0x04008120 RID: 33056
			Advanced
		}

		// Token: 0x020016F2 RID: 5874
		public enum EFDeltaType
		{
			// Token: 0x04008122 RID: 33058
			DeltaTime,
			// Token: 0x04008123 RID: 33059
			SmoothDeltaTime,
			// Token: 0x04008124 RID: 33060
			UnscaledDeltaTime,
			// Token: 0x04008125 RID: 33061
			FixedDeltaTime,
			// Token: 0x04008126 RID: 33062
			SafeDelta
		}

		// Token: 0x020016F3 RID: 5875
		public enum EAnimationStyle
		{
			// Token: 0x04008128 RID: 33064
			Quick,
			// Token: 0x04008129 RID: 33065
			Accelerating,
			// Token: 0x0400812A RID: 33066
			Linear
		}

		// Token: 0x020016F4 RID: 5876
		public enum ETailCategory
		{
			// Token: 0x0400812C RID: 33068
			Setup,
			// Token: 0x0400812D RID: 33069
			Tweak,
			// Token: 0x0400812E RID: 33070
			Features,
			// Token: 0x0400812F RID: 33071
			Shaping
		}

		// Token: 0x020016F5 RID: 5877
		public enum ETailFeaturesCategory
		{
			// Token: 0x04008131 RID: 33073
			Main,
			// Token: 0x04008132 RID: 33074
			Collisions,
			// Token: 0x04008133 RID: 33075
			IK,
			// Token: 0x04008134 RID: 33076
			Experimental
		}

		// Token: 0x020016F6 RID: 5878
		public enum EFixedMode
		{
			// Token: 0x04008136 RID: 33078
			None,
			// Token: 0x04008137 RID: 33079
			Basic,
			// Token: 0x04008138 RID: 33080
			Late
		}
	}
}
