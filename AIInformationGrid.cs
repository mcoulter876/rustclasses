using System;
using UnityEngine;

// Token: 0x020004F1 RID: 1265
public class AIInformationGrid : MonoBehaviour
{
	// Token: 0x06003BBF RID: 15295 RVA: 0x0016E1C0 File Offset: 0x0016C3C0
	[ContextMenu("Init")]
	public void Init()
	{
		global::AIInformationZone component = base.GetComponent<global::AIInformationZone>();
		if (component == null)
		{
			Debug.LogWarning("Unable to Init AIInformationGrid, no AIInformationZone found!");
			return;
		}
		this.BoundingBox = component.bounds;
		this.BoundingBox.center = base.transform.position + component.bounds.center + new Vector3(0f, this.BoundingBox.extents.y, 0f);
		float num = this.BoundingBox.extents.x * 2f;
		float num2 = this.BoundingBox.extents.z * 2f;
		this.xCellCount = (int)Mathf.Ceil(num / (float)this.CellSize);
		this.zCellCount = (int)Mathf.Ceil(num2 / (float)this.CellSize);
		this.Cells = new global::AIInformationCell[this.xCellCount * this.zCellCount];
		Vector3 min = this.BoundingBox.min;
		this.origin = min;
		min.x = this.BoundingBox.min.x + (float)this.CellSize / 2f;
		min.z = this.BoundingBox.min.z + (float)this.CellSize / 2f;
		for (int i = 0; i < this.zCellCount; i++)
		{
			for (int j = 0; j < this.xCellCount; j++)
			{
				Vector3 center = min;
				Bounds bounds = new Bounds(center, new Vector3((float)this.CellSize, this.BoundingBox.extents.y * 2f, (float)this.CellSize));
				this.Cells[this.GetIndex(j, i)] = new global::AIInformationCell(bounds, base.gameObject, j, i);
				min.x += (float)this.CellSize;
			}
			min.x = this.BoundingBox.min.x + (float)this.CellSize / 2f;
			min.z += (float)this.CellSize;
		}
	}

	// Token: 0x06003BC0 RID: 15296 RVA: 0x0016E3DC File Offset: 0x0016C5DC
	private int GetIndex(int x, int z)
	{
		return z * this.xCellCount + x;
	}

	// Token: 0x06003BC1 RID: 15297 RVA: 0x0016E3E8 File Offset: 0x0016C5E8
	public global::AIInformationCell CellAt(int x, int z)
	{
		return this.Cells[this.GetIndex(x, z)];
	}

	// Token: 0x06003BC2 RID: 15298 RVA: 0x0016E3FC File Offset: 0x0016C5FC
	public global::AIMovePoint[] GetMovePointsInRange(Vector3 position, float maxRange, out int pointCount)
	{
		pointCount = 0;
		int num;
		global::AIInformationCell[] cellsInRange = this.GetCellsInRange(position, maxRange, out num);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				if (cellsInRange[i] != null)
				{
					foreach (global::AIMovePoint aimovePoint in cellsInRange[i].MovePoints.Items)
					{
						this.movePointResults[pointCount] = aimovePoint;
						pointCount++;
					}
				}
			}
		}
		return this.movePointResults;
	}

	// Token: 0x06003BC3 RID: 15299 RVA: 0x0016E48C File Offset: 0x0016C68C
	public global::AICoverPoint[] GetCoverPointsInRange(Vector3 position, float maxRange, out int pointCount)
	{
		pointCount = 0;
		int num;
		global::AIInformationCell[] cellsInRange = this.GetCellsInRange(position, maxRange, out num);
		if (num > 0)
		{
			for (int i = 0; i < num; i++)
			{
				if (cellsInRange[i] != null)
				{
					foreach (global::AICoverPoint aicoverPoint in cellsInRange[i].CoverPoints.Items)
					{
						this.coverPointResults[pointCount] = aicoverPoint;
						pointCount++;
					}
				}
			}
		}
		return this.coverPointResults;
	}

	// Token: 0x06003BC4 RID: 15300 RVA: 0x0016E51C File Offset: 0x0016C71C
	public global::AIInformationCell[] GetCellsInRange(Vector3 position, float maxRange, out int cellCount)
	{
		cellCount = 0;
		int num = (int)(maxRange / (float)this.CellSize);
		global::AIInformationCell cell = this.GetCell(position);
		if (cell == null)
		{
			return this.resultCells;
		}
		int num2 = Mathf.Max(cell.X - num, 0);
		int num3 = Mathf.Min(cell.X + num, this.xCellCount - 1);
		int num4 = Mathf.Max(cell.Z - num, 0);
		int num5 = Mathf.Min(cell.Z + num, this.zCellCount - 1);
		for (int i = num4; i <= num5; i++)
		{
			for (int j = num2; j <= num3; j++)
			{
				this.resultCells[cellCount] = this.CellAt(j, i);
				cellCount++;
				if (cellCount >= 512)
				{
					return this.resultCells;
				}
			}
		}
		return this.resultCells;
	}

	// Token: 0x06003BC5 RID: 15301 RVA: 0x0016E5E8 File Offset: 0x0016C7E8
	public global::AIInformationCell GetCell(Vector3 position)
	{
		if (this.Cells == null)
		{
			return null;
		}
		Vector3 vector = position - this.origin;
		if (vector.x < 0f || vector.z < 0f)
		{
			return null;
		}
		int num = (int)(vector.x / (float)this.CellSize);
		int num2 = (int)(vector.z / (float)this.CellSize);
		if (num < 0 || num >= this.xCellCount)
		{
			return null;
		}
		if (num2 < 0 || num2 >= this.zCellCount)
		{
			return null;
		}
		return this.CellAt(num, num2);
	}

	// Token: 0x06003BC6 RID: 15302 RVA: 0x0016E670 File Offset: 0x0016C870
	public void OnDrawGizmosSelected()
	{
		this.DebugDraw();
	}

	// Token: 0x06003BC7 RID: 15303 RVA: 0x0016E678 File Offset: 0x0016C878
	public void DebugDraw()
	{
		if (this.Cells == null)
		{
			return;
		}
		foreach (global::AIInformationCell aiinformationCell in this.Cells)
		{
			if (aiinformationCell != null)
			{
				aiinformationCell.DebugDraw(Color.white, false, 1f);
			}
		}
	}

	// Token: 0x040026BB RID: 9915
	public int CellSize = 10;

	// Token: 0x040026BC RID: 9916
	public Bounds BoundingBox;

	// Token: 0x040026BD RID: 9917
	public global::AIInformationCell[] Cells;

	// Token: 0x040026BE RID: 9918
	private Vector3 origin;

	// Token: 0x040026BF RID: 9919
	private int xCellCount;

	// Token: 0x040026C0 RID: 9920
	private int zCellCount;

	// Token: 0x040026C1 RID: 9921
	private const int maxPointResults = 2048;

	// Token: 0x040026C2 RID: 9922
	private global::AIMovePoint[] movePointResults = new global::AIMovePoint[2048];

	// Token: 0x040026C3 RID: 9923
	private global::AICoverPoint[] coverPointResults = new global::AICoverPoint[2048];

	// Token: 0x040026C4 RID: 9924
	private const int maxCellResults = 512;

	// Token: 0x040026C5 RID: 9925
	private global::AIInformationCell[] resultCells = new global::AIInformationCell[512];
}
