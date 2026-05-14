using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004F6 RID: 1270
public class AIMovePointPath : MonoBehaviour
{
	// Token: 0x06003BFC RID: 15356 RVA: 0x0016FDB8 File Offset: 0x0016DFB8
	public void Clear()
	{
		this.Points.Clear();
	}

	// Token: 0x06003BFD RID: 15357 RVA: 0x0016FDC8 File Offset: 0x0016DFC8
	public void AddPoint(global::AIMovePoint point)
	{
		this.Points.Add(point);
	}

	// Token: 0x06003BFE RID: 15358 RVA: 0x0016FDD8 File Offset: 0x0016DFD8
	public global::AIMovePoint FindNearestPoint(Vector3 position)
	{
		return this.Points[this.FindNearestPointIndex(position)];
	}

	// Token: 0x06003BFF RID: 15359 RVA: 0x0016FDEC File Offset: 0x0016DFEC
	public int FindNearestPointIndex(Vector3 position)
	{
		float num = float.MaxValue;
		int result = 0;
		int num2 = 0;
		foreach (global::AIMovePoint aimovePoint in this.Points)
		{
			float num3 = Vector3.SqrMagnitude(position - aimovePoint.transform.position);
			if (num3 < num)
			{
				num = num3;
				result = num2;
			}
			num2++;
		}
		return result;
	}

	// Token: 0x06003C00 RID: 15360 RVA: 0x0016FE6C File Offset: 0x0016E06C
	public global::AIMovePoint GetPointAtIndex(int index)
	{
		if (index < 0 || index >= this.Points.Count)
		{
			return null;
		}
		return this.Points[index];
	}

	// Token: 0x06003C01 RID: 15361 RVA: 0x0016FE90 File Offset: 0x0016E090
	public int GetNextPointIndex(int currentPointIndex, ref global::AIMovePointPath.PathDirection pathDirection)
	{
		int num = currentPointIndex + ((pathDirection == global::AIMovePointPath.PathDirection.Forwards) ? 1 : -1);
		if (num < 0)
		{
			if (this.LoopMode == global::AIMovePointPath.Mode.Loop)
			{
				num = this.Points.Count - 1;
			}
			else
			{
				num = 1;
				pathDirection = global::AIMovePointPath.PathDirection.Forwards;
			}
		}
		else if (num >= this.Points.Count)
		{
			if (this.LoopMode == global::AIMovePointPath.Mode.Loop)
			{
				num = 0;
			}
			else
			{
				num = this.Points.Count - 2;
				pathDirection = global::AIMovePointPath.PathDirection.Backwards;
			}
		}
		return num;
	}

	// Token: 0x06003C02 RID: 15362 RVA: 0x0016FEF8 File Offset: 0x0016E0F8
	private void OnDrawGizmos()
	{
		Color color = Gizmos.color;
		Gizmos.color = this.DebugPathColor;
		int num = -1;
		foreach (global::AIMovePoint aimovePoint in this.Points)
		{
			num++;
			if (!(aimovePoint == null))
			{
				if (num + 1 < this.Points.Count)
				{
					Gizmos.DrawLine(aimovePoint.transform.position, this.Points[num + 1].transform.position);
				}
				else if (this.LoopMode == global::AIMovePointPath.Mode.Loop)
				{
					Gizmos.DrawLine(aimovePoint.transform.position, this.Points[0].transform.position);
				}
			}
		}
		Gizmos.color = color;
	}

	// Token: 0x06003C03 RID: 15363 RVA: 0x0016FFD8 File Offset: 0x0016E1D8
	private void OnDrawGizmosSelected()
	{
		if (this.Points == null)
		{
			return;
		}
		foreach (global::AIMovePoint aimovePoint in this.Points)
		{
			aimovePoint.DrawLookAtPoints();
		}
	}

	// Token: 0x06003C04 RID: 15364 RVA: 0x00170034 File Offset: 0x0016E234
	[ContextMenu("Add Child Points")]
	public void AddChildPoints()
	{
		this.Points = new List<global::AIMovePoint>();
		this.Points.AddRange(base.GetComponentsInChildren<global::AIMovePoint>());
	}

	// Token: 0x040026EC RID: 9964
	public Color DebugPathColor = Color.green;

	// Token: 0x040026ED RID: 9965
	public global::AIMovePointPath.Mode LoopMode;

	// Token: 0x040026EE RID: 9966
	public List<global::AIMovePoint> Points = new List<global::AIMovePoint>();

	// Token: 0x020004F7 RID: 1271
	public enum Mode
	{
		// Token: 0x040026F0 RID: 9968
		Loop,
		// Token: 0x040026F1 RID: 9969
		Reverse
	}

	// Token: 0x020004F8 RID: 1272
	public enum PathDirection
	{
		// Token: 0x040026F3 RID: 9971
		Forwards,
		// Token: 0x040026F4 RID: 9972
		Backwards
	}
}
