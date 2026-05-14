using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;

namespace UnityEngine
{
	// Token: 0x020014F0 RID: 5360
	public static class TransformEx
	{
		// Token: 0x0600782D RID: 30765 RVA: 0x002A4540 File Offset: 0x002A2740
		public static string GetRecursiveName(this Transform transform, string strEndName = "")
		{
			string text = transform.name;
			if (!string.IsNullOrEmpty(strEndName))
			{
				text = text + "/" + strEndName;
			}
			if (transform.parent != null)
			{
				text = transform.parent.GetRecursiveName(text);
			}
			return text;
		}

		// Token: 0x0600782E RID: 30766 RVA: 0x002A4588 File Offset: 0x002A2788
		public static void RemoveComponent<T>(this Transform transform) where T : Component
		{
			T component = transform.GetComponent<T>();
			if (component == null)
			{
				return;
			}
			global::GameManager.Destroy(component, 0f);
		}

		// Token: 0x0600782F RID: 30767 RVA: 0x002A45BC File Offset: 0x002A27BC
		public static void RetireAllChildren(this Transform transform, global::GameManager gameManager)
		{
			List<GameObject> list = Pool.Get<List<GameObject>>();
			foreach (object obj in transform)
			{
				Transform transform2 = (Transform)obj;
				if (!transform2.CompareTag("persist"))
				{
					list.Add(transform2.gameObject);
				}
			}
			foreach (GameObject instance in list)
			{
				gameManager.Retire(instance);
			}
			Pool.FreeUnmanaged<GameObject>(ref list);
		}

		// Token: 0x06007830 RID: 30768 RVA: 0x002A4670 File Offset: 0x002A2870
		public static List<Transform> GetChildren(this Transform transform)
		{
			return transform.Cast<Transform>().ToList<Transform>();
		}

		// Token: 0x06007831 RID: 30769 RVA: 0x002A4680 File Offset: 0x002A2880
		public static void OrderChildren(this Transform tx, Func<Transform, object> selector)
		{
			foreach (Transform transform in tx.Cast<Transform>().OrderBy(selector))
			{
				transform.SetAsLastSibling();
			}
		}

		// Token: 0x06007832 RID: 30770 RVA: 0x002A46D0 File Offset: 0x002A28D0
		public static List<Transform> GetAllChildren(this Transform transform)
		{
			List<Transform> list = new List<Transform>();
			if (transform != null)
			{
				transform.AddAllChildren(list);
			}
			return list;
		}

		// Token: 0x06007833 RID: 30771 RVA: 0x002A46F4 File Offset: 0x002A28F4
		public static void AddAllChildren(this Transform transform, List<Transform> list)
		{
			list.Add(transform);
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (!(child == null))
				{
					child.AddAllChildren(list);
				}
			}
		}

		// Token: 0x06007834 RID: 30772 RVA: 0x002A4734 File Offset: 0x002A2934
		public static Transform[] GetChildrenWithTag(this Transform transform, string strTag)
		{
			return (from x in transform.GetAllChildren()
			where x.CompareTag(strTag)
			select x).ToArray<Transform>();
		}

		// Token: 0x06007835 RID: 30773 RVA: 0x002A476C File Offset: 0x002A296C
		public static Matrix4x4 LocalToPrefabRoot(this Transform transform)
		{
			Matrix4x4 matrix4x = Matrix4x4.identity;
			while (transform.parent != null)
			{
				matrix4x *= Matrix4x4.TRS(transform.localPosition, transform.localRotation, transform.localScale);
				transform = transform.parent;
			}
			return matrix4x;
		}

		// Token: 0x06007836 RID: 30774 RVA: 0x002A47B8 File Offset: 0x002A29B8
		public static void Identity(this GameObject go, bool resetScale = true)
		{
			Transform transform = go.transform;
			transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
			if (resetScale)
			{
				transform.localScale = Vector3.one;
			}
		}

