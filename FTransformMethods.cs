using System;
using System.Collections.Generic;
using UnityEngine;

namespace FIMSpace
{
	// Token: 0x02001663 RID: 5731
	public static class FTransformMethods
	{
		// Token: 0x060080A3 RID: 32931 RVA: 0x002D5948 File Offset: 0x002D3B48
		public static Transform FindChildByNameInDepth(string name, Transform transform, bool findInDeactivated = true, string[] additionalContains = null)
		{
			if (transform.name == name)
			{
				return transform;
			}
			foreach (Transform transform2 in transform.GetComponentsInChildren<Transform>(findInDeactivated))
			{
				if (transform2.name.ToLower().Contains(name.ToLower()))
				{
					bool flag = false;
					if (additionalContains == null || additionalContains.Length == 0)
					{
						flag = true;
					}
					else
					{
						for (int j = 0; j < additionalContains.Length; j++)
						{
							if (transform2.name.ToLower().Contains(additionalContains[j].ToLower()))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						return transform2;
					}
				}
			}
			return null;
		}

		// Token: 0x060080A4 RID: 32932 RVA: 0x002D59DC File Offset: 0x002D3BDC
		public static List<T> FindComponentsInAllChildren<T>(Transform transformToSearchIn, bool includeInactive = false, bool tryGetMultipleOutOfSingleObject = false) where T : Component
		{
			List<T> list = new List<T>();
			foreach (T t in transformToSearchIn.GetComponents<T>())
			{
				if (t)
				{
					list.Add(t);
				}
			}
			foreach (Transform transform in transformToSearchIn.GetComponentsInChildren<Transform>(includeInactive))
			{
				if (!tryGetMultipleOutOfSingleObject)
				{
					T component = transform.GetComponent<T>();
					if (component && !list.Contains(component))
					{
						list.Add(component);
					}
				}
				else
				{
					foreach (T t2 in transform.GetComponents<T>())
					{
						if (t2 && !list.Contains(t2))
						{
							list.Add(t2);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x060080A5 RID: 32933 RVA: 0x002D5AB4 File Offset: 0x002D3CB4
		public static T FindComponentInAllChildren<T>(Transform transformToSearchIn) where T : Component
		{
			Transform[] componentsInChildren = transformToSearchIn.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				T component = componentsInChildren[i].GetComponent<T>();
				if (component)
				{
					return component;
				}
			}
			return default(T);
		}

		// Token: 0x060080A6 RID: 32934 RVA: 0x002D5AF8 File Offset: 0x002D3CF8
		public static T FindComponentInAllParents<T>(Transform transformToSearchIn) where T : Component
		{
			Transform parent = transformToSearchIn.parent;
			for (int i = 0; i < 100; i++)
			{
				T component = parent.GetComponent<T>();
				if (component)
				{
					return component;
				}
				parent = parent.parent;
				if (parent == null)
				{
					return default(T);
				}
			}
			return default(T);
		}

		// Token: 0x060080A7 RID: 32935 RVA: 0x002D5B54 File Offset: 0x002D3D54
		public static void ChangeActiveChildrenInside(Transform parentOfThem, bool active)
		{
			for (int i = 0; i < parentOfThem.childCount; i++)
			{
				parentOfThem.GetChild(i).gameObject.SetActive(active);
			}
		}

		// Token: 0x060080A8 RID: 32936 RVA: 0x002D5B84 File Offset: 0x002D3D84
		public static void ChangeActiveThroughParentTo(Transform start, Transform end, bool active, bool changeParentsChildrenActivation = false)
		{
			start.gameObject.SetActive(active);
			Transform parent = start.parent;
			for (int i = 0; i < 100; i++)
			{
				if (parent == end)
				{
					return;
				}
				if (parent == null)
				{
					return;
				}
				if (changeParentsChildrenActivation)
				{
					FTransformMethods.ChangeActiveChildrenInside(parent, active);
				}
				parent = parent.parent;
			}
		}

		// Token: 0x060080A9 RID: 32937 RVA: 0x002D5BD8 File Offset: 0x002D3DD8
		public static Transform GetObjectByPath(Transform root, string path)
		{
			if (root == null)
			{
				return null;
			}
			string[] array = path.Split('/', StringSplitOptions.None);
			Transform transform = root;
			for (int i = 0; i < array.Length; i++)
			{
				Transform transform2 = transform.Find(array[i]);
				if (transform2 == null)
				{
					return null;
				}
				transform = transform2;
			}
			return transform;
		}

		// Token: 0x060080AA RID: 32938 RVA: 0x002D5C24 File Offset: 0x002D3E24
		public static string CalculateTransformPath(Transform child, Transform root)
		{
			if (child.parent == null)
			{
				return "";
			}
			string text = "";
			bool flag = true;
			while (child != root)
			{
				if (child == null)
				{
					return "";
				}
				if (flag)
				{
					text = child.name;
				}
				else
				{
					text = child.name + "/" + text;
				}
				flag = false;
				child = child.parent;
			}
			return text;
		}
	}
}
