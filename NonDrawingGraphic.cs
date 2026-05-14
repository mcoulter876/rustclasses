using System;
using UnityEngine.UI;

// Token: 0x0200122E RID: 4654
public class NonDrawingGraphic : Graphic
{
	// Token: 0x06006E05 RID: 28165 RVA: 0x002735A8 File Offset: 0x002717A8
	public override void SetMaterialDirty()
	{
	}

	// Token: 0x06006E06 RID: 28166 RVA: 0x002735AC File Offset: 0x002717AC
	public override void SetVerticesDirty()
	{
	}

	// Token: 0x06006E07 RID: 28167 RVA: 0x002735B0 File Offset: 0x002717B0
	protected override void OnPopulateMesh(VertexHelper vh)
	{
		vh.Clear();
	}
}
