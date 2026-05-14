using System;
using UnityEngine;

// Token: 0x020009A1 RID: 2465
public class MagnetLiftable : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x17000604 RID: 1540
	// (get) Token: 0x0600500E RID: 20494 RVA: 0x001CF264 File Offset: 0x001CD464
	// (set) Token: 0x0600500F RID: 20495 RVA: 0x001CF26C File Offset: 0x001CD46C
	public global::BasePlayer associatedPlayer { get; private set; }

	// Token: 0x06005010 RID: 20496 RVA: 0x001CF278 File Offset: 0x001CD478
	public virtual void SetMagnetized(bool wantsOn, global::BaseMagnet magnetSource, global::BasePlayer player)
	{
		this.associatedPlayer = player;
	}

	// Token: 0x04003E00 RID: 15872
	public global::ItemAmount[] shredResources;

	// Token: 0x04003E01 RID: 15873
	public bool scaleScrapResourcesByHealth;

	// Token: 0x04003E02 RID: 15874
	public Vector3 shredDirection = Vector3.forward;

	// Token: 0x04003E03 RID: 15875
	public bool requireObjectOff;
}
