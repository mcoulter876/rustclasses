using System;

// Token: 0x02000566 RID: 1382
public class AmbienceZone : global::TriggerBase, IClientComponentEx
{
	// Token: 0x06003E42 RID: 15938 RVA: 0x0017AA70 File Offset: 0x00178C70
	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(this);
		p.NominateForDeletion(base.gameObject);
	}

	// Token: 0x04002932 RID: 10546
	public global::AmbienceDefinitionList baseAmbience;

	// Token: 0x04002933 RID: 10547
	public global::AmbienceDefinitionList stings;

	// Token: 0x04002934 RID: 10548
	public float priority;

	// Token: 0x04002935 RID: 10549
	public bool overrideCrossfadeTime;

	// Token: 0x04002936 RID: 10550
	public float crossfadeTime = 1f;

	// Token: 0x04002937 RID: 10551
	public float ambienceGain = 1f;
}
