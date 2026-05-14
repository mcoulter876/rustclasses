using System;
using UnityEngine;

// Token: 0x0200048C RID: 1164
public class LineRendererActivate : MonoBehaviour, IClientComponent
{
	// Token: 0x0600396D RID: 14701 RVA: 0x00165604 File Offset: 0x00163804
	private void OnEnable()
	{
		base.GetComponent<LineRenderer>().enabled = true;
	}
}
