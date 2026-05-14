using System;
using Rust;
using Rust.Registry;
using UnityEngine;

// Token: 0x020007CC RID: 1996
public class BaseEntityChild : MonoBehaviour
{
	// Token: 0x0600465C RID: 18012 RVA: 0x0019FE94 File Offset: 0x0019E094
	public static void Setup(GameObject obj, global::BaseEntity parent)
	{
		using (TimeWarning.New("Registry.Entity.Register", 0))
		{
			Entity.Register(obj, parent);
		}
	}

	// Token: 0x0600465D RID: 18013 RVA: 0x0019FED0 File Offset: 0x0019E0D0
	public void OnDestroy()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		using (TimeWarning.New("Registry.Entity.Unregister", 0))
		{
			Entity.Unregister(base.gameObject);
		}
	}
}
