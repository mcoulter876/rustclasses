using System;
using UnityEngine;

// Token: 0x020008DD RID: 2269
public class FruitScale : MonoBehaviour, IClientComponent
{
	// Token: 0x06004C53 RID: 19539 RVA: 0x001BC908 File Offset: 0x001BAB08
	public void SetProgress(float progress)
	{
		base.transform.localScale = Vector3.one * progress;
	}
}
