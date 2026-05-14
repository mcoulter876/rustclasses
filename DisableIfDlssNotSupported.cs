using System;
using UnityEngine;

// Token: 0x02000D04 RID: 3332
public class DisableIfDlssNotSupported : MonoBehaviour
{
	// Token: 0x06005EB0 RID: 24240 RVA: 0x00217E28 File Offset: 0x00216028
	private void OnEnable()
	{
		base.gameObject.SetActive(false);
	}
}
