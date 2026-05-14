using System;
using UnityEngine;

// Token: 0x02000456 RID: 1110
public class RuntimeInterestNode : global::IAIPathInterestNode
{
	// Token: 0x170003FE RID: 1022
	// (get) Token: 0x06003894 RID: 14484 RVA: 0x00162484 File Offset: 0x00160684
	// (set) Token: 0x06003895 RID: 14485 RVA: 0x0016248C File Offset: 0x0016068C
	public Vector3 Position { get; set; }

	// Token: 0x170003FF RID: 1023
	// (get) Token: 0x06003896 RID: 14486 RVA: 0x00162498 File Offset: 0x00160698
	// (set) Token: 0x06003897 RID: 14487 RVA: 0x001624A0 File Offset: 0x001606A0
	public float NextVisitTime { get; set; }

	// Token: 0x06003898 RID: 14488 RVA: 0x001624AC File Offset: 0x001606AC
	public RuntimeInterestNode(Vector3 position)
	{
		this.Position = position;
	}
}
