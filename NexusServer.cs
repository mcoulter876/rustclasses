using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ProtoBuf;
using ProtoBuf.Nexus;
using Rust.Nexus.Handlers;
using UnityEngine;

// Token: 0x02000F79 RID: 3961
public static class NexusServer
{
	// Token: 0x060067FD RID: 26621 RVA: 0x00259D1C File Offset: 0x00257F1C
	private static void RefreshCompanionVariables()
	{
		if (global::NexusServer._isRefreshingCompanion || global::NexusServer._lastCompanionRefresh < 60f)
		{
			return;
		}
		global::NexusServer.<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0();
	}

	// Token: 0x17000825 RID: 2085
	// (get) Token: 0x060067FE RID: 26622 RVA: 0x00259D3C File Offset: 0x00257F3C
	// (set) Token: 0x060067FF RID: 26623 RVA: 0x00259D44 File Offset: 0x00257F44
	public static NexusZoneClient ZoneClient { get; private set; }

	// Token: 0x17000826 RID: 2086
	// (get) Token: 0x06006800 RID: 26624 RVA: 0x00259D4C File Offset: 0x00257F4C
	// (set) Token: 0x06006801 RID: 26625 RVA: 0x00259D54 File Offset: 0x00257F54
	public static bool Started { get; private set; }

	// Token: 0x17000827 RID: 2087
	// (get) Token: 0x06006802 RID: 26626 RVA: 0x00259D5C File Offset: 0x00257F5C
	// (set) Token: 0x06006803 RID: 26627 RVA: 0x00259D64 File Offset: 0x00257F64
	public static bool FailedToStart { get; private set; }

	// Token: 0x17000828 RID: 2088
	// (get) Token: 0x06006804 RID: 26628 RVA: 0x00259D6C File Offset: 0x00257F6C
	public static int? NexusId
	{
		get
		{
			NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
			if (zoneClient == null)
			{
				return null;
			}
			ZoneDetails zone = zoneClient.Zone;
			if (zone == null)
			{
				return null;
			}
			return new int?(zone.NexusId);
		}
	}

	// Token: 0x17000829 RID: 2089
	// (get) Token: 0x06006805 RID: 26629 RVA: 0x00259DAC File Offset: 0x00257FAC
	public static string ZoneKey
	{
		get
		{
			NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
			if (zoneClient == null)
			{
				return null;
			}
			ZoneDetails zone = zoneClient.Zone;
			if (zone == null)
			{
				return null;
			}
			return zone.Key;
		}
	}

	// Token: 0x1700082A RID: 2090
	// (get) Token: 0x06006806 RID: 26630 RVA: 0x00259DCC File Offset: 0x00257FCC
	public static long? LastReset
	{
		get
		{
			NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
			if (zoneClient == null)
			{
				return null;
			}
			NexusDetails nexus = zoneClient.Nexus;
			if (nexus == null)
			{
				return null;
			}
			return new long?(nexus.LastReset);
		}
	}

	// Token: 0x1700082B RID: 2091
	// (get) Token: 0x06006807 RID: 26631 RVA: 0x00259E0C File Offset: 0x0025800C
	public static List<NexusZoneDetails> Zones
	{
		get
		{
			NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
			if (zoneClient == null)
			{
				return null;
			}
			NexusDetails nexus = zoneClient.Nexus;
			if (nexus == null)
			{
				return null;
			}
			return nexus.Zones;
		}
	}

	// Token: 0x06006808 RID: 26632 RVA: 0x00259E2C File Offset: 0x0025802C
	public static IEnumerator Initialize()
	{
		if (global::NexusServer.Started)
		{
			Debug.LogError("NexusServer was already started");
			yield break;
		}
		NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
		if (zoneClient != null)
		{
			zoneClient.Dispose();
		}
		global::NexusServer.ZoneClient = null;
		global::NexusDB database = global::NexusServer._database;
		if (database != null)
		{
			database.Close();
		}
		global::NexusServer._database = null;
		global::ZoneController.Instance = null;
		global::NexusServer.Started = false;
		global::NexusServer.FailedToStart = true;
		if (string.IsNullOrWhiteSpace(ConVar.Nexus.endpoint) || !ConVar.Nexus.endpoint.StartsWith("http") || string.IsNullOrWhiteSpace(ConVar.Nexus.secretKey))
		{
			Debug.Log("Nexus endpoint and/or secret key is not set, not starting nexus connection");
			global::NexusServer.FailedToStart = false;
			yield break;
		}
		GameObject gameObject = new GameObject("NexusCleanupOnShutdown");
		gameObject.AddComponent<global::NexusCleanupOnShutdown>();
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
		try
		{
			global::NexusServer._database = new global::NexusDB();
			global::NexusServer._database.Open(string.Format("{0}/nexus.{1}.db", ConVar.Server.rootFolder, 281), true);
			global::NexusServer._database.Initialize();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			yield break;
		}
		global::NexusServer.ZoneClient = new NexusZoneClient(global::NexusServerLogger.Instance, ConVar.Nexus.endpoint, ConVar.Nexus.secretKey, ConVar.Nexus.messageLockDuration);
		global::NexusServer.ZoneClient.OnError += delegate(BaseNexusClient _, Exception ex)
		{
			Debug.LogException(ex);
		};
		Task startTask = global::NexusServer.ZoneClient.Start();
		yield return new WaitUntil(() => startTask.IsCompleted);
		if (startTask.Exception != null)
		{
			Debug.LogException(startTask.Exception);
			yield break;
		}
		if (string.IsNullOrWhiteSpace(global::NexusServer.ZoneKey))
		{
			Debug.LogError("Zone name is not available after nexus initialization");
			yield break;
		}
		Debug.Log(string.Format("Connected as zone '{0}' in Nexus {1} (id={2})", global::NexusServer.ZoneKey, global::NexusServer.ZoneClient.Zone.NexusName, global::NexusServer.ZoneClient.Zone.NexusId));
		global::ZoneController.Instance = global::NexusServer.BuildZoneController(ConVar.Nexus.zoneController);
		if (global::ZoneController.Instance == null)
		{
			Debug.LogError(string.IsNullOrWhiteSpace(ConVar.Nexus.zoneController) ? "Zone controller was not specified (nexus.zoneController convar)" : ("Zone controller is not supported: " + ConVar.Nexus.zoneController));
			yield break;
		}
		Variable cfgVariable;
		if (global::NexusServer.ZoneClient.TryGetNexusVariable("server.cfg", out cfgVariable))
		{
			Debug.Log("Running server.cfg from nexus variable");
			global::NexusServer.<Initialize>g__RunConsoleConfig|26_2(cfgVariable);
		}
		Variable cfgVariable2;
		if (global::NexusServer.ZoneClient.TryGetZoneVariable("server.cfg", out cfgVariable2))
		{
			Debug.Log("Running server.cfg from zone variable");
			global::NexusServer.<Initialize>g__RunConsoleConfig|26_2(cfgVariable2);
		}
		if (string.IsNullOrWhiteSpace(ConVar.World.configString) && string.IsNullOrWhiteSpace(ConVar.World.configFile))
		{
			Debug.Log("Attempting to pull world config from the nexus");
			string worldConfigString;
			try
			{
				worldConfigString = global::NexusServer.GetWorldConfigString();
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
				yield break;
			}
			Debug.Log("Will use world config from nexus: " + worldConfigString);
			ConVar.World.configString = worldConfigString;
		}
		else
		{
			Debug.LogWarning("World config convar(s) are already set, will not pull world config from nexus");
		}
		global::NexusServer.Started = true;
		global::NexusServer.FailedToStart = false;
		yield break;
	}

	// Token: 0x06006809 RID: 26633 RVA: 0x00259E34 File Offset: 0x00258034
	public static void Shutdown()
	{
		global::NexusServer.Started = false;
		global::NexusServer.FailedToStart = false;
		Dictionary<string, global::NexusIsland> existingIslands = global::NexusServer._existingIslands;
		if (existingIslands != null)
		{
			existingIslands.Clear();
		}
		NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
		if (zoneClient != null)
		{
			zoneClient.Dispose();
		}
		global::NexusServer.ZoneClient = null;
		global::NexusDB database = global::NexusServer._database;
		if (database != null)
		{
			database.Close();
		}
		global::NexusServer._database = null;
	}

