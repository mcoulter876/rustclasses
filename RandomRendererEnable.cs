using System;
using UnityEngine;

// Token: 0x020003D8 RID: 984
public class RandomRendererEnable : MonoBehaviour
{
	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06003656 RID: 13910 RVA: 0x00157E28 File Offset: 0x00156028
	// (set) Token: 0x06003657 RID: 13911 RVA: 0x00157E30 File Offset: 0x00156030
	public int EnabledIndex { get; private set; }

	// Token: 0x06003658 RID: 13912 RVA: 0x00157E3C File Offset: 0x0015603C
	public void OnEnable()
	{
		int num = UnityEngine.Random.Range(0, this.randoms.Length);
		this.EnabledIndex = num;
		this.randoms[num].enabled = true;
	}

	// Token: 0x040021D9 RID: 8665
	public Renderer[] randoms;
}
