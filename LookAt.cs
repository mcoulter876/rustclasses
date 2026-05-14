using System;
using UnityEngine;

// Token: 0x0200065D RID: 1629
[ExecuteInEditMode]
public class LookAt : MonoBehaviour, IClientComponent
{
	// Token: 0x060040C8 RID: 16584 RVA: 0x00187A54 File Offset: 0x00185C54
	private void Update()
	{
		if (this.target == null)
		{
			return;
		}
		base.transform.LookAt(this.target);
	}

	// Token: 0x04002DB8 RID: 11704
	public Transform target;
}