	// Token: 0x0600680A RID: 26634 RVA: 0x00259E8C File Offset: 0x0025808C
	public static void Update()
	{
		if (!global::NexusServer.Started)
		{
			return;
		}
		global::NexusServer.ReadIncomingMessages();
		global::NexusServer.CheckForRpcTimeouts();
		global::NexusServer.RefreshZoneStatus();
		global::NexusServer.UpdatePlayerManifest();
		global::NexusServer.RefreshCompanionVariables();
	}

	// Token: 0x0600680B RID: 26635 RVA: 0x00259EB0 File Offset: 0x002580B0
	public static NexusZoneDetails FindZone(string zoneKey)
	{
		NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
		if (zoneClient == null)
		{
			return null;
		}
		NexusDetails nexus = zoneClient.Nexus;
		if (nexus == null)
		{
			return null;
		}
		List<NexusZoneDetails> zones = nexus.Zones;
		if (zones == null)
		{
			return null;
		}
		return zones.FindWith((NexusZoneDetails z) => z.Key, zoneKey, StringComparer.InvariantCultureIgnoreCase);
	}

	// Token: 0x0600680C RID: 26636 RVA: 0x00259F08 File Offset: 0x00258108
	public static Task<NexusLoginResult> Login(ulong steamId)
	{
		return global::NexusServer.ZoneClient.PlayerLogin(global::NexusServer.SteamIdToString.Get(steamId));
	}

	// Token: 0x0600680D RID: 26637 RVA: 0x00259F20 File Offset: 0x00258120
	public static void Logout(ulong steamId)
	{
		NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
		if (zoneClient == null)
		{
			return;
		}
		zoneClient.PlayerLogout(global::NexusServer.SteamIdToString.Get(steamId));
	}

	// Token: 0x0600680E RID: 26638 RVA: 0x00259F3C File Offset: 0x0025813C
	public static bool TryGetPlayer(ulong steamId, out NexusPlayer player)
	{
		if (!global::NexusServer.Started)
		{
			player = null;
			return false;
		}
		return global::NexusServer.ZoneClient.TryGetPlayer(global::NexusServer.SteamIdToString.Get(steamId), out player);
	}

	// Token: 0x0600680F RID: 26639 RVA: 0x00259F60 File Offset: 0x00258160
	public static Task AssignInitialZone(ulong steamId, string zoneKey)
	{
		return global::NexusServer.ZoneClient.Assign(steamId.ToString("G"), zoneKey);
	}

	// Token: 0x06006810 RID: 26640 RVA: 0x00259F7C File Offset: 0x0025817C
	private static global::ZoneController BuildZoneController(string name)
	{
		if (name.ToLowerInvariant() == "basic")
		{
			return new global::BasicZoneController(global::NexusServer.ZoneClient);
		}
		return null;
	}

	// Token: 0x06006811 RID: 26641 RVA: 0x00259F9C File Offset: 0x0025819C
	public static void PostGameSaved()
	{
		global::NexusDB database = global::NexusServer._database;
		if (database != null)
		{
			database.ClearJournal();
		}
		global::NexusDB database2 = global::NexusServer._database;
		if (database2 != null)
		{
			database2.ClearTransferred();
		}
		global::NexusServer._lastUnsavedTransfer = null;
	}

	// Token: 0x06006812 RID: 26642 RVA: 0x00259FCC File Offset: 0x002581CC
	public static void UpdateFerries()
	{
		global::NexusServer.<UpdateFerries>d__39 <UpdateFerries>d__;
		<UpdateFerries>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<UpdateFerries>d__.<>1__state = -1;
		<UpdateFerries>d__.<>t__builder.Start<global::NexusServer.<UpdateFerries>d__39>(ref <UpdateFerries>d__);
	}

	// Token: 0x06006813 RID: 26643 RVA: 0x00259FFC File Offset: 0x002581FC
	private static Task UpdateFerriesImpl()
	{
		global::NexusServer.<UpdateFerriesImpl>d__40 <UpdateFerriesImpl>d__;
		<UpdateFerriesImpl>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<UpdateFerriesImpl>d__.<>1__state = -1;
		<UpdateFerriesImpl>d__.<>t__builder.Start<global::NexusServer.<UpdateFerriesImpl>d__40>(ref <UpdateFerriesImpl>d__);
		return <UpdateFerriesImpl>d__.<>t__builder.Task;
	}

	// Token: 0x06006814 RID: 26644 RVA: 0x0025A038 File Offset: 0x00258238
	public static bool TryGetFerryStatus(string ownerZone, out string currentZone, out FerryStatus status)
	{
		List<ValueTuple<string, FerryStatus>> list;
		if (!global::NexusServer.FerryEntries.TryGetValue(ownerZone, out list) || list.Count < 1)
		{
			currentZone = null;
			status = null;
			return false;
		}
		ValueTuple<string, FerryStatus> valueTuple = list[0];
		currentZone = valueTuple.Item1;
		status = valueTuple.Item2;
		return true;
	}

	// Token: 0x06006815 RID: 26645 RVA: 0x0025A080 File Offset: 0x00258280
	private static Task RetireFerry(string zone, NetworkableId entityId, long timestamp)
	{
		Request request = Facepunch.Pool.Get<Request>();
		request.ferryRetire = Facepunch.Pool.Get<FerryRetireRequest>();
		request.ferryRetire.entityId = entityId;
		request.ferryRetire.timestamp = timestamp;
		return global::NexusServer.ZoneRpc(zone, request, 30f);
	}

	// Token: 0x06006816 RID: 26646 RVA: 0x0025A0C4 File Offset: 0x002582C4
	private static Task UpdateFerrySchedule(string zone, NetworkableId entityId, long timestamp, List<string> schedule)
	{
		Request request = Facepunch.Pool.Get<Request>();
		request.ferryUpdateSchedule = Facepunch.Pool.Get<FerryUpdateScheduleRequest>();
		request.ferryUpdateSchedule.entityId = entityId;
		request.ferryUpdateSchedule.timestamp = timestamp;
		request.ferryUpdateSchedule.schedule = schedule.ShallowClonePooled<string>();
		return global::NexusServer.ZoneRpc(zone, request, 30f);
	}

	// Token: 0x06006817 RID: 26647 RVA: 0x0025A118 File Offset: 0x00258318
	private static bool TryParseFerrySchedule(string zone, string scheduleString, out List<string> entries)
	{
		string[] source;
		if (!global::NexusUtil.TryParseFerrySchedule(zone, scheduleString, out source))
		{
			entries = null;
			return false;
		}
		List<string> list = source.ToList<string>();
		foreach (string text in list)
		{
			if (global::NexusServer.FindZone(text) == null)
			{
				Debug.LogError(string.Concat(new string[]
				{
					"Ferry schedule for '",
					zone,
					"' lists an invalid zone '",
					text,
					"': ",
					scheduleString
				}));
				entries = null;
				return false;
			}
		}
		entries = list;
		return true;
	}

	// Token: 0x06006818 RID: 26648 RVA: 0x0025A1C4 File Offset: 0x002583C4
	private static void UpdateFerryStatuses(global::NexusRpcResult statusResponse)
	{
		foreach (KeyValuePair<string, List<ValueTuple<string, FerryStatus>>> keyValuePair in global::NexusServer.FerryEntries)
		{
			List<ValueTuple<string, FerryStatus>> value = keyValuePair.Value;
			foreach (ValueTuple<string, FerryStatus> valueTuple in value)
			{
				valueTuple.Item2.Dispose();
			}
			Facepunch.Pool.FreeUnmanaged<ValueTuple<string, FerryStatus>>(ref value);
		}
		global::NexusServer.FerryEntries.Clear();
		foreach (KeyValuePair<string, Response> keyValuePair2 in statusResponse.Responses)
		{
			FerryStatusResponse ferryStatus = keyValuePair2.Value.ferryStatus;
			if (((ferryStatus != null) ? ferryStatus.statuses : null) != null)
			{
				foreach (FerryStatus status in ferryStatus.statuses)
				{
					global::NexusServer.<UpdateFerryStatuses>g__AddFerryStatus|45_0(keyValuePair2.Key, status);
				}
			}
		}
		string zoneKey = global::NexusServer.ZoneKey;
		foreach (global::NexusFerry nexusFerry in global::NexusFerry.All)
		{
			global::NexusServer.<UpdateFerryStatuses>g__AddFerryStatus|45_0(zoneKey, nexusFerry.GetStatus());
		}
		foreach (List<ValueTuple<string, FerryStatus>> list in global::NexusServer.FerryEntries.Values)
		{
			if (list.Count > 1)
			{
				list.Sort(([TupleElementNames(new string[]
				{
					"Zone",
					"Status"
				})] ValueTuple<string, FerryStatus> a, [TupleElementNames(new string[]
				{
					"Zone",
					"Status"
				})] ValueTuple<string, FerryStatus> b) => a.Item2.timestamp.CompareTo(b.Item2.timestamp));
			}
		}
	}

