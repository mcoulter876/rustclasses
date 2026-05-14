using System;
using UnityEngine;

// Token: 0x020012E9 RID: 4841
[Serializable]
public class BaseEntityRef : global::ResourceRef<global::BaseEntity>
{
	// Token: 0x060070EE RID: 28910 RVA: 0x0027F7CC File Offset: 0x0027D9CC
	public override global::BaseEntity Get()
	{
		if (this._cachedObject != null)
		{
			return this._cachedObject;
		}
		GameObject gameObject = global::GameManifest.GUIDToObject(this.guid) as GameObject;
		global::BaseEntity baseEntity = null;
		if (gameObject != null && gameObject.TryGetComponent<global::BaseEntity>(out baseEntity))
		{
			this._cachedObject = baseEntity;
		}
		return baseEntity;
	}
}
