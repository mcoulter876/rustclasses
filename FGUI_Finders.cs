using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace.FEditor
{
	// Token: 0x02001670 RID: 5744
	public static class FGUI_Finders
	{
		// Token: 0x0600813B RID: 33083 RVA: 0x002D9FD4 File Offset: 0x002D81D4
		public static void ResetFinders(bool resetClicks = true)
		{
			FGUI_Finders.checkForAnim = true;
			FGUI_Finders.FoundAnimator = null;
			if (resetClicks)
			{
				FGUI_Finders.clicks = 0;
			}
		}

		// Token: 0x0600813C RID: 33084 RVA: 0x002D9FEC File Offset: 0x002D81EC
		public static bool CheckForAnimator(GameObject root, bool needAnimatorBox = true, bool drawInactiveWarning = true, int clicksTohide = 1)
		{
			bool flag = false;
			if (FGUI_Finders.checkForAnim)
			{
				FGUI_Finders.FoundAnimator = FGUI_Finders.SearchForParentWithAnimator(root);
			}
			if (FGUI_Finders.FoundAnimator)
			{
				Animation animation = FGUI_Finders.FoundAnimator as Animation;
				Animator animator = FGUI_Finders.FoundAnimator as Animator;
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
				int num = FGUI_Finders.clicks;
			}
			FGUI_Finders.checkForAnim = false;
			return flag;
		}

		// Token: 0x0600813D RID: 33085 RVA: 0x002DA084 File Offset: 0x002D8284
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

		// Token: 0x0600813E RID: 33086 RVA: 0x002DA108 File Offset: 0x002D8308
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

		// Token: 0x0600813F RID: 33087 RVA: 0x002DA220 File Offset: 0x002D8420
		public static bool IsChildOf(Transform child, Transform rootParent)
		{
			Transform transform = child;
			while (transform != null && transform != rootParent)
			{
				transform = transform.parent;
			}
			return !(transform == null);
		}

		// Token: 0x06008140 RID: 33088 RVA: 0x002DA258 File Offset: 0x002D8458
		public static Transform GetLastChild(Transform rootParent)
		{
			Transform transform = rootParent;
			while (transform.childCount > 0)
			{
				transform = transform.GetChild(0);
			}
			return transform;
		}

		// Token: 0x06008141 RID: 33089 RVA: 0x002DA27C File Offset: 0x002D847C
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

		// Token: 0x06008142 RID: 33090 RVA: 0x002DA408 File Offset: 0x002D8608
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

		// Token: 0x06008143 RID: 33091 RVA: 0x002DA454 File Offset: 0x002D8654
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

		// Token: 0x04007B25 RID: 31525
		public static Component FoundAnimator;

		// Token: 0x04007B26 RID: 31526
		private static bool checkForAnim = true;

		// Token: 0x04007B27 RID: 31527
		private static int clicks = 0;
	}
}
