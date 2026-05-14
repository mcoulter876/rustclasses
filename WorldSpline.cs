using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012D0 RID: 4816
public class WorldSpline : MonoBehaviour
{
	// Token: 0x06007069 RID: 28777 RVA: 0x0027D450 File Offset: 0x0027B650
	public global::WorldSplineData GetData()
	{
		global::WorldSplineData result;
		if (global::WorldSplineSharedData.TryGetDataFor(this, out result))
		{
			return result;
		}
		if (Application.isPlaying && this.privateData == null)
		{
			this.privateData = new global::WorldSplineData(this);
		}
		return this.privateData;
	}

	// Token: 0x0600706A RID: 28778 RVA: 0x0027D48C File Offset: 0x0027B68C
	public void SetAll(Vector3[] points, Vector3[] tangents, float lutInterval)
	{
		this.points = points;
		this.tangents = tangents;
		this.lutInterval = lutInterval;
	}

	// Token: 0x0600706B RID: 28779 RVA: 0x0027D4A4 File Offset: 0x0027B6A4
	public void CheckValidity()
	{
		this.lutInterval = Mathf.Clamp(this.lutInterval, 0.05f, 100f);
		if (this.points == null || this.points.Length < 2)
		{
			this.points = new Vector3[2];
			this.points[0] = Vector3.zero;
			this.points[1] = Vector3.zero;
		}
		if (this.tangents == null || this.points.Length != this.tangents.Length)
		{
			Vector3[] array = new Vector3[this.points.Length];
			for (int i = 0; i < array.Length; i++)
			{
				if (this.tangents != null && i < this.tangents.Length)
				{
					array[i] = this.tangents[i];
				}
				else
				{
					array[i] = Vector3.forward;
				}
			}
			this.tangents = array;
		}
	}

	// Token: 0x0600706C RID: 28780 RVA: 0x0027D580 File Offset: 0x0027B780
	protected virtual void OnDrawGizmosSelected()
	{
		if (this.showGizmos)
		{
			global::WorldSpline.DrawSplineGizmo(this, Color.magenta);
		}
	}

	// Token: 0x0600706D RID: 28781 RVA: 0x0027D598 File Offset: 0x0027B798
	protected static void DrawSplineGizmo(global::WorldSpline ws, Color splineColour)
	{
		if (ws == null)
		{
			return;
		}
		global::WorldSplineData data = ws.GetData();
		if (data == null)
		{
			return;
		}
		if (ws.points.Length < 2 || ws.points.Length != ws.tangents.Length)
		{
			return;
		}
		Vector3[] pointsWorld = ws.GetPointsWorld();
		Vector3[] tangentsWorld = ws.GetTangentsWorld();
		for (int i = 0; i < pointsWorld.Length; i++)
		{
			Gizmos.color = Color.magenta;
			Gizmos.DrawSphere(pointsWorld[i], 0.25f);
			if (tangentsWorld[i].magnitude > 0f)
			{
				Gizmos.color = Color.cyan;
				Vector3 to = pointsWorld[i] + tangentsWorld[i] + Vector3.up * 0.1f;
				Gizmos.DrawLine(pointsWorld[i] + Vector3.up * 0.1f, to);
			}
		}
		Gizmos.color = splineColour;
		Vector3[] visualSpline = global::WorldSpline.GetVisualSpline(ws, data, 1f);
		for (int j = 0; j < visualSpline.Length - 1; j++)
		{
			Gizmos.color = Color.Lerp(Color.white, splineColour, (float)j / (float)(visualSpline.Length - 1));
			Gizmos.DrawLine(visualSpline[j], visualSpline[j + 1]);
			Gizmos.DrawLine(visualSpline[j], visualSpline[j] + Vector3.up * 0.25f);
		}
	}

	// Token: 0x0600706E RID: 28782 RVA: 0x0027D708 File Offset: 0x0027B908
	private static Vector3[] GetVisualSpline(global::WorldSpline ws, global::WorldSplineData data, float distBetweenPoints)
	{
		global::WorldSpline.visualSplineList.Clear();
		if (ws != null && ws.points.Length > 1)
		{
			Vector3 startPointWorld = ws.GetStartPointWorld();
			Vector3 endPointWorld = ws.GetEndPointWorld();
			global::WorldSpline.visualSplineList.Add(startPointWorld);
			for (float num = distBetweenPoints; num <= data.Length - distBetweenPoints; num += distBetweenPoints)
			{
				global::WorldSpline.visualSplineList.Add(ws.GetPointCubicHermiteWorld(num, data));
			}
			global::WorldSpline.visualSplineList.Add(endPointWorld);
		}
		return global::WorldSpline.visualSplineList.ToArray();
	}

	// Token: 0x0600706F RID: 28783 RVA: 0x0027D788 File Offset: 0x0027B988
	public Vector3 GetStartPointWorld()
	{
		return base.transform.TransformPoint(this.points[0]);
	}

