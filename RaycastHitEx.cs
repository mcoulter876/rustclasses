using System;
using Rust;
using UnityEngine;

// Token: 0x0200128F RID: 4751
public static class RaycastHitEx
{
	// Token: 0x06006F1B RID: 28443 RVA: 0x00276ED0 File Offset: 0x002750D0
	public static Transform GetTransform(this RaycastHit hit)
	{
		return hit.transform;
	}

	// Token: 0x06006F1C RID: 28444 RVA: 0x00276EDC File Offset: 0x002750DC
	public static Rigidbody GetRigidbody(this RaycastHit hit)
	{
		return hit.rigidbody;
	}

	// Token: 0x06006F1D RID: 28445 RVA: 0x00276EE8 File Offset: 0x002750E8
	public static Collider GetCollider(this RaycastHit hit)
	{
		return hit.collider;
	}

	// Token: 0x06006F1E RID: 28446 RVA: 0x00276EF4 File Offset: 0x002750F4
	public static global::BaseEntity GetEntity(this RaycastHit hit)
	{
		if (!(hit.collider != null))
		{
			return null;
		}
		return hit.collider.ToBaseEntity(false);
	}

	// Token: 0x06006F1F RID: 28447 RVA: 0x00276F14 File Offset: 0x00275114
	public static bool IsOnLayer(this RaycastHit hit, Layer rustLayer)
	{
		return hit.collider != null && hit.collider.gameObject.IsOnLayer(rustLayer);
	}

	// Token: 0x06006F20 RID: 28448 RVA: 0x00276F3C File Offset: 0x0027513C
	public static bool IsOnLayer(this RaycastHit hit, int layer)
	{
		return hit.collider != null && hit.collider.gameObject.IsOnLayer(layer);
	}

	// Token: 0x06006F21 RID: 28449 RVA: 0x00276F64 File Offset: 0x00275164
	public static bool IsWaterHit(this RaycastHit hit)
	{
		return hit.collider == null || hit.collider.gameObject.IsOnLayer(Layer.Water);
	}

	// Token: 0x06006F22 RID: 28450 RVA: 0x00276F8C File Offset: 0x0027518C
	public static global::WaterBody GetWaterBody(this RaycastHit hit)
	{
		if (hit.collider == null)
		{
			return global::WaterSystem.Ocean;
		}
		Transform transform = hit.collider.transform;
		global::WaterBody result;
		if (transform.TryGetComponent<global::WaterBody>(out result))
		{
			return result;
		}
		return transform.parent.GetComponentInChildren<global::WaterBody>();
	}
}
