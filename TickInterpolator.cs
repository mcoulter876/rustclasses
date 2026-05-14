using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012C6 RID: 4806
public class TickInterpolator
{
	// Token: 0x170008B2 RID: 2226
	// (get) Token: 0x06007030 RID: 28720 RVA: 0x0027C798 File Offset: 0x0027A998
	public int Count
	{
		get
		{
			return this.points.Count;
		}
	}

	// Token: 0x06007031 RID: 28721 RVA: 0x0027C7A8 File Offset: 0x0027A9A8
	public void Reset()
	{
		this.index = 0;
		this.CurrentPoint = this.StartPoint;
	}

	// Token: 0x06007032 RID: 28722 RVA: 0x0027C7C0 File Offset: 0x0027A9C0
	public void Reset(Vector3 point)
	{
		this.points.Clear();
		this.index = 0;
		this.Length = 0f;
		this.EndPoint = point;
		this.StartPoint = point;
		this.CurrentPoint = point;
	}

	// Token: 0x06007033 RID: 28723 RVA: 0x0027C804 File Offset: 0x0027AA04
	public void AddPoint(Vector3 point)
	{
		global::TickInterpolator.Segment segment = new global::TickInterpolator.Segment(this.EndPoint, point);
		this.points.Add(segment);
		this.Length += segment.length;
		this.EndPoint = segment.point;
	}

	// Token: 0x06007034 RID: 28724 RVA: 0x0027C84C File Offset: 0x0027AA4C
	public bool MoveNext(float distance)
	{
		float num = 0f;
		while (num < distance && this.index < this.points.Count)
		{
			global::TickInterpolator.Segment segment = this.points[this.index];
			this.CurrentPoint = segment.point;
			num += segment.length;
			this.index++;
		}
		return num > 0f;
	}

	// Token: 0x06007035 RID: 28725 RVA: 0x0027C8B8 File Offset: 0x0027AAB8
	public bool HasNext()
	{
		return this.index < this.points.Count;
	}

	// Token: 0x06007036 RID: 28726 RVA: 0x0027C8D0 File Offset: 0x0027AAD0
	public void TransformEntries(Matrix4x4 matrix)
	{
		for (int i = 0; i < this.points.Count; i++)
		{
			global::TickInterpolator.Segment segment = this.points[i];
			segment.point = matrix.MultiplyPoint3x4(segment.point);
			this.points[i] = segment;
		}
		this.CurrentPoint = matrix.MultiplyPoint3x4(this.CurrentPoint);
		this.StartPoint = matrix.MultiplyPoint3x4(this.StartPoint);
		this.EndPoint = matrix.MultiplyPoint3x4(this.EndPoint);
	}

	// Token: 0x040068D2 RID: 26834
	private readonly List<global::TickInterpolator.Segment> points = new List<global::TickInterpolator.Segment>();

	// Token: 0x040068D3 RID: 26835
	private int index;

	// Token: 0x040068D4 RID: 26836
	public float Length;

	// Token: 0x040068D5 RID: 26837
	public Vector3 CurrentPoint;

	// Token: 0x040068D6 RID: 26838
	public Vector3 StartPoint;

	// Token: 0x040068D7 RID: 26839
	public Vector3 EndPoint;

	// Token: 0x020012C7 RID: 4807
	public struct Segment
	{
		// Token: 0x06007038 RID: 28728 RVA: 0x0027C970 File Offset: 0x0027AB70
		public Segment(Vector3 a, Vector3 b)
		{
			this.point = b;
			this.length = Vector3.Distance(a, b);
		}

		// Token: 0x06007039 RID: 28729 RVA: 0x0027C988 File Offset: 0x0027AB88
		public Segment(Vector3 b)
		{
			this.point = b;
			this.length = 0f;
		}

		// Token: 0x040068D8 RID: 26840
		public Vector3 point;

		// Token: 0x040068D9 RID: 26841
		public readonly float length;
	}
}
