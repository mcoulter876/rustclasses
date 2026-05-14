using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020004EF RID: 1263
public class AIInformationCell
{
	// Token: 0x17000442 RID: 1090
	// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x0016DF90 File Offset: 0x0016C190
	public int X { get; }

	// Token: 0x17000443 RID: 1091
	// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x0016DF98 File Offset: 0x0016C198
	public int Z { get; }

	// Token: 0x06003BB6 RID: 15286 RVA: 0x0016DFA0 File Offset: 0x0016C1A0
	public AIInformationCell(Bounds bounds, GameObject root, int x, int z)
	{
		this.BoundingBox = bounds;
		this.X = x;
		this.Z = z;
		this.MovePoints.Init(bounds, root);
		this.CoverPoints.Init(bounds, root);
	}

	// Token: 0x06003BB7 RID: 15287 RVA: 0x0016E004 File Offset: 0x0016C204
	public void DebugDraw(Color color, bool points, float scale = 1f)
	{
		Color color2 = Gizmos.color;
		Gizmos.color = color;
		Gizmos.DrawWireCube(this.BoundingBox.center, this.BoundingBox.size * scale);
		Gizmos.color = color2;
		if (points)
		{
			foreach (global::AIMovePoint aimovePoint in this.MovePoints.Items)
			{
				Gizmos.DrawLine(this.BoundingBox.center, aimovePoint.transform.position);
			}
			foreach (global::AICoverPoint aicoverPoint in this.CoverPoints.Items)
			{
				Gizmos.DrawLine(this.BoundingBox.center, aicoverPoint.transform.position);
			}
		}
	}

	// Token: 0x040026B4 RID: 9908
	public Bounds BoundingBox;

	// Token: 0x040026B5 RID: 9909
	public List<global::AIInformationCell> NeighbourCells = new List<global::AIInformationCell>();

	// Token: 0x040026B6 RID: 9910
	public global::AIInformationCellContents<global::AIMovePoint> MovePoints = new global::AIInformationCellContents<global::AIMovePoint>();

	// Token: 0x040026B7 RID: 9911
	public global::AIInformationCellContents<global::AICoverPoint> CoverPoints = new global::AIInformationCellContents<global::AICoverPoint>();
}
