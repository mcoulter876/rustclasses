using System;
using UnityEngine;

// Token: 0x0200058B RID: 1419
public class ReverbZoneTrigger : global::TriggerBase, IClientComponentEx, global::ILOD
{
	// Token: 0x06003EAA RID: 16042 RVA: 0x0017C0CC File Offset: 0x0017A2CC
	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(this.trigger);
		p.RemoveComponent(this.reverbZone);
		p.RemoveComponent(this);
		p.NominateForDeletion(base.gameObject);
	}

	// Token: 0x06003EAB RID: 16043 RVA: 0x0017C0FC File Offset: 0x0017A2FC
	public bool IsSyncedToParent()
	{
		return false;
	}

	// Token: 0x04002A33 RID: 10803
	public Collider trigger;

	// Token: 0x04002A34 RID: 10804
	public AudioReverbZone reverbZone;

	// Token: 0x04002A35 RID: 10805
	public float lodDistance = 100f;

	// Token: 0x04002A36 RID: 10806
	public bool inRange;

	// Token: 0x04002A37 RID: 10807
	public global::ReverbSettings reverbSettings;
}
