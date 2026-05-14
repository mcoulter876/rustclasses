using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.UI;

// Token: 0x020000A0 RID: 160
public class BaseArcadeMachine : global::BaseVehicle
{
	// Token: 0x06001055 RID: 4181 RVA: 0x00057CC8 File Offset: 0x00055EC8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseArcadeMachine.OnRpcMessage", 0))
		{
			if (rpc == 271542211U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BroadcastEntityMessage ");
				}
				using (TimeWarning.New("BroadcastEntityMessage", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(271542211U, "BroadcastEntityMessage", this, player, 7UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(271542211U, "BroadcastEntityMessage", this, player, 3f))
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
							this.BroadcastEntityMessage(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BroadcastEntityMessage", true);
					}
				}
				return true;
			}
			if (rpc == 1365277306U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DestroyMessageFromHost ");
				}
				using (TimeWarning.New("DestroyMessageFromHost", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1365277306U, "DestroyMessageFromHost", this, player, 3f))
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
							this.DestroyMessageFromHost(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DestroyMessageFromHost", true);
					}
				}
				return true;
			}
			if (rpc == 2467852388U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - GetSnapshotFromClient ");
				}
				using (TimeWarning.New("GetSnapshotFromClient", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2467852388U, "GetSnapshotFromClient", this, player, 30UL))
						{
							return true;
						}
						long position = msg.read.Position;
						using (ArcadeGame arcadeGame = msg.read.Proto<ArcadeGame>(null))
						{
							foreach (ArcadeGame.arcadeEnt arcadeEnt in arcadeGame.arcadeEnts)
							{
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(arcadeEnt.position))
								{
									return true;
								}
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(arcadeEnt.heading))
								{
									return true;
								}
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(arcadeEnt.scale))
								{
									return true;
								}
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(arcadeEnt.colliderScale))
								{
									return true;
								}
								if (!global::BaseEntity.RPC_Server.InputValidation.Test(arcadeEnt.alpha))
								{
									return true;
								}
							}
							msg.read.Position = position;
							if (!global::BaseEntity.RPC_Server.IsVisible.Test(2467852388U, "GetSnapshotFromClient", this, player, 3f))
							{
								return true;
							}
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.GetSnapshotFromClient(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in GetSnapshotFromClient", true);
					}
				}
				return true;
			}
			if (rpc == 2990871635U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestAddScore ");
				}
				using (TimeWarning.New("RequestAddScore", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2990871635U, "RequestAddScore", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RequestAddScore(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in RequestAddScore", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x000583EC File Offset: 0x000565EC
	public void AddScore(global::BasePlayer player, int score)
	{
		global::BaseArcadeMachine.ScoreEntry scoreEntry = new global::BaseArcadeMachine.ScoreEntry();
		scoreEntry.displayName = player.displayName;
		scoreEntry.score = score;
		scoreEntry.playerID = player.userID;
		this.scores.Add(scoreEntry);
		this.scores.Sort((global::BaseArcadeMachine.ScoreEntry a, global::BaseArcadeMachine.ScoreEntry b) => b.score.CompareTo(a.score));
		this.scores.TrimExcess();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnArcadeScoreAdded", this, player, score);
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x00058480 File Offset: 0x00056680
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RequestAddScore(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!this.PlayerIsMounted(player))
		{
			return;
		}
		int score = msg.read.Int32();
		this.AddScore(player, score);
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x000584BC File Offset: 0x000566BC
	public override void PlayerMounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerMounted(player, seat);
		base.ClientRPC(global::RpcTarget.Player("BeginHosting", player));
		base.SetFlag(global::BaseEntity.Flags.Reserved7, true, true, true);
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x000584E8 File Offset: 0x000566E8
	public override void PlayerDismounted(global::BasePlayer player, global::BaseMountable seat)
	{
		base.PlayerDismounted(player, seat);
		base.ClientRPC(global::RpcTarget.Player("EndHosting", player));
		base.SetFlag(global::BaseEntity.Flags.Reserved7, false, true, true);
		if (!this.AnyMounted())
		{
			this.NearbyClientMessage("NoHost");
		}
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x00058524 File Offset: 0x00056724
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.arcadeMachine = Facepunch.Pool.Get<ArcadeMachine>();
		info.msg.arcadeMachine.scores = Facepunch.Pool.Get<List<ArcadeMachine.ScoreEntry>>();
		for (int i = 0; i < this.scores.Count; i++)
		{
			ArcadeMachine.ScoreEntry scoreEntry = Facepunch.Pool.Get<ArcadeMachine.ScoreEntry>();
			scoreEntry.displayName = this.scores[i].displayName;
			scoreEntry.playerID = this.scores[i].playerID;
			scoreEntry.score = this.scores[i].score;
			info.msg.arcadeMachine.scores.Add(scoreEntry);
		}
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x000585D4 File Offset: 0x000567D4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.arcadeMachine != null && info.msg.arcadeMachine.scores != null)
		{
			this.scores.Clear();
			for (int i = 0; i < info.msg.arcadeMachine.scores.Count; i++)
			{
				global::BaseArcadeMachine.ScoreEntry scoreEntry = new global::BaseArcadeMachine.ScoreEntry();
				scoreEntry.displayName = info.msg.arcadeMachine.scores[i].displayName;
				scoreEntry.score = info.msg.arcadeMachine.scores[i].score;
				scoreEntry.playerID = info.msg.arcadeMachine.scores[i].playerID;
				this.scores.Add(scoreEntry);
			}
		}
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x000586B0 File Offset: 0x000568B0
	protected override bool CanPushNow(global::BasePlayer pusher)
	{
		return false;
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x000586B4 File Offset: 0x000568B4
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x000586B8 File Offset: 0x000568B8
	public void NearbyClientMessage(string msg)
	{
		if (this.networkTrigger.entityContents != null)
		{
			foreach (global::BaseEntity baseEntity in this.networkTrigger.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					base.ClientRPC(global::RpcTarget.Player(msg, basePlayer));
				}
			}
		}
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x0005872C File Offset: 0x0005692C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void DestroyMessageFromHost(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || base.GetDriver() != player)
		{
			return;
		}
		if (this.networkTrigger.entityContents != null)
		{
			uint arg = msg.read.UInt32();
			foreach (global::BaseEntity baseEntity in this.networkTrigger.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					base.ClientRPC(global::RpcTarget.Player("DestroyEntity", basePlayer), arg);
				}
			}
		}
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x000587D0 File Offset: 0x000569D0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(7UL)]
	public void BroadcastEntityMessage(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || base.GetDriver() != player)
		{
			return;
		}
		if (this.networkTrigger.entityContents != null)
		{
			uint arg = msg.read.UInt32();
			string arg2 = msg.read.String(256, false);
			foreach (global::BaseEntity baseEntity in this.networkTrigger.entityContents)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null)
				{
					base.ClientRPC(global::RpcTarget.Player("GetEntityMessage", basePlayer), arg, arg2);
				}
			}
		}
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x0005888C File Offset: 0x00056A8C
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(ArcadeGame)
	})]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(30UL)]
	[global::BaseEntity.RPC_Server]
	public void GetSnapshotFromClient(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (player == null || player != base.GetDriver())
		{
			return;
		}
		using (ArcadeGame arcadeGame = msg.read.Proto<ArcadeGame>(null))
		{
			Connection sourceConnection = null;
			if (this.networkTrigger.entityContents != null)
			{
				foreach (global::BaseEntity baseEntity in this.networkTrigger.entityContents)
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null)
					{
						base.ClientRPCPlayer<ArcadeGame>(sourceConnection, basePlayer, "GetSnapshotFromServer", arcadeGame);
					}
				}
			}
		}
	}

	// Token: 0x04000403 RID: 1027
	public global::BaseArcadeGame arcadeGamePrefab;

	// Token: 0x04000404 RID: 1028
	public global::BaseArcadeGame activeGame;

	// Token: 0x04000405 RID: 1029
	public global::ArcadeNetworkTrigger networkTrigger;

	// Token: 0x04000406 RID: 1030
	public float broadcastRadius = 8f;

	// Token: 0x04000407 RID: 1031
	public Transform gameScreen;

	// Token: 0x04000408 RID: 1032
	public RawImage RTImage;

	// Token: 0x04000409 RID: 1033
	public Transform leftJoystick;

	// Token: 0x0400040A RID: 1034
	public Transform rightJoystick;

	// Token: 0x0400040B RID: 1035
	public global::SoundPlayer musicPlayer;

	// Token: 0x0400040C RID: 1036
	public const global::BaseEntity.Flags Flag_P1 = global::BaseEntity.Flags.Reserved7;

	// Token: 0x0400040D RID: 1037
	public const global::BaseEntity.Flags Flag_P2 = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400040E RID: 1038
	public List<global::BaseArcadeMachine.ScoreEntry> scores = new List<global::BaseArcadeMachine.ScoreEntry>(10);

	// Token: 0x0400040F RID: 1039
	private const int inputFrameRate = 60;

	// Token: 0x04000410 RID: 1040
	private const int snapshotFrameRate = 15;

	// Token: 0x020000A1 RID: 161
	public class ScoreEntry
	{
		// Token: 0x04000411 RID: 1041
		public ulong playerID;

		// Token: 0x04000412 RID: 1042
		public int score;

		// Token: 0x04000413 RID: 1043
		public string displayName;
	}
}
