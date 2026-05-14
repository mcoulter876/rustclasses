using System;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001778 RID: 6008
	[ConsoleSystem.Factory("gamemode")]
	public class gamemode : ConsoleSystem
	{
		// Token: 0x06008B04 RID: 35588 RVA: 0x0031AC28 File Offset: 0x00318E28
		[ServerUserVar]
		public static void setteam(ConsoleSystem.Arg arg)
		{
			global::BasePlayer basePlayer = arg.Player();
			if (basePlayer == null)
			{
				return;
			}
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			if (!activeGameMode)
			{
				return;
			}
			int @int = arg.GetInt(0, 0);
			if (@int < 0 || @int >= activeGameMode.GetNumTeams())
			{
				return;
			}
			activeGameMode.ResetPlayerScores(basePlayer);
			activeGameMode.SetPlayerTeam(basePlayer, @int);
			basePlayer.Respawn();
		}

		// Token: 0x06008B05 RID: 35589 RVA: 0x0031AC84 File Offset: 0x00318E84
		[ServerVar]
		public static void set(ConsoleSystem.Arg arg)
		{
			string @string = arg.GetString(0, "");
			if (string.IsNullOrEmpty(@string))
			{
				Debug.Log("Invalid gamemode");
			}
			global::BaseGameMode baseGameMode = null;
			global::GameObjectRef gameObjectRef = null;
			global::GameModeManifest gameModeManifest = global::GameModeManifest.Get();
			Debug.Log("total gamemodes : " + gameModeManifest.gameModePrefabs.Count.ToString());
			foreach (global::GameObjectRef gameObjectRef2 in gameModeManifest.gameModePrefabs)
			{
				global::BaseGameMode component = gameObjectRef2.Get().GetComponent<global::BaseGameMode>();
				if (component.shortname == @string)
				{
					baseGameMode = component;
					gameObjectRef = gameObjectRef2;
					Debug.Log(string.Concat(new string[]
					{
						"Found :",
						component.shortname,
						" prefab name is :",
						component.PrefabName,
						": rpath is ",
						gameObjectRef2.resourcePath,
						":"
					}));
					break;
				}
				Debug.Log("search name " + @string + "searched against : " + component.shortname);
			}
			if (baseGameMode == null)
			{
				Debug.Log("Unknown gamemode : " + @string);
				return;
			}
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			if (activeGameMode)
			{
				if (baseGameMode.shortname == activeGameMode.shortname)
				{
					Debug.Log("Same gamemode, resetting");
				}
				if (activeGameMode.permanent)
				{
					Debug.LogError("This game mode is permanent, you must reset the server to switch game modes.");
					return;
				}
				activeGameMode.ShutdownGame();
				activeGameMode.Kill(global::BaseNetworkable.DestroyMode.None);
				global::BaseGameMode.SetActiveGameMode(null, true);
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(gameObjectRef.resourcePath, Vector3.zero, Quaternion.identity, true);
			if (baseEntity)
			{
				Debug.Log("Spawning new game mode : " + baseGameMode.shortname);
				baseEntity.Spawn();
				return;
			}
			Debug.Log("Failed to create new game mode :" + baseGameMode.PrefabName);
		}
	}
}
