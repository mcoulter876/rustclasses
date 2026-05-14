using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using Rust.Registry;

namespace UnityEngine
{
	// Token: 0x020014E9 RID: 5353
	public static class GameObjectEx
	{
		// Token: 0x06007816 RID: 30742 RVA: 0x002A40BC File Offset: 0x002A22BC
		public static global::BaseEntity ToBaseEntity(this GameObject go, bool allowDestroyed = false)
		{
			return go.transform.ToBaseEntity(allowDestroyed);
		}

		// Token: 0x06007817 RID: 30743 RVA: 0x002A40CC File Offset: 0x002A22CC
		public static global::BaseEntity ToBaseEntity(this Collider collider, bool allowDestroyed = false)
		{
			return collider.transform.ToBaseEntity(allowDestroyed);
		}

		// Token: 0x06007818 RID: 30744 RVA: 0x002A40DC File Offset: 0x002A22DC
		public static global::BaseEntity ToBaseEntity(this Transform transform, bool allowDestroyed = false)
		{
			IEntity entity = GameObjectEx.GetEntityFromRegistry(transform, allowDestroyed);
			if (entity == null && !transform.gameObject.activeInHierarchy)
			{
				entity = GameObjectEx.GetEntityFromComponent(transform);
			}
			return entity as global::BaseEntity;
		}

		// Token: 0x06007819 RID: 30745 RVA: 0x002A4110 File Offset: 0x002A2310
		public static bool IsOnLayer(this GameObject go, Layer rustLayer)
		{
			return go.IsOnLayer((int)rustLayer);
		}

		// Token: 0x0600781A RID: 30746 RVA: 0x002A411C File Offset: 0x002A231C
		public static bool IsOnLayer(this GameObject go, int layer)
		{
			return go != null && go.layer == layer;
		}

		// Token: 0x0600781B RID: 30747 RVA: 0x002A4134 File Offset: 0x002A2334
		private static IEntity GetEntityFromRegistry(Transform transform, bool allowDestroyed = false)
		{
			Transform transform2 = transform;
			IEntity entity = Entity.Get(transform2);
			while (entity == null && transform2.parent != null)
			{
				transform2 = transform2.parent;
				entity = Entity.Get(transform2);
			}
			if (entity == null || (entity.IsDestroyed && !allowDestroyed))
			{
				return null;
			}
			return entity;
		}

		// Token: 0x0600781C RID: 30748 RVA: 0x002A417C File Offset: 0x002A237C
		private static IEntity GetEntityFromComponent(Transform transform)
		{
			Transform transform2 = transform;
			IEntity component = transform2.GetComponent<IEntity>();
			while (component == null && transform2.parent != null)
			{
				transform2 = transform2.parent;
				component = transform2.GetComponent<IEntity>();
			}
			if (component != null && !component.IsDestroyed)
			{
				return component;
			}
			return null;
		}

		// Token: 0x0600781D RID: 30749 RVA: 0x002A41C4 File Offset: 0x002A23C4
		public static bool HasComponent<T>(this GameObject obj) where T : Component
		{
			return obj.GetComponent<T>() != null;
		}

		// Token: 0x0600781E RID: 30750 RVA: 0x002A41D8 File Offset: 0x002A23D8
		public static bool HasComponentInParent<T>(this GameObject obj) where T : Component
		{
			return obj.GetComponentInParent<T>() != null;
		}

		// Token: 0x0600781F RID: 30751 RVA: 0x002A41EC File Offset: 0x002A23EC
		public static void SetChildComponentsEnabled<T>(this GameObject gameObject, bool enabled) where T : MonoBehaviour
		{
			List<T> list = Pool.Get<List<T>>();
			gameObject.GetComponentsInChildren<T>(true, list);
			foreach (T t in list)
			{
				t.enabled = enabled;
			}
			Pool.FreeUnmanaged<T>(ref list);
		}

		// Token: 0x06007820 RID: 30752 RVA: 0x002A4254 File Offset: 0x002A2454
		public static GameObject FindInChildren(this GameObject parent, string name)
		{
			if (parent.name == name)
			{
				return parent;
			}
			foreach (object obj in parent.transform)
			{
				GameObject gameObject = ((Transform)obj).gameObject.FindInChildren(name);
				if (gameObject != null)
				{
					return gameObject;
				}
			}
			return null;
		}
	}
}
