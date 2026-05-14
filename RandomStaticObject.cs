using System;
using UnityEngine;

// Token: 0x02000D92 RID: 3474
public class RandomStaticObject : MonoBehaviour
{
	// Token: 0x060060A2 RID: 24738 RVA: 0x0022469C File Offset: 0x0022289C
	protected void Start()
	{
		uint seed = base.transform.position.Seed(global::World.Seed + this.Seed);
		if (SeedRandom.Value(ref seed) > this.Probability)
		{
			for (int i = 0; i < this.Candidates.Length; i++)
			{
				global::GameManager.Destroy(this.Candidates[i], 0f);
			}
			global::GameManager.Destroy(this, 0f);
			return;
		}
		int num = SeedRandom.Range(seed, 0, base.transform.childCount);
		for (int j = 0; j < this.Candidates.Length; j++)
		{
			GameObject gameObject = this.Candidates[j];
			if (j == num)
			{
				gameObject.SetActive(true);
			}
			else
			{
				global::GameManager.Destroy(gameObject, 0f);
			}
		}
		global::GameManager.Destroy(this, 0f);
	}

	// Token: 0x04004FD3 RID: 20435
	public uint Seed;

	// Token: 0x04004FD4 RID: 20436
	public float Probability = 0.5f;

	// Token: 0x04004FD5 RID: 20437
	public GameObject[] Candidates;
}
