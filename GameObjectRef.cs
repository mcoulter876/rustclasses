using System;
using Facepunch;
using UnityEngine;

// Token: 0x020012EA RID: 4842
[Serializable]
public class GameObjectRef : global::ResourceRef<GameObject>
{
	// Token: 0x060070F0 RID: 28912 RVA: 0x0027F824 File Offset: 0x0027DA24
	public GameObject Instantiate(Transform parent = null)
	{
		return Facepunch.Instantiate.GameObject(this.Get(), parent);
	}

	// Token: 0x060070F1 RID: 28913 RVA: 0x0027F834 File Offset: 0x0027DA34
	public global::BaseEntity GetEntity()
	{
		GameObject gameObject = this.Get();
		if (!(gameObject == null))
		{
			return gameObject.GetComponent<global::BaseEntity>();
		}
		return null;
	}
}
