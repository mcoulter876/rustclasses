using System;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001A4 RID: 420
public class CommandBlock : global::IOEntity
{
	// Token: 0x06001DEA RID: 7658 RVA: 0x000B9C58 File Offset: 0x000B7E58
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("CommandBlock.OnRpcMessage", 0))
		{
			if (rpc == 1558722905U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetCommand ");
				}
				using (TimeWarning.New("RPC_SetCommand", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1558722905U, "RPC_SetCommand", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1558722905U, "RPC_SetCommand", this, player, 3f))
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
							this.RPC_SetCommand(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetCommand", true);
					}
				}
				return true;
			}
			if (rpc == 1052196345U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RequestOpenPanel ");
				}
				using (TimeWarning.New("SERVER_RequestOpenPanel", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3f))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(1052196345U, "SERVER_RequestOpenPanel", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_RequestOpenPanel(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_RequestOpenPanel", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001DEB RID: 7659 RVA: 0x000B9FCC File Offset: 0x000B81CC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.commandBlock != null)
		{
			this.currentCommand = info.msg.commandBlock.currentCommand;
			this.lastPlayerID = info.msg.commandBlock.lastPlayerID;
		}
	}

	// Token: 0x06001DEC RID: 7660 RVA: 0x000BA01C File Offset: 0x000B821C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			if (info.msg.commandBlock == null)
			{
				info.msg.commandBlock = Facepunch.Pool.Get<ProtoBuf.CommandBlock>();
			}
			info.msg.commandBlock.currentCommand = this.currentCommand;
			info.msg.commandBlock.lastPlayerID = this.lastPlayerID;
		}
	}

	// Token: 0x06001DED RID: 7661 RVA: 0x000BA084 File Offset: 0x000B8284
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (!global::CommandBlock.commands_enabled)
		{
			this.currentPower = inputAmount;
			return;
		}
		if (inputAmount == 0 || this.currentPower > 0)
		{
			this.currentPower = inputAmount;
			return;
		}
		if (string.IsNullOrEmpty(this.currentCommand))
		{
			this.currentPower = inputAmount;
			return;
		}
		if (global::CommandBlock.log_executions)
		{
			Debug.Log("Executing \"" + this.currentCommand + "\" via CommandBlock");
		}
		ConsoleSystem.Option options = ConsoleSystem.Option.Server;
		options.FromCommandBlock = true;
		if (global::CommandBlock.use_player)
		{
			global::BasePlayer basePlayer = global::BasePlayer.FindByID(this.lastPlayerID);
			if (basePlayer != null && basePlayer.Connection != null)
			{
				options = ConsoleSystem.Option.Server.FromConnection(basePlayer.Connection);
			}
		}
		ConsoleSystem.Run(options, this.currentCommand, Array.Empty<object>());
		this.currentPower = inputAmount;
	}

	// Token: 0x06001DEE RID: 7662 RVA: 0x000BA154 File Offset: 0x000B8354
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06001DEF RID: 7663 RVA: 0x000BA158 File Offset: 0x000B8358
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void SERVER_RequestOpenPanel(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || (!player.IsAdmin && !player.IsDeveloper))
		{
			return;
		}
		if (!global::CommandBlock.commands_enabled)
		{
			player.ShowToast(global::GameTip.Styles.Error, global::CommandBlock.disabledErrorPhrase, true, Array.Empty<string>());
		}
		base.ClientRPC(global::RpcTarget.Player("CLIENT_OpenPanel", player), this.currentCommand);
	}

	// Token: 0x06001DF0 RID: 7664 RVA: 0x000BA1B8 File Offset: 0x000B83B8
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void RPC_SetCommand(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || (!player.IsAdmin && !player.IsDeveloper))
		{
			return;
		}
		string text = msg.read.String(256, false);
		this.currentCommand = text;
		this.lastPlayerID = player.userID.Get();
	}

	// Token: 0x04000E72 RID: 3698
	public global::GameObjectRef commandPanelPrefab;

	// Token: 0x04000E73 RID: 3699
	[HideInInspector]
	public string currentCommand;

	// Token: 0x04000E74 RID: 3700
	private int currentPower;

	// Token: 0x04000E75 RID: 3701
	[HideInInspector]
	public ulong lastPlayerID;

	// Token: 0x04000E76 RID: 3702
	private static readonly Translate.Phrase disabledErrorPhrase = new Translate.Phrase("commandblock.disabled.error", "Command blocks are currently disabled");

	// Token: 0x04000E77 RID: 3703
	[ServerVar(Help = "Can command blocks execute commands")]
	public static bool commands_enabled = false;

	// Token: 0x04000E78 RID: 3704
	[ServerVar(Help = "If enabled, commands from command blocks will run using the last player who set them, allowing for a wider range of commands to be used")]
	public static bool use_player = false;

	// Token: 0x04000E79 RID: 3705
	[ServerVar(Help = "Print a log message when a command block is executed")]
	public static bool log_executions = true;
}
