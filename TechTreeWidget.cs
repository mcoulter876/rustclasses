using System;
using UnityEngine;

// Token: 0x02001099 RID: 4249
public class TechTreeWidget : global::BaseMonoBehaviour
{
	// Token: 0x17000856 RID: 2134
	// (get) Token: 0x06006B01 RID: 27393 RVA: 0x0026ADC4 File Offset: 0x00268FC4
	public RectTransform rectTransform
	{
		get
		{
			return base.GetComponent<RectTransform>();
		}
	}

	// Token: 0x04005E5C RID: 24156
	public int id;
}
