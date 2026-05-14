using System;
using UnityEngine;

// Token: 0x0200066F RID: 1647
public class ParticleDisableOnParentDestroy : MonoBehaviour, global::IOnParentDestroying
{
	// Token: 0x060040FD RID: 16637 RVA: 0x0018834C File Offset: 0x0018654C
	public void OnParentDestroying()
	{
		base.transform.parent = null;
		ParticleSystem component = base.GetComponent<ParticleSystem>();
		if (component)
		{
			component.enableEmission = false;
		}
		if (this.destroyAfterSeconds > 0f)
		{
			global::GameManager.Destroy(base.gameObject, this.destroyAfterSeconds);
		}
	}

	// Token: 0x04002E18 RID: 11800
	public float destroyAfterSeconds;
}
