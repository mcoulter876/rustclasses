using System;
using System.Collections;
using System.IO;
using ConVar;
using Facepunch;
using Network;
using Rust;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000AB9 RID: 2745
public class GameSetup : MonoBehaviour
{
	// Token: 0x0600554A RID: 21834 RVA: 0x001E6160 File Offset: 0x001E4360
	protected void Awake()
	{
		if (global::GameSetup.RunOnce)
		{
			global::GameManager.Destroy(base.gameObject, 0f);
			return;
		}
		if (!string.IsNullOrEmpty(this.initializationCommands))
		{
			CommandLine.Force(CommandLine.Full + " " + this.initializationCommands);
		}
		ConVar.Render.use_normal_rendering = this.normalRendering;
		global::GameManifest.Load();
		global::GameManifest.LoadAssets();
		global::GameSetup.RunOnce = true;
		if (global::Bootstrap.needsSetup)
		{
			global::Bootstrap.Init_Tier0();
			if (!string.IsNullOrEmpty(this.initializationFile))
			{
				if (!File.Exists(this.initializationFile))
				{
					Debug.Log("Unable to load " + this.initializationFile + ", does not exist");
				}
				else
				{
					Debug.Log("Loading initialization file: " + this.initializationFile);
					ConsoleSystem.RunFile(ConsoleSystem.Option.Server, File.ReadAllText(this.initializationFile));
				}
			}
			if (!string.IsNullOrEmpty(this.initializationCommands))
			{
				foreach (string text in this.initializationCommands.Split(';', StringSplitOptions.None))
				{
					Debug.Log("Running initialization command: " + text);
					string strCommand = text.Trim();
					ConsoleSystem.Run(ConsoleSystem.Option.Server, strCommand, Array.Empty<object>());
				}
			}
			global::Bootstrap.Init_Systems();
			global::Bootstrap.Init_Config();
		}
		base.StartCoroutine(this.DoGameSetup());
	}

	// Token: 0x0600554B RID: 21835 RVA: 0x001E62A4 File Offset: 0x001E44A4
	private IEnumerator DoGameSetup()
	{
		Rust.Application.isLoading = true;
		global::TerrainMeta.InitNoTerrain(false);
		global::ItemManager.Initialize();
		global::LevelManager.CurrentLevelName = SceneManager.GetActiveScene().name;
		if (this.startServer)
		{
			yield return base.StartCoroutine(global::Bootstrap.StartNexusServer());
		}
		if (this.loadLevel && !string.IsNullOrEmpty(this.loadLevelScene))
		{
			Network.Net.sv.Reset();
			ConVar.Server.level = this.loadLevelScene;
			global::LoadingScreen.Update("LOADING SCENE");
			UnityEngine.Application.LoadLevelAdditive(this.loadLevelScene);
			global::LoadingScreen.Update(this.loadLevelScene.ToUpper() + " LOADED");
		}
		if (this.startServer)
		{
			yield return base.StartCoroutine(this.StartServer());
		}
		yield return null;
		Rust.Application.isLoading = false;
		yield break;
	}

	// Token: 0x0600554C RID: 21836 RVA: 0x001E62B4 File Offset: 0x001E44B4
	private IEnumerator StartServer()
	{
		ConVar.GC.collect();
		ConVar.GC.unload();
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		if (this.loadSaveFile.StartsWith('"') && this.loadSaveFile.EndsWith('"'))
		{
			this.loadSaveFile = this.loadSaveFile.Substring(1, this.loadSaveFile.Length - 2);
		}
		yield return base.StartCoroutine(global::Bootstrap.StartServer(this.loadSave, this.loadSaveFile, true));
		yield break;
	}

	// Token: 0x0400430D RID: 17165
	public static bool RunOnce;

	// Token: 0x0400430E RID: 17166
	public bool startServer = true;

	// Token: 0x0400430F RID: 17167
	public string demoPath;

	// Token: 0x04004310 RID: 17168
	public string clientConnectCommand = "client.connect 127.0.0.1:28015";

	// Token: 0x04004311 RID: 17169
	public bool loadMenu = true;

	// Token: 0x04004312 RID: 17170
	public bool loadLevel;

	// Token: 0x04004313 RID: 17171
	public string loadLevelScene = "";

	// Token: 0x04004314 RID: 17172
	public bool loadSave;

	// Token: 0x04004315 RID: 17173
	public string loadSaveFile = "";

	// Token: 0x04004316 RID: 17174
	public string initializationFile = "";

	// Token: 0x04004317 RID: 17175
	public string initializationCommands = "";

	// Token: 0x04004318 RID: 17176
	public bool normalRendering;

	// Token: 0x04004319 RID: 17177
	public bool forceDeepSea;
}
