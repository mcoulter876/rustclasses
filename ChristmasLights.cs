using System;
using ConVar;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000184 RID: 388
public class ChristmasLights : global::StringLights
{
	// Token: 0x06001D5F RID: 7519 RVA: 0x000B2148 File Offset: 0x000B0348
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ChristmasLights.OnRpcMessage", 0))
		{
			if (rpc == 115959498U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_SetAnimationStyle ");
				}
				using (TimeWarning.New("SERVER_SetAnimationStyle", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(115959498U, "SERVER_SetAnimationStyle", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(115959498U, "SERVER_SetAnimationStyle", this, player, 3f))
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
							this.SERVER_SetAnimationStyle(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_SetAnimationStyle", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001D60 RID: 7520 RVA: 0x000B2318 File Offset: 0x000B0518
	public override int ConsumptionAmount()
	{
		return 5;
	}

	// Token: 0x06001D61 RID: 7521 RVA: 0x000B231C File Offset: 0x000B051C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void SERVER_SetAnimationStyle(global::BaseEntity.RPCMessage msg)
	{
		global::ChristmasLights.AnimationType animationType = (global::ChristmasLights.AnimationType)Mathf.Clamp(msg.read.Int32(), 1, 7);
		if (animationType == this.animationStyle)
		{
			return;
		}
		this.animationStyle = animationType;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06001D62 RID: 7522 RVA: 0x000B2354 File Offset: 0x000B0554
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.lightString.animationStyle = (int)this.animationStyle;
	}

	// Token: 0x06001D63 RID: 7523 RVA: 0x000B2374 File Offset: 0x000B0574
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.lightString != null)
		{
			this.animationStyle = (global::ChristmasLights.AnimationType)info.msg.lightString.animationStyle;
		}
	}

	// Token: 0x04000D7E RID: 3454
	public global::ChristmasLights.AnimationType animationStyle = global::ChristmasLights.AnimationType.ON;

	// Token: 0x02000185 RID: 389
	public enum AnimationType
	{
		// Token: 0x04000D80 RID: 3456
		ON = 1,
		// Token: 0x04000D81 RID: 3457
		FLASHING,
		// Token: 0x04000D82 RID: 3458
		CHASING,
		// Token: 0x04000D83 RID: 3459
		FADE,
		// Token: 0x04000D84 RID: 3460
		SLOWGLOW = 6
	}
}
