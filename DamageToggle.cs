using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200105D RID: 4189
[RequireComponent(typeof(Toggle))]
public class DamageToggle : MonoBehaviour
{
	// Token: 0x06006AB5 RID: 27317 RVA: 0x0026AAD4 File Offset: 0x00268CD4
	private void Reset()
	{
		this.toggle = base.GetComponent<Toggle>();
	}

	// Token: 0x04005C8B RID: 23691
	public Toggle toggle;
}