	// Token: 0x06007070 RID: 28784 RVA: 0x0027D7A4 File Offset: 0x0027B9A4
	public Vector3 GetEndPointWorld()
	{
		return base.transform.TransformPoint(this.points[this.points.Length - 1]);
	}

	// Token: 0x06007071 RID: 28785 RVA: 0x0027D7C8 File Offset: 0x0027B9C8
	public Vector3 GetStartTangentWorld()
	{
		return Vector3.Scale(base.transform.rotation * this.tangents[0], base.transform.localScale);
	}

	// Token: 0x06007072 RID: 28786 RVA: 0x0027D7F8 File Offset: 0x0027B9F8
	public Vector3 GetEndTangentWorld()
	{
		return Vector3.Scale(base.transform.rotation * this.tangents[this.tangents.Length - 1], base.transform.localScale);
	}

	// Token: 0x06007073 RID: 28787 RVA: 0x0027D830 File Offset: 0x0027BA30
	public Vector3 GetTangentCubicHermiteWorld(float distance)
	{
		return Vector3.Scale(base.transform.rotation * this.GetData().GetTangentCubicHermite(distance), base.transform.localScale);
	}

	// Token: 0x06007074 RID: 28788 RVA: 0x0027D860 File Offset: 0x0027BA60
	public Vector3 GetTangentCubicHermiteWorld(float distance, global::WorldSplineData data)
	{
		return Vector3.Scale(base.transform.rotation * data.GetTangentCubicHermite(distance), base.transform.localScale);
	}

	// Token: 0x06007075 RID: 28789 RVA: 0x0027D88C File Offset: 0x0027BA8C
	public Vector3 GetPointCubicHermiteWorld(float distance)
	{
		return base.transform.TransformPoint(this.GetData().GetPointCubicHermite(distance));
	}

	// Token: 0x06007076 RID: 28790 RVA: 0x0027D8A8 File Offset: 0x0027BAA8
	public Vector3 GetPointCubicHermiteWorld(float distance, global::WorldSplineData data)
	{
		return base.transform.TransformPoint(data.GetPointCubicHermite(distance));
	}

	// Token: 0x06007077 RID: 28791 RVA: 0x0027D8BC File Offset: 0x0027BABC
	public Vector3 GetPointAndTangentCubicHermiteWorld(float distance, out Vector3 tangent)
	{
		Vector3 pointAndTangentCubicHermite = this.GetData().GetPointAndTangentCubicHermite(distance, out tangent);
		tangent = base.transform.TransformVector(tangent);
		return base.transform.TransformPoint(pointAndTangentCubicHermite);
	}

	// Token: 0x06007078 RID: 28792 RVA: 0x0027D8FC File Offset: 0x0027BAFC
	public Vector3 GetPointAndTangentCubicHermiteWorld(float distance, global::WorldSplineData data, out Vector3 tangent)
	{
		Vector3 pointAndTangentCubicHermite = data.GetPointAndTangentCubicHermite(distance, out tangent);
		tangent = base.transform.TransformVector(tangent);
		return base.transform.TransformPoint(pointAndTangentCubicHermite);
	}

	// Token: 0x06007079 RID: 28793 RVA: 0x0027D938 File Offset: 0x0027BB38
	public Vector3[] GetPointsWorld()
	{
		return global::WorldSpline.PointsToWorld(this.points, base.transform);
	}

	// Token: 0x0600707A RID: 28794 RVA: 0x0027D94C File Offset: 0x0027BB4C
	public Vector3[] GetTangentsWorld()
	{
		return global::WorldSpline.TangentsToWorld(this.tangents, base.transform);
	}

	// Token: 0x0600707B RID: 28795 RVA: 0x0027D960 File Offset: 0x0027BB60
	private static Vector3[] PointsToWorld(Vector3[] points, Transform tr)
	{
		Vector3[] array = new Vector3[points.Length];
		for (int i = 0; i < points.Length; i++)
		{
			array[i] = tr.TransformPoint(points[i]);
		}
		return array;
	}

	// Token: 0x0600707C RID: 28796 RVA: 0x0027D99C File Offset: 0x0027BB9C
	private static Vector3[] TangentsToWorld(Vector3[] tangents, Transform tr)
	{
		Vector3[] array = new Vector3[tangents.Length];
		for (int i = 0; i < tangents.Length; i++)
		{
			array[i] = Vector3.Scale(tr.rotation * tangents[i], tr.localScale);
		}
		return array;
	}

	// Token: 0x040068F2 RID: 26866
	public int dataIndex = -1;

	// Token: 0x040068F3 RID: 26867
	public Vector3[] points;

	// Token: 0x040068F4 RID: 26868
	public Vector3[] tangents;

	// Token: 0x040068F5 RID: 26869
	[Range(0.05f, 100f)]
	public float lutInterval = 0.25f;

	// Token: 0x040068F6 RID: 26870
	[SerializeField]
	private bool showGizmos = true;

	// Token: 0x040068F7 RID: 26871
	private static List<Vector3> visualSplineList = new List<Vector3>();

	// Token: 0x040068F8 RID: 26872
	private global::WorldSplineData privateData;
}
