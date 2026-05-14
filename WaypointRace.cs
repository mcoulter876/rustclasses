using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000411 RID: 1041
public class WaypointRace : global::BaseEntity
{
	// Token: 0x06003729 RID: 14121 RVA: 0x0015B740 File Offset: 0x00159940
	[ServerVar]
	public static void startRace(ConsoleSystem.Arg arg)
	{
		string @string = arg.GetString(0, "");
		List<Transform> list = Pool.Get<List<Transform>>();
		global::WaypointRaceTarget.GetWaypoints(@string, list, 20);
		if (list.Count == 0)
		{
			arg.ReplyWith("Couldn't find any waypoints for " + @string + ", is the name correct?");
			return;
		}
		Debug.Log(string.Format("Starting race {0} with {1} waypoints", @string, list.Count));
		List<global::BasePlayer> list2 = Pool.Get<List<global::BasePlayer>>();
		global::Vis.Entities<global::BasePlayer>(list[0].position, 30f, list2, 131072, QueryTriggerInteraction.Collide);
		List<global::BaseVehicle> list3 = Pool.Get<List<global::BaseVehicle>>();
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i].isClient)
			{
				list2.RemoveAt(i);
				i--;
			}
			else if (!list2[i].isMounted)
			{
				Debug.Log("Remove player " + list2[i].displayName + " from race, not mounted");
				list2.RemoveAt(i);
				i--;
			}
			else
			{
				global::BaseMountable mounted = list2[i].GetMounted();
				if (mounted == null || mounted.VehicleParent() == null)
				{
					Debug.Log("Remove player " + list2[i].displayName + " from race, no vehicle");
					list2.RemoveAt(i);
					i--;
				}
				else
				{
					global::BaseVehicle baseVehicle = mounted.VehicleParent();
					if (!baseVehicle.IsDriver(list2[i]))
					{
						Debug.Log("Remove player " + list2[i].displayName + " from race, not a driver");
						list2.RemoveAt(i);
						i--;
					}
					else if (!list3.Contains(baseVehicle))
					{
						list3.Add(baseVehicle);
					}
				}
			}
		}
		global::WaypointRace.PendingRaceResults results = new global::WaypointRace.PendingRaceResults
		{
			totalParticipants = list3.Count
		};
		foreach (global::BaseVehicle baseVehicle2 in list3)
		{
			global::WaypointRace waypointRace = global::GameManager.server.CreateEntity("assets/prefabs/misc/waypointrace/waypointrace.prefab", baseVehicle2.transform.position, Quaternion.identity, true) as global::WaypointRace;
			waypointRace.Setup(list, baseVehicle2, results);
			waypointRace.Spawn();
		}
		Pool.FreeUnmanaged<global::BasePlayer>(ref list2);
		Pool.FreeUnmanaged<global::BaseVehicle>(ref list3);
		Pool.FreeUnmanaged<Transform>(ref list);
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x0015B99C File Offset: 0x00159B9C
	private void Setup(List<Transform> waypoints, global::BaseVehicle participant, global::WaypointRace.PendingRaceResults results)
	{
		this.racingVehicle.Set(participant);
		foreach (Transform transform in waypoints)
		{
			this.racePoints.Add(transform.position);
		}
		this.raceResults = results;
		this.startTime = 0f;
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x0015BA18 File Offset: 0x00159C18
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.msg.waypointRace == null)
		{
			info.msg.waypointRace = Pool.Get<ProtoBuf.WaypointRace>();
		}
		info.msg.waypointRace.positions = Pool.Get<List<Vector3>>();
		info.msg.waypointRace.positions.Clear();
		foreach (Vector3 item in this.racePoints)
		{
			info.msg.waypointRace.positions.Add(item);
		}
		info.msg.waypointRace.racingVehicle = this.racingVehicle.uid;
		info.msg.waypointRace.currentWaypoint = this.currentWaypoint;
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x0015BAFC File Offset: 0x00159CFC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x0600372D RID: 14125 RVA: 0x0015BB08 File Offset: 0x00159D08
	private void Update()
	{
		if (base.isServer)
		{
			global::BaseVehicle baseVehicle = this.racingVehicle.Get(base.isServer);
			if (baseVehicle == null || baseVehicle.IsDestroyed || baseVehicle.IsDead() || this.startTime > global::WaypointRace.raceTimeout)
			{
				this.raceResults.RegisterCompletion(new List<global::BasePlayer>(), this.startTime, false);
				base.Kill(global::BaseNetworkable.DestroyMode.None);
				return;
			}
			base.transform.position = baseVehicle.transform.position;
			if (this.racePoints.Count > this.currentWaypoint + 1)
			{
				Vector3 b = this.racePoints[this.currentWaypoint + 1];
				if ((baseVehicle.transform.position - b).sqrMagnitude <= this.WaypointRadius * this.WaypointRadius)
				{
					this.currentWaypoint++;
					List<global::BasePlayer> list = Pool.Get<List<global::BasePlayer>>();
					baseVehicle.GetMountedPlayers(list);
					if (this.currentWaypoint >= this.racePoints.Count - 1)
					{
						int num = this.raceResults.RegisterCompletion(list, this.startTime, true);
						foreach (global::BasePlayer basePlayer in list)
						{
							basePlayer.ShowToast(global::GameTip.Styles.Blue_Normal, global::WaypointRace.raceCompletePhrase, false, new string[]
							{
								num.ToString(),
								this.raceResults.totalParticipants.ToString(),
								this.startTime.SnapTo(0.1f).ToString()
							});
						}
						base.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					else
					{
						foreach (global::BasePlayer basePlayer2 in list)
						{
							basePlayer2.ShowToast(global::GameTip.Styles.Blue_Normal, global::WaypointRace.stageNotifyPhrase, false, new string[]
							{
								this.currentWaypoint.ToString(),
								(this.racePoints.Count - 1).ToString(),
								this.startTime.SnapTo(0.1f).ToString()
							});
						}
						base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
					Pool.FreeUnmanaged<global::BasePlayer>(ref list);
				}
			}
		}
	}

	// Token: 0x040022FB RID: 8955
	public float WaypointRadius = 10f;

	// Token: 0x040022FC RID: 8956
	public global::RaceWaypointVisual TargetWaypointVisual;

	// Token: 0x040022FD RID: 8957
	public global::RaceWaypointVisual NextWaypointVisual;

	// Token: 0x040022FE RID: 8958
	private List<Vector3> racePoints = new List<Vector3>();

	// Token: 0x040022FF RID: 8959
	private global::EntityRef<global::BaseVehicle> racingVehicle;

	// Token: 0x04002300 RID: 8960
	private int currentWaypoint;

	// Token: 0x04002301 RID: 8961
	public static Translate.Phrase stageNotifyPhrase = new Translate.Phrase("race_notify", "Reached checkpoint {0}/{1} : {2}s");

	// Token: 0x04002302 RID: 8962
	public static Translate.Phrase raceCompletePhrase = new Translate.Phrase("race_complete", "Finished race {0}/{1} in {2}s");

	// Token: 0x04002303 RID: 8963
	private global::WaypointRace.PendingRaceResults raceResults;

	// Token: 0x04002304 RID: 8964
	private TimeSince startTime;

	// Token: 0x04002305 RID: 8965
	[ServerVar(Saved = true, Help = "How long a race can go until it times out (in seconds)")]
	public static float raceTimeout = 900f;

	// Token: 0x02000412 RID: 1042
	private class PendingRaceResults
	{
		// Token: 0x06003730 RID: 14128 RVA: 0x0015BDCC File Offset: 0x00159FCC
		public int RegisterCompletion(List<global::BasePlayer> forPlayers, float time, bool valid)
		{
			global::WaypointRace.PendingRaceResults.Completion completion = new global::WaypointRace.PendingRaceResults.Completion();
			foreach (global::BasePlayer item in forPlayers)
			{
				completion.players.Add(item);
			}
			completion.time = time;
			completion.valid = valid;
			this.Completions.Add(completion);
			if (this.Completions.Count == this.totalParticipants)
			{
				using (TextTable textTable = Pool.Get<TextTable>())
				{
					textTable.AddColumns(new string[]
					{
						"Place",
						"Players",
						"Time"
					});
					for (int i = 0; i < this.Completions.Count; i++)
					{
						global::WaypointRace.PendingRaceResults.Completion completion2 = this.Completions[i];
						if (completion2.valid)
						{
							string text = "";
							foreach (global::BasePlayer basePlayer in completion2.players)
							{
								text = text + basePlayer.displayName + ",";
							}
							textTable.AddRow(new string[]
							{
								string.Format("P{0}", i + 1),
								text,
								completion2.time.SnapTo(0.1f).ToString()
							});
						}
					}
					string msg = textTable.ToString();
					foreach (global::WaypointRace.PendingRaceResults.Completion completion3 in this.Completions)
					{
						foreach (global::BasePlayer basePlayer2 in completion3.players)
						{
							basePlayer2.ChatMessage(msg);
						}
					}
				}
			}
			return this.Completions.Count;
		}

		// Token: 0x04002306 RID: 8966
		private List<global::WaypointRace.PendingRaceResults.Completion> Completions = new List<global::WaypointRace.PendingRaceResults.Completion>();

		// Token: 0x04002307 RID: 8967
		public int totalParticipants;

		// Token: 0x02000413 RID: 1043
		private class Completion
		{
			// Token: 0x04002308 RID: 8968
			public List<global::BasePlayer> players = new List<global::BasePlayer>();

			// Token: 0x04002309 RID: 8969
			public float time;

			// Token: 0x0400230A RID: 8970
			public bool valid;
		}
	}
}
