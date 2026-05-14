using System;
using UnityEngine;

// Token: 0x020012EF RID: 4847
public class RandomScale : MonoBehaviour
{
	// Token: 0x060070FD RID: 28925 RVA: 0x0027F93C File Offset: 0x0027DB3C
	private void Awake()
	{
		if (this.multiplyByExistingScale)
		{
			base.transform.localScale *= UnityEngine.Random.Range(this.minScale.x, this.maxScale.x);
			return;
		}
		base.transform.localScale = Vector3.one * UnityEngine.Random.Range(this.minScale.x, this.maxScale.x);
	}

	// Token: 0x0400694C RID: 26956
	[SerializeField]
	private bool multiplyByExistingScale = true;

	// Token: 0x0400694D RID: 26957
	[SerializeField]
	private Vector3 minScale = Vector3.one * 0.8f;

	// Token: 0x0400694E RID: 26958
	[SerializeField]
	private Vector3 maxScale = Vector3.one * 1.2f;
}
