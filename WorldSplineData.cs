using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020012D1 RID: 4817
[Serializable]
public class WorldSplineData
{
	// Token: 0x0600707F RID: 28799 RVA: 0x0027DA18 File Offset: 0x0027BC18
	public WorldSplineData(global::WorldSpline worldSpline)
	{
		worldSpline.CheckValidity();
		this.LUTValues = new List<global::WorldSplineData.LUTEntry>();
		this.inputPoints = new Vector3[worldSpline.points.Length];
		worldSpline.points.CopyTo(this.inputPoints, 0);
		this.inputTangents = new Vector3[worldSpline.tangents.Length];
		worldSpline.tangents.CopyTo(this.inputTangents, 0);
		this.inputLUTInterval = worldSpline.lutInterval;
		this.maxPointsIndex = this.inputPoints.Length - 1;
		this.CreateLookupTable(worldSpline);
	}

	// Token: 0x06007080 RID: 28800 RVA: 0x0027DAAC File Offset: 0x0027BCAC
	public bool IsSameAs(global::WorldSpline worldSpline)
	{
		return this.inputPoints.SequenceEqual(worldSpline.points) && this.inputTangents.SequenceEqual(worldSpline.tangents) && this.inputLUTInterval == worldSpline.lutInterval;
	}

	// Token: 0x06007081 RID: 28801 RVA: 0x0027DAE4 File Offset: 0x0027BCE4
	public bool IsDifferentTo(global::WorldSpline worldSpline)
	{
		return !this.IsSameAs(worldSpline);
	}

	// Token: 0x06007082 RID: 28802 RVA: 0x0027DAF0 File Offset: 0x0027BCF0
	public Vector3 GetStartPoint()
	{
		return this.inputPoints[0];
	}

	// Token: 0x06007083 RID: 28803 RVA: 0x0027DB00 File Offset: 0x0027BD00
	public Vector3 GetEndPoint()
	{
		return this.inputPoints[this.maxPointsIndex];
	}

	// Token: 0x06007084 RID: 28804 RVA: 0x0027DB14 File Offset: 0x0027BD14
	public Vector3 GetStartTangent()
	{
		return this.inputTangents[0];
	}

	// Token: 0x06007085 RID: 28805 RVA: 0x0027DB24 File Offset: 0x0027BD24
	public Vector3 GetEndTangent()
	{
		return this.inputTangents[this.maxPointsIndex];
	}

	// Token: 0x06007086 RID: 28806 RVA: 0x0027DB38 File Offset: 0x0027BD38
	public Vector3 GetPointCubicHermite(float distance)
	{
		Vector3 vector;
		return this.GetPointAndTangentCubicHermite(distance, out vector);
	}

	// Token: 0x06007087 RID: 28807 RVA: 0x0027DB50 File Offset: 0x0027BD50
	public Vector3 GetTangentCubicHermite(float distance)
	{
		Vector3 result;
		this.GetPointAndTangentCubicHermite(distance, out result);
		return result;
	}

	// Token: 0x06007088 RID: 28808 RVA: 0x0027DB68 File Offset: 0x0027BD68
	public Vector3 GetPointAndTangentCubicHermite(float distance, out Vector3 tangent)
	{
		if (distance <= 0f)
		{
			tangent = this.GetStartTangent();
			return this.GetStartPoint();
		}
		if (distance >= this.Length)
		{
			tangent = this.GetEndTangent();
			return this.GetEndPoint();
		}
		int num = Mathf.FloorToInt(distance);
		if (this.LUTValues.Count > num)
		{
			int num2 = -1;
			while (num2 < 0 && (float)num > 0f)
			{
				global::WorldSplineData.LUTEntry lutentry = this.LUTValues[num];
				int num3 = 0;
				while (num3 < lutentry.points.Count && lutentry.points[num3].distance <= distance)
				{
					num2 = num3;
					num3++;
				}
				if (num2 < 0)
				{
					num--;
				}
			}
			float a;
			Vector3 vector;
			if (num2 < 0)
			{
				a = 0f;
				vector = this.GetStartPoint();
			}
			else
			{
				global::WorldSplineData.LUTEntry.LUTPoint lutpoint = this.LUTValues[num].points[num2];
				a = lutpoint.distance;
				vector = lutpoint.pos;
			}
			num2 = -1;
			while (num2 < 0 && num < this.LUTValues.Count)
			{
				global::WorldSplineData.LUTEntry lutentry2 = this.LUTValues[num];
				for (int i = 0; i < lutentry2.points.Count; i++)
				{
					if (lutentry2.points[i].distance > distance)
					{
						num2 = i;
						break;
					}
				}
				if (num2 < 0)
				{
					num++;
				}
			}
			float b;
			Vector3 vector2;
			if (num2 < 0)
			{
				b = this.Length;
				vector2 = this.GetEndPoint();
			}
			else
			{
				global::WorldSplineData.LUTEntry.LUTPoint lutpoint2 = this.LUTValues[num].points[num2];
				b = lutpoint2.distance;
				vector2 = lutpoint2.pos;
			}
			float t = Mathf.InverseLerp(a, b, distance);
			tangent = (vector2 - vector).normalized;
			return Vector3.Lerp(vector, vector2, t);
		}
		tangent = this.GetEndTangent();
		return this.GetEndPoint();
	}

