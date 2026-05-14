using System;
using UnityEngine;

namespace FIMSpace.Basics
{
	// Token: 0x02001687 RID: 5767
	public class FBasic_DuplicateObjects : MonoBehaviour
	{
		// Token: 0x0600826D RID: 33389 RVA: 0x002DFB00 File Offset: 0x002DDD00
		private void Start()
		{
			if (this.DuplicateAtStart)
			{
				this.Duplicate();
			}
		}

		// Token: 0x0600826E RID: 33390 RVA: 0x002DFB10 File Offset: 0x002DDD10
		private void Reset()
		{
			this.Seed = UnityEngine.Random.Range(-2147483646, 2147483646);
		}

		// Token: 0x0600826F RID: 33391 RVA: 0x002DFB28 File Offset: 0x002DDD28
		public void Duplicate()
		{
			if (this.ToDuplicate == null)
			{
				return;
			}
			UnityEngine.Random.InitState(this.Seed);
			Vector3 position;
			if (this.DuplicationOrigin == FBasic_DuplicateObjects.FEDuplicateOrigin.FromComponent)
			{
				position = base.transform.position;
			}
			else
			{
				position = this.ToDuplicate.transform.position;
			}
			if (this.DuplicationType == FBasic_DuplicateObjects.FEDuplicateDirection.GoIterative)
			{
				int num = 0;
				while ((float)num < this.DuplicatesCount.x)
				{
					int num2 = 0;
					while ((float)num2 < this.DuplicatesCount.y)
					{
						int num3 = 0;
						while ((float)num3 < this.DuplicatesCount.z)
						{
							if (this.DuplicationOrigin != FBasic_DuplicateObjects.FEDuplicateOrigin.FromToDuplicate || num != 0 || num2 != 0 || num3 != 0)
							{
								Vector3 a = position;
								a.x += (float)num * this.Offsets.x;
								a.y += (float)num2 * this.Offsets.y;
								a.z += (float)num3 * this.Offsets.z;
								GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ToDuplicate);
								gameObject.transform.position = a + this.GetRandomVector();
								gameObject.transform.rotation *= Quaternion.Euler(UnityEngine.Random.Range(-this.RandomRotate.x, this.RandomRotate.x), UnityEngine.Random.Range(-this.RandomRotate.y, this.RandomRotate.y), UnityEngine.Random.Range(-this.RandomRotate.z, this.RandomRotate.z));
								Vector3 localScale = gameObject.transform.localScale + new Vector3(UnityEngine.Random.Range(-this.RandomScale.x, this.RandomScale.x), UnityEngine.Random.Range(-this.RandomScale.y, this.RandomScale.y), UnityEngine.Random.Range(-this.RandomScale.z, this.RandomScale.z));
								gameObject.transform.localScale = localScale;
								if (this.PlaceOnGround)
								{
									RaycastHit raycastHit;
									Physics.Raycast(gameObject.transform.position + Vector3.up * 100f, Vector3.down, out raycastHit, 200f);
									if (raycastHit.transform)
									{
										gameObject.transform.position = raycastHit.point;
									}
								}
							}
							num3++;
						}
						num2++;
					}
					num++;
				}
				return;
			}
			if (this.DuplicationType == FBasic_DuplicateObjects.FEDuplicateDirection.GoFromCenter)
			{
				int num4 = 0;
				while ((float)num4 < this.DuplicatesCount.x)
				{
					int num5 = 0;
					while ((float)num5 < this.DuplicatesCount.y)
					{
						int num6 = 0;
						while ((float)num6 < this.DuplicatesCount.z)
						{
							float num7 = 1f;
							float num8 = 1f;
							float num9 = 1f;
							if (num4 % 2 == 1)
							{
								num7 = -1f;
							}
							if (num5 % 2 == 1)
							{
								num8 = -1f;
							}
							if (num6 % 2 == 1)
							{
								num9 = -1f;
							}
							Vector3 vector = new Vector3((float)num4, (float)num5, (float)num6);
							if (num4 == 0)
							{
								vector.x = 0.5f;
							}
							if (num5 == 0)
							{
								vector.y = 0.5f;
							}
							if (num6 == 0)
							{
								vector.z = 0.5f;
							}
							Vector3 a2 = position;
							a2.x += vector.x * this.Offsets.x * num7;
							a2.y += vector.y * this.Offsets.y * num8;
							a2.z += vector.z * this.Offsets.z * num9;
							GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.ToDuplicate);
							gameObject2.transform.position = a2 + this.GetRandomVector();
							gameObject2.transform.rotation *= Quaternion.Euler(UnityEngine.Random.Range(-this.RandomRotate.x, this.RandomRotate.x), UnityEngine.Random.Range(-this.RandomRotate.y, this.RandomRotate.y), UnityEngine.Random.Range(-this.RandomRotate.z, this.RandomRotate.z));
							Vector3 localScale2 = gameObject2.transform.localScale + new Vector3(UnityEngine.Random.Range(-this.RandomScale.x, this.RandomScale.x), UnityEngine.Random.Range(-this.RandomScale.y, this.RandomScale.y), UnityEngine.Random.Range(-this.RandomScale.z, this.RandomScale.z));
							gameObject2.transform.localScale = localScale2;
							if (this.PlaceOnGround)
							{
								RaycastHit raycastHit2;
								Physics.Raycast(gameObject2.transform.position + Vector3.up * 100f, Vector3.down, out raycastHit2, 200f);
								if (raycastHit2.transform)
								{
									gameObject2.transform.position = raycastHit2.point;
								}
							}
							num6++;
						}
						num5++;
					}
					num4++;
				}
			}
		}

		// Token: 0x06008270 RID: 33392 RVA: 0x002E0068 File Offset: 0x002DE268
		private void OnDrawGizmos()
		{
			if (this.ToDuplicate == null)
			{
				return;
			}
			UnityEngine.Random.InitState(this.Seed);
			Vector3 position;
			if (this.DuplicationOrigin == FBasic_DuplicateObjects.FEDuplicateOrigin.FromComponent)
			{
				position = base.transform.position;
			}
			else
			{
				position = this.ToDuplicate.transform.position;
			}
			Gizmos.color = new Color(0.2f, 0.7f, 0.2f, 0.6f);
			if (this.DuplicationType == FBasic_DuplicateObjects.FEDuplicateDirection.GoIterative)
			{
				int num = 0;
				while ((float)num < this.DuplicatesCount.x)
				{
					int num2 = 0;
					while ((float)num2 < this.DuplicatesCount.y)
					{
						int num3 = 0;
						while ((float)num3 < this.DuplicatesCount.z)
						{
							Vector3 a = position;
							a.x += (float)num * this.Offsets.x;
							a.y += (float)num2 * this.Offsets.y;
							a.z += (float)num3 * this.Offsets.z;
							Gizmos.DrawCube(a + this.GetRandomVector(), Vector3.one * 0.25f * this.GizmosSize);
							num3++;
						}
						num2++;
					}
					num++;
				}
				return;
			}
			if (this.DuplicationType == FBasic_DuplicateObjects.FEDuplicateDirection.GoFromCenter)
			{
				int num4 = 0;
				while ((float)num4 < this.DuplicatesCount.x)
				{
					int num5 = 0;
					while ((float)num5 < this.DuplicatesCount.y)
					{
						int num6 = 0;
						while ((float)num6 < this.DuplicatesCount.z)
						{
							float num7 = 1f;
							float num8 = 1f;
							float num9 = 1f;
							if (num4 % 2 == 1)
							{
								num7 = -1f;
							}
							if (num5 % 2 == 1)
							{
								num8 = -1f;
							}
							if (num6 % 2 == 1)
							{
								num9 = -1f;
							}
							Vector3 vector = new Vector3((float)num4, (float)num5, (float)num6);
							if (num4 == 0)
							{
								vector.x = 0.5f;
							}
							if (num5 == 0)
							{
								vector.y = 0.5f;
							}
							if (num6 == 0)
							{
								vector.z = 0.5f;
							}
							Vector3 a2 = position;
							a2.x += vector.x * this.Offsets.x * num7;
							a2.y += vector.y * this.Offsets.y * num8;
							a2.z += vector.z * this.Offsets.z * num9;
							Gizmos.DrawCube(a2 + this.GetRandomVector(), Vector3.one * 0.25f * this.GizmosSize);
							num6++;
						}
						num5++;
					}
					num4++;
				}
			}
		}

		// Token: 0x06008271 RID: 33393 RVA: 0x002E0330 File Offset: 0x002DE530
		private Vector3 GetRandomVector()
		{
			if (this.Randomize == Vector3.zero)
			{
				return this.Randomize;
			}
			return new Vector3(UnityEngine.Random.Range(-this.Randomize.x, this.Randomize.x), UnityEngine.Random.Range(-this.Randomize.y, this.Randomize.y), UnityEngine.Random.Range(-this.Randomize.z, this.Randomize.z));
		}

		// Token: 0x04007BF6 RID: 31734
		[Tooltip("Put here object which you want duplicate")]
		public GameObject ToDuplicate;

		// Token: 0x04007BF7 RID: 31735
		[Tooltip("How many copies in which axis")]
		public Vector3 DuplicatesCount = new Vector3(3f, 1f, 3f);

		// Token: 0x04007BF8 RID: 31736
		[Tooltip("How far from each other should be created copies")]
		public Vector3 Offsets = new Vector3(3f, 0f, 3f);

		// Token: 0x04007BF9 RID: 31737
		public Vector3 Randomize = new Vector3(0f, 0f, 0f);

		// Token: 0x04007BFA RID: 31738
		public Vector3 RandomRotate = new Vector3(0f, 0f, 0f);

		// Token: 0x04007BFB RID: 31739
		public Vector3 RandomScale = new Vector3(0f, 0f, 0f);

		// Token: 0x04007BFC RID: 31740
		public int Seed;

		// Token: 0x04007BFD RID: 31741
		[Tooltip("If you want raycast from up and put objects for example on terrain")]
		public bool PlaceOnGround;

		// Token: 0x04007BFE RID: 31742
		[Tooltip("Duplicates will be created when entered playmode")]
		public bool DuplicateAtStart;

		// Token: 0x04007BFF RID: 31743
		public float GizmosSize = 1f;

		// Token: 0x04007C00 RID: 31744
		public FBasic_DuplicateObjects.FEDuplicateDirection DuplicationType;

		// Token: 0x04007C01 RID: 31745
		public FBasic_DuplicateObjects.FEDuplicateOrigin DuplicationOrigin;

		// Token: 0x02001688 RID: 5768
		public enum FEDuplicateDirection
		{
			// Token: 0x04007C03 RID: 31747
			GoIterative,
			// Token: 0x04007C04 RID: 31748
			GoFromCenter
		}

		// Token: 0x02001689 RID: 5769
		public enum FEDuplicateOrigin
		{
			// Token: 0x04007C06 RID: 31750
			FromToDuplicate,
			// Token: 0x04007C07 RID: 31751
			FromComponent
		}
	}
}
