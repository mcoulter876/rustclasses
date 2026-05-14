using System;
using Network;
using UnityEngine;

// Token: 0x020002DF RID: 735
public class Toolgun : global::Hammer
{
	// Token: 0x06002F7C RID: 12156 RVA: 0x0012F960 File Offset: 0x0012DB60
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Toolgun.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F7D RID: 12157 RVA: 0x0012F9A0 File Offset: 0x0012DBA0
	public override void DoAttackShared(global::HitInfo info)
	{
		if (base.isServer)
		{
			base.ClientRPC(global::RpcTarget.NetworkGroup("EffectSpawn"), info.HitPositionWorld, info.HitNormalWorld);
		}
		base.DoAttackShared(info);
	}

	// Token: 0x04001AF0 RID: 6896
	public global::GameObjectRef attackEffect;

	// Token: 0x04001AF1 RID: 6897
	public global::GameObjectRef beamEffect;

	// Token: 0x04001AF2 RID: 6898
	public global::GameObjectRef beamImpactEffect;

	// Token: 0x04001AF3 RID: 6899
	public global::GameObjectRef errorEffect;

	// Token: 0x04001AF4 RID: 6900
	public global::GameObjectRef beamEffectClassic;

	// Token: 0x04001AF5 RID: 6901
	public global::GameObjectRef beamImpactEffectClassic;

	// Token: 0x04001AF6 RID: 6902
	public Transform muzzlePoint;
}
