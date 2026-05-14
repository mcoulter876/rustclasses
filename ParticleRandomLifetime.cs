using System;
using UnityEngine;

// Token: 0x02000670 RID: 1648
public class ParticleRandomLifetime : MonoBehaviour
{
	// Token: 0x060040FF RID: 16639 RVA: 0x001883A4 File Offset: 0x001865A4
	public void Awake()
	{
		if (!this.mySystem)
		{
			return;
		}
		float startLifetime = UnityEngine.Random.Range(this.minScale, this.maxScale);
		this.mySystem.startLifetime = startLifetime;
	}

	// Token: 0x04002E19 RID: 11801
	public ParticleSystem mySystem;

	// Token: 0x04002E1A RID: 11802
	public float minScale = 0.5f;

	// Token: 0x04002E1B RID: 11803
	public float maxScale = 1f;
}
