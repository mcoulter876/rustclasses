using System;
using Network;

// Token: 0x0200005A RID: 90
public class RepeatingFirework : global::BaseFirework
{
	// Token: 0x0600017E RID: 382 RVA: 0x00008FE8 File Offset: 0x000071E8
	public override void Begin()
	{
		base.Begin();
		base.InvokeRepeating(new Action(this.SendFire), 0f, this.timeBetweenRepeats);
		base.CancelInvoke(new Action(this.OnExhausted));
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00009020 File Offset: 0x00007220
	public void SendFire()
	{
		base.ClientRPC(global::RpcTarget.NetworkGroup("RPCFire"));
		this.numFired++;
		if (this.numFired >= this.maxRepeats)
		{
			base.CancelInvoke(new Action(this.SendFire));
			this.numFired = 0;
			this.OnExhausted();
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x00009078 File Offset: 0x00007278
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("RepeatingFirework.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0400017E RID: 382
	public float timeBetweenRepeats = 1f;

	// Token: 0x0400017F RID: 383
	public int maxRepeats = 12;

	// Token: 0x04000180 RID: 384
	public global::SoundPlayer launchSound;

	// Token: 0x04000181 RID: 385
	private int numFired;
}
