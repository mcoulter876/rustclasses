using System;
using UnityEngine;

// Token: 0x02000A74 RID: 2676
public class CreateEffect : MonoBehaviour
{
	// Token: 0x0600542C RID: 21548 RVA: 0x001E1680 File Offset: 0x001DF880
	public void OnEnable()
	{
		global::Effect.client.Run(this.EffectToCreate.resourcePath, base.transform.position, base.transform.up, base.transform.forward, global::Effect.Type.Generic, 0);
	}

	// Token: 0x040041E4 RID: 16868
	public global::GameObjectRef EffectToCreate;
}
