using System;
using UnityEngine;

// Token: 0x02000699 RID: 1689
public class UnparentOnDestroy : MonoBehaviour, global::IOnParentDestroying
{
	// Token: 0x0600416A RID: 16746 RVA: 0x0018A2E0 File Offset: 0x001884E0
	public void OnParentDestroying()
	{
		base.transform.parent = null;
		global::GameManager.Destroy(base.gameObject, (this.destroyAfterSeconds <= 0f) ? 1f : this.destroyAfterSeconds);
	}

	// Token: 0x0600416B RID: 16747 RVA: 0x0018A314 File Offset: 0x00188514
	protected void OnValidate()
	{
		if (this.destroyAfterSeconds <= 0f)
		{
			this.destroyAfterSeconds = 1f;
		}
	}

	// Token: 0x04002EDF RID: 11999
	public float destroyAfterSeconds = 1f;
}
