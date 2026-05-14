using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using VLB;

namespace UnityEngine
{
	// Token: 0x020014E2 RID: 5346
	public static class ColliderEx
	{
		// Token: 0x060077F9 RID: 30713 RVA: 0x002A3A7C File Offset: 0x002A1C7C
		public static PhysicMaterial GetMaterialAt(this Collider obj, Vector3 pos)
		{
			if (obj == null)
			{
				return global::TerrainMeta.Config.WaterMaterial;
			}
			if (obj is TerrainCollider)
			{
				return global::TerrainMeta.Physics.GetMaterial(pos);
			}
			return obj.sharedMaterial;
		}

		// Token: 0x060077FA RID: 30714 RVA: 0x002A3AAC File Offset: 0x002A1CAC
		public static float EstimateVolume(this Collider collider)
		{
			Vector3 lossyScale = collider.transform.lossyScale;
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider != null)
			{
				return sphereCollider.radius * lossyScale.x * sphereCollider.radius * lossyScale.y * sphereCollider.radius * lossyScale.z * 4.1887903f;
			}
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider != null)
			{
				return boxCollider.size.x * lossyScale.x * boxCollider.size.y * lossyScale.y * boxCollider.size.z * lossyScale.z;
			}
			MeshCollider meshCollider = collider as MeshCollider;
			if (meshCollider != null)
			{
				Vector3 size = meshCollider.bounds.size;
				return size.x * lossyScale.x * size.y * lossyScale.y * size.z * lossyScale.z;
			}
			CapsuleCollider capsuleCollider = collider as CapsuleCollider;
			if (capsuleCollider != null)
			{
				float num = capsuleCollider.radius * Mathf.Max(lossyScale.x, lossyScale.z);
				float num2 = (capsuleCollider.height - num * 2f) * lossyScale.y;
				return 3.1415927f * num * num * num2 + 4.1887903f * num * num * num;
			}
			return 0f;
		}

		// Token: 0x060077FB RID: 30715 RVA: 0x002A3BF0 File Offset: 0x002A1DF0
		public static bool IsOnLayer(this Collider col, Layer rustLayer)
		{
			return col != null && col.gameObject.IsOnLayer(rustLayer);
		}

		// Token: 0x060077FC RID: 30716 RVA: 0x002A3C0C File Offset: 0x002A1E0C
		public static bool IsOnLayer(this Collider col, int layer)
		{
			return col != null && col.gameObject.IsOnLayer(layer);
		}

		// Token: 0x060077FD RID: 30717 RVA: 0x002A3C28 File Offset: 0x002A1E28
		public static float GetRadius(this Collider col, Vector3 transformScale)
		{
			float result = 1f;
			SphereCollider sphereCollider = col as SphereCollider;
			if (sphereCollider != null)
			{
				result = sphereCollider.radius * transformScale.Max();
			}
			else
			{
				BoxCollider boxCollider = col as BoxCollider;
				if (boxCollider != null)
				{
					result = Vector3.Scale(boxCollider.size, transformScale).Max() * 0.5f;
				}
				else
				{
					CapsuleCollider capsuleCollider = col as CapsuleCollider;
					if (capsuleCollider != null)
					{
						int direction = capsuleCollider.direction;
						float num;
						if (direction != 0)
						{
							if (direction != 1)
							{
								num = transformScale.x;
							}
							else
							{
								num = transformScale.x;
							}
						}
						else
						{
							num = transformScale.y;
						}
						result = capsuleCollider.radius * num;
					}
					else
					{
						MeshCollider meshCollider = col as MeshCollider;
						if (meshCollider != null)
						{
							result = Vector3.Scale(meshCollider.bounds.size, transformScale).Max() * 0.5f;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060077FE RID: 30718 RVA: 0x002A3CF0 File Offset: 0x002A1EF0
		public static global::MonumentInfo GetMonument(this Collider collider, bool ignoreEntity = true)
		{
			if (collider == null)
			{
				return null;
			}
			if (ignoreEntity && collider.ToBaseEntity(false) != null)
			{
				return null;
			}
			CachedMonumentComponent cachedMonumentComponent = collider.GetComponent<CachedMonumentComponent>();
			if (cachedMonumentComponent == null || cachedMonumentComponent.LastPosition != collider.transform.position)
			{
				cachedMonumentComponent = collider.gameObject.GetOrAddComponent<CachedMonumentComponent>();
				global::PreventBuildingMonumentTag component = collider.GetComponent<global::PreventBuildingMonumentTag>();
				if (component != null)
				{
					cachedMonumentComponent.UpdateMonument(component.GetAttachedMonument(), collider);
					return cachedMonumentComponent.Monument;
				}
				List<Collider> list = Pool.Get<List<Collider>>();
				global::GamePhysics.OverlapBounds(collider.bounds, list, 536870912, QueryTriggerInteraction.Collide);
				foreach (Collider collider2 in list)
				{
					component = collider2.GetComponent<global::PreventBuildingMonumentTag>();
					if (component != null)
					{
						cachedMonumentComponent.UpdateMonument(component.GetAttachedMonument(), collider);
					}
				}
				Pool.FreeUnmanaged<Collider>(ref list);
			}
			if (cachedMonumentComponent == null)
			{
				return null;
			}
			return cachedMonumentComponent.Monument;
		}
	}
}
