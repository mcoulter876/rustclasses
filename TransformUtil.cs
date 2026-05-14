using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using UnityEngine;

// Token: 0x020012CE RID: 4814
public static class TransformUtil
{
	// Token: 0x06007058 RID: 28760 RVA: 0x0027D058 File Offset: 0x0027B258
	public static bool GetGroundInfo(Vector3 startPos, out RaycastHit hit, Transform ignoreTransform = null)
	{
		return global::TransformUtil.GetGroundInfo(startPos, out hit, 100f, -1, ignoreTransform);
	}

	// Token: 0x06007059 RID: 28761 RVA: 0x0027D070 File Offset: 0x0027B270
	public static bool GetGroundInfo(Vector3 startPos, out RaycastHit hit, float range, Transform ignoreTransform = null)
	{
		return global::TransformUtil.GetGroundInfo(startPos, out hit, range, -1, ignoreTransform);
	}

	// Token: 0x0600705A RID: 28762 RVA: 0x0027D084 File Offset: 0x0027B284
	public static bool GetGroundInfo(Vector3 startPos, out RaycastHit hitOut, float range, LayerMask mask, Transform ignoreTransform = null)
	{
		startPos.y += 0.25f;
		range += 0.25f;
		hitOut = default(RaycastHit);
		RaycastHit raycastHit;
		if (!global::GamePhysics.Trace(new Ray(startPos, Vector3.down), 0f, out raycastHit, range, mask, QueryTriggerInteraction.UseGlobal, null))
		{
			return false;
		}
		if (ignoreTransform != null && raycastHit.collider != null && (raycastHit.collider.transform == ignoreTransform || raycastHit.collider.transform.IsChildOf(ignoreTransform)))
		{
			return global::TransformUtil.GetGroundInfo(startPos - new Vector3(0f, 0.01f, 0f), out hitOut, range, mask, ignoreTransform);
		}
		hitOut = raycastHit;
		return true;
	}

	// Token: 0x0600705B RID: 28763 RVA: 0x0027D148 File Offset: 0x0027B348
	public static bool GetGroundInfo(Vector3 startPos, out Vector3 pos, out Vector3 normal, Transform ignoreTransform = null)
	{
		return global::TransformUtil.GetGroundInfo(startPos, out pos, out normal, 100f, -1, ignoreTransform);
	}

	// Token: 0x0600705C RID: 28764 RVA: 0x0027D160 File Offset: 0x0027B360
	public static bool GetGroundInfo(Vector3 startPos, out Vector3 pos, out Vector3 normal, float range, Transform ignoreTransform = null)
	{
		return global::TransformUtil.GetGroundInfo(startPos, out pos, out normal, range, -1, ignoreTransform);
	}

	// Token: 0x0600705D RID: 28765 RVA: 0x0027D174 File Offset: 0x0027B374
	public static bool GetGroundInfo(Vector3 startPos, out Vector3 pos, out Vector3 normal, float range, LayerMask mask, Transform ignoreTransform = null)
	{
		startPos.y += 0.25f;
		range += 0.25f;
		List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(startPos, Vector3.down), 0f, list, range, mask, QueryTriggerInteraction.Ignore, null);
		foreach (RaycastHit raycastHit in list)
		{
			Collider collider = raycastHit.collider;
			if (!(collider == null))
			{
				if (ignoreTransform != null)
				{
					Transform transform = collider.transform;
					if (transform == null || transform == ignoreTransform || transform.IsChildOf(ignoreTransform))
					{
						continue;
					}
				}
				pos = raycastHit.point;
				normal = raycastHit.normal;
				Pool.FreeUnmanaged<RaycastHit>(ref list);
				return true;
			}
		}
		pos = startPos;
		normal = Vector3.up;
		Pool.FreeUnmanaged<RaycastHit>(ref list);
		return false;
	}

	// Token: 0x0600705E RID: 28766 RVA: 0x0027D280 File Offset: 0x0027B480
	public static bool GetGroundInfoTerrainOnly(Vector3 startPos, out Vector3 pos, out Vector3 normal)
	{
		return global::TransformUtil.GetGroundInfoTerrainOnly(startPos, out pos, out normal, 100f, -1);
	}

	// Token: 0x0600705F RID: 28767 RVA: 0x0027D298 File Offset: 0x0027B498
	public static bool GetGroundInfoTerrainOnly(Vector3 startPos, out Vector3 pos, out Vector3 normal, float range)
	{
		return global::TransformUtil.GetGroundInfoTerrainOnly(startPos, out pos, out normal, range, -1);
	}

	// Token: 0x06007060 RID: 28768 RVA: 0x0027D2AC File Offset: 0x0027B4AC
	public static bool GetGroundInfoTerrainOnly(Vector3 startPos, out Vector3 pos, out Vector3 normal, float range, LayerMask mask)
	{
		startPos.y += 0.25f;
		range += 0.25f;
		RaycastHit raycastHit;
		if (Physics.Raycast(new Ray(startPos, Vector3.down), out raycastHit, range, mask) && raycastHit.collider is TerrainCollider)
		{
			pos = raycastHit.point;
			normal = raycastHit.normal;
			return true;
		}
		pos = startPos;
		normal = Vector3.up;
		return false;
	}

	// Token: 0x06007061 RID: 28769 RVA: 0x0027D32C File Offset: 0x0027B52C
	public static Transform[] GetRootObjects()
	{
		return (from x in UnityEngine.Object.FindObjectsOfType<Transform>()
		where x.transform == x.transform.root
		select x).ToArray<Transform>();
	}

	// Token: 0x06007062 RID: 28770 RVA: 0x0027D35C File Offset: 0x0027B55C
	public static Transform[] GetAllRootObjects()
	{
		return (from x in UnityEngine.Object.FindObjectsOfType<Transform>(true)
		where x.transform == x.transform.root
		select x).ToArray<Transform>();
	}

	// Token: 0x06007063 RID: 28771 RVA: 0x0027D390 File Offset: 0x0027B590
	public static Transform[] GetWholeHierarchy(Transform root)
	{
		List<Transform> list = new List<Transform>();
		global::TransformUtil.AddChildrenRecursive(root, list);
		return list.ToArray();
	}

	// Token: 0x06007064 RID: 28772 RVA: 0x0027D3B0 File Offset: 0x0027B5B0
	private static void AddChildrenRecursive(Transform current, List<Transform> list)
	{
		list.Add(current);
		foreach (object obj in current)
		{
			global::TransformUtil.AddChildrenRecursive((Transform)obj, list);
		}
	}
}
