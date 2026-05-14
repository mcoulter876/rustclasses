using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Facepunch.Math;
using Facepunch.Nexus;
using Facepunch.Nexus.Models;
using Facepunch.Rust;
using Facepunch.Sqlite;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000FA9 RID: 4009
public class UserPersistance : IDisposable
{
	// Token: 0x06006925 RID: 26917 RVA: 0x00264E38 File Offset: 0x00263038
	public UserPersistance(string strFolder)
	{
		global::UserPersistance.blueprints = new Facepunch.Sqlite.Database();
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		string str = strFolder + "/player.blueprints.";
		if (activeGameMode != null && activeGameMode.wipeBpsOnProtocol)
		{
			str = str + 281.ToString() + ".";
		}
		global::UserPersistance.blueprints.Open(str + 10.ToString() + ".db", true);
		if (!global::UserPersistance.blueprints.TableExists("data"))
		{
			global::UserPersistance.blueprints.Execute("CREATE TABLE data ( userid TEXT PRIMARY KEY, info BLOB, updated INTEGER )");
		}
		global::UserPersistance.deaths = new Facepunch.Sqlite.Database();
		global::UserPersistance.deaths.Open(strFolder + "/player.deaths." + 10.ToString() + ".db", true);
		if (!global::UserPersistance.deaths.TableExists("data"))
		{
			global::UserPersistance.deaths.Execute("CREATE TABLE data ( userid TEXT, born INTEGER, died INTEGER, info BLOB )");
			global::UserPersistance.deaths.Execute("CREATE INDEX IF NOT EXISTS userindex ON data ( userid )");
			global::UserPersistance.deaths.Execute("CREATE INDEX IF NOT EXISTS diedindex ON data ( died )");
		}
		global::UserPersistance.identities = new Facepunch.Sqlite.Database();
		global::UserPersistance.identities.Open(strFolder + "/player.identities." + 10.ToString() + ".db", true);
		if (!global::UserPersistance.identities.TableExists("data"))
		{
			global::UserPersistance.identities.Execute("CREATE TABLE data ( userid INT PRIMARY KEY, username TEXT )");
		}
		global::UserPersistance.tokens = new Facepunch.Sqlite.Database();
		global::UserPersistance.tokens.Open(strFolder + "/player.tokens.db", true);
		if (!global::UserPersistance.tokens.TableExists("data"))
		{
			global::UserPersistance.tokens.Execute("CREATE TABLE data ( userid INT PRIMARY KEY, token INT, locked BOOLEAN DEFAULT 0 )");
		}
		if (!global::UserPersistance.tokens.ColumnExists("data", "locked"))
		{
			global::UserPersistance.tokens.Execute("ALTER TABLE data ADD COLUMN locked BOOLEAN DEFAULT 0");
		}
		global::UserPersistance.playerState = new Facepunch.Sqlite.Database();
		global::UserPersistance.playerState.Open(strFolder + "/player.states." + 281.ToString() + ".db", true);
		if (!global::UserPersistance.playerState.TableExists("data"))
		{
			global::UserPersistance.playerState.Execute("CREATE TABLE data ( userid INT PRIMARY KEY, state BLOB )");
		}
		global::UserPersistance.nameCache = new Dictionary<ulong, string>();
		global::UserPersistance.tokenCache = new MruDictionary<ulong, ValueTuple<int, bool>>(500, null);
		global::UserPersistance.wipeIdCache = new Dictionary<ulong, string>();
	}

	// Token: 0x06006926 RID: 26918 RVA: 0x0026506C File Offset: 0x0026326C
	public virtual void Dispose()
	{
		if (global::UserPersistance.blueprints != null)
		{
			global::UserPersistance.blueprints.Close();
			global::UserPersistance.blueprints = null;
		}
		if (global::UserPersistance.deaths != null)
		{
			global::UserPersistance.deaths.Close();
			global::UserPersistance.deaths = null;
		}
		if (global::UserPersistance.identities != null)
		{
			global::UserPersistance.identities.Close();
			global::UserPersistance.identities = null;
		}
		if (global::UserPersistance.tokens != null)
		{
			global::UserPersistance.tokens.Close();
			global::UserPersistance.tokens = null;
		}
		if (global::UserPersistance.playerState != null)
		{
			global::UserPersistance.playerState.Close();
			global::UserPersistance.playerState = null;
		}
	}