	// Token: 0x06007089 RID: 28809 RVA: 0x0027DD34 File Offset: 0x0027BF34
	public void SetDefaultTangents(global::WorldSpline worldSpline)
	{
		global::PathInterpolator pathInterpolator = new global::PathInterpolator(worldSpline.points, worldSpline.tangents);
		pathInterpolator.RecalculateTangents();
		worldSpline.tangents = pathInterpolator.Tangents;
	}

	// Token: 0x0600708A RID: 28810 RVA: 0x0027DD68 File Offset: 0x0027BF68
	public bool DetectSplineProblems(global::WorldSpline worldSpline)
	{
		bool result = false;
		Vector3 to = this.GetTangentCubicHermite(0f);
		for (float num = 0.05f; num <= this.Length; num += 0.05f)
		{
			Vector3 tangentCubicHermite = this.GetTangentCubicHermite(num);
			float num2 = Vector3.Angle(tangentCubicHermite, to);
			if (num2 > 5f)
			{
				if (worldSpline != null)
				{
					Vector3 dir;
					Vector3 pointAndTangentCubicHermiteWorld = worldSpline.GetPointAndTangentCubicHermiteWorld(num, out dir);
					Debug.DrawRay(pointAndTangentCubicHermiteWorld, dir, Color.red, 30f);
					Debug.DrawRay(pointAndTangentCubicHermiteWorld, Vector3.up, Color.red, 30f);
				}
				Debug.Log(string.Format("Spline may have a too-sharp bend at {0:P0}. Angle change: ", num / this.Length) + num2.ToString());
				result = true;
			}
			to = tangentCubicHermite;
		}
		return result;
	}

	// Token: 0x0600708B RID: 28811 RVA: 0x0027DE20 File Offset: 0x0027C020
	private void CreateLookupTable(global::WorldSpline worldSpline)
	{
		global::PathInterpolator pathInterpolator = new global::PathInterpolator(worldSpline.points, worldSpline.tangents);
		Vector3 b = pathInterpolator.GetPointCubicHermite(0f);
		this.Length = 0f;
		this.AddEntry(0f, this.GetStartPoint());
		Vector3 vector;
		for (float num = worldSpline.lutInterval; num < pathInterpolator.Length; num += worldSpline.lutInterval)
		{
			vector = pathInterpolator.GetPointCubicHermite(num);
			this.Length += Vector3.Distance(vector, b);
			this.AddEntry(this.Length, pathInterpolator.GetPointCubicHermite(num));
			b = vector;
		}
		vector = this.GetEndPoint();
		this.Length += Vector3.Distance(vector, b);
		this.AddEntry(this.Length, vector);
	}

	// Token: 0x0600708C RID: 28812 RVA: 0x0027DEDC File Offset: 0x0027C0DC
	private void AddEntry(float distance, Vector3 pos)
	{
		int num = Mathf.FloorToInt(distance);
		if (this.LUTValues.Count < num + 1)
		{
			for (int i = this.LUTValues.Count; i < num + 1; i++)
			{
				this.LUTValues.Add(new global::WorldSplineData.LUTEntry());
			}
		}
		this.LUTValues[num].points.Add(new global::WorldSplineData.LUTEntry.LUTPoint(distance, pos));
	}

	// Token: 0x040068F9 RID: 26873
	public Vector3[] inputPoints;

	// Token: 0x040068FA RID: 26874
	public Vector3[] inputTangents;

	// Token: 0x040068FB RID: 26875
	public float inputLUTInterval;

	// Token: 0x040068FC RID: 26876
	public List<global::WorldSplineData.LUTEntry> LUTValues;

	// Token: 0x040068FD RID: 26877
	public float Length;

	// Token: 0x040068FE RID: 26878
	[SerializeField]
	private int maxPointsIndex;

	// Token: 0x020012D2 RID: 4818
	[Serializable]
	public class LUTEntry
	{
		// Token: 0x040068FF RID: 26879
		public List<global::WorldSplineData.LUTEntry.LUTPoint> points = new List<global::WorldSplineData.LUTEntry.LUTPoint>();

		// Token: 0x020012D3 RID: 4819
		[Serializable]
		public struct LUTPoint
		{
			// Token: 0x0600708E RID: 28814 RVA: 0x0027DF5C File Offset: 0x0027C15C
			public LUTPoint(float distance, Vector3 pos)
			{
				this.distance = distance;
				this.pos = pos;
			}

			// Token: 0x04006900 RID: 26880
			public float distance;

			// Token: 0x04006901 RID: 26881
			public Vector3 pos;
		}
	}
}
