using System;
using System.Collections.Generic;
using System.Linq;
using CompanionServer;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020000DB RID: 219
[Serializable]
public class BaseGameMode : global::BaseEntity
{
	// Token: 0x060012E3 RID: 4835 RVA: 0x0006666C File Offset: 0x0006486C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseGameMode.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x000666AC File Offset: 0x000648AC
	public GameMode GetGameScores()
	{
		return this.gameModeScores;
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x000666B4 File Offset: 0x000648B4
	public int ScoreColumnIndex(string scoreName)
	{
		for (int i = 0; i < this.scoreColumns.Length; i++)
		{
			if (this.scoreColumns[i] == scoreName)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x000666E8 File Offset: 0x000648E8
	public void InitScores()
	{
		this.gameModeScores = new GameMode();
		this.gameModeScores.scoreColumns = new List<GameMode.ScoreColumn>();
		this.gameModeScores.playerScores = new List<GameMode.PlayerScore>();
		this.gameModeScores.teams = new List<GameMode.TeamInfo>();
		foreach (global::BaseGameMode.GameModeTeam gameModeTeam in this.teams)
		{
			GameMode.TeamInfo teamInfo = new GameMode.TeamInfo();
			teamInfo.score = 0;
			teamInfo.ShouldPool = false;
			this.gameModeScores.teams.Add(teamInfo);
		}
		foreach (string name in this.scoreColumns)
		{
			GameMode.ScoreColumn scoreColumn = new GameMode.ScoreColumn();
			scoreColumn.name = name;
			scoreColumn.ShouldPool = false;
			this.gameModeScores.scoreColumns.Add(scoreColumn);
		}
		this.gameModeScores.ShouldPool = false;
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x000667C0 File Offset: 0x000649C0
	public void CopyGameModeScores(GameMode from, GameMode to)
	{
		to.teams.Clear();
		to.scoreColumns.Clear();
		to.playerScores.Clear();
		foreach (GameMode.TeamInfo teamInfo in from.teams)
		{
			GameMode.TeamInfo teamInfo2 = new GameMode.TeamInfo();
			teamInfo2.score = teamInfo.score;
			to.teams.Add(teamInfo2);
		}
		foreach (GameMode.ScoreColumn scoreColumn in from.scoreColumns)
		{
			GameMode.ScoreColumn scoreColumn2 = new GameMode.ScoreColumn();
			scoreColumn2.name = scoreColumn.name;
			to.scoreColumns.Add(scoreColumn2);
		}
		foreach (GameMode.PlayerScore playerScore in from.playerScores)
		{
			GameMode.PlayerScore playerScore2 = new GameMode.PlayerScore();
			playerScore2.playerName = playerScore.playerName;
			playerScore2.userid = playerScore.userid;
			playerScore2.team = playerScore.team;
			playerScore2.scores = new List<int>();
			foreach (int item in playerScore.scores)
			{
				playerScore2.scores.Add(item);
			}
			to.playerScores.Add(playerScore2);
		}
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x00066984 File Offset: 0x00064B84
	public GameMode.PlayerScore GetPlayerScoreForPlayer(global::BasePlayer player)
	{
		GameMode.PlayerScore playerScore = null;
		foreach (GameMode.PlayerScore playerScore2 in this.gameModeScores.playerScores)
		{
			if (playerScore2.userid == player.userID)
			{
				playerScore = playerScore2;
				break;
			}
		}
		if (playerScore == null)
		{
			playerScore = new GameMode.PlayerScore();
			playerScore.ShouldPool = false;
			playerScore.playerName = player.displayName;
			playerScore.userid = player.userID;
			playerScore.scores = new List<int>();
			foreach (string text in this.scoreColumns)
			{
				playerScore.scores.Add(0);
			}
			this.gameModeScores.playerScores.Add(playerScore);
		}
		return playerScore;
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x00066A64 File Offset: 0x00064C64
	public int GetScoreIndexByName(string name)
	{
		for (int i = 0; i < this.scoreColumns.Length; i++)
		{
			if (this.scoreColumns[i] == name)
			{
				return i;
			}
		}
		Debug.LogWarning("No score colum named : " + name + "returning default");
		return 0;
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x00066AAC File Offset: 0x00064CAC
	public virtual bool IsDraw()
	{
		if (this.IsTeamGame())
		{
			int num = -1;
			int num2 = 1000000;
			for (int i = 0; i < this.teams.Length; i++)
			{
				int teamScore = this.GetTeamScore(i);
				if (teamScore < num2)
				{
					num2 = teamScore;
				}
				if (teamScore > num)
				{
					num = teamScore;
				}
			}
			return num == num2;
		}
		int num3 = -1;
		int num4 = 0;
		int num5 = this.ScoreColumnIndex(this.victoryScoreName);
		if (num5 != -1)
		{
			for (int j = 0; j < this.gameModeScores.playerScores.Count; j++)
			{
				GameMode.PlayerScore playerScore = this.gameModeScores.playerScores[j];
				if (playerScore.scores[num5] > num3)
				{
					num3 = playerScore.scores[num5];
					num4 = 1;
				}
				else if (playerScore.scores[num5] == num3)
				{
					num4++;
				}
			}
		}
		return num3 == 0 || num4 > 1;
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x00066B90 File Offset: 0x00064D90
	public virtual string GetWinnerName()
	{
		int num = -1;
		int num2 = -1;
		if (this.IsTeamGame())
		{
			for (int i = 0; i < this.teams.Length; i++)
			{
				int teamScore = this.GetTeamScore(i);
				if (teamScore > num)
				{
					num = teamScore;
					num2 = i;
				}
			}
			if (num2 == -1)
			{
				return "NO ONE";
			}
			return this.teams[num2].name;
		}
		else
		{
			int num3 = this.ScoreColumnIndex(this.victoryScoreName);
			if (num3 != -1)
			{
				for (int j = 0; j < this.gameModeScores.playerScores.Count; j++)
				{
					GameMode.PlayerScore playerScore = this.gameModeScores.playerScores[j];
					if (playerScore.scores[num3] > num)
					{
						num = playerScore.scores[num3];
						num2 = j;
					}
				}
			}
			if (num2 != -1)
			{
				return this.gameModeScores.playerScores[num2].playerName;
			}
			return "";
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x00066C70 File Offset: 0x00064E70
	public virtual int GetPlayerTeamPosition(global::BasePlayer player)
	{
		return 0;
	}

	// Token: 0x060012ED RID: 4845 RVA: 0x00066C74 File Offset: 0x00064E74
	public virtual int GetPlayerRank(global::BasePlayer player)
	{
		int num = this.ScoreColumnIndex(this.victoryScoreName);
		if (num == -1)
		{
			return 10;
		}
		int num2 = this.GetPlayerScoreForPlayer(player).scores[num];
		int num3 = 0;
		foreach (GameMode.PlayerScore playerScore in this.gameModeScores.playerScores)
		{
			if (playerScore.scores[num] > num2 && playerScore.userid != player.userID)
			{
				num3++;
			}
		}
		return num3 + 1;
	}

	// Token: 0x060012EE RID: 4846 RVA: 0x00066D1C File Offset: 0x00064F1C
	public int GetWinningTeamIndex()
	{
		int num = -1;
		int num2 = -1;
		if (!this.IsTeamGame())
		{
			return -1;
		}
		for (int i = 0; i < this.teams.Length; i++)
		{
			int teamScore = this.GetTeamScore(i);
			if (teamScore > num)
			{
				num = teamScore;
				num2 = i;
			}
		}
		if (num2 == -1)
		{
			return -1;
		}
		return num2;
	}

	// Token: 0x060012EF RID: 4847 RVA: 0x00066D64 File Offset: 0x00064F64
	public virtual bool DidPlayerWin(global::BasePlayer player)
	{
		if (player == null)
		{
			return false;
		}
		if (this.IsDraw())
		{
			return false;
		}
		if (this.IsTeamGame())
		{
			GameMode.PlayerScore playerScoreForPlayer = this.GetPlayerScoreForPlayer(player);
			return playerScoreForPlayer.team != -1 && playerScoreForPlayer.team == this.GetWinningTeamIndex();
		}
		return this.GetPlayerRank(player) == 1;
	}

	// Token: 0x060012F0 RID: 4848 RVA: 0x00066DBC File Offset: 0x00064FBC
	public bool IsTeamGame()
	{
		return this.teams.Length > 1;
	}

	// Token: 0x060012F1 RID: 4849 RVA: 0x00066DCC File Offset: 0x00064FCC
	public bool KeepScores()
	{
		return this.scoreColumns.Length != 0;
	}

	// Token: 0x060012F2 RID: 4850 RVA: 0x00066DD8 File Offset: 0x00064FD8
	public void ModifyTeamScore(int teamIndex, int modifyAmount)
	{
		if (!this.KeepScores())
		{
			return;
		}
		this.gameModeScores.teams[teamIndex].score += modifyAmount;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.CheckGameConditions(false);
	}

	// Token: 0x060012F3 RID: 4851 RVA: 0x00066E10 File Offset: 0x00065010
	public void SetTeamScore(int teamIndex, int score)
	{
		this.gameModeScores.teams[teamIndex].score = score;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060012F4 RID: 4852 RVA: 0x00066E30 File Offset: 0x00065030
	public virtual void ResetPlayerScores(global::BasePlayer player)
	{
		if (base.isClient)
		{
			return;
		}
		for (int i = 0; i < this.scoreColumns.Length; i++)
		{
			this.SetPlayerGameScore(player, i, 0);
		}
	}

	// Token: 0x060012F5 RID: 4853 RVA: 0x00066E64 File Offset: 0x00065064
	public void ModifyPlayerGameScore(global::BasePlayer player, string scoreName, int modifyAmount)
	{
		if (!this.KeepScores())
		{
			return;
		}
		int scoreIndexByName = this.GetScoreIndexByName(scoreName);
		this.ModifyPlayerGameScore(player, scoreIndexByName, modifyAmount);
	}

	// Token: 0x060012F6 RID: 4854 RVA: 0x00066E8C File Offset: 0x0006508C
	public void ModifyPlayerGameScore(global::BasePlayer player, int scoreIndex, int modifyAmount)
	{
		if (!this.KeepScores())
		{
			return;
		}
		this.GetPlayerScoreForPlayer(player);
		int playerGameScore = this.GetPlayerGameScore(player, scoreIndex);
		if (this.IsTeamGame() && player.gamemodeteam >= 0 && scoreIndex == this.GetScoreIndexByName(this.teamScoreName))
		{
			this.gameModeScores.teams[player.gamemodeteam].score = this.gameModeScores.teams[player.gamemodeteam].score + modifyAmount;
		}
		this.SetPlayerGameScore(player, scoreIndex, playerGameScore + modifyAmount);
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x00066F18 File Offset: 0x00065118
	public int GetPlayerGameScore(global::BasePlayer player, int scoreIndex)
	{
		return this.GetPlayerScoreForPlayer(player).scores[scoreIndex];
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x00066F2C File Offset: 0x0006512C
	public void SetPlayerTeam(global::BasePlayer player, int newTeam)
	{
		player.gamemodeteam = newTeam;
		this.GetPlayerScoreForPlayer(player).team = newTeam;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x00066F4C File Offset: 0x0006514C
	public void SetPlayerGameScore(global::BasePlayer player, int scoreIndex, int scoreValue)
	{
		if (base.isClient)
		{
			return;
		}
		if (!this.KeepScores())
		{
			return;
		}
		this.GetPlayerScoreForPlayer(player).scores[scoreIndex] = scoreValue;
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.CheckGameConditions(false);
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x00066F84 File Offset: 0x00065184
	public int GetMaxBeds(global::BasePlayer player)
	{
		return this.maximumSleepingBags;
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x00066F8C File Offset: 0x0006518C
	protected virtual void SetupTags()
	{
		this.gameModeTags.Add("missions-" + (this.missionSystem ? "enabled" : "disabled"));
		this.gameModeTags.Add("mlrs-" + (this.mlrs ? "enabled" : "disabled"));
		this.gameModeTags.Add("map-" + (this.ingameMap ? "enabled" : "disabled"));
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x00067014 File Offset: 0x00065214
	public virtual global::BaseGameMode.ResearchCostResult GetScrapCostForResearch(global::ItemDefinition item, global::ResearchTable.ResearchType researchType)
	{
		return default(global::BaseGameMode.ResearchCostResult);
	}

	// Token: 0x060012FD RID: 4861 RVA: 0x0006702C File Offset: 0x0006522C
	public virtual float? EvaluateSleepingBagReset(global::SleepingBag bag, Vector3 position, global::SleepingBag.SleepingBagResetReason reason)
	{
		return null;
	}

	// Token: 0x060012FE RID: 4862 RVA: 0x00067044 File Offset: 0x00065244
	private void DeleteEntities()
	{
		if (SingletonComponent<global::ServerMgr>.Instance == null || !SingletonComponent<global::ServerMgr>.Instance.runFrameUpdate)
		{
			base.Invoke(new Action(this.DeleteEntities), 5f);
			return;
		}
		foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
		{
			if (monumentInfo.IsSafeZone && !this.safeZone)
			{
				List<global::BaseEntity> list = new List<global::BaseEntity>();
				global::Vis.Entities<global::BaseEntity>(new OBB(monumentInfo.transform, monumentInfo.Bounds), list, -1, QueryTriggerInteraction.Collide);
				foreach (global::BaseEntity baseEntity in list)
				{
					if (baseEntity is global::HumanNPC || baseEntity is global::NPCAutoTurret || baseEntity is global::Marketplace)
					{
						baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					else if (!this.missionSystem && baseEntity is global::NPCSimpleMissionProvider)
					{
						baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
				global::NPCSpawner[] componentsInChildren = monumentInfo.GetComponentsInChildren<global::NPCSpawner>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].isSpawnerActive = false;
				}
			}
			if (!this.mlrs)
			{
				foreach (global::IndividualSpawner individualSpawner in monumentInfo.GetComponentsInChildren<global::IndividualSpawner>())
				{
					if (individualSpawner.entityPrefab.isValid && individualSpawner.entityPrefab.GetEntity() is global::MLRS)
					{
						individualSpawner.isSpawnerActive = false;
					}
				}
			}
		}
		foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities.ToArray<global::BaseNetworkable>())
		{
			if (!this.mlrs && baseNetworkable is global::MLRS)
			{
				baseNetworkable.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			if (!this.missionSystem && baseNetworkable is global::NPCMissionProvider)
			{
				baseNetworkable.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		if (!this.mlrs && SingletonComponent<global::SpawnHandler>.Instance != null)
		{
			for (int j = 0; j < SingletonComponent<global::SpawnHandler>.Instance.SpawnIndividuals.Count; j++)
			{
				global::SpawnIndividual spawnIndividual = SingletonComponent<global::SpawnHandler>.Instance.SpawnIndividuals[j];
				GameObject gameObject = global::GameManager.server.FindPrefab(spawnIndividual.PrefabID);
				if (gameObject != null && gameObject.GetComponent<global::MLRS>() != null)
				{
					SingletonComponent<global::SpawnHandler>.Instance.SpawnIndividuals.RemoveAt(j);
					j--;
				}
			}
		}
	}

	// Token: 0x060012FF RID: 4863 RVA: 0x000672EC File Offset: 0x000654EC
	protected void OnCreated_Vanilla()
	{
		if (Rust.Application.isServerStarted && this.rustPlus != CompanionServer.Server.IsEnabled)
		{
			if (this.rustPlus)
			{
				CompanionServer.Server.Initialize(false);
			}
			else
			{
				CompanionServer.Server.Shutdown();
			}
		}
		if (!this.teamSystem)
		{
			global::RelationshipManager.maxTeamSize = 0;
		}
		if (this.maximumSleepingBags != -1)
		{
			ConVar.Server.max_sleeping_bags = this.maximumSleepingBags;
		}
		ConVar.Server.crawlingenabled = this.crawling;
		this.DeleteEntities();
		if (this.wipeBpsOnProtocol)
		{
			SingletonComponent<global::ServerMgr>.Instance.persistance.Dispose();
			SingletonComponent<global::ServerMgr>.Instance.persistance = new global::UserPersistance(ConVar.Server.rootFolder);
			global::BasePlayer[] array = UnityEngine.Object.FindObjectsOfType<global::BasePlayer>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].InvalidateCachedPeristantPlayer();
			}
		}
		global::RelationshipManager.contacts = this.contactSystem;
		ConVar.Chat.globalchat = this.globalChat;
		ConVar.Chat.localchat = this.localChat;
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06001300 RID: 4864 RVA: 0x000673C0 File Offset: 0x000655C0
	// (remove) Token: 0x06001301 RID: 4865 RVA: 0x000673F4 File Offset: 0x000655F4
	public static event Action<global::BaseGameMode> GameModeChanged;

	// Token: 0x06001302 RID: 4866 RVA: 0x00067428 File Offset: 0x00065628
	public bool HasAnyGameModeTag(string[] tags)
	{
		for (int i = 0; i < this.gameModeTags.Count; i++)
		{
			for (int j = 0; j < tags.Length; j++)
			{
				if (tags[j] == this.gameModeTags[i])
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06001303 RID: 4867 RVA: 0x00067474 File Offset: 0x00065674
	public bool HasGameModeTag(string tag)
	{
		for (int i = 0; i < this.gameModeTags.Count; i++)
		{
			if (this.gameModeTags[i] == tag)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001304 RID: 4868 RVA: 0x000674B0 File Offset: 0x000656B0
	public bool AllowsSleeping()
	{
		return this.allowSleeping;
	}

	// Token: 0x06001305 RID: 4869 RVA: 0x000674B8 File Offset: 0x000656B8
	public bool HasLoadouts()
	{
		return this.loadouts.Length != 0 || (this.IsTeamGame() && this.teams[0].teamloadouts.Length != 0);
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x000674E0 File Offset: 0x000656E0
	public int GetNumTeams()
	{
		if (this.teams.Length > 1)
		{
			return this.teams.Length;
		}
		return 1;
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x000674F8 File Offset: 0x000656F8
	public int GetTeamScore(int teamIndex)
	{
		return this.gameModeScores.teams[teamIndex].score;
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x00067510 File Offset: 0x00065710
	public static void CreateGameMode(string overrideMode = "")
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode)
		{
			activeGameMode.ShutdownGame();
			activeGameMode.Kill(global::BaseNetworkable.DestroyMode.None);
			global::BaseGameMode.SetActiveGameMode(null, true);
		}
		string text = ConVar.Server.gamemode;
		Debug.Log("Gamemode Convar :" + text);
		if (!string.IsNullOrEmpty(overrideMode))
		{
			text = overrideMode;
		}
		if (string.IsNullOrEmpty(text))
		{
			Debug.Log("No Gamemode.");
			if (global::BaseGameMode.GameModeChanged != null)
			{
				global::BaseGameMode.GameModeChanged(null);
				return;
			}
		}
		else
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/prefabs/gamemodes/" + text + ".prefab", Vector3.zero, Quaternion.identity, true);
			if (baseEntity)
			{
				baseEntity.Spawn();
				return;
			}
			Debug.Log("Failed to create gamemode : " + text);
		}
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x000675CC File Offset: 0x000657CC
	public static void SetActiveGameMode(global::BaseGameMode newActive, bool serverside)
	{
		if (newActive)
		{
			newActive.InitScores();
		}
		if (global::BaseGameMode.GameModeChanged != null)
		{
			global::BaseGameMode.GameModeChanged(newActive);
		}
		if (serverside)
		{
			global::BaseGameMode.svActiveGameMode = newActive;
			return;
		}
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x000675F8 File Offset: 0x000657F8
	public static uint GetActiveGameModeId(bool serverside)
	{
		if (!(global::BaseGameMode.svActiveGameMode != null))
		{
			return 0U;
		}
		return global::BaseGameMode.svActiveGameMode.prefabID;
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x00067614 File Offset: 0x00065814
	public static global::BaseGameMode GetActiveGameMode(bool serverside)
	{
		return global::BaseGameMode.svActiveGameMode;
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x0006761C File Offset: 0x0006581C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.gameMode != null)
		{
			this.CopyGameModeScores(info.msg.gameMode, this.gameModeScores);
		}
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0006764C File Offset: 0x0006584C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.gameMode = Facepunch.Pool.Get<GameMode>();
		info.msg.gameMode.scoreColumns = Facepunch.Pool.Get<List<GameMode.ScoreColumn>>();
		info.msg.gameMode.playerScores = Facepunch.Pool.Get<List<GameMode.PlayerScore>>();
		info.msg.gameMode.teams = Facepunch.Pool.Get<List<GameMode.TeamInfo>>();
		this.CopyGameModeScores(this.gameModeScores, info.msg.gameMode);
		info.msg.gameMode.ShouldPool = true;
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x000676D8 File Offset: 0x000658D8
	public virtual float CorpseRemovalTime(global::BaseCorpse corpse)
	{
		return ConVar.Server.corpsedespawn;
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x000676E0 File Offset: 0x000658E0
	public virtual bool InWarmup()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved1);
	}

	// Token: 0x06001310 RID: 4880 RVA: 0x000676F0 File Offset: 0x000658F0
	public virtual bool IsWaitingForPlayers()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved3);
	}

	// Token: 0x06001311 RID: 4881 RVA: 0x00067700 File Offset: 0x00065900
	public virtual bool IsMatchOver()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved2);
	}

	// Token: 0x06001312 RID: 4882 RVA: 0x00067710 File Offset: 0x00065910
	public virtual bool IsMatchActive()
	{
		return !this.InWarmup() && !this.IsWaitingForPlayers() && !this.IsMatchOver() && this.matchStartTime != -1f;
	}

	// Token: 0x06001313 RID: 4883 RVA: 0x0006773C File Offset: 0x0006593C
	public override void InitShared()
	{
		base.InitShared();
		if (global::BaseGameMode.GetActiveGameMode(base.isServer) != null && global::BaseGameMode.GetActiveGameMode(base.isServer) != this)
		{
			Debug.LogError("Already an active game mode! was : " + global::BaseGameMode.GetActiveGameMode(base.isServer).name);
			UnityEngine.Object.Destroy(global::BaseGameMode.GetActiveGameMode(base.isServer).gameObject);
		}
		this.SetupTags();
		global::BaseGameMode.SetActiveGameMode(this, base.isServer);
		this.OnCreated();
	}

	// Token: 0x06001314 RID: 4884 RVA: 0x000677C4 File Offset: 0x000659C4
	public override void DestroyShared()
	{
		if (global::BaseGameMode.GetActiveGameMode(base.isServer) == this)
		{
			global::BaseGameMode.SetActiveGameMode(null, base.isServer);
		}
		base.DestroyShared();
	}

	// Token: 0x06001315 RID: 4885 RVA: 0x000677EC File Offset: 0x000659EC
	protected virtual void OnCreated()
	{
		this.OnCreated_Vanilla();
		if (base.isServer)
		{
			this.ApplyConVars();
			this.gameModeSpawnGroups = UnityEngine.Object.FindObjectsOfType<global::GameModeSpawnGroup>();
			this.UnassignAllPlayers();
			foreach (global::BasePlayer player in global::BasePlayer.activePlayerList)
			{
				this.AutoAssignTeam(player);
			}
			this.InstallSpawnpoints();
			this.ResetMatch();
		}
		Debug.Log("Game created! type was : " + base.name);
	}

	// Token: 0x06001316 RID: 4886 RVA: 0x00067884 File Offset: 0x00065A84
	public void ApplyConVars()
	{
		foreach (string text in this.convars)
		{
			try
			{
				ConsoleSystem.Run(ConsoleSystem.Option.Server, text.ToLower(), Array.Empty<object>());
			}
			catch (Exception exception)
			{
				Debug.LogError("Failed to run ConVar '" + text + "' for gamemode");
				Debug.LogException(exception);
			}
		}
		ConVar.Server.mapenabled = this.ingameMap;
		ConVar.Server.hideplayeronmap = this.hidePlayerOnMap;
		ConVar.Server.hideplayermapdirection = this.hideMapPlayerDirectionIndicator;
		ConVar.Server.fogofwar = this.fogOfWar;
		ConVar.Server.fogofwarrevealsize = (int)this.fogOfWarRevealSize;
		ConVar.Server.compassenabled = this.compass;
	}

	// Token: 0x06001317 RID: 4887 RVA: 0x00067954 File Offset: 0x00065B54
	protected virtual void OnMatchBegin()
	{
		this.matchStartTime = UnityEngine.Time.realtimeSinceStartup;
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
	}

	// Token: 0x06001318 RID: 4888 RVA: 0x0006798C File Offset: 0x00065B8C
	public virtual void ResetMatch()
	{
		if (this.IsWaitingForPlayers())
		{
			return;
		}
		global::BaseGameMode.isResetting = true;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		this.ResetTeamScores();
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			this.ResetPlayerScores(basePlayer);
			basePlayer.Hurt(100000f, Rust.DamageType.Suicide, null, false);
			basePlayer.Respawn();
		}
		global::GameModeSpawnGroup[] array = this.gameModeSpawnGroups;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ResetSpawnGroup();
		}
		this.matchStartTime = -1f;
		base.Invoke(new Action(this.OnMatchBegin), this.warmupDuration);
		global::BaseGameMode.isResetting = false;
	}

	// Token: 0x06001319 RID: 4889 RVA: 0x00067A6C File Offset: 0x00065C6C
	public virtual void ResetTeamScores()
	{
		for (int i = 0; i < this.teams.Length; i++)
		{
			this.SetTeamScore(i, 0);
		}
	}

	// Token: 0x0600131A RID: 4890 RVA: 0x00067A94 File Offset: 0x00065C94
	public virtual void ShutdownGame()
	{
		this.ResetTeamScores();
		foreach (global::BasePlayer player in global::BasePlayer.activePlayerList)
		{
			this.SetPlayerTeam(player, -1);
		}
	}

	// Token: 0x0600131B RID: 4891 RVA: 0x00067AF0 File Offset: 0x00065CF0
	private void Update()
	{
		if (base.isClient)
		{
			return;
		}
		this.OnThink(UnityEngine.Time.deltaTime);
	}

	// Token: 0x0600131C RID: 4892 RVA: 0x00067B08 File Offset: 0x00065D08
	protected virtual void OnThink(float delta)
	{
		if (this.matchStartTime != -1f)
		{
			float num = UnityEngine.Time.realtimeSinceStartup - this.matchStartTime;
			if (this.IsMatchActive() && this.matchDuration > 0f && num >= this.matchDuration)
			{
				this.OnMatchEnd();
			}
		}
		int num2 = 0;
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (this.autoHealDelay > 0f && basePlayer.healthFraction < 1f && basePlayer.IsAlive() && !basePlayer.IsWounded() && basePlayer.SecondsSinceAttacked >= this.autoHealDelay)
			{
				basePlayer.Heal(basePlayer.MaxHealth() * delta / this.autoHealDuration);
			}
			if (basePlayer.IsConnected)
			{
				num2++;
			}
		}
		if (num2 >= this.minPlayersToStart || this.IsWaitingForPlayers())
		{
			if (this.IsWaitingForPlayers() && num2 >= this.minPlayersToStart)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
				base.CancelInvoke(new Action(this.ResetMatch));
				this.ResetMatch();
			}
			return;
		}
		if (this.IsMatchActive())
		{
			this.OnMatchEnd();
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x0600131D RID: 4893 RVA: 0x00067C70 File Offset: 0x00065E70
	public virtual void OnMatchEnd()
	{
		this.matchEndTime = UnityEngine.Time.time;
		Debug.Log("Match over!");
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
		base.Invoke(new Action(this.ResetMatch), this.timeBetweenMatches);
	}

	// Token: 0x0600131E RID: 4894 RVA: 0x00067CB0 File Offset: 0x00065EB0
	public virtual void OnNewPlayer(global::BasePlayer player, bool shouldSpawnNow)
	{
		if (!shouldSpawnNow)
		{
			return;
		}
		player.Respawn();
		if (!this.AllowsSleeping())
		{
			player.EndSleeping();
			player.SendNetworkUpdateImmediate();
		}
		this.PostPlayerRespawn(player);
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x00067CD8 File Offset: 0x00065ED8
	public void PostPlayerRespawn(global::BasePlayer player)
	{
		if (this.startHealthOverride > 0f)
		{
			player.SetMaxHealth(this.startHealthOverride);
			player.health = this.startHealthOverride;
		}
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00067D00 File Offset: 0x00065F00
	public virtual void OnPlayerConnected(global::BasePlayer player)
	{
		this.AutoAssignTeam(player);
		this.ResetPlayerScores(player);
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x00067D10 File Offset: 0x00065F10
	public virtual void UnassignAllPlayers()
	{
		foreach (global::BasePlayer player in global::BasePlayer.activePlayerList)
		{
			this.SetPlayerTeam(player, -1);
		}
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x00067D64 File Offset: 0x00065F64
	public void AutoAssignTeam(global::BasePlayer player)
	{
		int newTeam = 0;
		int[] array = new int[this.teams.Length];
		int num = UnityEngine.Random.Range(0, this.teams.Length);
		int num2 = 0;
		if (this.teams.Length > 1)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (basePlayer.gamemodeteam >= 0 && basePlayer.gamemodeteam < this.teams.Length)
				{
					array[basePlayer.gamemodeteam]++;
				}
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] < num2)
				{
					num = i;
				}
			}
			newTeam = num;
		}
		this.SetPlayerTeam(player, newTeam);
	}

	// Token: 0x06001323 RID: 4899 RVA: 0x00067E30 File Offset: 0x00066030
	public virtual void OnPlayerDisconnected(global::BasePlayer player)
	{
		if (this.gameModeScores == null)
		{
			return;
		}
		if (base.isClient)
		{
			return;
		}
		GameMode.PlayerScore playerScore = null;
		foreach (GameMode.PlayerScore playerScore2 in this.gameModeScores.playerScores)
		{
			if (playerScore2.userid == player.userID)
			{
				playerScore = playerScore2;
				break;
			}
		}
		if (playerScore != null)
		{
			this.gameModeScores.playerScores.Remove(playerScore);
		}
	}

	// Token: 0x06001324 RID: 4900 RVA: 0x00067EC4 File Offset: 0x000660C4
	public virtual void OnPlayerWounded(global::BasePlayer instigator, global::BasePlayer victim, global::HitInfo info)
	{
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x00067EC8 File Offset: 0x000660C8
	public virtual void OnPlayerRevived(global::BasePlayer instigator, global::BasePlayer victim)
	{
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00067ECC File Offset: 0x000660CC
	public virtual void OnPlayerHurt(global::BasePlayer instigator, global::BasePlayer victim, global::HitInfo deathInfo = null)
	{
		if (!this.allowBleeding && victim.metabolism.bleeding.value != 0f)
		{
			victim.metabolism.bleeding.value = 0f;
			victim.metabolism.SendChangesToClient();
		}
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x00067F18 File Offset: 0x00066118
	public virtual void OnPlayerDeath(global::BasePlayer instigator, global::BasePlayer victim, global::HitInfo deathInfo = null)
	{
		if (!this.IsMatchActive())
		{
			return;
		}
		if (victim != null && victim.IsConnected && !victim.IsNpc)
		{
			this.ModifyPlayerGameScore(victim, "deaths", 1);
		}
		bool flag = this.IsTeamGame() && instigator != null && victim != null && instigator.gamemodeteam == victim.gamemodeteam;
		if (instigator != null && victim != instigator && !flag && !instigator.IsNpc)
		{
			this.ModifyPlayerGameScore(instigator, "kills", 1);
		}
		if (instigator != null && instigator.IsConnected && !instigator.IsNpc && instigator != victim)
		{
			base.ClientRPC(global::RpcTarget.Player("RPC_ScoreSplash", instigator), victim.displayName, 100, true);
		}
		if (this.hasKillFeed && instigator != null && victim != null && deathInfo.Weapon != null && deathInfo.Weapon.GetItem() != null)
		{
			string str = Vector3.Distance(instigator.transform.position, victim.transform.position).ToString("N0") + "m";
			string text = " with a " + deathInfo.Weapon.GetItem().info.displayName.translated + " from " + str;
			string msg = "You Killed " + victim.displayName + text;
			string msg2 = instigator.displayName + " Killed You" + text;
			string msg3 = instigator.displayName + " Killed" + victim.displayName + text;
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (basePlayer == instigator)
				{
					basePlayer.ChatMessage(msg);
				}
				else if (basePlayer == victim)
				{
					basePlayer.ChatMessage(msg2);
				}
				else if (global::BasePlayer.activePlayerList.Count <= 5)
				{
					basePlayer.ChatMessage(msg3);
				}
			}
		}
		this.CheckGameConditions(true);
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x00068150 File Offset: 0x00066350
	public virtual bool CanPlayerRespawn(global::BasePlayer player)
	{
		return !this.IsMatchOver() || this.IsWaitingForPlayers() || global::BaseGameMode.isResetting;
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x0006816C File Offset: 0x0006636C
	public virtual void OnPlayerRespawn(global::BasePlayer player)
	{
		if (!this.AllowsSleeping())
		{
			player.EndSleeping();
			player.MarkRespawn(this.respawnDelayOverride);
			base.SendNetworkUpdateImmediate();
		}
		this.PostPlayerRespawn(player);
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00068198 File Offset: 0x00066398
	public virtual void CheckGameConditions(bool force = false)
	{
		if (!this.IsMatchActive())
		{
			return;
		}
		if (this.IsTeamGame())
		{
			for (int i = 0; i < this.teams.Length; i++)
			{
				if (this.GetTeamScore(i) >= this.numScoreForVictory)
				{
					this.OnMatchEnd();
				}
			}
			return;
		}
		int num = this.ScoreColumnIndex(this.victoryScoreName);
		if (num != -1)
		{
			using (List<GameMode.PlayerScore>.Enumerator enumerator = this.gameModeScores.playerScores.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.scores[num] >= this.numScoreForVictory)
					{
						this.OnMatchEnd();
					}
				}
			}
		}
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x0006824C File Offset: 0x0006644C
	public virtual void LoadoutPlayer(global::BasePlayer player)
	{
		global::PlayerInventoryProperties playerInventoryProperties;
		if (this.IsTeamGame())
		{
			if (player.gamemodeteam == -1)
			{
				Debug.LogWarning("Player loading out without team assigned, auto assigning!");
				this.AutoAssignTeam(player);
			}
			playerInventoryProperties = this.teams[player.gamemodeteam].teamloadouts[SeedRandom.Range((uint)player.userID, 0, this.teams[player.gamemodeteam].teamloadouts.Length)];
		}
		else if (this.useStaticLoadoutPerPlayer)
		{
			playerInventoryProperties = this.loadouts[SeedRandom.Range((uint)player.userID, 0, this.loadouts.Length)];
		}
		else
		{
			playerInventoryProperties = this.loadouts[UnityEngine.Random.Range(0, this.loadouts.Length)];
		}
		if (playerInventoryProperties)
		{
			playerInventoryProperties.GiveToPlayer(player);
		}
		else
		{
			player.inventory.GiveItem(global::ItemManager.CreateByName("hazmatsuit", 1, 0UL), player.inventory.containerWear, global::GiveItemOptions.None);
		}
		if (this.topUpMagazines)
		{
			foreach (global::Item item in player.inventory.containerBelt.itemList)
			{
				global::BaseEntity heldEntity = item.GetHeldEntity();
				if (heldEntity != null)
				{
					global::BaseProjectile component = heldEntity.GetComponent<global::BaseProjectile>();
					if (component != null)
					{
						component.TopUpAmmo();
					}
				}
			}
		}
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x000683A4 File Offset: 0x000665A4
	public virtual void InstallSpawnpoints()
	{
		this.allspawns = GameObject.FindGameObjectsWithTag("spawnpoint");
		if (this.allspawns != null)
		{
			Debug.Log("Installed : " + this.allspawns.Length.ToString() + "spawn points.");
		}
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x000683F0 File Offset: 0x000665F0
	public virtual global::BasePlayer.SpawnPoint GetPlayerSpawn(global::BasePlayer forPlayer)
	{
		if (this.allspawns == null)
		{
			this.InstallSpawnpoints();
		}
		float num = 0f;
		int num2 = UnityEngine.Random.Range(0, this.allspawns.Length);
		if (this.allspawns.Length != 0 && forPlayer != null)
		{
			for (int i = 0; i < this.allspawns.Length; i++)
			{
				GameObject gameObject = this.allspawns[i];
				float num3 = 0f;
				for (int j = 0; j < global::BasePlayer.activePlayerList.Count; j++)
				{
					global::BasePlayer basePlayer = global::BasePlayer.activePlayerList[j];
					if (!(basePlayer == null) && basePlayer.IsAlive() && !(basePlayer == forPlayer))
					{
						float value = Vector3.Distance(basePlayer.transform.position, gameObject.transform.position);
						num3 -= 100f * (1f - Mathf.InverseLerp(8f, 16f, value));
						if (!this.IsTeamGame() || basePlayer.gamemodeteam != forPlayer.gamemodeteam)
						{
							num3 += 100f * Mathf.InverseLerp(16f, 32f, value);
						}
					}
				}
				float value2 = Vector3.Distance((forPlayer.ServerCurrentDeathNote == null) ? this.allspawns[UnityEngine.Random.Range(0, this.allspawns.Length)].transform.position : forPlayer.ServerCurrentDeathNote.worldPosition, gameObject.transform.position);
				float num4 = Mathf.InverseLerp(8f, 25f, value2);
				num3 *= num4;
				if (num3 > num)
				{
					num2 = i;
					num = num3;
				}
			}
		}
		GameObject gameObject2 = this.allspawns[num2];
		return new global::BasePlayer.SpawnPoint
		{
			pos = gameObject2.transform.position,
			rot = gameObject2.transform.rotation
		};
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x000685C0 File Offset: 0x000667C0
	public virtual int GetMaxRelationshipTeamSize()
	{
		return global::RelationshipManager.maxTeamSize;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x000685C8 File Offset: 0x000667C8
	public virtual PooledList<global::SleepingBag> FindSleepingBagsForPlayer(ulong playerID, bool ignoreTimers)
	{
		return global::SleepingBag.FindForPlayer(playerID, ignoreTimers);
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x000685D4 File Offset: 0x000667D4
	public virtual global::PlayerInventory.CanMoveFromResponse CanMoveItemsFrom(global::PlayerInventory inv, global::BaseEntity source, global::Item item)
	{
		return global::PlayerInventory.CanMoveFromResponse.Success();
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x000685DC File Offset: 0x000667DC
	public bool HasBlockedMission(global::BaseMission mission)
	{
		global::BaseMission[] array = this.blockedMissions;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].id == mission.id)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001332 RID: 4914 RVA: 0x00068614 File Offset: 0x00066814
	public int GetLootWeightModifier(global::ItemDefinition forDefinition)
	{
		if (forDefinition == null)
		{
			return 0;
		}
		int num = 0;
		foreach (global::BaseGameMode.LootTypeModifier lootTypeModifier in this.LootDistributionModifiers)
		{
			if ((lootTypeModifier.LootType & forDefinition.lootDistributionType) != global::ItemDefinition.LootDistributionModifierType.None)
			{
				num += lootTypeModifier.Modifier;
			}
		}
		return num;
	}

	// Token: 0x06001333 RID: 4915 RVA: 0x00068664 File Offset: 0x00066864
	public float GetCraftingCostModifier(global::ItemDefinition forDefinition)
	{
		if (forDefinition == null)
		{
			return 1f;
		}
		global::BaseGameMode.CraftingCostMultiplier[] craftingCostModifiers = this.CraftingCostModifiers;
		int i = 0;
		while (i < craftingCostModifiers.Length)
		{
			global::BaseGameMode.CraftingCostMultiplier craftingCostMultiplier = craftingCostModifiers[i];
			if ((craftingCostMultiplier.LootType & forDefinition.lootDistributionType) != global::ItemDefinition.LootDistributionModifierType.None)
			{
				if (craftingCostMultiplier.ConVarToUse != global::BaseGameMode.CraftingCostConVar.None)
				{
					return this.GetCraftingCostConVar(craftingCostMultiplier.ConVarToUse);
				}
				return craftingCostMultiplier.Multiplier;
			}
			else
			{
				i++;
			}
		}
		return 1f;
	}

	// Token: 0x06001334 RID: 4916 RVA: 0x000686D0 File Offset: 0x000668D0
	protected virtual float GetCraftingCostConVar(global::BaseGameMode.CraftingCostConVar conVar)
	{
		return 1f;
	}

	// Token: 0x06001335 RID: 4917 RVA: 0x000686D8 File Offset: 0x000668D8
	public bool IsAllowed(global::ItemDefinition item, EraRestriction restriction)
	{
		foreach (global::BaseGameMode.ItemRestriction itemRestriction in this.Restrictions)
		{
			if (itemRestriction.Definition == item && restriction != EraRestriction.Default && itemRestriction.Restriction != EraRestriction.Default && (itemRestriction.Restriction & restriction) == EraRestriction.Default)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06001336 RID: 4918 RVA: 0x00068728 File Offset: 0x00066928
	public bool IsAllowed(global::TechTreeData techTree)
	{
		if (this.allowedTechTrees == null || this.allowedTechTrees.Length == 0)
		{
			return !techTree.RequireGameMode;
		}
		global::TechTreeData[] array = this.allowedTechTrees;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] == techTree)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04000587 RID: 1415
	private GameMode gameModeScores;

	// Token: 0x04000588 RID: 1416
	public string[] scoreColumns;

	// Token: 0x04000589 RID: 1417
	[Header("Vanilla")]
	public bool globalChat = true;

	// Token: 0x0400058A RID: 1418
	public bool localChat;

	// Token: 0x0400058B RID: 1419
	public bool teamSystem = true;

	// Token: 0x0400058C RID: 1420
	public bool safeZone = true;

	// Token: 0x0400058D RID: 1421
	public bool ingameMap = true;

	// Token: 0x0400058E RID: 1422
	public bool compass = true;

	// Token: 0x0400058F RID: 1423
	public bool contactSystem = true;

	// Token: 0x04000590 RID: 1424
	public bool crawling = true;

	// Token: 0x04000591 RID: 1425
	public bool rustPlus = true;

	// Token: 0x04000592 RID: 1426
	public bool wipeBpsOnProtocol;

	// Token: 0x04000593 RID: 1427
	public int maximumSleepingBags = -1;

	// Token: 0x04000594 RID: 1428
	public bool returnValidCombatlog = true;

	// Token: 0x04000595 RID: 1429
	public bool missionSystem = true;

	// Token: 0x04000596 RID: 1430
	public bool mlrs = true;

	// Token: 0x04000597 RID: 1431
	public const global::BaseEntity.Flags Flag_Warmup = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04000598 RID: 1432
	public const global::BaseEntity.Flags Flag_GameOver = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04000599 RID: 1433
	public const global::BaseEntity.Flags Flag_WaitingForPlayers = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400059A RID: 1434
	[Header("Changelog")]
	public Translate.Phrase[] addedFeatures;

	// Token: 0x0400059B RID: 1435
	public Translate.Phrase[] removedFeatures;

	// Token: 0x0400059C RID: 1436
	public Translate.Phrase[] changedFeatures;

	// Token: 0x0400059D RID: 1437
	public List<string> convars = new List<string>();

	// Token: 0x0400059F RID: 1439
	public string shortname = "vanilla";

	// Token: 0x040005A0 RID: 1440
	public float matchDuration = -1f;

	// Token: 0x040005A1 RID: 1441
	public float warmupDuration = 10f;

	// Token: 0x040005A2 RID: 1442
	public float timeBetweenMatches = 10f;

	// Token: 0x040005A3 RID: 1443
	public int minPlayersToStart = 1;

	// Token: 0x040005A4 RID: 1444
	public bool useCustomSpawns = true;

	// Token: 0x040005A5 RID: 1445
	public string victoryScoreName = "kills";

	// Token: 0x040005A6 RID: 1446
	public string teamScoreName = "kills";

	// Token: 0x040005A7 RID: 1447
	public int numScoreForVictory = 10;

	// Token: 0x040005A8 RID: 1448
	public string gamemodeTitle;

	// Token: 0x040005A9 RID: 1449
	public global::SoundDefinition[] warmupMusics;

	// Token: 0x040005AA RID: 1450
	public global::SoundDefinition[] lossMusics;

	// Token: 0x040005AB RID: 1451
	public global::SoundDefinition[] winMusics;

	// Token: 0x040005AC RID: 1452
	[NonSerialized]
	private float warmupStartTime;

	// Token: 0x040005AD RID: 1453
	[NonSerialized]
	private float matchStartTime = -1f;

	// Token: 0x040005AE RID: 1454
	[NonSerialized]
	private float matchEndTime;

	// Token: 0x040005AF RID: 1455
	public List<string> gameModeTags;

	// Token: 0x040005B0 RID: 1456
	public global::BasePlayer.CameraMode deathCameraMode = global::BasePlayer.CameraMode.Eyes;

	// Token: 0x040005B1 RID: 1457
	public bool permanent = true;

	// Token: 0x040005B2 RID: 1458
	public bool limitTeamAuths;

	// Token: 0x040005B3 RID: 1459
	public bool allowSleeping = true;

	// Token: 0x040005B4 RID: 1460
	public bool allowWounding = true;

	// Token: 0x040005B5 RID: 1461
	public bool allowBleeding = true;

	// Token: 0x040005B6 RID: 1462
	public bool allowTemperature = true;

	// Token: 0x040005B7 RID: 1463
	public bool quickRespawn;

	// Token: 0x040005B8 RID: 1464
	public bool quickDeploy;

	// Token: 0x040005B9 RID: 1465
	public float respawnDelayOverride = 5f;

	// Token: 0x040005BA RID: 1466
	public float startHealthOverride;

	// Token: 0x040005BB RID: 1467
	public float autoHealDelay;

	// Token: 0x040005BC RID: 1468
	public float autoHealDuration = 1f;

	// Token: 0x040005BD RID: 1469
	public float corpseRemovalTimeOverride;

	// Token: 0x040005BE RID: 1470
	public bool canRepairIfCraftingBanned;

	// Token: 0x040005BF RID: 1471
	public bool hasKillFeed;

	// Token: 0x040005C0 RID: 1472
	[Header("Map")]
	public bool allowPings = true;

	// Token: 0x040005C1 RID: 1473
	public bool fogOfWar;

	// Token: 0x040005C2 RID: 1474
	public float fogOfWarRevealSize = 256f;

	// Token: 0x040005C3 RID: 1475
	public bool mapMarkers = true;

	// Token: 0x040005C4 RID: 1476
	public bool hidePlayerOnMap;

	// Token: 0x040005C5 RID: 1477
	public bool hideMapPlayerDirectionIndicator;

	// Token: 0x040005C6 RID: 1478
	public bool hideUndergroundOnMap;

	// Token: 0x040005C7 RID: 1479
	public bool blockMapInDeepSea;

	// Token: 0x040005C8 RID: 1480
	public global::BaseMission[] blockedMissions = new global::BaseMission[0];

	// Token: 0x040005C9 RID: 1481
	public global::TechTreeData[] allowedTechTrees = new global::TechTreeData[0];

	// Token: 0x040005CA RID: 1482
	public static global::BaseGameMode svActiveGameMode = null;

	// Token: 0x040005CB RID: 1483
	public static List<global::BaseGameMode> svGameModeManifest = new List<global::BaseGameMode>();

	// Token: 0x040005CC RID: 1484
	[NonSerialized]
	private GameObject[] allspawns;

	// Token: 0x040005CD RID: 1485
	[NonSerialized]
	private global::GameModeSpawnGroup[] gameModeSpawnGroups;

	// Token: 0x040005CE RID: 1486
	public global::PlayerInventoryProperties[] loadouts;

	// Token: 0x040005CF RID: 1487
	[Tooltip("Use steamID to always pick the same loadout per player")]
	public bool useStaticLoadoutPerPlayer;

	// Token: 0x040005D0 RID: 1488
	public bool topUpMagazines;

	// Token: 0x040005D1 RID: 1489
	public bool sendKillNotifications;

	// Token: 0x040005D2 RID: 1490
	public global::BaseGameMode.GameModeTeam[] teams;

	// Token: 0x040005D3 RID: 1491
	public global::BaseGameMode.ItemRestriction[] Restrictions;

	// Token: 0x040005D4 RID: 1492
	public global::BaseGameMode.LootTypeModifier[] LootDistributionModifiers = new global::BaseGameMode.LootTypeModifier[0];

	// Token: 0x040005D5 RID: 1493
	public global::BaseGameMode.CraftingCostMultiplier[] CraftingCostModifiers = new global::BaseGameMode.CraftingCostMultiplier[0];

	// Token: 0x040005D6 RID: 1494
	private static bool isResetting = false;

	// Token: 0x020000DC RID: 220
	public struct ResearchCostResult
	{
		// Token: 0x040005D7 RID: 1495
		public float? Scale;

		// Token: 0x040005D8 RID: 1496
		public int? Amount;
	}

	// Token: 0x020000DD RID: 221
	[Serializable]
	public class GameModeTeam
	{
		// Token: 0x040005D9 RID: 1497
		public string name;

		// Token: 0x040005DA RID: 1498
		public global::PlayerInventoryProperties[] teamloadouts;
	}

	// Token: 0x020000DE RID: 222
	[Serializable]
	public struct ItemRestriction
	{
		// Token: 0x040005DB RID: 1499
		public global::ItemDefinition Definition;

		// Token: 0x040005DC RID: 1500
		public EraRestriction Restriction;
	}

	// Token: 0x020000DF RID: 223
	[Serializable]
	public struct LootTypeModifier
	{
		// Token: 0x040005DD RID: 1501
		public global::ItemDefinition.LootDistributionModifierType LootType;

		// Token: 0x040005DE RID: 1502
		public int Modifier;
	}

	// Token: 0x020000E0 RID: 224
	[Serializable]
	public struct CraftingCostMultiplier
	{
		// Token: 0x040005DF RID: 1503
		public global::ItemDefinition.LootDistributionModifierType LootType;

		// Token: 0x040005E0 RID: 1504
		[Range(0f, 20f)]
		public float Multiplier;

		// Token: 0x040005E1 RID: 1505
		[Tooltip("Will override the Multiplier if set")]
		public global::BaseGameMode.CraftingCostConVar ConVarToUse;
	}

	// Token: 0x020000E1 RID: 225
	public enum CraftingCostConVar
	{
		// Token: 0x040005E3 RID: 1507
		None,
		// Token: 0x040005E4 RID: 1508
		HardcoreFirearmAmmunition
	}
}
