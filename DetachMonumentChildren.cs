using System;
using UnityEngine;

// Token: 0x02000A8C RID: 2700
public class DetachMonumentChildren : MonoBehaviour
{
	// Token: 0x06005483 RID: 21635 RVA: 0x001E2F44 File Offset: 0x001E1144
	private void Awake()
	{
		base.transform.DetachChildren();
	}
}
