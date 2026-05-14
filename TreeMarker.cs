using System;
using Network;
using UnityEngine;

// Token: 0x02000040 RID: 64
public class TreeMarker : global::BaseEntity
{
	// Token: 0x060000F6 RID: 246 RVA: 0x0000550C File Offset: 0x0000370C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("TreeMarker.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x040000B9 RID: 185
	public global::GameObjectRef hitEffect;

	// Token: 0x040000BA RID: 186
	public global::SoundDefinition hitEffectSound;

	// Token: 0x040000BB RID: 187
	public global::GameObjectRef spawnEffect;

	// Token: 0x040000BC RID: 188
	private Vector3 initialPosition;

	// Token: 0x040000BD RID: 189
	public bool SpherecastOnInit = true;
}
