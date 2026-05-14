using System;
using UnityEngine;

// Token: 0x0200057B RID: 1403
public class MovementSoundTrigger : global::TriggerBase, IClientComponentEx, global::ILOD
{
	// Token: 0x06003E71 RID: 15985 RVA: 0x0017B570 File Offset: 0x00179770
	public virtual void PreClientComponentCull(IPrefabProcessor p)
	{
		p.RemoveComponent(this.collider);
		p.RemoveComponent(this);
		p.NominateForDeletion(base.gameObject);
	}

	// Token: 0x040029CB RID: 10699
	public global::SoundDefinition softSound;

	// Token: 0x040029CC RID: 10700
	public global::SoundDefinition medSound;

	// Token: 0x040029CD RID: 10701
	public global::SoundDefinition hardSound;

	// Token: 0x040029CE RID: 10702
	public Collider collider;
}
