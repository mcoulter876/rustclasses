using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x020008B8 RID: 2232
public class SupplySignal : global::TimedExplosive
{
	// Token: 0x06004B86 RID: 19334 RVA: 0x001B8C5C File Offset: 0x001B6E5C
	public override void Explode()
	{
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.EntityToCreate.resourcePath, default(Vector3), default(Quaternion), true);
		if (baseEntity)
		{
			Vector3 b = new Vector3(UnityEngine.Random.Range(-20f, 20f), 0f, UnityEngine.Random.Range(-20f, 20f));
			baseEntity.SendMessage("InitDropPosition", base.transform.position + b, SendMessageOptions.DontRequireReceiver);
			baseEntity.Spawn();
			Interface.CallHook("OnCargoPlaneSignaled", baseEntity, this);
		}
		base.Invoke(new Action(this.FinishUp), 210f);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SendNetworkUpdateImmediate();
	}

	// Token: 0x06004B87 RID: 19335 RVA: 0x001B8D20 File Offset: 0x001B6F20
	public void FinishUp()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x04003810 RID: 14352
	public global::GameObjectRef smokeEffectPrefab;

	// Token: 0x04003811 RID: 14353
	public global::GameObjectRef EntityToCreate;

	// Token: 0x04003812 RID: 14354
	[NonSerialized]
	public GameObject smokeEffect;
}
