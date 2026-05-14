using System;
using UnityEngine;

// Token: 0x0200123B RID: 4667
public class VitalRadial : MonoBehaviour
{
	// Token: 0x06006E15 RID: 28181 RVA: 0x0027374C File Offset: 0x0027194C
	private void Awake()
	{
		Debug.LogWarning("VitalRadial is obsolete " + base.transform.GetRecursiveName(""), base.gameObject);
	}
}
