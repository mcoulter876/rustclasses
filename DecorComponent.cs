using System;
using UnityEngine;

// Token: 0x02000D6C RID: 3436
public abstract class DecorComponent : global::PrefabAttribute
{
	// Token: 0x0600604F RID: 24655
	public abstract void Apply(ref Vector3 pos, ref Quaternion rot, ref Vector3 scale);

	// Token: 0x06006050 RID: 24656 RVA: 0x002231EC File Offset: 0x002213EC
	protected override void AttributeSetup(GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		base.AttributeSetup(rootObj, name, serverside, clientside, bundling);
		this.isRoot = (rootObj == base.gameObject);
	}

	// Token: 0x06006051 RID: 24657 RVA: 0x00223210 File Offset: 0x00221410
	protected override Type GetIndexedType()
	{
		return typeof(global::DecorComponent);
	}

	// Token: 0x04004F5A RID: 20314
	internal bool isRoot;
}
