using System;
using UnityEngine;

// Token: 0x020012A8 RID: 4776
public static class GizmosUtil
{
	// Token: 0x06006F7A RID: 28538 RVA: 0x00278DD4 File Offset: 0x00276FD4
	public static void DrawWireCircleX(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(0f, 1f, 1f));
		Gizmos.DrawWireSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F7B RID: 28539 RVA: 0x00278E24 File Offset: 0x00277024
	public static void DrawWireCircleY(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(1f, 0f, 1f));
		Gizmos.DrawWireSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F7C RID: 28540 RVA: 0x00278E74 File Offset: 0x00277074
	public static void DrawWireCircleZ(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(1f, 1f, 0f));
		Gizmos.DrawWireSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F7D RID: 28541 RVA: 0x00278EC4 File Offset: 0x002770C4
	public static void DrawCircleX(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(0f, 1f, 1f));
		Gizmos.DrawSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F7E RID: 28542 RVA: 0x00278F14 File Offset: 0x00277114
	public static void DrawCircleY(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(1f, 0f, 1f));
		Gizmos.DrawSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F7F RID: 28543 RVA: 0x00278F64 File Offset: 0x00277164
	public static void DrawCircleZ(Vector3 pos, float radius)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix *= Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(1f, 1f, 0f));
		Gizmos.DrawSphere(Vector3.zero, radius);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F80 RID: 28544 RVA: 0x00278FB4 File Offset: 0x002771B4
	public static void DrawWireCylinderX(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawWireCircleX(pos - new Vector3(0.5f * height, 0f, 0f), radius);
		global::GizmosUtil.DrawWireCircleX(pos + new Vector3(0.5f * height, 0f, 0f), radius);
	}

	// Token: 0x06006F81 RID: 28545 RVA: 0x00279008 File Offset: 0x00277208
	public static void DrawWireCylinderY(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawWireCircleY(pos - new Vector3(0f, 0.5f * height, 0f), radius);
		global::GizmosUtil.DrawWireCircleY(pos + new Vector3(0f, 0.5f * height, 0f), radius);
	}

	// Token: 0x06006F82 RID: 28546 RVA: 0x0027905C File Offset: 0x0027725C
	public static void DrawWireCylinderZ(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawWireCircleZ(pos - new Vector3(0f, 0f, 0.5f * height), radius);
		global::GizmosUtil.DrawWireCircleZ(pos + new Vector3(0f, 0f, 0.5f * height), radius);
	}

	// Token: 0x06006F83 RID: 28547 RVA: 0x002790B0 File Offset: 0x002772B0
	public static void DrawCylinderX(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawCircleX(pos - new Vector3(0.5f * height, 0f, 0f), radius);
		global::GizmosUtil.DrawCircleX(pos + new Vector3(0.5f * height, 0f, 0f), radius);
	}

	// Token: 0x06006F84 RID: 28548 RVA: 0x00279104 File Offset: 0x00277304
	public static void DrawCylinderY(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawCircleY(pos - new Vector3(0f, 0.5f * height, 0f), radius);
		global::GizmosUtil.DrawCircleY(pos + new Vector3(0f, 0.5f * height, 0f), radius);
	}

	// Token: 0x06006F85 RID: 28549 RVA: 0x00279158 File Offset: 0x00277358
	public static void DrawCylinderZ(Vector3 pos, float radius, float height)
	{
		global::GizmosUtil.DrawCircleZ(pos - new Vector3(0f, 0f, 0.5f * height), radius);
		global::GizmosUtil.DrawCircleZ(pos + new Vector3(0f, 0f, 0.5f * height), radius);
	}

	// Token: 0x06006F86 RID: 28550 RVA: 0x002791AC File Offset: 0x002773AC
	public static void DrawWireCapsuleX(Vector3 pos, float radius, float height)
	{
		Vector3 vector = pos - new Vector3(0.5f * height, 0f, 0f) + Vector3.right * radius;
		Vector3 vector2 = pos + new Vector3(0.5f * height, 0f, 0f) - Vector3.right * radius;
		Gizmos.DrawWireSphere(vector, radius);
		Gizmos.DrawWireSphere(vector2, radius);
		Gizmos.DrawLine(vector + Vector3.forward * radius, vector2 + Vector3.forward * radius);
		Gizmos.DrawLine(vector + Vector3.up * radius, vector2 + Vector3.up * radius);
		Gizmos.DrawLine(vector + Vector3.back * radius, vector2 + Vector3.back * radius);
		Gizmos.DrawLine(vector + Vector3.down * radius, vector2 + Vector3.down * radius);
	}

	// Token: 0x06006F87 RID: 28551 RVA: 0x002792BC File Offset: 0x002774BC
	public static void DrawWireCapsuleY(Vector3 pos, float radius, float height)
	{
		Vector3 vector = pos - new Vector3(0f, 0.5f * height, 0f) + Vector3.up * radius;
		Vector3 vector2 = pos + new Vector3(0f, 0.5f * height, 0f) - Vector3.up * radius;
		Gizmos.DrawWireSphere(vector, radius);
		Gizmos.DrawWireSphere(vector2, radius);
		Gizmos.DrawLine(vector + Vector3.forward * radius, vector2 + Vector3.forward * radius);
		Gizmos.DrawLine(vector + Vector3.right * radius, vector2 + Vector3.right * radius);
		Gizmos.DrawLine(vector + Vector3.back * radius, vector2 + Vector3.back * radius);
		Gizmos.DrawLine(vector + Vector3.left * radius, vector2 + Vector3.left * radius);
	}

	// Token: 0x06006F88 RID: 28552 RVA: 0x002793CC File Offset: 0x002775CC
	public static void DrawWireCapsuleZ(Vector3 pos, float radius, float height)
	{
		Vector3 vector = pos - new Vector3(0f, 0f, 0.5f * height) + Vector3.forward * radius;
		Vector3 vector2 = pos + new Vector3(0f, 0f, 0.5f * height) - Vector3.forward * radius;
		Gizmos.DrawWireSphere(vector, radius);
		Gizmos.DrawWireSphere(vector2, radius);
		Gizmos.DrawLine(vector + Vector3.up * radius, vector2 + Vector3.up * radius);
		Gizmos.DrawLine(vector + Vector3.right * radius, vector2 + Vector3.right * radius);
		Gizmos.DrawLine(vector + Vector3.down * radius, vector2 + Vector3.down * radius);
		Gizmos.DrawLine(vector + Vector3.left * radius, vector2 + Vector3.left * radius);
	}

	// Token: 0x06006F89 RID: 28553 RVA: 0x002794DC File Offset: 0x002776DC
	public static void DrawCapsuleX(Vector3 pos, float radius, float height)
	{
		Vector3 center = pos - new Vector3(0.5f * height, 0f, 0f);
		Vector3 center2 = pos + new Vector3(0.5f * height, 0f, 0f);
		Gizmos.DrawSphere(center, radius);
		Gizmos.DrawSphere(center2, radius);
	}

	// Token: 0x06006F8A RID: 28554 RVA: 0x00279530 File Offset: 0x00277730
	public static void DrawCapsuleY(Vector3 pos, float radius, float height)
	{
		Vector3 center = pos - new Vector3(0f, 0.5f * height, 0f);
		Vector3 center2 = pos + new Vector3(0f, 0.5f * height, 0f);
		Gizmos.DrawSphere(center, radius);
		Gizmos.DrawSphere(center2, radius);
	}

	// Token: 0x06006F8B RID: 28555 RVA: 0x00279584 File Offset: 0x00277784
	public static void DrawCapsuleZ(Vector3 pos, float radius, float height)
	{
		Vector3 center = pos - new Vector3(0f, 0f, 0.5f * height);
		Vector3 center2 = pos + new Vector3(0f, 0f, 0.5f * height);
		Gizmos.DrawSphere(center, radius);
		Gizmos.DrawSphere(center2, radius);
	}

	// Token: 0x06006F8C RID: 28556 RVA: 0x002795D8 File Offset: 0x002777D8
	public static void DrawWireCube(Vector3 pos, Vector3 size, Quaternion rot)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = Matrix4x4.TRS(pos, rot, size);
		Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F8D RID: 28557 RVA: 0x00279600 File Offset: 0x00277800
	public static void DrawCube(Vector3 pos, Vector3 size, Quaternion rot)
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = Matrix4x4.TRS(pos, rot, size);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	// Token: 0x06006F8E RID: 28558 RVA: 0x00279628 File Offset: 0x00277828
	public static void DrawWirePath(Vector3 a, Vector3 b, float thickness)
	{
		global::GizmosUtil.DrawWireCircleY(a, thickness);
		global::GizmosUtil.DrawWireCircleY(b, thickness);
		Vector3 normalized = (b - a).normalized;
		Vector3 a2 = Quaternion.Euler(0f, 90f, 0f) * normalized;
		Gizmos.DrawLine(b + a2 * thickness, a + a2 * thickness);
		Gizmos.DrawLine(b - a2 * thickness, a - a2 * thickness);
	}

	// Token: 0x06006F8F RID: 28559 RVA: 0x002796AC File Offset: 0x002778AC
	public static void DrawSemiCircle(float radius)
	{
		float num = radius * 0.017453292f * 0.5f;
		Vector3 vector = Mathf.Cos(num) * Vector3.forward + Mathf.Sin(num) * Vector3.right;
		Gizmos.DrawLine(Vector3.zero, vector);
		Vector3 vector2 = Mathf.Cos(-num) * Vector3.forward + Mathf.Sin(-num) * Vector3.right;
		Gizmos.DrawLine(Vector3.zero, vector2);
		float num2 = Mathf.Clamp(radius / 16f, 4f, 64f);
		float num3 = num / num2;
		for (float num4 = num; num4 > 0f; num4 -= num3)
		{
			Vector3 vector3 = Mathf.Cos(num4) * Vector3.forward + Mathf.Sin(num4) * Vector3.right;
			Gizmos.DrawLine(Vector3.zero, vector3);
			if (vector != Vector3.zero)
			{
				Gizmos.DrawLine(vector3, vector);
			}
			vector = vector3;
			Vector3 vector4 = Mathf.Cos(-num4) * Vector3.forward + Mathf.Sin(-num4) * Vector3.right;
			Gizmos.DrawLine(Vector3.zero, vector4);
			if (vector2 != Vector3.zero)
			{
				Gizmos.DrawLine(vector4, vector2);
			}
			vector2 = vector4;
		}
		Gizmos.DrawLine(vector, vector2);
	}

	// Token: 0x06006F90 RID: 28560 RVA: 0x00279808 File Offset: 0x00277A08
	public static void DrawArrowHead(Vector3 pos, Vector3 dir, float arrowHeadLength = 0.25f, float arrowHeadAngle = 20f)
	{
		Vector3 a = Quaternion.LookRotation(dir) * Quaternion.Euler(arrowHeadAngle, 0f, 0f) * Vector3.back;
		Vector3 a2 = Quaternion.LookRotation(dir) * Quaternion.Euler(-arrowHeadAngle, 0f, 0f) * Vector3.back;
		Vector3 a3 = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, arrowHeadAngle, 0f) * Vector3.back;
		Vector3 a4 = Quaternion.LookRotation(dir) * Quaternion.Euler(0f, -arrowHeadAngle, 0f) * Vector3.back;
		Gizmos.DrawRay(pos + dir, a * arrowHeadLength);
		Gizmos.DrawRay(pos + dir, a2 * arrowHeadLength);
		Gizmos.DrawRay(pos + dir, a3 * arrowHeadLength);
		Gizmos.DrawRay(pos + dir, a4 * arrowHeadLength);
	}

	// Token: 0x06006F91 RID: 28561 RVA: 0x002798FC File Offset: 0x00277AFC
	public static void DrawMeshes(Transform transform)
	{
		foreach (MeshRenderer meshRenderer in transform.GetComponentsInChildren<MeshRenderer>())
		{
			if (meshRenderer.enabled)
			{
				MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
				if (component)
				{
					Transform transform2 = meshRenderer.transform;
					if (transform2 != null && component != null && component.sharedMesh != null && component.sharedMesh.normals != null && component.sharedMesh.normals.Length != 0)
					{
						Gizmos.DrawMesh(component.sharedMesh, transform2.position, transform2.rotation, transform2.lossyScale);
					}
				}
			}
		}
	}

	// Token: 0x06006F92 RID: 28562 RVA: 0x002799A4 File Offset: 0x00277BA4
	public static void DrawBounds(Transform transform)
	{
		Bounds bounds = transform.GetBounds(true, false, true);
		Vector3 lossyScale = transform.lossyScale;
		Quaternion rotation = transform.rotation;
		Vector3 pos = transform.position + rotation * Vector3.Scale(lossyScale, bounds.center);
		Vector3 size = Vector3.Scale(lossyScale, bounds.size);
		global::GizmosUtil.DrawCube(pos, size, rotation);
		global::GizmosUtil.DrawWireCube(pos, size, rotation);
	}
}
