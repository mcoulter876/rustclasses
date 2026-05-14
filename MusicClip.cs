using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200057E RID: 1406
public class MusicClip : ScriptableObject
{
	// Token: 0x06003E75 RID: 15989 RVA: 0x0017B5D0 File Offset: 0x001797D0
	public float GetNextFadeInPoint(float currentClipTimeBars)
	{
		if (this.fadeInPoints.Count == 0)
		{
			return currentClipTimeBars + 0.125f;
		}
		float result = -1f;
		float num = float.PositiveInfinity;
		for (int i = 0; i < this.fadeInPoints.Count; i++)
		{
			float num2 = this.fadeInPoints[i];
			float num3 = num2 - currentClipTimeBars;
			if (num2 > 0.01f && num3 > 0f && num3 < num)
			{
				num = num3;
				result = num2;
			}
		}
		return result;
	}

	// Token: 0x040029D5 RID: 10709
	public AudioClip audioClip;

	// Token: 0x040029D6 RID: 10710
	public int lengthInBars = 1;

	// Token: 0x040029D7 RID: 10711
	public int lengthInBarsWithTail;

	// Token: 0x040029D8 RID: 10712
	public List<float> fadeInPoints = new List<float>();
}
