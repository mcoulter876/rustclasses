using System;
using UnityEngine;

// Token: 0x02000689 RID: 1673
public class ScaleByIntensity : MonoBehaviour
{
	// Token: 0x06004144 RID: 16708 RVA: 0x00189530 File Offset: 0x00187730
	private void Start()
	{
		this.initialScale = base.transform.localScale;
	}

	// Token: 0x06004145 RID: 16709 RVA: 0x00189544 File Offset: 0x00187744
	private void Update()
	{
		base.transform.localScale = (this.intensitySource.enabled ? (this.initialScale * this.intensitySource.intensity / this.maxIntensity) : Vector3.zero);
	}

	// Token: 0x04002E9D RID: 11933
	public Vector3 initialScale = Vector3.zero;

	// Token: 0x04002E9E RID: 11934
	public Light intensitySource;

	// Token: 0x04002E9F RID: 11935
	public float maxIntensity = 1f;
}
