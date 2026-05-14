using System;
using UnityEngine;

// Token: 0x02000848 RID: 2120
public class DisableSave : MonoBehaviour
{
	// Token: 0x0600492D RID: 18733 RVA: 0x001ACAB8 File Offset: 0x001AACB8
	private void OnValidate()
	{
		global::BaseEntity component = base.GetComponent<global::BaseEntity>();
		if (component != null)
		{
			Debug.LogWarning("DisableSave is attached to a GameObject '" + base.gameObject.name + "' but can't find entity");
			return;
		}
		if (component.enableSaving)
		{
			Debug.LogError("BaseEntity.enableSaving must be disabled for the DisableSave component to work");
		}
	}
}
