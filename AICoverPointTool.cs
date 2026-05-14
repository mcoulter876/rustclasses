using System;
using UnityEngine;

// Token: 0x020004ED RID: 1261
public class AICoverPointTool : MonoBehaviour
{
	// Token: 0x06003BAE RID: 15278 RVA: 0x0016DC94 File Offset: 0x0016BE94
	[ContextMenu("Place Cover Points")]
	public void PlaceCoverPoints()
	{
		foreach (object obj in base.transform)
		{
			UnityEngine.Object.DestroyImmediate(((Transform)obj).gameObject);
		}
		Vector3 pos = new Vector3(base.transform.position.x - 50f, base.transform.position.y, base.transform.position.z - 50f);
		for (int i = 0; i < 50; i++)
		{
			for (int j = 0; j < 50; j++)
			{
				global::AICoverPointTool.TestResult testResult = this.TestPoint(pos);
				if (testResult.Valid)
				{
					this.PlacePoint(testResult);
				}
				pos.x += 2f;
			}
			pos.x -= 100f;
			pos.z += 2f;
		}
	}

	// Token: 0x06003BAF RID: 15279 RVA: 0x0016DD9C File Offset: 0x0016BF9C
	private global::AICoverPointTool.TestResult TestPoint(Vector3 pos)
	{
		pos.y += 0.5f;
		global::AICoverPointTool.TestResult result = default(global::AICoverPointTool.TestResult);
		result.Position = pos;
		if (this.HitsCover(new Ray(pos, Vector3.forward), 1218519041, 1f))
		{
			result.Forward = true;
			result.Valid = true;
		}
		if (this.HitsCover(new Ray(pos, Vector3.right), 1218519041, 1f))
		{
			result.Right = true;
			result.Valid = true;
		}
		if (this.HitsCover(new Ray(pos, Vector3.back), 1218519041, 1f))
		{
			result.Backward = true;
			result.Valid = true;
		}
		if (this.HitsCover(new Ray(pos, Vector3.left), 1218519041, 1f))
		{
			result.Left = true;
			result.Valid = true;
		}
		return result;
	}

	// Token: 0x06003BB0 RID: 15280 RVA: 0x0016DE80 File Offset: 0x0016C080
	private void PlacePoint(global::AICoverPointTool.TestResult result)
	{
		if (result.Forward)
		{
			this.PlacePoint(result.Position, Vector3.forward);
		}
		if (result.Right)
		{
			this.PlacePoint(result.Position, Vector3.right);
		}
		if (result.Backward)
		{
			this.PlacePoint(result.Position, Vector3.back);
		}
		if (result.Left)
		{
			this.PlacePoint(result.Position, Vector3.left);
		}
	}

	// Token: 0x06003BB1 RID: 15281 RVA: 0x0016DEF4 File Offset: 0x0016C0F4
	private void PlacePoint(Vector3 pos, Vector3 dir)
	{
		global::AICoverPoint aicoverPoint = new GameObject("CP").AddComponent<global::AICoverPoint>();
		aicoverPoint.transform.position = pos;
		aicoverPoint.transform.forward = dir;
		aicoverPoint.transform.SetParent(base.transform);
	}

	// Token: 0x06003BB2 RID: 15282 RVA: 0x0016DF30 File Offset: 0x0016C130
	public bool HitsCover(Ray ray, int layerMask, float maxDistance)
	{
		RaycastHit raycastHit;
		return !ray.origin.IsNaNOrInfinity() && !ray.direction.IsNaNOrInfinity() && !(ray.direction == Vector3.zero) && global::GamePhysics.Trace(ray, 0f, out raycastHit, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal, null);
	}

	// Token: 0x020004EE RID: 1262
	private struct TestResult
	{
		// Token: 0x040026AE RID: 9902
		public Vector3 Position;

		// Token: 0x040026AF RID: 9903
		public bool Valid;

		// Token: 0x040026B0 RID: 9904
		public bool Forward;

		// Token: 0x040026B1 RID: 9905
		public bool Right;

		// Token: 0x040026B2 RID: 9906
		public bool Backward;

		// Token: 0x040026B3 RID: 9907
		public bool Left;
	}
}
