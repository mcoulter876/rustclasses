using System;
using UnityEngine;

// Token: 0x02000D93 RID: 3475
public class RandomStaticPrefab : MonoBehaviour
{
	// Token: 0x060060A4 RID: 24740 RVA: 0x00224770 File Offset: 0x00222970
	protected void Start()
	{
		uint num = base.transform.position.Seed(global::World.Seed + this.Seed);
		if (SeedRandom.Value(ref num) > this.Probability)
		{
			global::GameManager.Destroy(this, 0f);
			return;
		}
		global::Prefab.LoadRandom("assets/bundled/prefabs/autospawn/" + this.ResourceFolder, ref num, null, null, true).Spawn(base.transform, true);
		global::GameManager.Destroy(this, 0f);
	}

	// Token: 0x04004FD6 RID: 20438
	public uint Seed;

	// Token: 0x04004FD7 RID: 20439
	public float Probability = 0.5f;

	// Token: 0x04004FD8 RID: 20440
	public string ResourceFolder = string.Empty;
}
