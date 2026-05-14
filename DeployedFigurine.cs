using System;
using ConVar;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001C7 RID: 455
public class DeployedFigurine : global::BaseCombatEntity
{
	// Token: 0x06001F92 RID: 8082 RVA: 0x000C376C File Offset: 0x000C196C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("DeployedFigurine.OnRpcMessage", 0))
		{
			if (rpc == 1279596472U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_Poke ");
				}
				using (TimeWarning.New("Server_Poke", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1279596472U, "Server_Poke", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_Poke(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_Poke", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x000C3920 File Offset: 0x000C1B20
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void Server_Poke(global::BaseEntity.RPCMessage msg)
	{
		if (!this.CanWobble())
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		base.Hurt(this.HurtPerUse, Rust.DamageType.Generic, null, false);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.Invoke(new Action(this.ClearBusy), this.UseCooldown);
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x000C397C File Offset: 0x000C1B7C
	private void ClearBusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x000C398C File Offset: 0x000C1B8C
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x000C39A4 File Offset: 0x000C1BA4
	private bool CanWobble()
	{
		return !base.HasFlag(global::BaseEntity.Flags.Busy);
	}

	// Token: 0x04000F6D RID: 3949
	public float UseCooldown = 4f;

	// Token: 0x04000F6E RID: 3950
	public float HurtPerUse = 5f;

	// Token: 0x04000F6F RID: 3951
	public Animator WobbleAnimator;
}
