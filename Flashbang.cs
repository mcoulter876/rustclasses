using System;
using Network;

// Token: 0x020001E5 RID: 485
public class Flashbang : global::TimedExplosive
{
	// Token: 0x06002169 RID: 8553 RVA: 0x000CFA44 File Offset: 0x000CDC44
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Flashbang.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600216A RID: 8554 RVA: 0x000CFA84 File Offset: 0x000CDC84
	public override void Explode()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoFlash"), base.transform.position);
		base.Explode();
	}

	// Token: 0x0600216B RID: 8555 RVA: 0x000CFAA8 File Offset: 0x000CDCA8
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x040010E4 RID: 4324
	public global::SoundDefinition deafLoopDef;

	// Token: 0x040010E5 RID: 4325
	public float flashReductionPerSecond = 1f;

	// Token: 0x040010E6 RID: 4326
	public float flashToAdd = 3f;

	// Token: 0x040010E7 RID: 4327
	public float flashMinRange = 5f;

	// Token: 0x040010E8 RID: 4328
	public float flashMaxRange = 10f;
}
