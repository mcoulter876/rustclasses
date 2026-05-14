using System;
using UnityEngine;

// Token: 0x0200105B RID: 4187
public class NeedsCursor : MonoBehaviour, IClientComponent
{
	// Token: 0x06006AB1 RID: 27313 RVA: 0x0026AAAC File Offset: 0x00268CAC
	private void Update()
	{
		global::CursorManager.HoldOpen(1);
	}
}