	// Token: 0x06006819 RID: 26649 RVA: 0x0025A3D0 File Offset: 0x002585D0
	public static void UpdateIslands()
	{
		if (global::NexusServer.ZoneClient == null)
		{
			return;
		}
		Variable variable;
		float zoneContactRadius;
		if (global::NexusServer.ZoneClient.TryGetNexusVariable("map.contactRadius", out variable) && variable.Type == VariableType.String && float.TryParse(variable.GetAsString(), out zoneContactRadius))
		{
			global::NexusServer._zoneContactRadius = zoneContactRadius;
		}
		else
		{
			global::NexusServer._zoneContactRadius = ConVar.Nexus.defaultZoneContactRadius;
		}
		if (global::NexusServer._existingIslands == null)
		{
			global::NexusServer._existingIslands = new Dictionary<string, global::NexusIsland>();
		}
		HashSet<global::NexusIsland> hashSet = Facepunch.Pool.Get<HashSet<global::NexusIsland>>();
		hashSet.Clear();
		if (global::NexusServer._existingIslands.Count == 0)
		{
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::NexusIsland nexusIsland = baseNetworkable as global::NexusIsland;
				if (nexusIsland != null)
				{
					if (string.IsNullOrEmpty(nexusIsland.ZoneKey) || global::NexusServer._existingIslands.ContainsKey(nexusIsland.ZoneKey))
					{
						hashSet.Add(nexusIsland);
					}
					else
					{
						global::NexusServer._existingIslands.Add(nexusIsland.ZoneKey, nexusIsland);
					}
				}
			}
		}
		Dictionary<string, NexusZoneDetails> dictionary = Facepunch.Pool.Get<Dictionary<string, NexusZoneDetails>>();
		dictionary.Clear();
		foreach (NexusZoneDetails nexusZoneDetails in global::NexusServer.ZoneClient.Nexus.Zones)
		{
			global::ServerStatus serverStatus;
			if (global::NexusServer.TryGetZoneStatus(nexusZoneDetails.Key, out serverStatus) && serverStatus.IsOnline)
			{
				dictionary.Add(nexusZoneDetails.Key, nexusZoneDetails);
			}
		}
		foreach (KeyValuePair<string, NexusZoneDetails> keyValuePair in dictionary)
		{
			if (!(keyValuePair.Key == global::NexusServer.ZoneKey))
			{
				if (!global::NexusServer.IsCloseTo(keyValuePair.Value))
				{
					global::NexusIsland item;
					if (global::NexusServer._existingIslands.TryGetValue(keyValuePair.Key, out item))
					{
						hashSet.Add(item);
					}
				}
				else
				{
					ValueTuple<Vector3, Quaternion> valueTuple = global::NexusServer.CalculateIslandTransform(keyValuePair.Value);
					Vector3 item2 = valueTuple.Item1;
					Quaternion item3 = valueTuple.Item2;
					global::NexusIsland nexusIsland2;
					if (global::NexusServer._existingIslands.TryGetValue(keyValuePair.Key, out nexusIsland2) && nexusIsland2 != null)
					{
						nexusIsland2.transform.SetPositionAndRotation(item2, item3);
					}
					else
					{
						global::BaseEntity baseEntity = global::GameManager.server.CreateEntity("assets/content/nexus/island/nexusisland.prefab", item2, item3, true);
						global::NexusIsland nexusIsland3 = baseEntity as global::NexusIsland;
						if (nexusIsland3 == null)
						{
							baseEntity.Kill(global::BaseNetworkable.DestroyMode.None);
							Debug.LogError("Failed to spawn nexus island entity!");
							continue;
						}
						nexusIsland3.ZoneKey = keyValuePair.Key;
						nexusIsland3.Spawn();
						global::NexusServer._existingIslands[keyValuePair.Key] = nexusIsland3;
						nexusIsland2 = nexusIsland3;
					}
					global::ServerStatus serverStatus2;
					nexusIsland2.SetFlag(global::BaseEntity.Flags.Reserved1, global::NexusServer.TryGetZoneStatus(keyValuePair.Key, out serverStatus2) && serverStatus2.IsFull, false, true);
				}
			}
		}
		foreach (KeyValuePair<string, global::NexusIsland> keyValuePair2 in global::NexusServer._existingIslands)
		{
			if (!dictionary.ContainsKey(keyValuePair2.Key))
			{
				hashSet.Add(keyValuePair2.Value);
			}
		}
		foreach (global::NexusIsland nexusIsland4 in hashSet)
		{
			if (nexusIsland4 != null)
			{
				if (nexusIsland4.ZoneKey != null)
				{
					global::NexusServer._existingIslands.Remove(nexusIsland4.ZoneKey);
				}
				nexusIsland4.Kill(global::BaseNetworkable.DestroyMode.None);
			}
		}
		hashSet.Clear();
		Facepunch.Pool.FreeUnmanaged<global::NexusIsland>(ref hashSet);
		dictionary.Clear();
		Facepunch.Pool.FreeUnmanaged<string, NexusZoneDetails>(ref dictionary);
	}

	// Token: 0x0600681A RID: 26650 RVA: 0x0025A7BC File Offset: 0x002589BC
	public static bool TryGetIsland(string zoneKey, out global::NexusIsland island)
	{
		if (global::NexusServer._existingIslands == null)
		{
			island = null;
			return false;
		}
		return global::NexusServer._existingIslands.TryGetValue(zoneKey, out island) && island != null;
	}

	// Token: 0x0600681B RID: 26651 RVA: 0x0025A7E4 File Offset: 0x002589E4
	public static bool TryGetIslandPosition(string zoneKey, out Vector3 position)
	{
		NexusZoneDetails nexusZoneDetails = global::NexusServer.Zones.FindWith((NexusZoneDetails z) => z.Key, zoneKey, StringComparer.InvariantCultureIgnoreCase);
		if (nexusZoneDetails == null)
		{
			position = Vector3.zero;
			return false;
		}
		ValueTuple<Vector3, Quaternion> valueTuple = global::NexusServer.CalculateIslandTransform(nexusZoneDetails);
		position = valueTuple.Item1;
		return true;
	}

	// Token: 0x0600681C RID: 26652 RVA: 0x0025A848 File Offset: 0x00258A48
	private static ValueTuple<Vector3, Quaternion> CalculateIslandTransform(NexusZoneDetails otherZone)
	{
		Bounds worldBounds = global::NexusServer.GetWorldBounds();
		float d = Mathf.Max(worldBounds.extents.x, worldBounds.extents.z) * 1.5f;
		float y = Vector2Ex.AngleFromTo(global::NexusServer.ZoneClient.Zone.Position(), otherZone.Position());
		Vector3 point = global::TerrainMeta.Center + Quaternion.Euler(0f, y, 0f) * Vector3.right * d;
		Vector3 vector = worldBounds.ClosestPoint(point).WithY(global::TerrainMeta.Center.y);
		Quaternion item = Quaternion.LookRotation((global::TerrainMeta.Center - vector).normalized);
		return new ValueTuple<Vector3, Quaternion>(vector.WithY(global::WaterSystem.OceanLevel), item);
	}

	// Token: 0x0600681D RID: 26653 RVA: 0x0025A910 File Offset: 0x00258B10
	public static Bounds GetWorldBounds()
	{
		Vector3 vector = (SingletonComponent<global::ValidBounds>.Instance != null) ? SingletonComponent<global::ValidBounds>.Instance.worldBounds.extents : (Vector3.one * float.MaxValue);
		vector.x = Mathf.Min(vector.x, global::World.Size * 1.5f);
		vector.y = 0.01f;
		vector.z = Mathf.Min(vector.z, global::World.Size * 1.5f);
		vector.x = Mathf.Min(global::World.Size * ConVar.Nexus.islandSpawnDistance, vector.x * 0.9f);
		vector.z = Mathf.Min(global::World.Size * ConVar.Nexus.islandSpawnDistance, vector.z * 0.9f);
		return new Bounds(Vector3.zero, vector * 2f);
	}

	// Token: 0x0600681E RID: 26654 RVA: 0x0025A9F4 File Offset: 0x00258BF4
	private static bool IsCloseTo(NexusZoneDetails otherZone)
	{
		return Vector2.Distance(global::NexusServer.ZoneClient.Zone.Position(), otherZone.Position()) <= global::NexusServer._zoneContactRadius;
	}

	// Token: 0x1700082C RID: 2092
	// (get) Token: 0x0600681F RID: 26655 RVA: 0x0025AA1C File Offset: 0x00258C1C
	public static bool NeedsJournalFlush
	{
		get
		{
			return global::NexusServer.Started && global::NexusServer._database.OldestJournal != null && (DateTimeOffset.UtcNow - global::NexusServer._database.OldestJournal.Value).TotalSeconds >= (double)ConVar.Nexus.transferFlushTime;
		}
	}

	// Token: 0x06006820 RID: 26656 RVA: 0x0025AA78 File Offset: 0x00258C78
	private static void ReadIncomingMessages()
	{
		NexusMessage nexusMessage;
		while (global::NexusServer.ZoneClient.TryReceiveMessage(out nexusMessage))
		{
			if (!nexusMessage.IsBinary)
			{
				Debug.LogWarning("Received a nexus message that's not binary, ignoring");
				global::NexusServer.ZoneClient.AcknowledgeMessage(nexusMessage);
			}
			else
			{
				byte[] asBinary;
				Packet packet;
				try
				{
					asBinary = nexusMessage.AsBinary;
					packet = global::NexusServer.ReadPacket(asBinary);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					global::NexusServer.ZoneClient.AcknowledgeMessage(nexusMessage);
					continue;
				}
				bool flag = !global::NexusServer.RequiresJournaling(packet) || global::NexusServer._database.SeenJournaled(nexusMessage.Id, asBinary);
				global::NexusServer.ZoneClient.AcknowledgeMessage(nexusMessage);
				if (!flag)
				{
					Debug.LogWarning("Already saw this nexus message, ignoring");
					packet.Dispose();
				}
				else
				{
					global::NexusServer.HandleMessage(nexusMessage.Id, packet);
				}
			}
		}
	}

	// Token: 0x06006821 RID: 26657 RVA: 0x0025AB44 File Offset: 0x00258D44
	public static void RestoreUnsavedState()
	{
		if (!global::NexusServer.Started)
		{
			return;
		}
		global::NexusServer.ReplayJournaledMessages();
		global::NexusServer.DeleteTransferredEntities();
		ConsoleSystem.Run(ConsoleSystem.Option.Server, "server.save", Array.Empty<object>());
	}

	// Token: 0x06006822 RID: 26658 RVA: 0x0025AB70 File Offset: 0x00258D70
	private static void ReplayJournaledMessages()
	{
		List<ValueTuple<Guid, long, byte[]>> list = global::NexusServer._database.ReadJournal();
		if (list.Count == 0)
		{
			Debug.Log("No messages found in the nexus message journal");
			return;
		}
		Debug.Log(string.Format("Replaying {0} nexus messages from the journal", list.Count));
		foreach (ValueTuple<Guid, long, byte[]> valueTuple in list)
		{
			Guid item = valueTuple.Item1;
			long item2 = valueTuple.Item2;
			byte[] item3 = valueTuple.Item3;
			try
			{
				Debug.Log(string.Format("Replaying message ID {0}, received {1:R}", item, DateTimeOffset.FromUnixTimeSeconds(item2)));
				Packet packet = global::NexusServer.ReadPacket(item3);
				global::NexusServer.HandleMessage(item, packet);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		Debug.Log(string.Format("Finished replaying {0} nexus messages from the journal", list.Count));
	}

	// Token: 0x06006823 RID: 26659 RVA: 0x0025AC68 File Offset: 0x00258E68
	private static void DeleteTransferredEntities()
	{
		List<NetworkableId> list = global::NexusServer._database.ReadTransferred();
		if (list.Count == 0)
		{
			Debug.Log("No entities found in the transferred list");
			return;
		}
		foreach (NetworkableId uid in list)
		{
			try
			{
				global::BaseNetworkable baseNetworkable = global::BaseNetworkable.serverEntities.Find(uid);
				if (!(baseNetworkable == null))
				{
					Debug.Log(string.Format("Found {0}, killing it because it was transferred away", baseNetworkable));
					baseNetworkable.Kill(global::BaseNetworkable.DestroyMode.None);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
		Debug.Log(string.Format("Finished making sure {0} entities do not exist", list.Count));
	}

	// Token: 0x06006824 RID: 26660 RVA: 0x0025AD2C File Offset: 0x00258F2C
	private static bool RequiresJournaling(Packet packet)
	{
		return packet.request != null && packet.request.isFireAndForget && packet.request.transfer != null;
	}

	// Token: 0x06006825 RID: 26661 RVA: 0x0025AD54 File Offset: 0x00258F54
	public static void UploadMapImage(bool force = false)
	{
		global::NexusServer.<UploadMapImage>d__62 <UploadMapImage>d__;
		<UploadMapImage>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<UploadMapImage>d__.force = force;
		<UploadMapImage>d__.<>1__state = -1;
		<UploadMapImage>d__.<>t__builder.Start<global::NexusServer.<UploadMapImage>d__62>(ref <UploadMapImage>d__);
	}

	// Token: 0x06006826 RID: 26662 RVA: 0x0025AD8C File Offset: 0x00258F8C
	private static void HandleMessage(Uuid id, Packet packet)
	{
		try
		{
			if (packet.protocol != 281U)
			{
				Debug.LogWarning("Received a nexus message with wrong protocol, ignoring");
			}
			else
			{
				NexusZoneDetails nexusZoneDetails = global::NexusServer.ZoneClient.Nexus.Zones.FindWith((NexusZoneDetails z) => z.Id, packet.sourceZone, null);
				if (nexusZoneDetails == null)
				{
					Debug.LogWarning(string.Format("Received a nexus message from unknown zone ID {0}, ignoring", packet.sourceZone));
				}
				else if (packet.request != null)
				{
					global::NexusServer.HandleRpcInvocation(nexusZoneDetails, id, packet.request);
				}
				else if (packet.response != null)
				{
					global::NexusServer.HandleRpcResponse(nexusZoneDetails, id, packet.response);
				}
				else
				{
					Debug.LogWarning("Received a nexus message without the request or request sections set, ignoring");
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		finally
		{
			if (packet != null)
			{
				packet.Dispose();
			}
		}
	}

	// Token: 0x06006827 RID: 26663 RVA: 0x0025AE78 File Offset: 0x00259078
	private static Packet ReadPacket(byte[] data)
	{
		return Packet.Deserialize(data);
	}

	// Token: 0x06006828 RID: 26664 RVA: 0x0025AE80 File Offset: 0x00259080
	private static Task SendRequestImpl(Uuid id, Request request, string toZoneKey, int? ttl = null)
	{
		Packet packet = Facepunch.Pool.Get<Packet>();
		packet.protocol = 281U;
		packet.sourceZone = global::NexusServer.ZoneClient.Zone.ZoneId;
		packet.request = request;
		return global::NexusServer.SendPacket(id, packet, toZoneKey, ttl);
	}

	// Token: 0x06006829 RID: 26665 RVA: 0x0025AEC4 File Offset: 0x002590C4
	private static void SendResponseImpl(Response response, string toZoneKey, int? ttl = null)
	{
		global::NexusServer.<SendResponseImpl>d__66 <SendResponseImpl>d__;
		<SendResponseImpl>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<SendResponseImpl>d__.response = response;
		<SendResponseImpl>d__.toZoneKey = toZoneKey;
		<SendResponseImpl>d__.ttl = ttl;
		<SendResponseImpl>d__.<>1__state = -1;
		<SendResponseImpl>d__.<>t__builder.Start<global::NexusServer.<SendResponseImpl>d__66>(ref <SendResponseImpl>d__);
	}

	// Token: 0x0600682A RID: 26666 RVA: 0x0025AF0C File Offset: 0x0025910C
	private static Task SendPacket(Uuid id, Packet packet, string toZoneKey, int? ttl = null)
	{
		global::NexusServer.WriterStream.SetLength(0L);
		global::NexusServer.WriterStream.Position = 0L;
		packet.WriteToStream(global::NexusServer.WriterStream, false, 2097152);
		Memory<byte> message = new Memory<byte>(global::NexusServer.WriterStream.GetBuffer(), 0, (int)global::NexusServer.WriterStream.Length);
		packet.Dispose();
		return global::NexusServer.ZoneClient.SendMessage(toZoneKey, id, message, ttl);
	}

	// Token: 0x0600682B RID: 26667 RVA: 0x0025AF74 File Offset: 0x00259174
	public static bool IsOnline(ulong userId)
	{
		global::NexusServer.RebuildPlayerManifestIfDirty();
		return global::NexusServer.PlayerManifest.Contains(userId) || global::ServerPlayers.IsOnline(userId);
	}

	// Token: 0x0600682C RID: 26668 RVA: 0x0025AF90 File Offset: 0x00259190
	public static void AddZonePlayerManifest(string zoneKey, List<ulong> userIds)
	{
		global::NexusServer.ZonePlayerManifest zonePlayerManifest;
		if (global::NexusServer.ZonePlayerManifests.TryGetValue(zoneKey, out zonePlayerManifest))
		{
			if (zonePlayerManifest.UserIds != null)
			{
				Facepunch.Pool.FreeUnmanaged<ulong>(ref zonePlayerManifest.UserIds);
			}
			global::NexusServer.ZonePlayerManifests.Remove(zoneKey);
		}
		global::NexusServer.ZonePlayerManifests.Add(zoneKey, new global::NexusServer.ZonePlayerManifest
		{
			Received = 0f,
			UserIds = userIds.ShallowClonePooled<ulong>()
		});
	}

	// Token: 0x0600682D RID: 26669 RVA: 0x0025B000 File Offset: 0x00259200
	private static void UpdatePlayerManifest()
	{
		if (global::NexusServer._lastPlayerManifestBroadcast >= ConVar.Nexus.playerManifestInterval)
		{
			global::NexusServer._lastPlayerManifestBroadcast = 0f;
			global::NexusServer.BroadcastPlayerManifest();
		}
		if (global::NexusServer._lastPlayerManifestRebuild > ConVar.Nexus.playerManifestInterval)
		{
			global::NexusServer._playerManifestDirty = true;
		}
		global::NexusServer.RebuildPlayerManifestIfDirty();
	}

	// Token: 0x0600682E RID: 26670 RVA: 0x0025B050 File Offset: 0x00259250
	private static void BroadcastPlayerManifest()
	{
		global::NexusServer.<BroadcastPlayerManifest>d__77 <BroadcastPlayerManifest>d__;
		<BroadcastPlayerManifest>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<BroadcastPlayerManifest>d__.<>1__state = -1;
		<BroadcastPlayerManifest>d__.<>t__builder.Start<global::NexusServer.<BroadcastPlayerManifest>d__77>(ref <BroadcastPlayerManifest>d__);
	}

	// Token: 0x0600682F RID: 26671 RVA: 0x0025B080 File Offset: 0x00259280
	private static void RebuildPlayerManifestIfDirty()
	{
		if (!global::NexusServer._playerManifestDirty)
		{
			return;
		}
		global::NexusServer._playerManifestDirty = false;
		global::NexusServer._lastPlayerManifestRebuild = 0f;
		global::NexusServer.RemoveInvalidPlayerManifests();
		global::NexusServer.PlayerManifest.Clear();
		foreach (global::NexusServer.ZonePlayerManifest zonePlayerManifest in global::NexusServer.ZonePlayerManifests.Values)
		{
			foreach (ulong item in zonePlayerManifest.UserIds)
			{
				global::NexusServer.PlayerManifest.Add(item);
			}
		}
	}

	// Token: 0x06006830 RID: 26672 RVA: 0x0025B144 File Offset: 0x00259344
	private static void RemoveInvalidPlayerManifests()
	{
		List<string> list = Facepunch.Pool.Get<List<string>>();
		foreach (KeyValuePair<string, global::NexusServer.ZonePlayerManifest> keyValuePair in global::NexusServer.ZonePlayerManifests)
		{
			if (global::NexusServer.FindZone(keyValuePair.Key) == null || keyValuePair.Value.Received > ConVar.Nexus.playerManifestInterval * 3f)
			{
				list.Add(keyValuePair.Key);
			}
		}
		foreach (string key in list)
		{
			global::NexusServer.ZonePlayerManifest zonePlayerManifest;
			if (global::NexusServer.ZonePlayerManifests.TryGetValue(key, out zonePlayerManifest))
			{
				global::NexusServer.ZonePlayerManifests.Remove(key);
				if (zonePlayerManifest.UserIds != null)
				{
					Facepunch.Pool.FreeUnmanaged<ulong>(ref zonePlayerManifest.UserIds);
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<string>(ref list);
	}

	// Token: 0x1700082D RID: 2093
	// (get) Token: 0x06006831 RID: 26673 RVA: 0x0025B240 File Offset: 0x00259440
	private static int RpcResponseTtl
	{
		get
		{
			return ConVar.Nexus.messageLockDuration * 4;
		}
	}

	// Token: 0x06006832 RID: 26674 RVA: 0x0025B24C File Offset: 0x0025944C
	public static Task<Response> ZoneRpc(string zone, Request request, float timeoutAfter = 30f)
	{
		global::NexusServer.<ZoneRpc>d__85 <ZoneRpc>d__;
		<ZoneRpc>d__.<>t__builder = AsyncTaskMethodBuilder<Response>.Create();
		<ZoneRpc>d__.zone = zone;
		<ZoneRpc>d__.request = request;
		<ZoneRpc>d__.timeoutAfter = timeoutAfter;
		<ZoneRpc>d__.<>1__state = -1;
		<ZoneRpc>d__.<>t__builder.Start<global::NexusServer.<ZoneRpc>d__85>(ref <ZoneRpc>d__);
		return <ZoneRpc>d__.<>t__builder.Task;
	}

	// Token: 0x06006833 RID: 26675 RVA: 0x0025B2A0 File Offset: 0x002594A0
	public static Task<global::NexusRpcResult> BroadcastRpc(Request request, float timeoutAfter = 30f)
	{
		return global::NexusServer.CallRpcImpl(null, request, timeoutAfter, false);
	}

	// Token: 0x06006834 RID: 26676 RVA: 0x0025B2AC File Offset: 0x002594AC
	private static Task<global::NexusRpcResult> CallRpcImpl(string zone, Request request, float timeoutAfter, bool throwOnTimeout)
	{
		global::NexusServer.<CallRpcImpl>d__87 <CallRpcImpl>d__;
		<CallRpcImpl>d__.<>t__builder = AsyncTaskMethodBuilder<global::NexusRpcResult>.Create();
		<CallRpcImpl>d__.zone = zone;
		<CallRpcImpl>d__.request = request;
		<CallRpcImpl>d__.timeoutAfter = timeoutAfter;
		<CallRpcImpl>d__.throwOnTimeout = throwOnTimeout;
		<CallRpcImpl>d__.<>1__state = -1;
		<CallRpcImpl>d__.<>t__builder.Start<global::NexusServer.<CallRpcImpl>d__87>(ref <CallRpcImpl>d__);
		return <CallRpcImpl>d__.<>t__builder.Task;
	}

	// Token: 0x06006835 RID: 26677 RVA: 0x0025B308 File Offset: 0x00259508
	private static void HandleRpcInvocation(NexusZoneDetails from, Uuid id, Request request)
	{
		Response response = global::NexusServer.HandleRpcInvocationImpl(from, id, request);
		if (response != null)
		{
			global::NexusServer.SendResponseImpl(response, from.Key, new int?(global::NexusServer.RpcResponseTtl));
		}
	}

	// Token: 0x06006836 RID: 26678 RVA: 0x0025B338 File Offset: 0x00259538
	private static Response HandleRpcInvocationImpl(NexusZoneDetails from, Uuid id, Request request)
	{
		Response result;
		if (!global::NexusServer.Handle<TransferRequest, Rust.Nexus.Handlers.TransferHandler>(request.transfer, from, id, request, out result) && !global::NexusServer.Handle<PingRequest, Rust.Nexus.Handlers.PingHandler>(request.ping, from, id, request, out result) && !global::NexusServer.Handle<SpawnOptionsRequest, Rust.Nexus.Handlers.SpawnOptionsHandler>(request.spawnOptions, from, id, request, out result) && !global::NexusServer.Handle<SleepingBagRespawnRequest, Rust.Nexus.Handlers.RespawnAtBagHandler>(request.respawnAtBag, from, id, request, out result) && !global::NexusServer.Handle<SleepingBagDestroyRequest, Rust.Nexus.Handlers.DestroyBagHandler>(request.destroyBag, from, id, request, out result) && !global::NexusServer.Handle<FerryStatusRequest, Rust.Nexus.Handlers.FerryStatusHandler>(request.ferryStatus, from, id, request, out result) && !global::NexusServer.Handle<FerryRetireRequest, Rust.Nexus.Handlers.FerryRetireHandler>(request.ferryRetire, from, id, request, out result) && !global::NexusServer.Handle<FerryUpdateScheduleRequest, Rust.Nexus.Handlers.FerryUpdateScheduleHandler>(request.ferryUpdateSchedule, from, id, request, out result) && !global::NexusServer.Handle<ClanChatBatchRequest, Rust.Nexus.Handlers.ClanChatBatchHandler>(request.clanChatBatch, from, id, request, out result) && !global::NexusServer.Handle<PlayerManifestRequest, Rust.Nexus.Handlers.PlayerManifestHandler>(request.playerManifest, from, id, request, out result))
		{
			Debug.LogError("Received a nexus RPC invocation with a missing or unsupported request, ignoring");
			return null;
		}
		return result;
	}

	// Token: 0x06006837 RID: 26679 RVA: 0x0025B410 File Offset: 0x00259610
	private static bool Handle<TProto, THandler>(TProto proto, NexusZoneDetails from, Uuid id, Request request, out Response response) where TProto : class where THandler : Rust.Nexus.Handlers.BaseNexusRequestHandler<TProto>, new()
	{
		if (proto == null)
		{
			response = null;
			return false;
		}
		THandler thandler = Facepunch.Pool.Get<THandler>();
		thandler.Initialize(from, id, request.isFireAndForget, proto);
		thandler.Execute();
		response = thandler.Response;
		Facepunch.Pool.Free<THandler>(ref thandler);
		return true;
	}

	// Token: 0x06006838 RID: 26680 RVA: 0x0025B468 File Offset: 0x00259668
	private static void HandleRpcResponse(NexusZoneDetails from, Uuid id, Response response)
	{
		global::NexusServer.PendingCall pendingCall;
		if (!global::NexusServer.PendingCalls.TryGetValue(response.id, out pendingCall))
		{
			Debug.LogWarning("Received an unexpected nexus RPC response (likely timed out), ignoring");
			return;
		}
		if (!pendingCall.Result.Responses.ContainsKey(from.Key))
		{
			pendingCall.Result.Responses.Add(from.Key, response.Copy());
		}
		int num;
		if (!pendingCall.IsBroadcast)
		{
			num = 1;
		}
		else
		{
			NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
			int? num2;
			if (zoneClient == null)
			{
				num2 = null;
			}
			else
			{
				NexusDetails nexus = zoneClient.Nexus;
				if (nexus == null)
				{
					num2 = null;
				}
				else
				{
					List<NexusZoneDetails> zones = nexus.Zones;
					num2 = ((zones != null) ? new int?(zones.Count) : null);
				}
			}
			int? num3 = num2;
			num = num3.GetValueOrDefault() - 1;
		}
		int num4 = num;
		if (pendingCall.Result.Responses.Count >= num4)
		{
			global::NexusServer.PendingCalls.Remove(id);
			pendingCall.Completion.TrySetResult(true);
		}
	}

	// Token: 0x06006839 RID: 26681 RVA: 0x0025B550 File Offset: 0x00259750
	private static void CheckForRpcTimeouts()
	{
		if (global::NexusServer._sinceLastRpcTimeoutCheck < 1f)
		{
			return;
		}
		global::NexusServer._sinceLastRpcTimeoutCheck = 0f;
		List<ValueTuple<Uuid, global::NexusServer.PendingCall>> list = Facepunch.Pool.Get<List<ValueTuple<Uuid, global::NexusServer.PendingCall>>>();
		foreach (KeyValuePair<Uuid, global::NexusServer.PendingCall> keyValuePair in global::NexusServer.PendingCalls)
		{
			Uuid key = keyValuePair.Key;
			global::NexusServer.PendingCall value = keyValuePair.Value;
			if (value.TimeUntilTimeout <= 0f)
			{
				list.Add(new ValueTuple<Uuid, global::NexusServer.PendingCall>(key, value));
			}
		}
		foreach (ValueTuple<Uuid, global::NexusServer.PendingCall> valueTuple in list)
		{
			Uuid item = valueTuple.Item1;
			ref global::NexusServer.PendingCall item2 = valueTuple.Item2;
			global::NexusServer.PendingCalls.Remove(item);
			item2.Completion.TrySetResult(false);
		}
		Facepunch.Pool.FreeUnmanaged<ValueTuple<Uuid, global::NexusServer.PendingCall>>(ref list);
	}

	// Token: 0x0600683A RID: 26682 RVA: 0x0025B658 File Offset: 0x00259858
	private static void RefreshZoneStatus()
	{
		if (global::NexusServer._isRefreshingZoneStatus || global::NexusServer._lastZoneStatusRefresh < ConVar.Nexus.pingInterval)
		{
			return;
		}
		global::NexusServer.<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0();
	}

	// Token: 0x0600683B RID: 26683 RVA: 0x0025B678 File Offset: 0x00259878
	public static bool TryGetZoneStatus(string zone, out global::ServerStatus status)
	{
		if (!global::NexusServer.Started)
		{
			status = default(global::ServerStatus);
			return false;
		}
		if (string.Equals(zone, global::NexusServer.ZoneKey, StringComparison.InvariantCultureIgnoreCase))
		{
			status = new global::ServerStatus
			{
				IsOnline = true,
				LastSeen = 0f,
				Players = global::BasePlayer.activePlayerList.Count,
				MaxPlayers = ConVar.Server.maxplayers,
				QueuedPlayers = SingletonComponent<global::ServerMgr>.Instance.connectionQueue.Queued
			};
			return true;
		}
		return global::NexusServer.ZoneStatuses.TryGetValue(zone, out status);
	}

	// Token: 0x0600683C RID: 26684 RVA: 0x0025B70C File Offset: 0x0025990C
	private static void OnZoneStatusesRefreshed()
	{
		global::NexusServer.UpdateIslands();
		global::NexusServer.UpdateFerries();
	}

	// Token: 0x1700082E RID: 2094
	// (get) Token: 0x0600683D RID: 26685 RVA: 0x0025B718 File Offset: 0x00259918
	public static bool NeedTransferFlush
	{
		get
		{
			return global::NexusServer.Started && global::NexusServer._lastUnsavedTransfer != null && (DateTimeOffset.UtcNow - global::NexusServer._lastUnsavedTransfer.Value).TotalSeconds >= (double)ConVar.Nexus.transferFlushTime;
		}
	}

	// Token: 0x0600683E RID: 26686 RVA: 0x0025B764 File Offset: 0x00259964
	public static Task TransferEntity(global::BaseEntity entity, string toZoneKey, string method, bool includeFerry = true)
	{
		global::NexusServer.<TransferEntity>d__102 <TransferEntity>d__;
		<TransferEntity>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<TransferEntity>d__.entity = entity;
		<TransferEntity>d__.toZoneKey = toZoneKey;
		<TransferEntity>d__.method = method;
		<TransferEntity>d__.includeFerry = includeFerry;
		<TransferEntity>d__.<>1__state = -1;
		<TransferEntity>d__.<>t__builder.Start<global::NexusServer.<TransferEntity>d__102>(ref <TransferEntity>d__);
		return <TransferEntity>d__.<>t__builder.Task;
	}

	// Token: 0x0600683F RID: 26687 RVA: 0x0025B7C0 File Offset: 0x002599C0
	public static Task TransferEntityImpl(global::BaseEntity rootEntity, string toZoneKey, string method, string from, string to)
	{
		global::NexusServer.<TransferEntityImpl>d__103 <TransferEntityImpl>d__;
		<TransferEntityImpl>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<TransferEntityImpl>d__.rootEntity = rootEntity;
		<TransferEntityImpl>d__.toZoneKey = toZoneKey;
		<TransferEntityImpl>d__.method = method;
		<TransferEntityImpl>d__.from = from;
		<TransferEntityImpl>d__.to = to;
		<TransferEntityImpl>d__.<>1__state = -1;
		<TransferEntityImpl>d__.<>t__builder.Start<global::NexusServer.<TransferEntityImpl>d__103>(ref <TransferEntityImpl>d__);
		return <TransferEntityImpl>d__.<>t__builder.Task;
	}

	// Token: 0x06006840 RID: 26688 RVA: 0x0025B824 File Offset: 0x00259A24
	private static void UnparentUnknown(global::BaseEntity entity, HashSet<NetworkableId> knownEntityIds)
	{
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		foreach (global::BaseEntity baseEntity in entity.children)
		{
			if (knownEntityIds.Contains(baseEntity.net.ID))
			{
				global::NexusServer.UnparentUnknown(baseEntity, knownEntityIds);
			}
			else
			{
				list.Add(baseEntity);
			}
		}
		foreach (global::BaseEntity baseEntity2 in list)
		{
			Debug.Log(string.Format("Unparenting {0}", entity), entity);
			baseEntity2.SetParent(null, true, true);
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x06006841 RID: 26689 RVA: 0x0025B8F0 File Offset: 0x00259AF0
	public static void BuildTransferRequest(global::BaseEntity rootEntity, string method, string from, string to, out Request request, out List<global::BaseNetworkable> networkables, out List<global::BasePlayer> players, out List<string> playerIds)
	{
		global::NexusServer.<>c__DisplayClass105_0 CS$<>8__locals1 = new global::NexusServer.<>c__DisplayClass105_0();
		CS$<>8__locals1.rootEntity = rootEntity;
		global::NexusServer.<>c__DisplayClass105_0 CS$<>8__locals2 = CS$<>8__locals1;
		List<global::BaseNetworkable> entitiesList;
		networkables = (entitiesList = Facepunch.Pool.Get<List<global::BaseNetworkable>>());
		CS$<>8__locals2.entitiesList = entitiesList;
		global::NexusServer.<>c__DisplayClass105_0 CS$<>8__locals3 = CS$<>8__locals1;
		List<global::BasePlayer> playerList;
		players = (playerList = Facepunch.Pool.Get<List<global::BasePlayer>>());
		CS$<>8__locals3.playerList = playerList;
		global::NexusServer.<>c__DisplayClass105_0 CS$<>8__locals4 = CS$<>8__locals1;
		List<string> playerIdsList;
		playerIds = (playerIdsList = Facepunch.Pool.Get<List<string>>());
		CS$<>8__locals4.playerIdsList = playerIdsList;
		request = Facepunch.Pool.Get<Request>();
		request.isFireAndForget = true;
		request.transfer = Facepunch.Pool.Get<TransferRequest>();
		request.transfer.method = method;
		request.transfer.from = from;
		request.transfer.to = to;
		CS$<>8__locals1.serializedEntities = (request.transfer.entities = Facepunch.Pool.Get<List<ProtoBuf.Entity>>());
		CS$<>8__locals1.secondaryData = (request.transfer.secondaryData = Facepunch.Pool.Get<List<PlayerSecondaryData>>());
		CS$<>8__locals1.pendingEntities = Facepunch.Pool.Get<Queue<global::BaseNetworkable>>();
		CS$<>8__locals1.pendingEntities.Clear();
		CS$<>8__locals1.seenEntityIds = Facepunch.Pool.Get<HashSet<NetworkableId>>();
		CS$<>8__locals1.seenEntityIds.Clear();
		CS$<>8__locals1.pendingEntities.Enqueue(CS$<>8__locals1.rootEntity);
		CS$<>8__locals1.seenEntityIds.Add(CS$<>8__locals1.rootEntity.net.ID);
		while (CS$<>8__locals1.pendingEntities.Count > 0)
		{
			global::BaseNetworkable baseNetworkable = CS$<>8__locals1.pendingEntities.Dequeue();
			ProtoBuf.Entity entity = null;
			if (global::NexusServer.CanTransferEntity(baseNetworkable))
			{
				entity = CS$<>8__locals1.<BuildTransferRequest>g__AddEntity|1(baseNetworkable);
			}
			foreach (global::BaseEntity baseEntity in baseNetworkable.children)
			{
				if (baseEntity != null && CS$<>8__locals1.seenEntityIds.Add(baseEntity.net.ID))
				{
					CS$<>8__locals1.pendingEntities.Enqueue(baseEntity);
				}
			}
			global::BaseMountable baseMountable = baseNetworkable as global::BaseMountable;
			if (baseMountable != null)
			{
				global::BasePlayer mounted = baseMountable.GetMounted();
				if (mounted != null && CS$<>8__locals1.seenEntityIds.Add(mounted.net.ID))
				{
					CS$<>8__locals1.pendingEntities.Enqueue(mounted);
				}
			}
			if (entity != null)
			{
				entity.InspectUids(new UidInspector<ulong>(CS$<>8__locals1.<BuildTransferRequest>g__ScanForAdditionalEntities|0));
			}
		}
		CS$<>8__locals1.seenEntityIds.Clear();
		Facepunch.Pool.FreeUnmanaged<NetworkableId>(ref CS$<>8__locals1.seenEntityIds);
		CS$<>8__locals1.pendingEntities.Clear();
		Facepunch.Pool.FreeUnmanaged<global::BaseNetworkable>(ref CS$<>8__locals1.pendingEntities);
	}

	// Token: 0x06006842 RID: 26690 RVA: 0x0025BB4C File Offset: 0x00259D4C
	private static bool CanTransferEntity(global::BaseNetworkable networkable)
	{
		if (networkable == null)
		{
			return false;
		}
		global::BaseEntity baseEntity = networkable as global::BaseEntity;
		if (baseEntity != null && !baseEntity.enableSaving)
		{
			return false;
		}
		global::BasePlayer basePlayer = networkable as global::BasePlayer;
		return basePlayer == null || basePlayer.IsAlive();
	}

	// Token: 0x06006843 RID: 26691 RVA: 0x0025BB90 File Offset: 0x00259D90
	public static global::BaseEntity FindRootEntity(global::BaseEntity startEntity, bool includeFerry)
	{
		global::BaseEntity baseEntity = startEntity;
		global::BaseEntity baseEntity2;
		while (global::NexusServer.<FindRootEntity>g__TryGetParent|107_0(baseEntity, out baseEntity2) && (includeFerry || !(baseEntity2 is global::NexusFerry)))
		{
			baseEntity = baseEntity2;
		}
		return baseEntity;
	}

	// Token: 0x06006844 RID: 26692 RVA: 0x0025BBBC File Offset: 0x00259DBC
	private static string GetWorldConfigString()
	{
		List<string> stack = Facepunch.Pool.Get<List<string>>();
		JObject worldConfigImpl = global::NexusServer.GetWorldConfigImpl(global::NexusServer.ZoneKey, stack);
		Facepunch.Pool.FreeUnmanaged<string>(ref stack);
		if (worldConfigImpl == null)
		{
			return null;
		}
		return worldConfigImpl.ToString(Formatting.None, Array.Empty<JsonConverter>());
	}

	// Token: 0x06006845 RID: 26693 RVA: 0x0025BBF4 File Offset: 0x00259DF4
	private static JObject GetWorldConfigImpl(string zoneKey, List<string> stack)
	{
		if (stack.Count > 20)
		{
			throw new Exception("Cannot load world config from nexus - there is a cyclic dependency between zones (" + string.Join(" -> ", stack) + ")");
		}
		bool required = stack.Count > 0;
		JObject jobject;
		string str;
		if (!global::NexusServer.TryGetWorldConfigObject(zoneKey, required, out jobject, out str))
		{
			throw new Exception(str + " (" + string.Join(" -> ", stack) + ")");
		}
		JToken jtoken;
		if (!jobject.TryGetValue("$copyFrom", out jtoken))
		{
			return jobject;
		}
		if (jtoken.Type != JTokenType.String)
		{
			throw new Exception("Cannot get world config from nexus - zone '" + zoneKey + "' has a $copyFrom, but its value is not a string");
		}
		stack.Add(zoneKey);
		JObject jobject2 = global::NexusServer.MergeInto(global::NexusServer.GetWorldConfigImpl(jtoken.ToObject<string>(), stack), jobject);
		jobject2.Remove("$copyFrom");
		return jobject2;
	}

	// Token: 0x06006846 RID: 26694 RVA: 0x0025BCB8 File Offset: 0x00259EB8
	private static bool TryGetWorldConfigObject(string zoneKey, bool required, out JObject cfg, out string error)
	{
		cfg = null;
		NexusZoneClient zoneClient = global::NexusServer.ZoneClient;
		bool flag;
		if (zoneClient == null)
		{
			flag = (null != null);
		}
		else
		{
			NexusDetails nexus = zoneClient.Nexus;
			flag = (((nexus != null) ? nexus.Zones : null) != null);
		}
		if (!flag)
		{
			error = "Cannot get world config from nexus - nexus server isn't started";
			return false;
		}
		NexusZoneDetails nexusZoneDetails = global::NexusServer.FindZone(zoneKey);
		if (nexusZoneDetails == null)
		{
			error = "Cannot get world config for nexus zone '" + zoneKey + "' - zone was not found";
			return false;
		}
		VariableData variableData;
		if (!nexusZoneDetails.Variables.TryGetValue("world.cfg", out variableData))
		{
			if (required)
			{
				error = "Cannot get world config for nexus zone '" + zoneKey + "' - world.cfg variable not found but is required by another zone";
				return false;
			}
			cfg = new JObject();
			error = null;
			return true;
		}
		else
		{
			if (variableData.Type != VariableType.String || string.IsNullOrWhiteSpace(variableData.Value))
			{
				error = "Cannot get world config for nexus zone '" + zoneKey + "' - world.cfg variable is empty or not a string";
				return false;
			}
			bool result;
			try
			{
				cfg = JObject.Parse(variableData.Value);
				error = null;
				result = true;
			}
			catch (Exception ex)
			{
				error = string.Concat(new string[]
				{
					"Cannot get world config for nexus zone '",
					zoneKey,
					"' - failed to parse: `",
					variableData.Value,
					"` (",
					ex.Message,
					")"
				});
				result = false;
			}
			return result;
		}
	}

	// Token: 0x06006847 RID: 26695 RVA: 0x0025BDE4 File Offset: 0x00259FE4
	private static JObject MergeInto(JObject baseObject, JObject sourceObject)
	{
		JObject jobject = new JObject(baseObject);
		foreach (KeyValuePair<string, JToken> keyValuePair in sourceObject)
		{
			jobject[keyValuePair.Key] = keyValuePair.Value;
		}
		return jobject;
	}

	// Token: 0x06006849 RID: 26697 RVA: 0x0025BEC8 File Offset: 0x0025A0C8
	[CompilerGenerated]
	internal static void <RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0()
	{
		global::NexusServer.<<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d <<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d;
		<<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
		<<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d.<>1__state = -1;
		<<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d.<>t__builder.Start<global::NexusServer.<<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d>(ref <<RefreshCompanionVariables>g__RefreshCompanionVariablesImpl|2_0>d);
	}

	// Token: 0x0600684A RID: 26698 RVA: 0x0025BEF8 File Offset: 0x0025A0F8
	[CompilerGenerated]
	internal static void <Initialize>g__RunConsoleConfig|26_2(Variable cfgVariable)
	{
		if (cfgVariable != null && cfgVariable.Type == VariableType.String)
		{
			string asString = cfgVariable.GetAsString();
			if (!string.IsNullOrWhiteSpace(asString))
			{
				ConsoleSystem.RunFile(ConsoleSystem.Option.Server, asString);
			}
		}
	}

	// Token: 0x0600684B RID: 26699 RVA: 0x0025BF2C File Offset: 0x0025A12C
	[CompilerGenerated]
	internal static void <UpdateFerryStatuses>g__AddFerryStatus|45_0(string currentZone, FerryStatus status)
	{
		List<ValueTuple<string, FerryStatus>> list;
		if (!global::NexusServer.FerryEntries.TryGetValue(status.ownerZone, out list))
		{
			list = Facepunch.Pool.Get<List<ValueTuple<string, FerryStatus>>>();
			global::NexusServer.FerryEntries.Add(status.ownerZone, list);
		}
		list.Add(new ValueTuple<string, FerryStatus>(currentZone, status.Copy()));
	}

	// Token: 0x0600684C RID: 26700 RVA: 0x0025BF78 File Offset: 0x0025A178
	[CompilerGenerated]
	internal static void <RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0()
	{
		global::NexusServer.<<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d <<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d;
		<<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d.<>t__builder = AsyncVoidMethodBuilder.Create();
		<<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d.<>1__state = -1;
		<<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d.<>t__builder.Start<global::NexusServer.<<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d>(ref <<RefreshZoneStatus>g__RefreshZoneStatusImpl|96_0>d);
	}

	// Token: 0x0600684D RID: 26701 RVA: 0x0025BFA8 File Offset: 0x0025A1A8
	[CompilerGenerated]
	internal static bool <FindRootEntity>g__TryGetParent|107_0(global::BaseEntity entity, out global::BaseEntity parent)
	{
		global::BaseEntity parentEntity = entity.GetParentEntity();
		if (parentEntity != null && parentEntity.enableSaving)
		{
			parent = parentEntity;
			return true;
		}
		global::BasePlayer basePlayer = entity as global::BasePlayer;
		if (basePlayer != null)
		{
			global::BaseMountable mounted = basePlayer.GetMounted();
			if (mounted != null && mounted.enableSaving)
			{
				parent = mounted;
				return true;
			}
		}
		parent = null;
		return false;
	}

	// Token: 0x04005815 RID: 22549
	private static bool _isRefreshingCompanion;

	// Token: 0x04005816 RID: 22550
	private static RealTimeSince _lastCompanionRefresh;

	// Token: 0x04005817 RID: 22551
	private static readonly Memoized<string, ulong> SteamIdToString = new Memoized<string, ulong>((ulong i) => i.ToString("G"));

	// Token: 0x04005818 RID: 22552
	private static readonly MemoryStream WriterStream = new MemoryStream();

	// Token: 0x04005819 RID: 22553
	private static global::NexusDB _database;

	// Token: 0x0400581D RID: 22557
	[TupleElementNames(new string[]
	{
		"Zone",
		"Status"
	})]
	private static readonly Dictionary<string, List<ValueTuple<string, FerryStatus>>> FerryEntries = new Dictionary<string, List<ValueTuple<string, FerryStatus>>>(StringComparer.InvariantCultureIgnoreCase);

	// Token: 0x0400581E RID: 22558
	private static bool _updatingFerries;

	// Token: 0x0400581F RID: 22559
	private static int _cyclesWithoutFerry;

	// Token: 0x04005820 RID: 22560
	private static float _zoneContactRadius;

	// Token: 0x04005821 RID: 22561
	private static Dictionary<string, global::NexusIsland> _existingIslands;

	// Token: 0x04005822 RID: 22562
	private const int MapRenderVersion = 5;

	// Token: 0x04005823 RID: 22563
	private static readonly HashSet<ulong> PlayerManifest = new HashSet<ulong>();

	// Token: 0x04005824 RID: 22564
	private static readonly Dictionary<string, global::NexusServer.ZonePlayerManifest> ZonePlayerManifests = new Dictionary<string, global::NexusServer.ZonePlayerManifest>(StringComparer.InvariantCultureIgnoreCase);

	// Token: 0x04005825 RID: 22565
	private static RealTimeSince _lastPlayerManifestBroadcast;

	// Token: 0x04005826 RID: 22566
	private static bool _playerManifestDirty;

	// Token: 0x04005827 RID: 22567
	private static RealTimeSince _lastPlayerManifestRebuild;

	// Token: 0x04005828 RID: 22568
	private static readonly Dictionary<Uuid, global::NexusServer.PendingCall> PendingCalls = new Dictionary<Uuid, global::NexusServer.PendingCall>();

	// Token: 0x04005829 RID: 22569
	private static RealTimeSince _sinceLastRpcTimeoutCheck = 0f;

	// Token: 0x0400582A RID: 22570
	private static readonly Dictionary<string, global::ServerStatus> ZoneStatuses = new Dictionary<string, global::ServerStatus>(StringComparer.InvariantCultureIgnoreCase);

	// Token: 0x0400582B RID: 22571
	private static bool _isRefreshingZoneStatus;

	// Token: 0x0400582C RID: 22572
	private static RealTimeSince _lastZoneStatusRefresh;

	// Token: 0x0400582D RID: 22573
	private static DateTimeOffset? _lastUnsavedTransfer;

	// Token: 0x0400582E RID: 22574
	private const string CopyFromKey = "$copyFrom";

	// Token: 0x02000F7A RID: 3962
	private struct ZonePlayerManifest
	{
		// Token: 0x0400582F RID: 22575
		public RealTimeSince Received;

		// Token: 0x04005830 RID: 22576
		public List<ulong> UserIds;
	}

	// Token: 0x02000F7B RID: 3963
	private struct PendingCall
	{
		// Token: 0x04005831 RID: 22577
		public bool IsBroadcast;

		// Token: 0x04005832 RID: 22578
		public RealTimeUntil TimeUntilTimeout;

		// Token: 0x04005833 RID: 22579
		public TaskCompletionSource<bool> Completion;

		// Token: 0x04005834 RID: 22580
		public global::NexusRpcResult Result;
	}
}
