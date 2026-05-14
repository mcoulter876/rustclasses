using System;
using UnityEngine;

// Token: 0x02000D8F RID: 3471
public class RandomDestroy : MonoBehaviour
{
	// Token: 0x0600609E RID: 24734 RVA: 0x002245E4 File Offset: 0x002227E4
	protected void Start()
	{
		uint num = base.transform.position.Seed(global::World.Seed + this.Seed);
		if (SeedRandom.Value(ref num) > this.Probability)
		{
			global::GameManager.Destroy(this, 0f);
			return;
		}
		global::GameManager.Destroy(base.gameObject, 0f);
	}

	// Token: 0x04004FC9 RID: 20425
	public uint Seed;

	// Token: 0x04004FCA RID: 20426
	public float Probability = 0.5f;
}
