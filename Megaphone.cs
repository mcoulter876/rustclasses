using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200023B RID: 571
public class Megaphone : global::HeldEntity
{
	// Token: 0x0600258F RID: 9615 RVA: 0x000EA8E0 File Offset: 0x000E8AE0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Megaphone.OnRpcMessage", 0))
		{
			if (rpc == 4196056309U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_ToggleBroadcasting ");
				}
				using (TimeWarning.New("Server_ToggleBroadcasting", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(4196056309U, "Server_ToggleBroadcasting", this, player, false))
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
							this.Server_ToggleBroadcasting(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_ToggleBroadcasting", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06002590 RID: 9616 RVA: 0x000EAA90 File Offset: 0x000E8C90
	// (set) Token: 0x06002591 RID: 9617 RVA: 0x000EAA98 File Offset: 0x000E8C98
	[ReplicatedVar(Default = "100")]
	public static float MegaphoneVoiceRange { get; set; } = 100f;

	// Token: 0x06002592 RID: 9618 RVA: 0x000EAAA0 File Offset: 0x000E8CA0
	public void UpdateItemCondition()
	{
		global::Item ownerItem = base.GetOwnerItem();
		if (ownerItem == null || !ownerItem.hasCondition)
		{
			return;
		}
		ownerItem.LoseCondition(this.VoiceDamageAmount);
	}

	// Token: 0x06002593 RID: 9619 RVA: 0x000EAACC File Offset: 0x000E8CCC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void Server_ToggleBroadcasting(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Int8() == 1;
		base.SetFlag(global::BaseEntity.Flags.On, flag, false, true);
		if (flag)
		{
			if (!base.IsInvoking(new Action(this.UpdateItemCondition)))
			{
				base.InvokeRepeating(new Action(this.UpdateItemCondition), 0f, this.VoiceDamageMinFrequency);
				return;
			}
		}
		else if (base.IsInvoking(new Action(this.UpdateItemCondition)))
		{
			base.CancelInvoke(new Action(this.UpdateItemCondition));
		}
	}

	// Token: 0x040013DB RID: 5083
	[Header("Megaphone")]
	public global::VoiceProcessor voiceProcessor;

	// Token: 0x040013DC RID: 5084
	public float VoiceDamageMinFrequency = 2f;

	// Token: 0x040013DD RID: 5085
	public float VoiceDamageAmount = 1f;

	// Token: 0x040013DE RID: 5086
	public AudioSource VoiceSource;

	// Token: 0x040013DF RID: 5087
	public global::SoundDefinition StartBroadcastingSfx;

	// Token: 0x040013E0 RID: 5088
	public global::SoundDefinition StopBroadcastingSfx;
}
