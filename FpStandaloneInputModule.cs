using System;
using UnityEngine.EventSystems;

// Token: 0x020010A6 RID: 4262
public class FpStandaloneInputModule : StandaloneInputModule
{
	// Token: 0x17000857 RID: 2135
	// (get) Token: 0x06006B19 RID: 27417 RVA: 0x0026B3D0 File Offset: 0x002695D0
	public PointerEventData CurrentData
	{
		get
		{
			if (!this.m_PointerData.ContainsKey(-1))
			{
				return new PointerEventData(EventSystem.current);
			}
			return this.m_PointerData[-1];
		}
	}
}
