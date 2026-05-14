using System;
using UnityEngine;

// Token: 0x02001202 RID: 4610
public class UIBackgroundBlur : ListComponent<global::UIBackgroundBlur>, IClientComponent
{
	// Token: 0x17000880 RID: 2176
	// (get) Token: 0x06006DA7 RID: 28071 RVA: 0x00272790 File Offset: 0x00270990
	public static float currentMax
	{
		get
		{
			if (ListComponent<global::UIBackgroundBlur>.InstanceList.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < ListComponent<global::UIBackgroundBlur>.InstanceList.Count; i++)
			{
				num = Mathf.Max(ListComponent<global::UIBackgroundBlur>.InstanceList[i].amount, num);
			}
			return num;
		}
	}

	// Token: 0x040066B7 RID: 26295
	public float amount = 1f;
}
