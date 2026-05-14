using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200122B RID: 4651
public class GridLayoutGroupNeat : GridLayoutGroup
{
	// Token: 0x06006DFD RID: 28157 RVA: 0x002734AC File Offset: 0x002716AC
	private float IdealCellWidth(float cellSize)
	{
		float num = base.rectTransform.rect.x + (float)(base.padding.left + base.padding.right) * 0.5f;
		float num2 = Mathf.Floor(num / cellSize);
		return num / num2 - this.m_Spacing.x;
	}

	// Token: 0x06006DFE RID: 28158 RVA: 0x00273504 File Offset: 0x00271704
	public override void SetLayoutHorizontal()
	{
		Vector2 cellSize = this.m_CellSize;
		this.m_CellSize.x = this.IdealCellWidth(cellSize.x);
		base.SetLayoutHorizontal();
		this.m_CellSize = cellSize;
	}

	// Token: 0x06006DFF RID: 28159 RVA: 0x0027353C File Offset: 0x0027173C
	public override void SetLayoutVertical()
	{
		Vector2 cellSize = this.m_CellSize;
		this.m_CellSize.x = this.IdealCellWidth(cellSize.x);
		base.SetLayoutVertical();
		this.m_CellSize = cellSize;
	}
}
