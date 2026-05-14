using System;

// Token: 0x02000565 RID: 1381
public class AmbienceWaveSoundZone : global::TriggerBase, IClientComponentEx
{
	// Token: 0x06003E40 RID: 15936 RVA: 0x0017AA44 File Offset: 0x00178C44
	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(this);
		p.NominateForDeletion(base.gameObject);
	}

	// Token: 0x04002930 RID: 10544
	public float priority;

	// Token: 0x04002931 RID: 10545
	public float gain = 1f;
}
