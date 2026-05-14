using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.AnimationTools
{
	// Token: 0x0200168F RID: 5775
	public static class SkeletonRecognize
	{
		// Token: 0x06008297 RID: 33431 RVA: 0x002E10E8 File Offset: 0x002DF2E8
		public static bool IsChildOf(Transform child, Transform parent)
		{
			Transform transform = child;
			while (transform != null)
			{
				if (transform == parent)
				{
					return true;
				}
				transform = transform.parent;
			}
			return false;
		}

		// Token: 0x06008298 RID: 33432 RVA: 0x002E1118 File Offset: 0x002DF318
		public static Transform GetBottomMostChildTransform(Transform parent)
		{
			Transform[] componentsInChildren = parent.GetComponentsInChildren<Transform>(true);
			int num = 0;
			Transform result = parent;
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!(componentsInChildren[i] == parent))
				{
					Transform transform = componentsInChildren[i];
					int num2 = 0;
					while (transform.parent != parent && transform.parent != null)
					{
						num2++;
						transform = transform.parent;
					}
					if (num2 > num)
					{
						num = num2;
						result = componentsInChildren[i];
					}
				}
			}
			return result;
		}

		// Token: 0x06008299 RID: 33433 RVA: 0x002E1190 File Offset: 0x002DF390
		public static Transform GetContinousChildTransform(Transform root)
		{
			Transform result = null;
			if (root.childCount > 0)
			{
				if (root.childCount == 1)
				{
					return root.GetChild(0);
				}
				int num = 0;
				Transform child = root.GetChild(0);
				for (int i = 0; i < root.childCount; i++)
				{
					int num2 = SkeletonRecognize.CountChildChainLength(root.GetChild(i));
					if (num2 > num)
					{
						num = num2;
						child = root.GetChild(i);
					}
				}
				result = child;
			}
			return result;
		}

		// Token: 0x0600829A RID: 33434 RVA: 0x002E11F8 File Offset: 0x002DF3F8
		public static int CountChildChainLength(Transform root)
		{
			if (root == null)
			{
				return 0;
			}
			if (root.childCount == 0)
			{
				return 0;
			}
			return SkeletonRecognize.GetDepth(SkeletonRecognize.GetBottomMostChildTransform(root), root);
		}

		// Token: 0x0600829B RID: 33435 RVA: 0x002E121C File Offset: 0x002DF41C
		public static int GetDepth(Transform t, Transform skelRootBone)
		{
			int num = 0;
			if (t == skelRootBone)
			{
				return 0;
			}
			if (t == null)
			{
				return 0;
			}
			if (t.parent == null)
			{
				return 0;
			}
			while (t != null && t != skelRootBone)
			{
				t = t.parent;
				num++;
			}
			return num;
		}

		// Token: 0x0600829C RID: 33436 RVA: 0x002E1270 File Offset: 0x002DF470
		public static Transform GetParent(Transform start, int depth)
		{
			if (start == null)
			{
				return null;
			}
			Transform parent = start.parent;
			int num = 0;
			while (num < depth && !(parent == null))
			{
				parent = parent.parent;
				num++;
			}
			return parent;
		}

		// Token: 0x0600829D RID: 33437 RVA: 0x002E12AC File Offset: 0x002DF4AC
		public static Transform GetLastChild(Transform rootParent)
		{
			Transform transform = rootParent;
			while (transform.childCount > 0)
			{
				transform = transform.GetChild(0);
			}
			return transform;
		}

		// Token: 0x0600829E RID: 33438 RVA: 0x002E12D0 File Offset: 0x002DF4D0
		public static bool? IsRightOrLeft(string name, bool includeNotSure = false)
		{
			string text = name.ToLower();
			if (text.Contains("right"))
			{
				return new bool?(true);
			}
			if (text.Contains("left"))
			{
				return new bool?(false);
			}
			if (text.StartsWith("r_"))
			{
				return new bool?(true);
			}
			if (text.StartsWith("l_"))
			{
				return new bool?(false);
			}
			if (text.EndsWith("_r"))
			{
				return new bool?(true);
			}
			if (text.EndsWith("_l"))
			{
				return new bool?(false);
			}
			if (text.StartsWith("r."))
			{
				return new bool?(true);
			}
			if (text.StartsWith("l."))
			{
				return new bool?(false);
			}
			if (text.EndsWith(".r"))
			{
				return new bool?(true);
			}
			if (text.EndsWith(".l"))
			{
				return new bool?(false);
			}
			if (includeNotSure)
			{
				if (text.Contains("r_"))
				{
					return new bool?(true);
				}
				if (text.Contains("l_"))
				{
					return new bool?(false);
				}
				if (text.Contains("_r"))
				{
					return new bool?(true);
				}
				if (text.Contains("_l"))
				{
					return new bool?(false);
				}
				if (text.Contains("r."))
				{
					return new bool?(true);
				}
				if (text.Contains("l."))
				{
					return new bool?(false);
				}
				if (text.Contains(".r"))
				{
					return new bool?(true);
				}
				if (text.Contains(".l"))
				{
					return new bool?(false);
				}
			}
			return null;
		}

		// Token: 0x0600829F RID: 33439 RVA: 0x002E145C File Offset: 0x002DF65C
		public static bool? IsRightOrLeft(Transform child, Transform itsRoot)
		{
			Vector3 vector = itsRoot.InverseTransformPoint(child.position);
			if (vector.x < 0f)
			{
				return new bool?(false);
			}
			if (vector.x > 0f)
			{
				return new bool?(true);
			}
			return null;
		}

		// Token: 0x060082A0 RID: 33440 RVA: 0x002E14A8 File Offset: 0x002DF6A8
		public static void ResetFinders(bool resetClicks = true)
		{
			SkeletonRecognize.checkForAnim = true;
			SkeletonRecognize.FoundAnimator = null;
			if (resetClicks)
			{
				SkeletonRecognize.clicks = 0;
			}
		}

		// Token: 0x060082A1 RID: 33441 RVA: 0x002E14C0 File Offset: 0x002DF6C0
		public static bool CheckForAnimator(GameObject root, bool needAnimatorBox = true, bool drawInactiveWarning = true, int clicksTohide = 1)
		{
			bool flag = false;
			if (SkeletonRecognize.checkForAnim)
			{
				SkeletonRecognize.FoundAnimator = SkeletonRecognize.SearchForParentWithAnimator(root);
			}
			if (SkeletonRecognize.FoundAnimator)
			{
				Animation animation = SkeletonRecognize.FoundAnimator as Animation;
				Animator animator = SkeletonRecognize.FoundAnimator as Animator;
				if (animation && animation.enabled)
				{
					flag = true;
				}
				if (animator)
				{
					if (animator.enabled)
					{
						flag = true;
					}
					if (animator.runtimeAnimatorController == null)
					{
						drawInactiveWarning = false;
						flag = false;
					}
				}
				if (needAnimatorBox && drawInactiveWarning && !flag)
				{
				}
			}
			else if (needAnimatorBox)
			{
				int num = SkeletonRecognize.clicks;
			}
			SkeletonRecognize.checkForAnim = false;
			return flag;
		}

		// Token: 0x060082A2 RID: 33442 RVA: 0x002E1558 File Offset: 0x002DF758
		public static Component SearchForParentWithAnimator(GameObject root)
		{
			Animation animation = root.GetComponentInChildren<Animation>();
			if (animation)
			{
				return animation;
			}
			Animator animator = root.GetComponentInChildren<Animator>();
			if (animator)
			{
				return animator;
			}
			if (root.transform.parent != null)
			{
				Transform parent = root.transform.parent;
				while (parent != null)
				{
					animation = parent.GetComponent<Animation>();
					if (animation)
					{
						return animation;
					}
					animator = parent.GetComponent<Animator>();
					if (animator)
					{
						return animator;
					}
					parent = parent.parent;
				}
			}
			return null;
		}

		// Token: 0x060082A3 RID: 33443 RVA: 0x002E15DC File Offset: 0x002DF7DC
		public static SkinnedMeshRenderer GetBoneSearchArray(Transform root)
		{
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			SkinnedMeshRenderer skinnedMeshRenderer = null;
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SkinnedMeshRenderer component = componentsInChildren[i].GetComponent<SkinnedMeshRenderer>();
				if (component)
				{
					list.Add(component);
				}
			}
			if (list.Count == 0)
			{
				Transform transform = root;
				while (transform != null && !(transform.parent == null))
				{
					transform = transform.parent;
				}
				componentsInChildren = transform.GetComponentsInChildren<Transform>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					SkinnedMeshRenderer component2 = componentsInChildren[i].GetComponent<SkinnedMeshRenderer>();
					if (!list.Contains(component2) && component2)
					{
						list.Add(component2);
					}
				}
			}
			if (list.Count > 1)
			{
				skinnedMeshRenderer = list[0];
				for (int j = 1; j < list.Count; j++)
				{
					if (list[j].bones.Length > skinnedMeshRenderer.bones.Length)
					{
						skinnedMeshRenderer = list[j];
					}
				}
			}
			else if (list.Count > 0)
			{
				skinnedMeshRenderer = list[0];
			}
			if (skinnedMeshRenderer == null)
			{
				return null;
			}
			return skinnedMeshRenderer;
		}

		// Token: 0x060082A4 RID: 33444 RVA: 0x002E16F4 File Offset: 0x002DF8F4
		public static bool HaveKey(string text, string[] keys)
		{
			for (int i = 0; i < keys.Length; i++)
			{
				if (text.Contains(keys[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060082A5 RID: 33445 RVA: 0x002E1720 File Offset: 0x002DF920
		public static bool NameContains(string name, string[] names)
		{
			string text = name.ToLower();
			text = text.Replace("-", "");
			text = text.Replace(" ", "");
			text = text.Replace("_", "");
			text = text.Replace("|", "");
			text = text.Replace("@", "");
			for (int i = 0; i < names.Length; i++)
			{
				if (text.Contains(names[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04007C17 RID: 31767
		public static Component FoundAnimator;

		// Token: 0x04007C18 RID: 31768
		private static bool checkForAnim = true;

		// Token: 0x04007C19 RID: 31769
		private static int clicks = 0;

		// Token: 0x04007C1A RID: 31770
		public static readonly string[] SpineNames = new string[]
		{
			"spine"
		};

		// Token: 0x04007C1B RID: 31771
		public static readonly string[] NeckNames = new string[]
		{
			"neck"
		};

		// Token: 0x04007C1C RID: 31772
		public static readonly string[] HeadNames = new string[]
		{
			"head"
		};

		// Token: 0x04007C1D RID: 31773
		public static readonly string[] RootNames = new string[]
		{
			"root",
			"origin",
			"skel"
		};

		// Token: 0x04007C1E RID: 31774
		public static readonly string[] PelvisNames = new string[]
		{
			"pelvis",
			"hips",
			"pelv"
		};

		// Token: 0x04007C1F RID: 31775
		public static readonly string[] ChestNames = new string[]
		{
			"chest",
			"upperspine"
		};

		// Token: 0x04007C20 RID: 31776
		public static readonly string[] ShouldersNames = new string[]
		{
			"shoulde",
			"collarbon",
			"clavicl"
		};

		// Token: 0x04007C21 RID: 31777
		public static readonly string[] UpperLegNames = new string[]
		{
			"upperleg",
			"thigh"
		};

		// Token: 0x04007C22 RID: 31778
		public static readonly string[] KneeNames = new string[]
		{
			"knee",
			"calf",
			"lowerleg"
		};

		// Token: 0x04007C23 RID: 31779
		public static readonly string[] ElbowNames = new string[]
		{
			"elbow",
			"lowerarm"
		};

		// Token: 0x02001690 RID: 5776
		public enum EWhatIsIt
		{
			// Token: 0x04007C25 RID: 31781
			Unknown,
			// Token: 0x04007C26 RID: 31782
			Humanoidal,
			// Token: 0x04007C27 RID: 31783
			Quadroped,
			// Token: 0x04007C28 RID: 31784
			Creature
		}

		// Token: 0x02001691 RID: 5777
		public class SkeletonInfo
		{
			// Token: 0x17000B58 RID: 2904
			// (get) Token: 0x060082A7 RID: 33447 RVA: 0x002E18D8 File Offset: 0x002DFAD8
			public int SpineChainLength
			{
				get
				{
					return this.ProbablySpineChain.Count;
				}
			}

			// Token: 0x17000B59 RID: 2905
			// (get) Token: 0x060082A8 RID: 33448 RVA: 0x002E18E8 File Offset: 0x002DFAE8
			public int LeftArms
			{
				get
				{
					return this.ProbablyLeftArms.Count;
				}
			}

			// Token: 0x17000B5A RID: 2906
			// (get) Token: 0x060082A9 RID: 33449 RVA: 0x002E18F8 File Offset: 0x002DFAF8
			public int LeftLegs
			{
				get
				{
					return this.ProbablyLeftLegs.Count;
				}
			}

			// Token: 0x17000B5B RID: 2907
			// (get) Token: 0x060082AA RID: 33450 RVA: 0x002E1908 File Offset: 0x002DFB08
			public int RightArms
			{
				get
				{
					return this.ProbablyRightArms.Count;
				}
			}

			// Token: 0x17000B5C RID: 2908
			// (get) Token: 0x060082AB RID: 33451 RVA: 0x002E1918 File Offset: 0x002DFB18
			public int RightLegs
			{
				get
				{
					return this.ProbablyRightLegs.Count;
				}
			}

			// Token: 0x17000B5D RID: 2909
			// (get) Token: 0x060082AC RID: 33452 RVA: 0x002E1928 File Offset: 0x002DFB28
			public int Legs
			{
				get
				{
					return this.RightLegs + this.LeftLegs;
				}
			}

			// Token: 0x17000B5E RID: 2910
			// (get) Token: 0x060082AD RID: 33453 RVA: 0x002E1938 File Offset: 0x002DFB38
			public int Arms
			{
				get
				{
					return this.LeftArms + this.RightArms;
				}
			}

			// Token: 0x060082AE RID: 33454 RVA: 0x002E1948 File Offset: 0x002DFB48
			public SkeletonInfo(Transform t, List<Transform> checkOnly = null, Transform pelvisHelp = null)
			{
				this.AnimatorTransform = t;
				Transform[] array;
				if (checkOnly != null)
				{
					array = new Transform[checkOnly.Count];
					for (int i = 0; i < checkOnly.Count; i++)
					{
						array[i] = checkOnly[i];
					}
				}
				else
				{
					array = this.AnimatorTransform.GetComponentsInChildren<Transform>(true);
				}
				if (array.Length != 0)
				{
					Vector3 vector = this.AnimatorTransform.InverseTransformPoint(array[0].position);
					this.LocalSpaceHighest = vector;
					this.LocalSpaceMostRight = vector;
					this.LocalSpaceMostForward = vector;
					this.LocalSpaceMostBack = vector;
					this.LocalSpaceMostLeft = vector;
					this.LocalSpaceLowest = vector;
				}
				List<Transform> list = new List<Transform>();
				foreach (Transform transform in array)
				{
					if (!(transform.GetComponentInChildren<SkinnedMeshRenderer>() != null))
					{
						list.Add(transform);
					}
				}
				for (int k = 0; k < list.Count; k++)
				{
					Transform transform2 = list[k];
					if (!transform2.GetComponent<SkinnedMeshRenderer>())
					{
						Vector3 vector2 = this.AnimatorTransform.InverseTransformPoint(transform2.position);
						if (vector2.x > this.LocalSpaceMostRight.x)
						{
							this.LocalSpaceMostRight = vector2;
						}
						else if (vector2.x < this.LocalSpaceMostLeft.x)
						{
							this.LocalSpaceMostLeft = vector2;
						}
						if (vector2.z > this.LocalSpaceMostForward.z)
						{
							this.LocalSpaceMostForward = vector2;
						}
						else if (vector2.z < this.LocalSpaceMostBack.z)
						{
							this.LocalSpaceMostBack = vector2;
						}
						if (vector2.y > this.LocalSpaceHighest.y)
						{
							this.LocalSpaceHighest = vector2;
						}
						else if (vector2.y < this.LocalSpaceLowest.y)
						{
							this.LocalSpaceLowest = vector2;
						}
					}
				}
				this.LowestVsHighestLen = Mathf.Abs(this.LocalSpaceLowest.y - this.LocalSpaceHighest.y);
				this.MostLeftVsMostRightLen = Mathf.Abs(this.LocalSpaceMostLeft.x - this.LocalSpaceMostRight.x);
				this.MostForwVsMostBackLen = Mathf.Abs(this.LocalSpaceMostForward.z - this.LocalSpaceMostBack.z);
				this.AverageLen = (this.LowestVsHighestLen + this.MostLeftVsMostRightLen + this.MostForwVsMostBackLen) / 3f;
				float lowestVsHighestLen = this.LowestVsHighestLen;
				for (int l = 0; l < list.Count; l++)
				{
					Transform transform3 = list[l];
					if (SkeletonRecognize.NameContains(transform3.name, SkeletonRecognize.ShouldersNames))
					{
						Transform bottomMostChildTransform = SkeletonRecognize.GetBottomMostChildTransform(transform3);
						if (this.NotContainedYetByLimbs(bottomMostChildTransform))
						{
							this.TrReachingSides.Add(bottomMostChildTransform);
						}
					}
					else if (SkeletonRecognize.NameContains(transform3.name, SkeletonRecognize.ElbowNames))
					{
						Transform bottomMostChildTransform2 = SkeletonRecognize.GetBottomMostChildTransform(transform3);
						if (this.NotContainedYetByLimbs(bottomMostChildTransform2))
						{
							this.TrReachingSides.Add(bottomMostChildTransform2);
						}
					}
				}
				for (int m = 0; m < list.Count; m++)
				{
					Transform transform4 = list[m];
					if (SkeletonRecognize.NameContains(transform4.name, SkeletonRecognize.UpperLegNames))
					{
						Transform bottomMostChildTransform3 = SkeletonRecognize.GetBottomMostChildTransform(transform4);
						if (this.NotContainedYetByLimbs(bottomMostChildTransform3))
						{
							this.TrReachingGround.Add(bottomMostChildTransform3);
						}
					}
					else if (SkeletonRecognize.NameContains(transform4.name, SkeletonRecognize.KneeNames))
					{
						Transform bottomMostChildTransform4 = SkeletonRecognize.GetBottomMostChildTransform(transform4);
						if (this.NotContainedYetByLimbs(bottomMostChildTransform4))
						{
							this.TrReachingGround.Add(bottomMostChildTransform4);
						}
					}
				}
				bool flag = false;
				for (int n = 0; n < list.Count; n++)
				{
					Transform transform5 = list[n];
					if (SkeletonRecognize.NameContains(transform5.name, SkeletonRecognize.PelvisNames))
					{
						flag = true;
						this.ProbablyHips = transform5;
						break;
					}
				}
				bool flag2 = false;
				for (int num = 0; num < list.Count; num++)
				{
					Transform transform6 = list[num];
					if (SkeletonRecognize.NameContains(transform6.name, SkeletonRecognize.ChestNames))
					{
						flag2 = true;
						this.ProbablyChest = transform6;
						break;
					}
				}
				bool flag3 = false;
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					Transform transform7 = list[num2];
					if (SkeletonRecognize.NameContains(transform7.name, SkeletonRecognize.HeadNames))
					{
						flag3 = true;
						this.ProbablyHead = transform7;
						break;
					}
				}
				if (this.ProbablyHead != null && this.ProbablyHips != null && !SkeletonRecognize.IsChildOf(this.ProbablyHead, this.ProbablyHips))
				{
					this.ProbablyHead = null;
				}
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					Transform transform8 = list[num3];
					if (SkeletonRecognize.NameContains(transform8.name, SkeletonRecognize.RootNames))
					{
						this.ProbablyRootBone = transform8;
						break;
					}
				}
				if (list.Count > 2)
				{
					for (int num4 = 1; num4 < list.Count; num4++)
					{
						Transform transform9 = list[num4];
						if (transform9.childCount == 0)
						{
							this.TrEnds.Add(transform9);
							Vector3 vector3 = this.Loc(transform9);
							if (vector3.y < this.LocalSpaceLowest.y + this.LowestVsHighestLen * 0.1f)
							{
								if (this.NotContainedYetByLimbs(transform9))
								{
									this.TrReachingGround.Add(transform9);
								}
							}
							else if (vector3.y > this.LocalSpaceLowest.y + this.LowestVsHighestLen * 0.2f && (vector3.x < this.MostLeftVsMostRightLen * -0.1f || vector3.x > this.MostLeftVsMostRightLen * 0.1f) && this.NotContainedYetByLimbs(transform9))
							{
								this.TrReachingSides.Add(transform9);
							}
						}
					}
				}
				if (!flag2)
				{
					List<Transform> list2 = new List<Transform>();
					for (int num5 = 0; num5 < this.TrReachingSides.Count; num5++)
					{
						if (!list[num5].GetComponent<SkinnedMeshRenderer>())
						{
							Transform parent = this.TrReachingSides[num5].parent;
							while (parent != null)
							{
								if (parent.childCount > 2)
								{
									Vector3 vector4 = this.Loc(parent);
									if (vector4.x > -this.MostLeftVsMostRightLen * 0.03f && vector4.x < this.MostLeftVsMostRightLen * 0.03f)
									{
										list2.Add(parent);
										break;
									}
								}
								parent = parent.parent;
							}
						}
					}
					if (list2.Count == 1)
					{
						this.ProbablyChest = list2[0];
					}
					else if (list2.Count > 1 && list2[0] == list2[1])
					{
						this.ProbablyChest = list2[0];
					}
				}
				if (!flag)
				{
					List<Transform> list3 = new List<Transform>();
					for (int num6 = 0; num6 < this.TrReachingGround.Count; num6++)
					{
						Transform parent2 = this.TrReachingGround[num6].parent;
						while (parent2 != null)
						{
							if (parent2.childCount > 2)
							{
								Vector3 vector5 = this.Loc(parent2);
								if (vector5.y > this.LocalSpaceLowest.y + this.LowestVsHighestLen * 0.04f && vector5.x > -this.MostLeftVsMostRightLen * 0.02f && vector5.x < this.MostLeftVsMostRightLen * 0.02f)
								{
									list3.Add(parent2);
									break;
								}
							}
							parent2 = parent2.parent;
						}
					}
					if (list3.Count == 1)
					{
						this.ProbablyChest = list3[0];
					}
					else if (list3.Count > 1 && list3[0] == list3[1])
					{
						this.ProbablyHips = list3[0];
					}
				}
				if (this.ProbablyHips == null)
				{
					this.ProbablyHips = pelvisHelp;
				}
				if ((this.ProbablyChest == null || this.ProbablyChest == this.ProbablyHips || (this.ProbablyHips != null && !SkeletonRecognize.IsChildOf(this.ProbablyChest, this.ProbablyHips))) && this.ProbablyHips && this.ProbablyHead)
				{
					Transform parent3 = this.ProbablyHead.parent;
					bool flag4 = false;
					while (parent3.parent != null && parent3.parent != this.ProbablyHips)
					{
						if (parent3.childCount > 2)
						{
							for (int num7 = 0; num7 < this.TrReachingSides.Count; num7++)
							{
								if (SkeletonRecognize.IsChildOf(this.TrReachingSides[num7], parent3))
								{
									flag4 = true;
									break;
								}
							}
						}
						if (flag4)
						{
							break;
						}
						parent3 = parent3.parent;
					}
					if (flag4)
					{
						this.ProbablyChest = parent3;
					}
				}
				if (this.ProbablyHips == null)
				{
					this.ProbablyHips = pelvisHelp;
				}
				if (this.ProbablyChest && this.ProbablyHips)
				{
					if (this.MostForwVsMostBackLen > this.LowestVsHighestLen * 0.9f && this.Loc(this.ProbablyChest).z < this.Loc(this.ProbablyHips).z)
					{
						Transform probablyChest = this.ProbablyChest;
						this.ProbablyChest = this.ProbablyHips;
						this.ProbablyHips = probablyChest;
						Debug.Log("Hips - Chest - Reversed Detection Swap!");
					}
					if (!flag3)
					{
						Vector3 vector6 = Vector3.zero;
						for (int num8 = 0; num8 < this.ProbablyChest.childCount; num8++)
						{
							Transform child = this.ProbablyChest.GetChild(num8);
							Vector3 vector7;
							if (child.childCount > 0)
							{
								for (int num9 = 0; num9 < child.childCount; num9++)
								{
									Transform child2 = child.GetChild(num9);
									vector7 = this.Loc(child2);
									if (vector7.x > -this.MostLeftVsMostRightLen * 0.04f && vector7.x < this.MostLeftVsMostRightLen * 0.04f && this.Loc(child2).y > vector6.y)
									{
										vector6 = this.Loc(child2);
										this.ProbablyHead = child2;
									}
								}
							}
							vector7 = this.Loc(child);
							if (vector7.x > -this.MostLeftVsMostRightLen * 0.04f && vector7.x < this.MostLeftVsMostRightLen * 0.04f && vector7.y > vector6.y)
							{
								vector6 = this.Loc(child);
								this.ProbablyHead = child;
							}
						}
						if (this.ProbablyChest && this.ProbablyHead && this.ProbablyHips)
						{
							float num10 = Vector3.Distance(this.Loc(this.ProbablyChest), this.Loc(this.ProbablyHips));
							if ((this.ProbablyChest.childCount < 3 || num10 < this.AverageLen * 0.12f) && this.ProbablyHead.childCount > 1)
							{
								this.ProbablyChest = this.ProbablyHead;
								this.ProbablyHead = this.GetHighestChild(this.ProbablyHead, this.AnimatorTransform, this.MostLeftVsMostRightLen * 0.05f);
								if (this.ProbablyHead == this.ProbablyChest)
								{
									this.ProbablyHead = this.ProbablyChest.GetChild(0);
								}
							}
						}
					}
					if (this.ProbablyHead)
					{
						for (int num11 = this.TrReachingSides.Count - 1; num11 >= 0; num11--)
						{
							if (SkeletonRecognize.IsChildOf(this.TrReachingSides[num11], this.ProbablyHead))
							{
								this.TrReachingSides.RemoveAt(num11);
							}
						}
					}
					for (int num12 = this.TrReachingSides.Count - 1; num12 >= 0; num12--)
					{
						if (SkeletonRecognize.SkeletonInfo.GetDepth(this.TrReachingSides[num12], this.AnimatorTransform) < 5)
						{
							this.TrReachingSides.RemoveAt(num12);
						}
					}
					Transform transform10 = null;
					if (this.ProbablyHead)
					{
						this.ProbablySpineChain.Add(this.ProbablyHead);
						transform10 = this.ProbablyHead.parent;
					}
					while (transform10 != null && transform10 != this.ProbablyHips)
					{
						this.ProbablySpineChain.Add(transform10);
						transform10 = transform10.parent;
					}
					this.ProbablySpineChain.Reverse();
					for (int num13 = 0; num13 < Mathf.Min(4, this.ProbablySpineChain.Count); num13++)
					{
						this.ProbablySpineChainShort.Add(this.ProbablySpineChain[num13]);
					}
					List<Transform> list4 = new List<Transform>();
					for (int num14 = 0; num14 < this.TrReachingGround.Count; num14++)
					{
						Transform transform11 = this.TrReachingGround[num14];
						Vector3 vector8 = this.Loc(transform11);
						List<Transform> list5 = new List<Transform>();
						Transform transform12 = transform11;
						while (transform12 != null && transform12 != this.ProbablyHips && transform12 != this.ProbablyChest)
						{
							list5.Add(transform12);
							transform12 = transform12.parent;
						}
						if (list5.Count >= 3)
						{
							List<Transform> list6 = new List<Transform>();
							list6.Add(list5[list5.Count - 1]);
							list6.Add(list5[list5.Count - 2]);
							list6.Add(list5[list5.Count - 3]);
							list4.Add(transform11);
							if (vector8.x < this.MostLeftVsMostRightLen * 0.02f)
							{
								this.ProbablyLeftLegs.Add(list6);
								this.ProbablyLeftLegRoot.Add(transform12);
							}
							else
							{
								this.ProbablyRightLegs.Add(list6);
								this.ProbablyRightLegRoot.Add(transform12);
							}
						}
					}
					for (int num15 = 0; num15 < this.TrReachingSides.Count; num15++)
					{
						Transform transform13 = this.TrReachingSides[num15];
						Vector3 vector9 = this.Loc(transform13);
						List<Transform> list7 = new List<Transform>();
						Transform transform14 = transform13;
						while (transform14 != null && transform14 != this.ProbablyChest)
						{
							list7.Add(transform14);
							transform14 = transform14.parent;
						}
						if (list7.Count >= 4)
						{
							List<Transform> list8 = new List<Transform>();
							list8.Add(list7[list7.Count - 1]);
							list8.Add(list7[list7.Count - 2]);
							list8.Add(list7[list7.Count - 3]);
							list8.Add(list7[list7.Count - 4]);
							if (vector9.x < this.MostLeftVsMostRightLen * 0.02f)
							{
								this.ProbablyLeftArms.Add(list8);
							}
							else
							{
								this.ProbablyRightArms.Add(list8);
							}
						}
					}
					this.ClearDuplicates(this.ProbablyLeftArms, null);
					this.ClearDuplicates(this.ProbablyRightArms, null);
					this.ClearDuplicates(this.ProbablyLeftLegs, this.ProbablyLeftLegRoot);
					this.ClearDuplicates(this.ProbablyRightLegs, this.ProbablyRightLegRoot);
					if (this.Legs == 2 && this.Arms == 2)
					{
						this.WhatIsIt = SkeletonRecognize.EWhatIsIt.Humanoidal;
					}
					else if (this.Legs == 4 && this.Arms == 0)
					{
						this.WhatIsIt = SkeletonRecognize.EWhatIsIt.Quadroped;
					}
					else if (this.Legs > 0 || this.Arms > 0)
					{
						this.WhatIsIt = SkeletonRecognize.EWhatIsIt.Creature;
					}
					else
					{
						this.WhatIsIt = SkeletonRecognize.EWhatIsIt.Unknown;
					}
				}
				float y = Mathf.Lerp(this.LocalSpaceLowest.y, this.LocalSpaceHighest.y, 0.5f);
				Debug.DrawLine(t.TransformPoint(new Vector3(this.LocalSpaceMostLeft.x, this.LocalSpaceHighest.y, this.LocalSpaceMostForward.z)), t.TransformPoint(new Vector3(this.LocalSpaceMostLeft.x, this.LocalSpaceLowest.y, this.LocalSpaceMostForward.z)), Color.green, 12f);
				Debug.DrawLine(t.TransformPoint(new Vector3(this.LocalSpaceMostLeft.x, y, this.LocalSpaceMostForward.z)), t.TransformPoint(new Vector3(this.LocalSpaceMostRight.x, y, this.LocalSpaceMostForward.z)), Color.red, 12f);
				Debug.DrawLine(t.TransformPoint(new Vector3(this.LocalSpaceMostRight.x, y, this.LocalSpaceMostForward.z)), t.TransformPoint(new Vector3(this.LocalSpaceMostRight.x, y, this.LocalSpaceMostBack.z)), Color.blue, 12f);
			}

			// Token: 0x060082AF RID: 33455 RVA: 0x002E2A6C File Offset: 0x002E0C6C
			private bool NotContainedYetByAny(Transform t)
			{
				return !this.TrReachingSides.Contains(t) && !this.TrReachingGround.Contains(t) && !this.TrEnds.Contains(t) && t != this.ProbablyChest && t != this.ProbablyHips && t != this.ProbablyHead && t != this.ProbablyChest && t != this.ProbablyRootBone && t != this.AnimatorTransform;
			}

			// Token: 0x060082B0 RID: 33456 RVA: 0x002E2AF8 File Offset: 0x002E0CF8
			private bool NotContainedYetByLimbs(Transform t)
			{
				return !this.TrReachingSides.Contains(t) && !this.TrReachingGround.Contains(t);
			}

			// Token: 0x060082B1 RID: 33457 RVA: 0x002E2B1C File Offset: 0x002E0D1C
			public Transform GetHighestChild(Transform t, Transform root, float inCenterRangeFactor)
			{
				if (t == null)
				{
					return null;
				}
				Transform result = t;
				Vector3 vector = root.InverseTransformPoint(t.position);
				foreach (Transform transform in t.GetComponentsInChildren<Transform>(true))
				{
					Vector3 vector2 = root.InverseTransformPoint(transform.position);
					if (vector2.x > -inCenterRangeFactor && vector2.x < inCenterRangeFactor && vector2.y > vector.y)
					{
						vector.y = vector2.y;
						result = transform;
					}
				}
				return result;
			}

			// Token: 0x060082B2 RID: 33458 RVA: 0x002E2BA4 File Offset: 0x002E0DA4
			private void ClearDuplicates(List<List<Transform>> limbs, List<Transform> roots)
			{
				if (limbs.Count > 1)
				{
					for (int i = 0; i < limbs.Count; i++)
					{
						if (i >= limbs.Count)
						{
							return;
						}
						List<Transform> list = limbs[i];
						for (int j = limbs.Count - 1; j >= 0; j--)
						{
							if (j != i)
							{
								List<Transform> list2 = limbs[j];
								bool flag = false;
								for (int k = 0; k < list2.Count; k++)
								{
									if (list.Contains(list2[k]))
									{
										flag = true;
										break;
									}
								}
								if (flag)
								{
									limbs.RemoveAt(j);
								}
							}
						}
					}
				}
			}

			// Token: 0x060082B3 RID: 33459 RVA: 0x002E2C34 File Offset: 0x002E0E34
			private Vector3 Loc(Transform t)
			{
				return this.AnimatorTransform.InverseTransformPoint(t.position);
			}

			// Token: 0x060082B4 RID: 33460 RVA: 0x002E2C48 File Offset: 0x002E0E48
			public string GetLog()
			{
				string text = "< " + this.AnimatorTransform.name + " >\n";
				text += "\nGenerate Guides:\n";
				string str = text;
				string str2 = "Highest: ";
				Vector3 vector = this.LocalSpaceHighest;
				text = str + str2 + vector.ToString() + "     ";
				string str3 = text;
				string str4 = "Lowest: ";
				vector = this.LocalSpaceLowest;
				text = str3 + str4 + vector.ToString() + "     ";
				string str5 = text;
				string str6 = "Left: ";
				vector = this.LocalSpaceMostLeft;
				text = str5 + str6 + vector.ToString() + "     ";
				string str7 = text;
				string str8 = "Right: ";
				vector = this.LocalSpaceMostRight;
				text = str7 + str8 + vector.ToString() + "     ";
				string str9 = text;
				string str10 = "Forward: ";
				vector = this.LocalSpaceMostForward;
				text = str9 + str10 + vector.ToString() + "     ";
				string str11 = text;
				string str12 = "Back: ";
				vector = this.LocalSpaceMostBack;
				text = str11 + str12 + vector.ToString() + "     ";
				text += "\n\nGenerated Helper Measurements: \n";
				text = text + "UpDown: " + this.LowestVsHighestLen.ToString() + "     ";
				text = text + "LeftRight: " + this.MostLeftVsMostRightLen.ToString() + "     ";
				text = text + "ForwBack: " + this.MostForwVsMostBackLen.ToString() + "     ";
				text = text + "Avr: " + this.AverageLen.ToString() + "     ";
				text += "\n\nDetected Propabilities: \n";
				string str13 = text;
				string str14 = "ProbablyHips: ";
				Transform probablyHips = this.ProbablyHips;
				text = str13 + str14 + ((probablyHips != null) ? probablyHips.ToString() : null) + "     ";
				string str15 = text;
				string str16 = "ProbablyChest: ";
				Transform probablyChest = this.ProbablyChest;
				text = str15 + str16 + ((probablyChest != null) ? probablyChest.ToString() : null) + "     ";
				string str17 = text;
				string str18 = "ProbablyHead: ";
				Transform probablyHead = this.ProbablyHead;
				text = str17 + str18 + ((probablyHead != null) ? probablyHead.ToString() : null) + "     ";
				text += "\n\nLimb End Detections: \n";
				text = text + "Reaching Ground: " + this.TrReachingGround.Count.ToString() + "     ";
				text = text + "Reaching Sides: " + this.TrReachingSides.Count.ToString() + "     ";
				text = string.Concat(new string[]
				{
					text,
					"Spine Chain Length: ",
					this.ProbablySpineChain.Count.ToString(),
					" (",
					this.ProbablySpineChainShort.Count.ToString(),
					")     "
				});
				text += "\n\nDetected Propabilities: \n";
				text = text + "Probably Left Arms: " + this.ProbablyLeftArms.Count.ToString() + "     ";
				text = text + "Probably Right Arms: " + this.ProbablyRightArms.Count.ToString() + "     ";
				text = text + "Probably Left Legs: " + this.ProbablyLeftLegs.Count.ToString() + "     ";
				text = text + "Probably Right Legs: " + this.ProbablyRightLegs.Count.ToString() + "     ";
				text += "\n\n\nTr Ends: \n";
				for (int i = 0; i < this.TrEnds.Count; i++)
				{
					if (!(this.TrEnds[i] == null))
					{
						text = text + this.TrEnds[i].name + "     ";
					}
				}
				text += "\n\nTr Reaching Ground: \n";
				for (int j = 0; j < this.TrReachingGround.Count; j++)
				{
					if (!(this.TrReachingGround[j] == null))
					{
						text = text + this.TrReachingGround[j].name + "     ";
					}
				}
				text += "\n\nTr Reaching Sides: \n";
				for (int k = 0; k < this.TrReachingSides.Count; k++)
				{
					if (!(this.TrReachingSides[k] == null))
					{
						text = text + this.TrReachingSides[k].name + "     ";
					}
				}
				if (this.ProbablyLeftArms.Count > 0)
				{
					text += "\n\nDebug Left Arms: \n";
					for (int l = 0; l < this.ProbablyLeftArms.Count; l++)
					{
						if (this.ProbablyLeftArms[l] != null)
						{
							text = text + "[" + l.ToString() + "] ";
							for (int m = 0; m < this.ProbablyLeftArms[l].Count; m++)
							{
								text = text + this.ProbablyLeftArms[l][m].name + "  ";
							}
							text += "\n";
						}
					}
				}
				if (this.ProbablySpineChainShort.Count > 0)
				{
					text += "\n\nDebug Spine Chain: \n";
					for (int n = 0; n < this.ProbablySpineChainShort.Count; n++)
					{
						if (!(this.ProbablySpineChainShort[n] == null))
						{
							text = text + this.ProbablySpineChainShort[n].name + "  ";
						}
					}
				}
				return text + "\n\n";
			}

			// Token: 0x060082B5 RID: 33461 RVA: 0x002E31BC File Offset: 0x002E13BC
			public static int GetDepth(Transform t, Transform skelRootBone)
			{
				int num = 0;
				if (t == skelRootBone)
				{
					return 0;
				}
				if (t == null)
				{
					return 0;
				}
				if (t.parent == null)
				{
					return 0;
				}
				while (t != null && t != skelRootBone)
				{
					t = t.parent;
					num++;
				}
				return num;
			}

			// Token: 0x04007C29 RID: 31785
			public Transform AnimatorTransform;

			// Token: 0x04007C2A RID: 31786
			public float LowestVsHighestLen;

			// Token: 0x04007C2B RID: 31787
			public float MostLeftVsMostRightLen;

			// Token: 0x04007C2C RID: 31788
			public float MostForwVsMostBackLen;

			// Token: 0x04007C2D RID: 31789
			public float AverageLen;

			// Token: 0x04007C2E RID: 31790
			public Transform ProbablyRootBone;

			// Token: 0x04007C2F RID: 31791
			public Transform ProbablyHips;

			// Token: 0x04007C30 RID: 31792
			public Transform ProbablyChest;

			// Token: 0x04007C31 RID: 31793
			public Transform ProbablyHead;

			// Token: 0x04007C32 RID: 31794
			public List<Transform> TrReachingGround = new List<Transform>();

			// Token: 0x04007C33 RID: 31795
			public List<Transform> TrReachingSides = new List<Transform>();

			// Token: 0x04007C34 RID: 31796
			public List<Transform> TrEnds = new List<Transform>();

			// Token: 0x04007C35 RID: 31797
			public List<Transform> ProbablySpineChain = new List<Transform>();

			// Token: 0x04007C36 RID: 31798
			public List<Transform> ProbablySpineChainShort = new List<Transform>();

			// Token: 0x04007C37 RID: 31799
			public List<List<Transform>> ProbablyRightArms = new List<List<Transform>>();

			// Token: 0x04007C38 RID: 31800
			public List<List<Transform>> ProbablyLeftArms = new List<List<Transform>>();

			// Token: 0x04007C39 RID: 31801
			public List<List<Transform>> ProbablyLeftLegs = new List<List<Transform>>();

			// Token: 0x04007C3A RID: 31802
			public List<Transform> ProbablyLeftLegRoot = new List<Transform>();

			// Token: 0x04007C3B RID: 31803
			public List<List<Transform>> ProbablyRightLegs = new List<List<Transform>>();

			// Token: 0x04007C3C RID: 31804
			public List<Transform> ProbablyRightLegRoot = new List<Transform>();

			// Token: 0x04007C3D RID: 31805
			public Vector3 LocalSpaceHighest = Vector3.zero;

			// Token: 0x04007C3E RID: 31806
			public Vector3 LocalSpaceMostRight = Vector3.zero;

			// Token: 0x04007C3F RID: 31807
			public Vector3 LocalSpaceMostForward = Vector3.zero;

			// Token: 0x04007C40 RID: 31808
			public Vector3 LocalSpaceMostBack = Vector3.zero;

			// Token: 0x04007C41 RID: 31809
			public Vector3 LocalSpaceMostLeft = Vector3.zero;

			// Token: 0x04007C42 RID: 31810
			public Vector3 LocalSpaceLowest = Vector3.zero;

			// Token: 0x04007C43 RID: 31811
			public SkeletonRecognize.EWhatIsIt WhatIsIt;
		}
	}
}
