using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using ConVar;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x020003CF RID: 975
public class EggHuntEvent : global::BaseHuntEvent
{
	// Token: 0x06003622 RID: 13858 RVA: 0x00156884 File Offset: 0x00154A84
	public bool IsEventActive()
	{
		return this.timeAlive > this.warmupTime && this.timeAlive - this.warmupTime < global::EggHuntEvent.durationSeconds;
	}

	// Token: 0x06003623 RID: 13859 RVA: 0x001568AC File Offset: 0x00154AAC
	public void Update()
	{
		this.timeAlive += UnityEngine.Time.deltaTime;
		if (base.isServer && !base.IsDestroyed)
		{
			if (this.timeAlive - this.warmupTime > global::EggHuntEvent.durationSeconds - this.warnTime)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
			}
			if (this.timeAlive - this.warmupTime > global::EggHuntEvent.durationSeconds && !base.IsInvoking(new Action(this.Cooldown)))
			{
				if (Interface.CallHook("OnHuntEventEnd", this) != null)
				{
					return;
				}
				base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
				this.CleanupEggs();
				this.PrintWinnersAndAward();
				base.Invoke(new Action(this.Cooldown), 10f);
			}
		}
	}

	// Token: 0x06003624 RID: 13860 RVA: 0x00156974 File Offset: 0x00154B74
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::EggHuntEvent.serverEvent = null;
			return;
		}
		global::EggHuntEvent.clientEvent = null;
	}

	// Token: 0x06003625 RID: 13861 RVA: 0x00156994 File Offset: 0x00154B94
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::EggHuntEvent.serverEvent && base.isServer)
		{
			global::EggHuntEvent.serverEvent.Kill(global::BaseNetworkable.DestroyMode.None);
			global::EggHuntEvent.serverEvent = null;
		}
		global::EggHuntEvent.serverEvent = this;
		this.SpawnEggs();
		base.Invoke(new Action(this.StartEvent), this.warmupTime);
	}

	// Token: 0x06003626 RID: 13862 RVA: 0x001569F0 File Offset: 0x00154BF0
	private void StartEvent()
	{
		if (Interface.CallHook("OnHuntEventStart", this) != null)
		{
			return;
		}
		int count = global::BasePlayer.activePlayerList.Count;
		if (global::EggHuntEvent.includeBots)
		{
			count = global::EggHuntEvent.GetCombinedPlayerList(true).Count;
		}
		if (this.initialSpawnIndex <= count)
		{
			this.eggSpawningFrameBudget = float.PositiveInfinity;
		}
		this.EnableEggs();
	}

	// Token: 0x06003627 RID: 13863 RVA: 0x00156A44 File Offset: 0x00154C44
	private void EnableEggs()
	{
		foreach (KeyValuePair<ulong, List<global::CollectableEasterEgg>> keyValuePair in this._spawnedEggs)
		{
			foreach (global::CollectableEasterEgg collectableEasterEgg in keyValuePair.Value)
			{
				collectableEasterEgg.gameObject.SetActive(true);
				collectableEasterEgg.SetFlag(global::BaseEntity.Flags.Disabled, false, false, true);
			}
		}
	}

	// Token: 0x06003628 RID: 13864 RVA: 0x00156AE4 File Offset: 0x00154CE4
	[ContextMenu("SpawnDebug")]
	public void SpawnEggs()
	{
		this.initialSpawnIndex = 0;
		base.StartCoroutine(this.SpawnInitialEggs());
	}

	// Token: 0x06003629 RID: 13865 RVA: 0x00156AFC File Offset: 0x00154CFC
	private IEnumerator SpawnInitialEggs()
	{
		NativeArray<RaycastCommand> raycastCommands = new NativeArray<RaycastCommand>(1024, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		NativeArray<RaycastHit> hits = new NativeArray<RaycastHit>(1024, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		NativeArray<ulong> ownerIDs = new NativeArray<ulong>(1024, Allocator.Persistent, NativeArrayOptions.ClearMemory);
		Queue<ValueTuple<Vector3, ulong>> pendingSpawns = new Queue<ValueTuple<Vector3, ulong>>();
		ListHashSet<global::BasePlayer> playerList = global::BasePlayer.activePlayerList;
		if (global::EggHuntEvent.includeBots)
		{
			playerList = global::EggHuntEvent.GetCombinedPlayerList(true);
		}
		while (this.initialSpawnIndex != playerList.Count)
		{
			this.stopwatch.Reset();
			this.stopwatch.Start();
			int commandIndex = 0;
			for (int i = this.initialSpawnIndex; i < playerList.Count; i++)
			{
				global::BasePlayer basePlayer = playerList[i];
				if (!basePlayer.isInvisible)
				{
					int num = UnityEngine.Random.Range(4, 6) + Mathf.RoundToInt(basePlayer.eggVision);
					Vector3 position = basePlayer.transform.position;
					for (int j = 0; j < num; j++)
					{
						Vector3 vector = this.GetRandomSpawnPoint(position, Vector3.zero, 15f, 25f, false);
						vector += Vector3.up * 100f;
						raycastCommands[commandIndex] = new RaycastCommand(vector, Vector3.down, 105f, 10551297, 1);
						ownerIDs[commandIndex] = basePlayer.userID;
						int num2 = commandIndex;
						commandIndex = num2 + 1;
						if (commandIndex >= 1024)
						{
							break;
						}
					}
					this.initialSpawnIndex++;
					if (commandIndex >= 1024 || this.stopwatch.Elapsed.TotalMilliseconds >= (double)this.eggSpawningFrameBudget)
					{
						break;
					}
				}
			}
			if (commandIndex > 0)
			{
				global::EggHuntEvent.<>c__DisplayClass26_0 CS$<>8__locals1 = new global::EggHuntEvent.<>c__DisplayClass26_0();
				CS$<>8__locals1.handle = RaycastCommand.ScheduleBatch(raycastCommands, hits, 1, default(JobHandle));
				yield return new WaitUntil(() => CS$<>8__locals1.handle.IsCompleted);
				CS$<>8__locals1.handle.Complete();
				for (int k = 0; k < commandIndex; k++)
				{
					Vector3 vector2 = raycastCommands[k].from;
					if (hits[k].collider == null)
					{
						vector2.y = global::TerrainMeta.HeightMap.GetHeight(vector2);
					}
					else
					{
						vector2 = hits[k].point;
					}
					pendingSpawns.Enqueue(new ValueTuple<Vector3, ulong>(vector2, ownerIDs[k]));
				}
				CS$<>8__locals1 = null;
			}
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		}
		while (pendingSpawns.Count > 0)
		{
			this.stopwatch.Reset();
			this.stopwatch.Start();
			while (pendingSpawns.Count > 0 && this.stopwatch.Elapsed.TotalMilliseconds < (double)this.eggSpawningFrameBudget)
			{
				ValueTuple<Vector3, ulong> valueTuple = pendingSpawns.Dequeue();
				Vector3 item = valueTuple.Item1;
				ulong item2 = valueTuple.Item2;
				global::CollectableEasterEgg collectableEasterEgg = this.SpawnEggAtPoint(item, false);
				collectableEasterEgg.ownerUserID = item2;
				collectableEasterEgg.SetFlag(global::BaseEntity.Flags.Disabled, true, false, false);
				collectableEasterEgg.Spawn();
				this.TryGetPlayerEggs(item2).Add(collectableEasterEgg);
			}
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		}
		raycastCommands.Dispose();
		hits.Dispose();
		ownerIDs.Dispose();
		yield break;
	}

	// Token: 0x0600362A RID: 13866 RVA: 0x00156B0C File Offset: 0x00154D0C
	private global::CollectableEasterEgg SpawnEggAtPoint(Vector3 pos, bool active)
	{
		if ((global::TerrainMeta.TopologyMap.GetTopology(pos) & 82048) != 0)
		{
			float waterLevel = global::WaterLevel.GetWaterLevel(pos, false);
			if (waterLevel > global::TerrainMeta.HeightMap.GetHeight(pos) && pos.y < waterLevel)
			{
				pos.y = waterLevel;
			}
		}
		return global::GameManager.server.CreateEntity(this.HuntableResourcePathCached[UnityEngine.Random.Range(0, this.HuntableResourcePathCached.Count)], pos, default(Quaternion), active) as global::CollectableEasterEgg;
	}

	// Token: 0x0600362B RID: 13867 RVA: 0x00156B8C File Offset: 0x00154D8C
	private Vector3 GetRandomSpawnPoint(Vector3 pos, Vector3 aimDir, float minDist = 1f, float maxDist = 2f, bool raycast = false)
	{
		aimDir = ((aimDir == Vector3.zero) ? UnityEngine.Random.onUnitSphere : global::AimConeUtil.GetModifiedAimConeDirection(90f, aimDir, true));
		Vector3 vector = pos + Vector3Ex.Direction2D(pos + aimDir * 10f, pos) * UnityEngine.Random.Range(minDist, maxDist);
		RaycastHit raycastHit;
		if (raycast && UnityEngine.Physics.Raycast(vector + Vector3.up * 100f, Vector3.down, out raycastHit, 105f, 10551297))
		{
			vector.y = raycastHit.point.y;
		}
		else
		{
			vector.y = global::TerrainMeta.HeightMap.GetHeight(vector);
		}
		return vector;
	}

	// Token: 0x0600362C RID: 13868 RVA: 0x00156C40 File Offset: 0x00154E40
	public void OnEggCollected(global::BasePlayer player, global::CollectableEasterEgg collectedEgg)
	{
		this.IncrementScore(player);
		List<global::CollectableEasterEgg> list;
		if (this._spawnedEggs.TryGetValue(collectedEgg.ownerUserID, out list))
		{
			list.Remove(collectedEgg);
		}
		int num = ((float)Mathf.RoundToInt(player.eggVision) * 0.5f < 1f) ? UnityEngine.Random.Range(0, 2) : 1;
		int num2 = UnityEngine.Random.Range(1 + num, 2 + num);
		List<global::CollectableEasterEgg> list2 = this.TryGetPlayerEggs(player.userID);
		for (int i = 0; i < num2; i++)
		{
			if (list2.Count + 1 > this.maxEggPerPlayer)
			{
				list2[0].Kill(global::BaseNetworkable.DestroyMode.None);
				list2.Remove(list2[0]);
			}
			Vector3 randomSpawnPoint = this.GetRandomSpawnPoint(player.transform.position, player.eyes.BodyForward(), 15f, 25f, true);
			global::CollectableEasterEgg collectableEasterEgg = this.SpawnEggAtPoint(randomSpawnPoint, true);
			collectableEasterEgg.ownerUserID = player.userID;
			collectableEasterEgg.Spawn();
			list2.Add(collectableEasterEgg);
		}
	}

	// Token: 0x0600362D RID: 13869 RVA: 0x00156D4C File Offset: 0x00154F4C
	private void IncrementScore(global::BasePlayer player)
	{
		global::EggHuntEvent.EggHunter eggHunter;
		if (!this._eggHunters.TryGetValue(player.userID, out eggHunter))
		{
			eggHunter = new global::EggHuntEvent.EggHunter();
			eggHunter.displayName = player.displayName;
			eggHunter.userid = player.userID;
			this._eggHunters.Add(player.userID, eggHunter);
		}
		eggHunter.numEggs++;
		this.QueueUpdate();
	}

	// Token: 0x0600362E RID: 13870 RVA: 0x00156DC4 File Offset: 0x00154FC4
	private void QueueUpdate()
	{
		if (base.IsInvoking(new Action(this.DoNetworkUpdate)))
		{
			return;
		}
		base.Invoke(new Action(this.DoNetworkUpdate), 2f);
	}

	// Token: 0x0600362F RID: 13871 RVA: 0x00156DF4 File Offset: 0x00154FF4
	private void DoNetworkUpdate()
	{
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06003630 RID: 13872 RVA: 0x00156E00 File Offset: 0x00155000
	private List<global::CollectableEasterEgg> TryGetPlayerEggs(ulong userID)
	{
		List<global::CollectableEasterEgg> list;
		if (!this._spawnedEggs.TryGetValue(userID, out list))
		{
			list = new List<global::CollectableEasterEgg>();
			this._spawnedEggs[userID] = list;
		}
		return list;
	}

	// Token: 0x06003631 RID: 13873 RVA: 0x00156E34 File Offset: 0x00155034
	protected List<global::EggHuntEvent.EggHunter> GetTopHunters()
	{
		List<global::EggHuntEvent.EggHunter> list = Facepunch.Pool.Get<List<global::EggHuntEvent.EggHunter>>();
		foreach (KeyValuePair<ulong, global::EggHuntEvent.EggHunter> keyValuePair in this._eggHunters)
		{
			list.Add(keyValuePair.Value);
		}
		list.Sort((global::EggHuntEvent.EggHunter a, global::EggHuntEvent.EggHunter b) => b.numEggs.CompareTo(a.numEggs));
		return list;
	}

	// Token: 0x06003632 RID: 13874 RVA: 0x00156EBC File Offset: 0x001550BC
	protected virtual Translate.Phrase GetTopBunnyPhrase()
	{
		return global::EggHuntEvent.topBunnyPhrase;
	}

	// Token: 0x06003633 RID: 13875 RVA: 0x00156EC4 File Offset: 0x001550C4
	protected virtual Translate.Phrase GetNoPlayersPhrase()
	{
		return global::EggHuntEvent.noPlayersPhrase;
	}

	// Token: 0x06003634 RID: 13876 RVA: 0x00156ECC File Offset: 0x001550CC
	protected virtual Translate.Phrase GetPlacePhrase()
	{
		return global::EggHuntEvent.placePhrase;
	}

	// Token: 0x06003635 RID: 13877 RVA: 0x00156ED4 File Offset: 0x001550D4
	protected virtual Translate.Phrase GetRewardPhrase()
	{
		return global::EggHuntEvent.rewardPhrase;
	}

	// Token: 0x06003636 RID: 13878 RVA: 0x00156EDC File Offset: 0x001550DC
	protected void PrintWinnersAndAward()
	{
		List<global::EggHuntEvent.EggHunter> topHunters = this.GetTopHunters();
		if (topHunters.Count > 0)
		{
			global::EggHuntEvent.EggHunter eggHunter = topHunters[0];
			ConVar.Chat.Broadcast(string.Format(this.GetTopBunnyPhrase().translated, eggHunter.displayName, eggHunter.numEggs), "", "#eee", 0UL);
			for (int i = 0; i < topHunters.Count; i++)
			{
				global::EggHuntEvent.EggHunter eggHunter2 = topHunters[i];
				global::BasePlayer basePlayer = global::BasePlayer.FindByID(eggHunter2.userid);
				if (basePlayer)
				{
					string text = this.GetPlacePhrase().translated;
					text = string.Format(text, i + 1, topHunters.Count, topHunters[i].numEggs);
					basePlayer.ChatMessage(text);
					this.ReportEggsCollected(topHunters[i].numEggs);
				}
				else
				{
					UnityEngine.Debug.LogWarning("EggHuntEvent PrintWinnersAndAward could not find player with id :" + eggHunter2.userid.ToString());
				}
			}
			this.ReportPlayerParticipated(topHunters.Count);
			int num = 0;
			while (num < this.placementAwards.Length && num < topHunters.Count)
			{
				global::BasePlayer basePlayer2 = global::BasePlayer.FindByID(topHunters[num].userid);
				if (basePlayer2)
				{
					basePlayer2.inventory.GiveItem(global::ItemManager.Create(this.placementAwards[num].itemDef, (int)this.placementAwards[num].amount, 0UL, true), basePlayer2.inventory.containerMain, global::GiveItemOptions.None);
					string text2 = this.GetRewardPhrase().translated;
					text2 = string.Format(text2, (int)this.placementAwards[num].amount, this.placementAwards[num].itemDef.displayName.english);
					basePlayer2.ChatMessage(text2);
				}
				num++;
			}
			return;
		}
		ConVar.Chat.Broadcast(this.GetNoPlayersPhrase().translated, "", "#eee", 0UL);
	}

	// Token: 0x06003637 RID: 13879 RVA: 0x001570D8 File Offset: 0x001552D8
	protected virtual void ReportEggsCollected(int numEggs)
	{
	}

	// Token: 0x06003638 RID: 13880 RVA: 0x001570DC File Offset: 0x001552DC
	protected virtual void ReportPlayerParticipated(int topCount)
	{
	}

	// Token: 0x06003639 RID: 13881 RVA: 0x001570E0 File Offset: 0x001552E0
	private void CleanupEggs()
	{
		foreach (KeyValuePair<ulong, List<global::CollectableEasterEgg>> keyValuePair in this._spawnedEggs)
		{
			if (keyValuePair.Value != null)
			{
				foreach (global::CollectableEasterEgg collectableEasterEgg in keyValuePair.Value)
				{
					if (collectableEasterEgg != null)
					{
						collectableEasterEgg.Kill(global::BaseNetworkable.DestroyMode.None);
					}
				}
			}
		}
	}

	// Token: 0x0600363A RID: 13882 RVA: 0x00157184 File Offset: 0x00155384
	private void Cooldown()
	{
		base.CancelInvoke(new Action(this.Cooldown));
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x0600363B RID: 13883 RVA: 0x001571A0 File Offset: 0x001553A0
	public static ListHashSet<global::BasePlayer> GetCombinedPlayerList(bool wantBots)
	{
		ListHashSet<global::BasePlayer> listHashSet = new ListHashSet<global::BasePlayer>(global::BasePlayer.activePlayerList.Count + (wantBots ? global::BasePlayer.bots.Count : 0));
		foreach (global::BasePlayer val in global::BasePlayer.activePlayerList)
		{
			listHashSet.Add(val);
		}
		if (wantBots)
		{
			foreach (global::BasePlayer val2 in global::BasePlayer.bots)
			{
				listHashSet.Add(val2);
			}
		}
		return listHashSet;
	}

	// Token: 0x0600363C RID: 13884 RVA: 0x00157258 File Offset: 0x00155458
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.eggHunt = Facepunch.Pool.Get<EggHunt>();
		List<global::EggHuntEvent.EggHunter> topHunters = this.GetTopHunters();
		info.msg.eggHunt.hunters = Facepunch.Pool.Get<List<EggHunt.EggHunter>>();
		for (int i = 0; i < Mathf.Min(10, topHunters.Count); i++)
		{
			EggHunt.EggHunter eggHunter = Facepunch.Pool.Get<EggHunt.EggHunter>();
			eggHunter.displayName = topHunters[i].displayName;
			eggHunter.numEggs = topHunters[i].numEggs;
			eggHunter.playerID = topHunters[i].userid;
			info.msg.eggHunt.hunters.Add(eggHunter);
		}
	}

	// Token: 0x0400219F RID: 8607
	public float warmupTime = 10f;

	// Token: 0x040021A0 RID: 8608
	public float warnTime = 20f;

	// Token: 0x040021A1 RID: 8609
	public float timeAlive;

	// Token: 0x040021A2 RID: 8610
	public static global::EggHuntEvent serverEvent = null;

	// Token: 0x040021A3 RID: 8611
	public static global::EggHuntEvent clientEvent = null;

	// Token: 0x040021A4 RID: 8612
	public const int CAST_LAYERS = 10551297;

	// Token: 0x040021A5 RID: 8613
	[NonSerialized]
	public static float durationSeconds = 180f;

	// Token: 0x040021A6 RID: 8614
	public Dictionary<ulong, global::EggHuntEvent.EggHunter> _eggHunters = new Dictionary<ulong, global::EggHuntEvent.EggHunter>();

	// Token: 0x040021A7 RID: 8615
	public global::ItemAmount[] placementAwards;

	// Token: 0x040021A8 RID: 8616
	private Dictionary<ulong, List<global::CollectableEasterEgg>> _spawnedEggs = new Dictionary<ulong, List<global::CollectableEasterEgg>>();

	// Token: 0x040021A9 RID: 8617
	private readonly int maxEggPerPlayer = 25;

	// Token: 0x040021AA RID: 8618
	private int initialSpawnIndex;

	// Token: 0x040021AB RID: 8619
	private readonly Stopwatch stopwatch = new Stopwatch();

	// Token: 0x040021AC RID: 8620
	private const int maxBatchSize = 1024;

	// Token: 0x040021AD RID: 8621
	private const int initialMinEggPerPlayer = 4;

	// Token: 0x040021AE RID: 8622
	private const int initialMaxEggPerPlayer = 6;

	// Token: 0x040021AF RID: 8623
	private float eggSpawningFrameBudget = 1.5f;

	// Token: 0x040021B0 RID: 8624
	[ServerVar(Help = "Will spawn eggs for bots, only for debug purposes - don't enable it!")]
	public static bool includeBots = false;

	// Token: 0x040021B1 RID: 8625
	public static Translate.Phrase topBunnyPhrase = new Translate.Phrase("egghunt.result.topbunny", "{0} is the top bunny with {1} eggs collected.");

	// Token: 0x040021B2 RID: 8626
	public static Translate.Phrase noPlayersPhrase = new Translate.Phrase("egghunt.result.noplayers", "Wow, no one played so no one won.");

	// Token: 0x040021B3 RID: 8627
	public static Translate.Phrase placePhrase = new Translate.Phrase("egghunt.result.place", "You placed {0} of {1} with {2} eggs collected.");

	// Token: 0x040021B4 RID: 8628
	public static Translate.Phrase rewardPhrase = new Translate.Phrase("egghunt.result.reward", "You received {0}x {1} as an award!.");

	// Token: 0x020003D0 RID: 976
	public class EggHunter
	{
		// Token: 0x040021B5 RID: 8629
		public ulong userid;

		// Token: 0x040021B6 RID: 8630
		public string displayName;

		// Token: 0x040021B7 RID: 8631
		public int numEggs;
	}
}