		// Token: 0x06007837 RID: 30775 RVA: 0x002A47EC File Offset: 0x002A29EC
		public static GameObject CreateChild(this GameObject go)
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.parent = go.transform;
			gameObject.Identity(true);
			return gameObject;
		}

		// Token: 0x06007838 RID: 30776 RVA: 0x002A480C File Offset: 0x002A2A0C
		public static GameObject InstantiateChild(this GameObject go, GameObject prefab)
		{
			GameObject gameObject = Instantiate.GameObject(prefab, null);
			gameObject.transform.SetParent(go.transform, false);
			gameObject.Identity(true);
			return gameObject;
		}

		// Token: 0x06007839 RID: 30777 RVA: 0x002A4830 File Offset: 0x002A2A30
		public static void SetLayerRecursive(this GameObject go, int Layer)
		{
			if (go.layer != Layer)
			{
				go.layer = Layer;
			}
			for (int i = 0; i < go.transform.childCount; i++)
			{
				go.transform.GetChild(i).gameObject.SetLayerRecursive(Layer);
			}
		}

		// Token: 0x0600783A RID: 30778 RVA: 0x002A487C File Offset: 0x002A2A7C
		public static bool DropToGround(this Transform transform, bool alignToNormal = false, float fRange = 100f)
		{
			Vector3 position;
			Vector3 upwards;
			if (transform.GetGroundInfo(out position, out upwards, fRange))
			{
				transform.position = position;
				if (alignToNormal)
				{
					transform.rotation = Quaternion.LookRotation(transform.forward, upwards);
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600783B RID: 30779 RVA: 0x002A48B8 File Offset: 0x002A2AB8
		public static bool GetGroundInfo(this Transform transform, out Vector3 pos, out Vector3 normal, float range = 100f)
		{
			return global::TransformUtil.GetGroundInfo(transform.position, out pos, out normal, range, transform);
		}

		// Token: 0x0600783C RID: 30780 RVA: 0x002A48CC File Offset: 0x002A2ACC
		public static bool GetGroundInfoTerrainOnly(this Transform transform, out Vector3 pos, out Vector3 normal, float range = 100f)
		{
			return global::TransformUtil.GetGroundInfoTerrainOnly(transform.position, out pos, out normal, range);
		}

		// Token: 0x0600783D RID: 30781 RVA: 0x002A48DC File Offset: 0x002A2ADC
		public static Bounds WorkoutRenderBounds(this Transform tx)
		{
			Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);
			foreach (Renderer renderer in tx.GetComponentsInChildren<Renderer>())
			{
				if (!(renderer is ParticleSystemRenderer))
				{
					if (bounds.center == Vector3.zero)
					{
						bounds = renderer.bounds;
					}
					else
					{
						bounds.Encapsulate(renderer.bounds);
					}
				}
			}
			return bounds;
		}

		// Token: 0x0600783E RID: 30782 RVA: 0x002A4948 File Offset: 0x002A2B48
		public static List<T> GetSiblings<T>(this Transform transform, bool includeSelf = false)
		{
			List<T> list = new List<T>();
			if (transform.parent == null)
			{
				return list;
			}
			for (int i = 0; i < transform.parent.childCount; i++)
			{
				Transform child = transform.parent.GetChild(i);
				if (includeSelf || !(child == transform))
				{
					T component = child.GetComponent<T>();
					if (component != null)
					{
						list.Add(component);
					}
				}
			}
			return list;
		}

		// Token: 0x0600783F RID: 30783 RVA: 0x002A49B4 File Offset: 0x002A2BB4
		public static void DestroyChildren(this Transform transform)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				global::GameManager.Destroy(transform.GetChild(i).gameObject, 0f);
			}
		}

		// Token: 0x06007840 RID: 30784 RVA: 0x002A49E8 File Offset: 0x002A2BE8
		public static void SetChildrenActive(this Transform transform, bool b)
		{
			for (int i = 0; i < transform.childCount; i++)
			{
				transform.GetChild(i).gameObject.SetActive(b);
			}
		}

		// Token: 0x06007841 RID: 30785 RVA: 0x002A4A18 File Offset: 0x002A2C18
		public static Transform ActiveChild(this Transform transform, string name, bool bDisableOthers)
		{
			Transform result = null;
			for (int i = 0; i < transform.childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (child.name.Equals(name, StringComparison.InvariantCultureIgnoreCase))
				{
					result = child;
					child.gameObject.SetActive(true);
				}
				else if (bDisableOthers)
				{
					child.gameObject.SetActive(false);
				}
			}
			return result;
		}

		// Token: 0x06007842 RID: 30786 RVA: 0x002A4A70 File Offset: 0x002A2C70
		public static T GetComponentInChildrenIncludeDisabled<T>(this Transform transform) where T : Component
		{
			List<T> list = Pool.Get<List<T>>();
			transform.GetComponentsInChildren<T>(true, list);
			T result = (list.Count > 0) ? list[0] : default(T);
			Pool.FreeUnmanaged<T>(ref list);
			return result;
		}

		// Token: 0x06007843 RID: 30787 RVA: 0x002A4AB0 File Offset: 0x002A2CB0
		public static bool HasComponentInChildrenIncludeDisabled<T>(this Transform transform) where T : Component
		{
			List<T> list = Pool.Get<List<T>>();
			transform.GetComponentsInChildren<T>(true, list);
			bool result = list.Count > 0;
			Pool.FreeUnmanaged<T>(ref list);
			return result;
		}

		// Token: 0x06007844 RID: 30788 RVA: 0x002A4ADC File Offset: 0x002A2CDC
		public static Bounds GetBounds(this Transform transform, bool includeRenderers = true, bool includeColliders = true, bool includeInactive = true)
		{
			Bounds result = new Bounds(Vector3.zero, Vector3.zero);
			if (includeRenderers)
			{
				foreach (global::MeshLOD meshLOD in transform.GetComponentsInChildren<global::MeshLOD>(includeInactive))
				{
					Mesh highestDetailMesh = meshLOD.GetHighestDetailMesh();
					if (highestDetailMesh != null)
					{
						Matrix4x4 matrix = transform.worldToLocalMatrix * meshLOD.transform.localToWorldMatrix;
						Bounds bounds = highestDetailMesh.bounds;
						result.Encapsulate(bounds.Transform(matrix));
					}
				}
				foreach (MeshFilter meshFilter in transform.GetComponentsInChildren<MeshFilter>(includeInactive))
				{
					if (meshFilter.sharedMesh)
					{
						Matrix4x4 matrix2 = transform.worldToLocalMatrix * meshFilter.transform.localToWorldMatrix;
						Bounds bounds2 = meshFilter.sharedMesh.bounds;
						result.Encapsulate(bounds2.Transform(matrix2));
					}
				}
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in transform.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive))
				{
					if (skinnedMeshRenderer.sharedMesh)
					{
						Matrix4x4 matrix3 = transform.worldToLocalMatrix * skinnedMeshRenderer.transform.localToWorldMatrix;
						Bounds bounds3 = skinnedMeshRenderer.sharedMesh.bounds;
						result.Encapsulate(bounds3.Transform(matrix3));
					}
				}
			}
			if (includeColliders)
			{
				foreach (MeshCollider meshCollider in transform.GetComponentsInChildren<MeshCollider>(includeInactive))
				{
					if (meshCollider.sharedMesh && !meshCollider.isTrigger)
					{
						Matrix4x4 matrix4 = transform.worldToLocalMatrix * meshCollider.transform.localToWorldMatrix;
						Bounds bounds4 = meshCollider.sharedMesh.bounds;
						result.Encapsulate(bounds4.Transform(matrix4));
					}
				}
			}
			return result;
		}
	}
}
