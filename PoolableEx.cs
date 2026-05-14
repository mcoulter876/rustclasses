using System;
using UnityEngine;

// Token: 0x020012DF RID: 4831
public static class PoolableEx
{
	// Token: 0x060070B5 RID: 28853 RVA: 0x0027EE70 File Offset: 0x0027D070
	public static bool SupportsPoolingInParent(this GameObject gameObject)
	{
		global::Poolable componentInParent = gameObject.GetComponentInParent<global::Poolable>();
		return componentInParent != null && componentInParent.prefabID > 0U;
	}

	// Token: 0x060070B6 RID: 28854 RVA: 0x0027EE98 File Offset: 0x0027D098
	public static bool SupportsPooling(this GameObject gameObject)
	{
		global::Poolable component = gameObject.GetComponent<global::Poolable>();
		return component != null && component.prefabID > 0U;
	}

	// Token: 0x060070B7 RID: 28855 RVA: 0x0027EEC0 File Offset: 0x0027D0C0
	public static void AwakeFromInstantiate(this GameObject gameObject)
	{
		if (gameObject.activeSelf)
		{
			gameObject.GetComponent<global::Poolable>().SetBehaviourEnabled(true);
			return;
		}
		gameObject.SetActive(true);
	}
}
