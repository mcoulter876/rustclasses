using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ConVar;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02000D6B RID: 3435
[JsonModel]
public class WorldConfig
{
	// Token: 0x06006048 RID: 24648 RVA: 0x00222D64 File Offset: 0x00220F64
	public bool IsPrefabAllowed(string name)
	{
		if (this.PrefabBlacklist.Count > 0)
		{
			foreach (string value in this.PrefabBlacklist)
			{
				if (name.Contains(value))
				{
					return false;
				}
			}
		}
		if (this.PrefabWhitelist.Count > 0)
		{
			foreach (string value2 in this.PrefabWhitelist)
			{
				if (name.Contains(value2))
				{
					return true;
				}
			}
			return false;
		}
		return true;
	}

	// Token: 0x06006049 RID: 24649 RVA: 0x00222E28 File Offset: 0x00221028
	public void LoadFromJsonFile(string fileName)
	{
		try
		{
			this.LoadFromJsonString(File.ReadAllText(fileName));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	// Token: 0x0600604A RID: 24650 RVA: 0x00222E60 File Offset: 0x00221060
	public void LoadFromJsonString(string data)
	{
		try
		{
			this.JsonString = data;
			this.LoadFromWorldConfig(JsonConvert.DeserializeObject<global::WorldConfig>(data));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
	}

	// Token: 0x0600604B RID: 24651 RVA: 0x00222EA0 File Offset: 0x002210A0
	public void LoadFromWorldConfig(global::WorldConfig data)
	{
		float num = data.PercentageTier0 + data.PercentageTier1 + data.PercentageTier2;
		if (num > 0f)
		{
			this.PercentageTier0 = data.PercentageTier0 / num;
			this.PercentageTier1 = data.PercentageTier1 / num;
			this.PercentageTier2 = data.PercentageTier2 / num;
		}
		else
		{
			this.PercentageTier0 = 0f;
			this.PercentageTier1 = 1f;
			this.PercentageTier2 = 0f;
		}
		float num2 = data.PercentageBiomeArid + data.PercentageBiomeTemperate + data.PercentageBiomeTundra + data.PercentageBiomeArctic;
		if (num2 > 0f)
		{
			this.PercentageBiomeArid = data.PercentageBiomeArid / num2;
			this.PercentageBiomeTemperate = data.PercentageBiomeTemperate / num2;
			this.PercentageBiomeTundra = data.PercentageBiomeTundra / num2;
			this.PercentageBiomeArctic = data.PercentageBiomeArctic / num2;
		}
		else
		{
			this.PercentageBiomeArid = 0f;
			this.PercentageBiomeTemperate = 1f;
			this.PercentageBiomeTundra = 0f;
			this.PercentageBiomeArctic = 0f;
		}
		this.MainRoads = data.MainRoads;
		this.SideRoads = data.SideRoads;
		this.Trails = data.Trails;
		this.Rivers = data.Rivers;
		this.Powerlines = data.Powerlines;
		this.AboveGroundRails = data.AboveGroundRails;
		this.BelowGroundRails = data.BelowGroundRails;
		this.UnderwaterLabs = data.UnderwaterLabs;
		this.PrefabBlacklist.Clear();
		if (data.PrefabBlacklist != null && data.PrefabBlacklist.Count > 0)
		{
			this.PrefabBlacklist.AddRange(data.PrefabBlacklist);
		}
		this.PrefabWhitelist.Clear();
		if (data.PrefabWhitelist != null && data.PrefabWhitelist.Count > 0)
		{
			this.PrefabWhitelist.AddRange(data.PrefabWhitelist);
		}
	}

	// Token: 0x0600604C RID: 24652 RVA: 0x00223068 File Offset: 0x00221268
	public void LoadScriptableConfigs()
	{
		global::ScriptableWorldConfig[] array = Resources.LoadAll<global::ScriptableWorldConfig>("");
		bool flag = false;
		foreach (global::ScriptableWorldConfig scriptableWorldConfig in array)
		{
			if (scriptableWorldConfig.GameModes != null && scriptableWorldConfig.GameModes.Contains(ConVar.Server.gamemode))
			{
				this.MergeScriptableConfig(scriptableWorldConfig);
				flag = true;
			}
		}
		if (flag)
		{
			this.JsonString = JsonConvert.SerializeObject(this);
		}
	}

	// Token: 0x0600604D RID: 24653 RVA: 0x002230C8 File Offset: 0x002212C8
	private void MergeScriptableConfig(global::ScriptableWorldConfig config)
	{
		this.UnderwaterLabs &= config.UnderwaterLabs;
		this.BelowGroundRails &= config.UndergroundTrains;
		if (this.PrefabBlacklist == null)
		{
			this.PrefabBlacklist = new List<string>();
		}
		if (config.BlacklistedPrefabs != null)
		{
			this.PrefabBlacklist.AddRange(config.BlacklistedPrefabs);
		}
	}

	// Token: 0x04004F47 RID: 20295
	public string JsonString = string.Empty;

	// Token: 0x04004F48 RID: 20296
	public float PercentageTier0 = 0.3f;

	// Token: 0x04004F49 RID: 20297
	public float PercentageTier1 = 0.3f;

	// Token: 0x04004F4A RID: 20298
	public float PercentageTier2 = 0.4f;

	// Token: 0x04004F4B RID: 20299
	public float PercentageBiomeArid = 0.4f;

	// Token: 0x04004F4C RID: 20300
	public float PercentageBiomeTemperate = 0.15f;

	// Token: 0x04004F4D RID: 20301
	public float PercentageBiomeTundra = 0.15f;

	// Token: 0x04004F4E RID: 20302
	public float PercentageBiomeArctic = 0.3f;

	// Token: 0x04004F4F RID: 20303
	public float PercentageBiomeJungle = 0.5f;

	// Token: 0x04004F50 RID: 20304
	public bool MainRoads = true;

	// Token: 0x04004F51 RID: 20305
	public bool SideRoads = true;

	// Token: 0x04004F52 RID: 20306
	public bool Trails = true;

	// Token: 0x04004F53 RID: 20307
	public bool Rivers = true;

	// Token: 0x04004F54 RID: 20308
	public bool Powerlines = true;

	// Token: 0x04004F55 RID: 20309
	public bool AboveGroundRails = true;

	// Token: 0x04004F56 RID: 20310
	public bool BelowGroundRails = true;

	// Token: 0x04004F57 RID: 20311
	public bool UnderwaterLabs = true;

	// Token: 0x04004F58 RID: 20312
	public List<string> PrefabBlacklist = new List<string>();

	// Token: 0x04004F59 RID: 20313
	public List<string> PrefabWhitelist = new List<string>();
}