	// Token: 0x06006927 RID: 26919 RVA: 0x002650EC File Offset: 0x002632EC
	public PersistantPlayer GetPlayerInfo(ulong playerID)
	{
		PersistantPlayer persistantPlayer = this.FetchFromDatabase(playerID);
		if (persistantPlayer == null)
		{
			persistantPlayer = Pool.Get<PersistantPlayer>();
		}
		if (persistantPlayer.unlockedItems == null)
		{
			persistantPlayer.unlockedItems = Pool.Get<List<int>>();
		}
		return persistantPlayer;
	}

	// Token: 0x06006928 RID: 26920 RVA: 0x00265120 File Offset: 0x00263320
	private PersistantPlayer FetchFromDatabase(ulong playerID)
	{
		try
		{
			byte[] array = null;
			NexusPlayer nexusPlayer;
			Variable variable;
			if (!global::NexusServer.Started)
			{
				array = global::UserPersistance.blueprints.Query<byte[], ulong>("SELECT info FROM data WHERE userid = ?", playerID);
			}
			else if (global::NexusServer.TryGetPlayer(playerID, out nexusPlayer) && nexusPlayer.TryGetVariable(global::NexusVariables.Blueprints, out variable) && variable.Type == VariableType.Binary)
			{
				array = variable.GetAsBinary();
			}
			if (array != null)
			{
				return PersistantPlayer.Deserialize(array);
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Error loading player blueprints: (" + ex.Message + ")");
		}
		return null;
	}

	// Token: 0x06006929 RID: 26921 RVA: 0x002651B4 File Offset: 0x002633B4
	public void SetPlayerInfo(ulong playerID, PersistantPlayer info)
	{
		using (TimeWarning.New("SetPlayerInfo", 0))
		{
			byte[] array;
			using (TimeWarning.New("ToProtoBytes", 0))
			{
				array = info.ToProtoBytes();
			}
			NexusPlayer nexusPlayer;
			if (!global::NexusServer.Started)
			{
				global::UserPersistance.blueprints.Execute<ulong, byte[], int>("INSERT OR REPLACE INTO data ( userid, info, updated ) VALUES ( ?, ?, ? )", playerID, array, Epoch.Current);
			}
			else if (!global::NexusServer.TryGetPlayer(playerID, out nexusPlayer))
			{
				Debug.LogError(string.Format("Couldn't find NexusPlayer to save player info! {0}", playerID));
			}
			else
			{
				nexusPlayer.SetVariable(global::NexusVariables.Blueprints, array, false, true);
			}
		}
	}

	// Token: 0x0600692A RID: 26922 RVA: 0x00265264 File Offset: 0x00263464
	public void AddLifeStory(ulong playerID, PlayerLifeStory lifeStory)
	{
		if (global::UserPersistance.deaths == null)
		{
			return;
		}
		if (lifeStory == null)
		{
			return;
		}
		using (TimeWarning.New("AddLifeStory", 0))
		{
			byte[] arg;
			using (TimeWarning.New("ToProtoBytes", 0))
			{
				arg = lifeStory.ToProtoBytes();
			}
			global::UserPersistance.deaths.Execute<ulong, int, int, byte[]>("INSERT INTO data ( userid, born, died, info ) VALUES ( ?, ?, ?, ? )", playerID, (int)lifeStory.timeBorn, (int)lifeStory.timeDied, arg);
		}
	}

	// Token: 0x0600692B RID: 26923 RVA: 0x002652F0 File Offset: 0x002634F0
	public PlayerLifeStory GetLastLifeStory(ulong playerID)
	{
		if (global::UserPersistance.deaths == null)
		{
			return null;
		}
		PlayerLifeStory result;
		using (TimeWarning.New("GetLastLifeStory", 0))
		{
			try
			{
				byte[] array = global::UserPersistance.deaths.Query<byte[], ulong>("SELECT info FROM data WHERE userid = ? ORDER BY died DESC LIMIT 1", playerID);
				if (array == null)
				{
					return null;
				}
				PlayerLifeStory playerLifeStory = PlayerLifeStory.Deserialize(array);
				playerLifeStory.ShouldPool = false;
				return playerLifeStory;
			}
			catch (Exception ex)
			{
				Debug.LogError("Error loading lifestory from database: (" + ex.Message + ")");
			}
			result = null;
		}
		return result;
	}

	// Token: 0x0600692C RID: 26924 RVA: 0x00265384 File Offset: 0x00263584
	public bool DoesPlayerExist(ulong steamId)
	{
		return this.GetPlayerName(steamId) != null;
	}

	// Token: 0x0600692D RID: 26925 RVA: 0x00265390 File Offset: 0x00263590
	public string GetPlayerName(ulong playerID)
	{
		if (playerID == 0UL)
		{
			return null;
		}
		string result;
		if (global::UserPersistance.nameCache.TryGetValue(playerID, out result))
		{
			return result;
		}
		string text = global::UserPersistance.identities.Query<string, ulong>("SELECT username FROM data WHERE userid = ?", playerID);
		global::UserPersistance.nameCache[playerID] = text;
		return text;
	}

	// Token: 0x0600692E RID: 26926 RVA: 0x002653D4 File Offset: 0x002635D4
	public void SetPlayerName(ulong playerID, string name)
	{
		if (playerID == 0UL || string.IsNullOrEmpty(name))
		{
			return;
		}
		if (string.IsNullOrEmpty(this.GetPlayerName(playerID)))
		{
			global::UserPersistance.identities.Execute<ulong, string>("INSERT INTO data ( userid, username ) VALUES ( ?, ? )", playerID, name);
		}
		else
		{
			global::UserPersistance.identities.Execute<string, ulong>("UPDATE data SET username = ? WHERE userid = ?", name, playerID);
		}
		global::UserPersistance.nameCache[playerID] = name;
	}

	// Token: 0x0600692F RID: 26927 RVA: 0x0026542C File Offset: 0x0026362C
	public void SetDefaultPlayerName(ulong playerID, string name)
	{
		if (string.IsNullOrEmpty(this.GetPlayerName(playerID)))
		{
			this.SetPlayerName(playerID, name);
		}
	}

	// Token: 0x06006930 RID: 26928 RVA: 0x00265444 File Offset: 0x00263644
	public int GetOrGenerateAppToken(ulong playerID, out bool locked)
	{
		if (global::UserPersistance.tokens == null)
		{
			locked = false;
			return 0;
		}
		int result;
		using (TimeWarning.New("GetOrGenerateAppToken", 0))
		{
			ValueTuple<int, bool> valueTuple;
			if (global::UserPersistance.tokenCache.TryGetValue(playerID, out valueTuple))
			{
				locked = valueTuple.Item2;
				result = valueTuple.Item1;
			}
			else
			{
				int num = global::UserPersistance.tokens.Query<int, ulong>("SELECT token FROM data WHERE userid = ?", playerID);
				if (num != 0)
				{
					bool flag = global::UserPersistance.tokens.Query<int, ulong>("SELECT locked FROM data WHERE userid = ?", playerID) != 0;
					global::UserPersistance.tokenCache.Add(playerID, new ValueTuple<int, bool>(num, flag));
					locked = flag;
					result = num;
				}
				else
				{
					int num2 = global::UserPersistance.GenerateAppToken();
					global::UserPersistance.tokens.Execute<ulong, int>("INSERT INTO data ( userid, token ) VALUES ( ?, ? )", playerID, num2);
					global::UserPersistance.tokenCache.Add(playerID, new ValueTuple<int, bool>(num2, false));
					locked = false;
					result = num2;
				}
			}
		}
		return result;
	}

	// Token: 0x06006931 RID: 26929 RVA: 0x00265520 File Offset: 0x00263720
	public void RegenerateAppToken(ulong playerID)
	{
		if (global::UserPersistance.tokens == null)
		{
			return;
		}
		using (TimeWarning.New("RegenerateAppToken", 0))
		{
			global::UserPersistance.tokenCache.Remove(playerID);
			bool arg = global::UserPersistance.tokens.Query<int, ulong>("SELECT locked FROM data WHERE userid = ?", playerID) != 0;
			int num = global::UserPersistance.GenerateAppToken();
			global::UserPersistance.tokens.Execute<ulong, int, bool>("INSERT OR REPLACE INTO data ( userid, token, locked ) VALUES ( ?, ?, ? )", playerID, num, arg);
			global::UserPersistance.tokenCache.Add(playerID, new ValueTuple<int, bool>(num, false));
		}
	}

	// Token: 0x06006932 RID: 26930 RVA: 0x002655A8 File Offset: 0x002637A8
	private static int GenerateAppToken()
	{
		int num = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		if (num == 0)
		{
			num++;
		}
		return num;
	}

	// Token: 0x06006933 RID: 26931 RVA: 0x002655D0 File Offset: 0x002637D0
	public bool SetAppTokenLocked(ulong playerID, bool locked)
	{
		if (global::UserPersistance.tokens == null)
		{
			return false;
		}
		bool flag;
		this.GetOrGenerateAppToken(playerID, out flag);
		if (flag == locked)
		{
			return false;
		}
		global::UserPersistance.tokens.Execute<int, ulong>("UPDATE data SET locked = ? WHERE userid = ?", locked ? 1 : 0, playerID);
		global::UserPersistance.tokenCache.Remove(playerID);
		return true;
	}

	// Token: 0x06006934 RID: 26932 RVA: 0x0026561C File Offset: 0x0026381C
	public byte[] GetPlayerState(ulong playerID)
	{
		if (playerID == 0UL)
		{
			return null;
		}
		return global::UserPersistance.playerState.Query<byte[], ulong>("SELECT state FROM data WHERE userid = ?", playerID);
	}

	// Token: 0x06006935 RID: 26933 RVA: 0x00265634 File Offset: 0x00263834
	public void SetPlayerState(ulong playerID, byte[] state)
	{
		if (playerID == 0UL || state == null)
		{
			return;
		}
		global::UserPersistance.playerState.Execute<ulong, byte[]>("INSERT OR REPLACE INTO data ( userid, state ) VALUES ( ?, ? )", playerID, state);
	}

	// Token: 0x06006936 RID: 26934 RVA: 0x00265650 File Offset: 0x00263850
	public string GetUserWipeId(ulong playerID)
	{
		if (playerID <= 10000000UL)
		{
			return null;
		}
		string text;
		if (global::UserPersistance.wipeIdCache.TryGetValue(playerID, out text))
		{
			return text;
		}
		text = (playerID.ToString() + global::SaveRestore.WipeId).Sha256().HexString();
		global::UserPersistance.wipeIdCache[playerID] = text;
		Facepunch.Rust.Analytics.Azure.OnPlayerInitializedWipeId(playerID, text);
		return text;
	}

	// Token: 0x06006937 RID: 26935 RVA: 0x002656AC File Offset: 0x002638AC
	public void ResetPlayerState(ulong playerID)
	{
		if (playerID == 0UL)
		{
			return;
		}
		global::UserPersistance.playerState.Execute<ulong>("DELETE FROM data WHERE userid = ?", playerID);
	}

	// Token: 0x04005910 RID: 22800
	public static Facepunch.Sqlite.Database blueprints;

	// Token: 0x04005911 RID: 22801
	public static Facepunch.Sqlite.Database deaths;

	// Token: 0x04005912 RID: 22802
	public static Facepunch.Sqlite.Database identities;

	// Token: 0x04005913 RID: 22803
	public static Facepunch.Sqlite.Database tokens;

	// Token: 0x04005914 RID: 22804
	public static Facepunch.Sqlite.Database playerState;

	// Token: 0x04005915 RID: 22805
	public static Dictionary<ulong, string> nameCache;

	// Token: 0x04005916 RID: 22806
	private static Dictionary<ulong, string> wipeIdCache;

	// Token: 0x04005917 RID: 22807
	[TupleElementNames(new string[]
	{
		"Token",
		"Locked"
	})]
	public static MruDictionary<ulong, ValueTuple<int, bool>> tokenCache;
}
