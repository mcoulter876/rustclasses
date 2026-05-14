using System;
using UnityEngine;

// Token: 0x02001356 RID: 4950
public class FPD_IndentAttribute : PropertyAttribute
{
	// Token: 0x060071CD RID: 29133 RVA: 0x00282F78 File Offset: 0x00281178
	public FPD_IndentAttribute(int indent = 1, int labelsWidth = 0, int spaceAfter = 0)
	{
		this.IndentCount = indent;
		this.LabelsWidth = labelsWidth;
		this.SpaceAfter = spaceAfter;
	}

	// Token: 0x04006B1E RID: 27422
	public int IndentCount = 1;

	// Token: 0x04006B1F RID: 27423
	public int LabelsWidth;

	// Token: 0x04006B20 RID: 27424
	public int SpaceAfter;
}
