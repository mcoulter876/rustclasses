using System;
using UnityEngine;

// Token: 0x020012C5 RID: 4805
public class TickHistory
{
	// Token: 0x06007029 RID: 28713 RVA: 0x0027C5F8 File Offset: 0x0027A7F8
	public TickHistory(int capacity)
	{
		this.points = new Deque<Vector3>(capacity);
	}

	// Token: 0x170008B1 RID: 2225
	// (get) Token: 0x0600702A RID: 28714 RVA: 0x0027C60C File Offset: 0x0027A80C
	public int Count
	{
		get
		{
			return this.points.Count;
		}
	}

	// Token: 0x0600702B RID: 28715 RVA: 0x0027C61C File Offset: 0x0027A81C
	public void Reset()
	{
		this.points.Clear();
	}

	// Token: 0x0600702C RID: 28716 RVA: 0x0027C62C File Offset: 0x0027A82C
	public void Reset(Vector3 point)
	{
		this.Reset();
		this.AddPoint(point, -1);
	}

	// Token: 0x0600702D RID: 28717 RVA: 0x0027C63C File Offset: 0x0027A83C
	public float Distance(global::BasePlayer player, Vector3 point)
	{
		if (this.points.Count == 0)
		{
			return player.Distance(point);
		}
		Vector3 position = player.transform.position;
		Quaternion rotation = player.transform.rotation;
		Bounds bounds = player.bounds;
		Matrix4x4 tickHistoryMatrix = player.tickHistoryMatrix;
		float num = float.MaxValue;
		for (int i = 0; i < this.points.Count; i++)
		{
			Vector3 point2 = tickHistoryMatrix.MultiplyPoint3x4(this.points[i]);
			Vector3 point3 = (i == this.points.Count - 1) ? position : tickHistoryMatrix.MultiplyPoint3x4(this.points[i + 1]);
			Line line = new Line(point2, point3);
			Vector3 position2 = line.ClosestPoint(point);
			OBB obb = new OBB(position2, rotation, bounds);
			num = Mathf.Min(num, obb.Distance(point));
		}
		return num;
	}

	// Token: 0x0600702E RID: 28718 RVA: 0x0027C720 File Offset: 0x0027A920
	public void AddPoint(Vector3 point, int limit = -1)
	{
		while (limit > 0 && this.points.Count >= limit)
		{
			this.points.PopFront();
		}
		this.points.PushBack(point);
	}

	// Token: 0x0600702F RID: 28719 RVA: 0x0027C750 File Offset: 0x0027A950
	public void TransformEntries(Matrix4x4 matrix)
	{
		for (int i = 0; i < this.points.Count; i++)
		{
			Vector3 vector = this.points[i];
			vector = matrix.MultiplyPoint3x4(vector);
			this.points[i] = vector;
		}
	}

	// Token: 0x040068D1 RID: 26833
	private Deque<Vector3> points;
}
