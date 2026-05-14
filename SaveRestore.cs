using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Math;
using Facepunch.Rust;
using Network;
using Newtonsoft.Json;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000B2D RID: 2861
public class SaveRestore : SingletonComponent<global::SaveRestore>
{
	// Token: 0x170006BC RID: 1724
	// (get) Token: 0x06005679 RID: 22137 RVA: 0x001EAFB8 File Offset: 0x001E91B8
	// (set) Token: 0x0600567A RID: 22138 RVA: 0x001EAFC0 File Offset: 0x001E91C0
	public static string WipeId { get; private set; }

	// Token: 0x0600567B RID: 22139 RVA: 0x001EAFC8 File Offset: 0x001E91C8
	public static void AddOnSaveCallback(Action<Stream> callback)
	{
		object obj = global::SaveRestore.callbackLock;
		lock (obj)
		{
			global::SaveRestore.onSaveComplete = (Action<Stream>)Delegate.Combine(global::SaveRestore.onSaveComplete, callback);
		}
	}

	// Token: 0x0600567C RID: 22140 RVA: 0x001EB018 File Offset: 0x001E9218
	public static void RemoveOnSaveCallback(Action<Stream> callback)
	{
		object obj = global::SaveRestore.callbackLock;
		lock (obj)
		{
			global::SaveRestore.onSaveComplete = (Action<Stream>)Delegate.Remove(global::SaveRestore.onSaveComplete, callback);
		}
	}

	// Token: 0x0600567D RID: 22141 RVA: 0x001EB068 File Offset: 0x001E9268
	public static IEnumerator Save(string strFilename, bool AndWait = false)
	{
		if (Rust.Application.isQuitting)
		{
			yield break;
		}
		Stopwatch timerCache = new Stopwatch();
		Stopwatch timerWrite = new Stopwatch();
		Stopwatch timerDisk = new Stopwatch();
		global::SaveRestore.SaveBuffer.Position = 0L;
		global::SaveRestore.SaveBuffer.SetLength(0L);
		global::SaveRestore.InitializeWipeId();
		Facepunch.Rust.EventRecord eventRecord = Facepunch.Rust.EventRecord.New("save", true);
		eventRecord.AddField("name", strFilename);
		eventRecord.Submit();
		if (AndWait)
		{
			IEnumerator enumerator = global::SaveRestore.WarmUpEntityCaches(AndWait, timerCache);
			while (enumerator.MoveNext())
			{
			}
		}
		else
		{
			yield return SingletonComponent<global::SaveRestore>.Instance.StartCoroutine(global::SaveRestore.WarmUpEntityCaches(AndWait, timerCache));
		}
		timerWrite.Start();
		int iEnts = 0;
		using (TimeWarning.New("SaveWrite", 100))
		{
			BinaryWriter writer = new BinaryWriter(global::SaveRestore.SaveBuffer);
			global::SaveRestore.WriteHeader(writer);
			if (!AndWait)
			{
				yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			}
			iEnts = global::SaveRestore.WriteEntities(writer);
			writer = null;
		}
		TimeWarning timeWarning = null;
		timerWrite.Stop();
		if (!AndWait)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
		}
		timerDisk.Start();
		using (TimeWarning.New("SaveBackup", 100))
		{
			global::SaveRestore.ShiftSaveBackups(strFilename);
		}
		using (TimeWarning.New("SaveDisk", 100))
		{
			try
			{
				string text = strFilename + ".new";
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				try
				{
					using (FileStream fileStream = File.OpenWrite(text))
					{
						global::SaveRestore.SaveBuffer.Position = 0L;
						global::SaveRestore.SaveBuffer.CopyTo(fileStream);
					}
				}
				catch (Exception ex)
				{
					string str = "Couldn't write save file! We got an exception: ";
					Exception ex2 = ex;
					UnityEngine.Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					yield break;
				}
				File.Copy(text, strFilename, true);
				File.Delete(text);
			}
			catch (Exception ex3)
			{
				string str2 = "Error when saving to disk: ";
				Exception ex4 = ex3;
				UnityEngine.Debug.LogError(str2 + ((ex4 != null) ? ex4.ToString() : null));
				yield break;
			}
		}
		timerDisk.Stop();
		UnityEngine.Debug.LogFormat("Saved {0} ents, cache({1}), write({2}), disk({3}).", new object[]
		{
			iEnts.ToString("N0"),
			timerCache.Elapsed.TotalSeconds.ToString("0.00"),
			timerWrite.Elapsed.TotalSeconds.ToString("0.00"),
			timerDisk.Elapsed.TotalSeconds.ToString("0.00")
		});
		Facepunch.Rust.PerformanceLogging server = Facepunch.Rust.PerformanceLogging.server;
		if (server != null)
		{
			server.SetTiming("save.cache", timerCache.Elapsed);
		}
		Facepunch.Rust.PerformanceLogging server2 = Facepunch.Rust.PerformanceLogging.server;
		if (server2 != null)
		{
			server2.SetTiming("save.write", timerWrite.Elapsed);
		}
		Facepunch.Rust.PerformanceLogging server3 = Facepunch.Rust.PerformanceLogging.server;
		if (server3 != null)
		{
			server3.SetTiming("save.disk", timerDisk.Elapsed);
		}
		global::NexusServer.PostGameSaved();
		yield break;
		yield break;
	}

	// Token: 0x0600567E RID: 22142 RVA: 0x001EB080 File Offset: 0x001E9280
	private static IEnumerator SaveToStream(Stream stream)
	{
		global::SaveRestore.InitializeWipeId();
		yield return SingletonComponent<global::SaveRestore>.Instance.StartCoroutine(global::SaveRestore.WarmUpEntityCaches(false, null));
		using (TimeWarning.New("SaveWrite", 100))
		{
			BinaryWriter writer = new BinaryWriter(stream);
			global::SaveRestore.WriteHeader(writer);
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			global::SaveRestore.WriteEntities(writer);
			writer = null;
		}
		TimeWarning timeWarning = null;
		object obj = global::SaveRestore.callbackLock;
		Action<Stream> action;
		lock (obj)
		{
			action = global::SaveRestore.onSaveComplete;
		}
		action(stream);
		yield break;
		yield break;
	}

	// Token: 0x0600567F RID: 22143 RVA: 0x001EB090 File Offset: 0x001E9290
	private static void ShiftSaveBackups(string fileName)
	{
		global::SaveRestore.<>c__DisplayClass16_0 CS$<>8__locals1;
		CS$<>8__locals1.fileName = fileName;
		int num = Mathf.Max(ConVar.Server.saveBackupCount, 2);
		if (!File.Exists(CS$<>8__locals1.fileName))
		{
			return;
		}
		try
		{
			int num2 = 0;
			int num3 = 1;
			while (num3 <= num && File.Exists(CS$<>8__locals1.fileName + "." + num3.ToString()))
			{
				num2++;
				num3++;
			}
			string text = global::SaveRestore.<ShiftSaveBackups>g__GetBackupName|16_0(num2 + 1, ref CS$<>8__locals1);
			for (int i = num2; i > 0; i--)
			{
				string text2 = global::SaveRestore.<ShiftSaveBackups>g__GetBackupName|16_0(i, ref CS$<>8__locals1);
				if (i == num)
				{
					File.Delete(text2);
				}
				else if (File.Exists(text2))
				{
					if (File.Exists(text))
					{
						File.Delete(text);
					}
					File.Move(text2, text);
				}
				text = text2;
			}
			File.Copy(CS$<>8__locals1.fileName, text, true);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error while backing up old saves: " + ex.Message);
			UnityEngine.Debug.LogException(ex);
			throw;
		}
	}

	// Token: 0x06005680 RID: 22144 RVA: 0x001EB18C File Offset: 0x001E938C
	private void Start()
	{
		base.StartCoroutine(this.SaveRegularly());
		base.StartCoroutine(this.ProcessStreamRequests());
	}

	// Token: 0x06005681 RID: 22145 RVA: 0x001EB1A8 File Offset: 0x001E93A8
	private IEnumerator SaveRegularly()
	{
		for (;;)
		{
			yield return UnityEngine.CoroutineEx.waitForSeconds(1f);
			if (global::SaveRestore.TimeSinceLastSave >= (float)ConVar.Server.saveinterval || global::NexusServer.NeedsJournalFlush || global::NexusServer.NeedTransferFlush)
			{
				yield return base.StartCoroutine(this.DoAutomatedSave(false));
				global::SaveRestore.TimeSinceLastSave = 0f;
			}
		}
		yield break;
	}

	// Token: 0x06005682 RID: 22146 RVA: 0x001EB1B8 File Offset: 0x001E93B8
	private IEnumerator ProcessStreamRequests()
	{
		for (;;)
		{
			yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
			bool flag = false;
			Stream stream = null;
			object obj = global::SaveRestore.saveQueueLock;
			lock (obj)
			{
				flag = global::SaveRestore.saveQueue.TryDequeue(out stream);
			}
			if (flag)
			{
				base.StartCoroutine(global::SaveRestore.SaveToStream(stream));
			}
		}
		yield break;
	}

	// Token: 0x06005683 RID: 22147 RVA: 0x001EB1C8 File Offset: 0x001E93C8
	private IEnumerator DoAutomatedSave(bool AndWait = false)
	{
		Interface.CallHook("OnServerSave");
		global::SaveRestore.<DoAutomatedSave>d__20 <DoAutomatedSave>d__ = new global::SaveRestore.<DoAutomatedSave>d__20(0);
		<DoAutomatedSave>d__.<>4__this = this;
		<DoAutomatedSave>d__.AndWait = AndWait;
		return <DoAutomatedSave>d__;
	}

	// Token: 0x06005684 RID: 22148 RVA: 0x001EB1EC File Offset: 0x001E93EC
	public static bool Save(bool AndWait)
	{
		if (SingletonComponent<global::SaveRestore>.Instance == null)
		{
			return false;
		}
		if (global::SaveRestore.IsSaving)
		{
			return false;
		}
		IEnumerator enumerator = SingletonComponent<global::SaveRestore>.Instance.DoAutomatedSave(true);
		while (enumerator.MoveNext())
		{
		}
		return true;
	}

	// Token: 0x06005685 RID: 22149 RVA: 0x001EB228 File Offset: 0x001E9428
	public static void RequestSave(Stream stream)
	{
		object obj = global::SaveRestore.saveQueueLock;
		lock (obj)
		{
			global::SaveRestore.saveQueue.Enqueue(stream);
		}
	}

	// Token: 0x06005686 RID: 22150 RVA: 0x001EB26C File Offset: 0x001E946C
	private static IEnumerator WarmUpEntityCaches(bool isBlocking = false, Stopwatch cacheTimer = null)
	{
		if (cacheTimer != null)
		{
			cacheTimer.Start();
		}
		using (TimeWarning.New("SaveCache", 100))
		{
			Stopwatch sw = Stopwatch.StartNew();
			foreach (global::BaseEntity baseEntity in global::BaseEntity.saveList.ToArray<global::BaseEntity>())
			{
				if (!(baseEntity == null) && baseEntity.IsValid())
				{
					try
					{
						baseEntity.GetSaveCache();
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
					}
					if (sw.Elapsed.TotalMilliseconds > (double)ConVar.Server.saveframebudget)
					{
						if (!isBlocking)
						{
							yield return UnityEngine.CoroutineEx.waitForEndOfFrame;
						}
						sw.Reset();
						sw.Start();
					}
				}
			}
			global::BaseEntity[] array = null;
			sw = null;
		}
		TimeWarning timeWarning = null;
		if (cacheTimer != null)
		{
			cacheTimer.Stop();
		}
		yield break;
		yield break;
	}

	// Token: 0x06005687 RID: 22151 RVA: 0x001EB284 File Offset: 0x001E9484
	private static void WriteHeader(BinaryWriter writer)
	{
		writer.Write(83);
		writer.Write(65);
		writer.Write(86);
		writer.Write(82);
		global::SaveRestore.SaveExtraData saveExtraData = new global::SaveRestore.SaveExtraData();
		saveExtraData.WipeId = global::SaveRestore.WipeId;
		writer.Write(74);
		writer.Write(JsonConvert.SerializeObject(saveExtraData));
		writer.Write(68);
		writer.Write(Epoch.FromDateTime(global::SaveRestore.SaveCreatedTime));
		writer.Write(281U);
	}

	// Token: 0x06005688 RID: 22152 RVA: 0x001EB2FC File Offset: 0x001E94FC
	private static int WriteEntities(BinaryWriter writer)
	{
		int num = 0;
		foreach (global::BaseEntity baseEntity in global::BaseEntity.saveList)
		{
			if (baseEntity == null || baseEntity.IsDestroyed)
			{
				string str = "Entity is NULL but is still in saveList - not destroyed properly? ";
				global::BaseEntity baseEntity2 = baseEntity;
				UnityEngine.Debug.LogWarning(str + ((baseEntity2 != null) ? baseEntity2.ToString() : null), baseEntity);
			}
			else
			{
				MemoryStream memoryStream = null;
				try
				{
					memoryStream = baseEntity.GetSaveCache();
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
				if (memoryStream == null || memoryStream.Length <= 0L)
				{
					UnityEngine.Debug.LogWarningFormat("Skipping saving entity {0} - because {1}", new object[]
					{
						baseEntity,
						(memoryStream == null) ? "savecache is null" : "savecache is 0"
					});
				}
				else
				{
					writer.Write((uint)memoryStream.Length);
					writer.Write(memoryStream.GetBuffer(), 0, (int)memoryStream.Length);
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x06005689 RID: 22153 RVA: 0x001EB3F8 File Offset: 0x001E95F8
	public static List<global::BaseEntity> FindMapEntities()
	{
		return new List<global::BaseEntity>(UnityEngine.Object.FindObjectsOfType<global::BaseEntity>());
	}

	// Token: 0x0600568A RID: 22154 RVA: 0x001EB404 File Offset: 0x001E9604
	public static void ClearMapEntities(List<global::BaseEntity> entities)
	{
		int count = entities.Count;
		DebugEx.Log("Destroying " + count.ToString() + " old entities", StackTraceLogType.None);
		Stopwatch stopwatch = Stopwatch.StartNew();
		for (int i = count - 1; i >= 0; i--)
		{
			global::BaseEntity baseEntity = entities[i];
			if (baseEntity.enableSaving || !(baseEntity.GetComponent<global::DisableSave>() != null))
			{
				baseEntity.KillAsMapEntity();
				if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
				{
					stopwatch.Reset();
					stopwatch.Start();
					DebugEx.Log("\t" + (count - i).ToString() + " / " + count.ToString(), StackTraceLogType.None);
				}
				entities.RemoveAt(i);
			}
		}
		global::ItemManager.Heartbeat();
		DebugEx.Log("\tdone.", StackTraceLogType.None);
	}

	// Token: 0x0600568B RID: 22155 RVA: 0x001EB4D4 File Offset: 0x001E96D4
	public static void SpawnMapEntities(List<global::BaseEntity> entities)
	{
		DebugEx.Log("Spawning " + entities.Count.ToString() + " entities from map", StackTraceLogType.None);
		foreach (global::BaseEntity baseEntity in entities)
		{
			if (!(baseEntity == null))
			{
				baseEntity.SpawnAsMapEntity();
			}
		}
		DebugEx.Log("\tdone.", StackTraceLogType.None);
		DebugEx.Log("Postprocessing " + entities.Count.ToString() + " entities from map", StackTraceLogType.None);
		foreach (global::BaseEntity baseEntity2 in entities)
		{
			if (!(baseEntity2 == null))
			{
				baseEntity2.PostMapEntitySpawn();
			}
		}
		DebugEx.Log("\tdone.", StackTraceLogType.None);
	}

	// Token: 0x0600568C RID: 22156 RVA: 0x001EB5CC File Offset: 0x001E97CC
	public static bool Load(string strFilename = "", bool allowOutOfDateSaves = false)
	{
		global::SaveRestore.SaveCreatedTime = DateTime.UtcNow;
		bool result;
		try
		{
			if (strFilename == "")
			{
				strFilename = global::World.SaveFolderName + "/" + global::World.SaveFileName;
			}
			if (!File.Exists(strFilename))
			{
				Interface.CallHook("OnNewSave", strFilename);
				if (!File.Exists("TestSaves/" + strFilename))
				{
					UnityEngine.Debug.LogWarning("Couldn't load " + strFilename + " - file doesn't exist");
					return false;
				}
				strFilename = "TestSaves/" + strFilename;
			}
			List<global::BaseEntity> list = global::SaveRestore.FindMapEntities();
			Dictionary<global::BaseEntity, ProtoBuf.Entity> dictionary = new Dictionary<global::BaseEntity, ProtoBuf.Entity>();
			using (FileStream fileStream = File.OpenRead(strFilename))
			{
				using (BinaryReader binaryReader = new BinaryReader(fileStream))
				{
					global::SaveRestore.SaveCreatedTime = File.GetCreationTime(strFilename);
					if (binaryReader.ReadSByte() != 83 || binaryReader.ReadSByte() != 65 || binaryReader.ReadSByte() != 86 || binaryReader.ReadSByte() != 82)
					{
						UnityEngine.Debug.LogWarning("Invalid save (missing header)");
						return false;
					}
					if (binaryReader.PeekChar() == 74)
					{
						binaryReader.ReadChar();
						global::SaveRestore.WipeId = JsonConvert.DeserializeObject<global::SaveRestore.SaveExtraData>(binaryReader.ReadString()).WipeId;
					}
					if (binaryReader.PeekChar() == 68)
					{
						binaryReader.ReadChar();
						global::SaveRestore.SaveCreatedTime = Epoch.ToDateTime((long)binaryReader.ReadInt32());
					}
					if (binaryReader.ReadUInt32() != 281U)
					{
						if (allowOutOfDateSaves)
						{
							UnityEngine.Debug.LogWarning("This save is from an older (possibly incompatible) version!");
						}
						else
						{
							UnityEngine.Debug.LogWarning("This save is from an older version. It might not load properly.");
						}
					}
					global::SaveRestore.ClearMapEntities(list);
					Assert.IsTrue(global::BaseEntity.saveList.Count == 0, "BaseEntity.saveList isn't empty!");
					Network.Net.sv.Reset();
					Rust.Application.isLoadingSave = true;
					HashSet<NetworkableId> hashSet = new HashSet<NetworkableId>();
					while (fileStream.Position < fileStream.Length)
					{
						Facepunch.RCon.Update();
						uint num = binaryReader.ReadUInt32();
						long position = fileStream.Position;
						ProtoBuf.Entity entData = Facepunch.Pool.Get<ProtoBuf.Entity>();
						try
						{
							entData.ReadFromStream(fileStream, (int)num, false);
						}
						catch (Exception exception)
						{
							UnityEngine.Debug.LogWarning("Skipping entity since it could not be deserialized - stream position: " + position.ToString() + " size: " + num.ToString());
							UnityEngine.Debug.LogException(exception);
							fileStream.Position = position + (long)((ulong)num);
							Facepunch.Pool.Free<ProtoBuf.Entity>(ref entData);
							continue;
						}
						if (entData.basePlayer != null && dictionary.Any((KeyValuePair<global::BaseEntity, ProtoBuf.Entity> x) => x.Value.basePlayer != null && x.Value.basePlayer.userid == entData.basePlayer.userid))
						{
							string[] array = new string[5];
							array[0] = "Skipping entity ";
							int num2 = 1;
							NetworkableId uid = entData.baseNetworkable.uid;
							array[num2] = uid.ToString();
							array[2] = " - it's a player ";
							array[3] = entData.basePlayer.userid.ToString();
							array[4] = " who is in the save multiple times";
							UnityEngine.Debug.LogWarning(string.Concat(array));
							Facepunch.Pool.Free<ProtoBuf.Entity>(ref entData);
						}
						else if (entData.baseNetworkable.uid.IsValid && hashSet.Contains(entData.baseNetworkable.uid))
						{
							string[] array2 = new string[5];
							array2[0] = "Skipping entity ";
							int num3 = 1;
							NetworkableId uid = entData.baseNetworkable.uid;
							array2[num3] = uid.ToString();
							array2[2] = " ";
							array2[3] = global::StringPool.Get(entData.baseNetworkable.prefabID);
							array2[4] = " - uid is used multiple times";
							UnityEngine.Debug.LogWarning(string.Concat(array2));
							Facepunch.Pool.Free<ProtoBuf.Entity>(ref entData);
						}
						else
						{
							if (entData.baseNetworkable.uid.IsValid)
							{
								hashSet.Add(entData.baseNetworkable.uid);
							}
							global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(global::StringPool.Get(entData.baseNetworkable.prefabID), entData.baseEntity.pos, Quaternion.Euler(entData.baseEntity.rot), true);
							if (baseEntity)
							{
								baseEntity.InitLoad(entData.baseNetworkable.uid);
								baseEntity.PreServerLoad();
								dictionary.Add(baseEntity, entData);
							}
						}
					}
				}
			}
			DebugEx.Log("Spawning " + list.Count.ToString() + " entities from map", StackTraceLogType.None);
			foreach (global::BaseEntity baseEntity2 in list)
			{
				if (!(baseEntity2 == null))
				{
					baseEntity2.SpawnAsMapEntity();
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
			DebugEx.Log("Spawning " + dictionary.Count.ToString() + " entities from save", StackTraceLogType.None);
			object obj = Interface.CallHook("OnSaveLoad", dictionary);
			if (obj is bool)
			{
				return (bool)obj;
			}
			global::BaseNetworkable.LoadInfo info = default(global::BaseNetworkable.LoadInfo);
			info.fromDisk = true;
			Stopwatch stopwatch = Stopwatch.StartNew();
			int num4 = 0;
			foreach (KeyValuePair<global::BaseEntity, ProtoBuf.Entity> keyValuePair in dictionary)
			{
				global::BaseEntity key = keyValuePair.Key;
				if (!(key == null))
				{
					Facepunch.RCon.Update();
					info.msg = keyValuePair.Value;
					key.Spawn();
					key.Load(info);
					if (key.IsValid())
					{
						num4++;
						if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
						{
							stopwatch.Reset();
							stopwatch.Start();
							DebugEx.Log("\t" + num4.ToString() + " / " + dictionary.Count.ToString(), StackTraceLogType.None);
						}
					}
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
			DebugEx.Log("Postprocessing " + list.Count.ToString() + " entities from map", StackTraceLogType.None);
			foreach (global::BaseEntity baseEntity3 in list)
			{
				if (!(baseEntity3 == null))
				{
					baseEntity3.PostMapEntitySpawn();
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
			DebugEx.Log("Postprocessing " + list.Count.ToString() + " entities from save", StackTraceLogType.None);
			foreach (KeyValuePair<global::BaseEntity, ProtoBuf.Entity> keyValuePair2 in dictionary)
			{
				global::BaseEntity key2 = keyValuePair2.Key;
				if (!(key2 == null))
				{
					Facepunch.RCon.Update();
					if (key2.IsValid())
					{
						key2.UpdateNetworkGroup();
						key2.PostServerLoad();
					}
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
			foreach (KeyValuePair<global::BaseEntity, ProtoBuf.Entity> keyValuePair3 in dictionary)
			{
				ProtoBuf.Entity value = keyValuePair3.Value;
				keyValuePair3.Value.Dispose();
			}
			dictionary.Clear();
			if (SingletonComponent<global::SpawnHandler>.Instance)
			{
				DebugEx.Log("Enforcing SpawnPopulation Limits", StackTraceLogType.None);
				SingletonComponent<global::SpawnHandler>.Instance.EnforceLimits(false);
				DebugEx.Log("\tdone.", StackTraceLogType.None);
			}
			global::SaveRestore.InitializeWipeId();
			Rust.Application.isLoadingSave = false;
			result = true;
		}
		catch (Exception exception2)
		{
			UnityEngine.Debug.LogWarning("Error loading save (" + strFilename + ")");
			UnityEngine.Debug.LogException(exception2);
			result = false;
		}
		return result;
	}

	// Token: 0x0600568D RID: 22157 RVA: 0x001EBE28 File Offset: 0x001EA028
	public static void GetSaveCache()
	{
		global::BaseEntity[] array = global::BaseEntity.saveList.ToArray<global::BaseEntity>();
		if (array.Length != 0)
		{
			DebugEx.Log("Initializing " + array.Length.ToString() + " entity save caches", StackTraceLogType.None);
			Stopwatch stopwatch = Stopwatch.StartNew();
			for (int i = 0; i < array.Length; i++)
			{
				global::BaseEntity baseEntity = array[i];
				if (baseEntity.IsValid())
				{
					baseEntity.GetSaveCache();
					if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
					{
						stopwatch.Reset();
						stopwatch.Start();
						DebugEx.Log("\t" + (i + 1).ToString() + " / " + array.Length.ToString(), StackTraceLogType.None);
					}
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
		}
	}

	// Token: 0x0600568E RID: 22158 RVA: 0x001EBEF0 File Offset: 0x001EA0F0
	public static void InitializeEntityLinks()
	{
		global::BaseEntity[] array = (from x in global::BaseNetworkable.serverEntities
		where x is global::BaseEntity
		select x as global::BaseEntity).ToArray<global::BaseEntity>();
		if (array.Length != 0)
		{
			DebugEx.Log("Initializing " + array.Length.ToString() + " entity links", StackTraceLogType.None);
			Stopwatch stopwatch = Stopwatch.StartNew();
			for (int i = 0; i < array.Length; i++)
			{
				Facepunch.RCon.Update();
				array[i].RefreshEntityLinks();
				if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
				{
					stopwatch.Reset();
					stopwatch.Start();
					DebugEx.Log("\t" + (i + 1).ToString() + " / " + array.Length.ToString(), StackTraceLogType.None);
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
		}
	}

	// Token: 0x0600568F RID: 22159 RVA: 0x001EBFF4 File Offset: 0x001EA1F4
	public static void InitializeEntitySupports()
	{
		if (!ConVar.Server.stability)
		{
			return;
		}
		global::StabilityEntity[] array = (from x in global::BaseNetworkable.serverEntities
		where x is global::StabilityEntity
		select x as global::StabilityEntity).ToArray<global::StabilityEntity>();
		if (array.Length != 0)
		{
			DebugEx.Log("Initializing " + array.Length.ToString() + " stability supports", StackTraceLogType.None);
			Stopwatch stopwatch = Stopwatch.StartNew();
			for (int i = 0; i < array.Length; i++)
			{
				Facepunch.RCon.Update();
				array[i].InitializeSupports();
				if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
				{
					stopwatch.Reset();
					stopwatch.Start();
					DebugEx.Log("\t" + (i + 1).ToString() + " / " + array.Length.ToString(), StackTraceLogType.None);
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
		}
	}

	// Token: 0x06005690 RID: 22160 RVA: 0x001EC100 File Offset: 0x001EA300
	public static void InitializeEntityConditionals()
	{
		global::BuildingBlock[] array = (from x in global::BaseNetworkable.serverEntities
		where x is global::BuildingBlock
		select x as global::BuildingBlock).ToArray<global::BuildingBlock>();
		if (array.Length != 0)
		{
			DebugEx.Log("Initializing " + array.Length.ToString() + " conditional models", StackTraceLogType.None);
			Stopwatch stopwatch = Stopwatch.StartNew();
			for (int i = 0; i < array.Length; i++)
			{
				Facepunch.RCon.Update();
				array[i].UpdateSkin(true);
				if (stopwatch.Elapsed.TotalMilliseconds > 2000.0)
				{
					stopwatch.Reset();
					stopwatch.Start();
					DebugEx.Log("\t" + (i + 1).ToString() + " / " + array.Length.ToString(), StackTraceLogType.None);
				}
			}
			DebugEx.Log("\tdone.", StackTraceLogType.None);
		}
	}

	// Token: 0x06005691 RID: 22161 RVA: 0x001EC208 File Offset: 0x001EA408
	public static void InitializeWipeId()
	{
		if (global::SaveRestore.WipeId == null)
		{
			global::SaveRestore.WipeId = Guid.NewGuid().ToString("N");
		}
	}

	// Token: 0x06005694 RID: 22164 RVA: 0x001EC274 File Offset: 0x001EA474
	[CompilerGenerated]
	internal static string <ShiftSaveBackups>g__GetBackupName|16_0(int i, ref global::SaveRestore.<>c__DisplayClass16_0 A_1)
	{
		return string.Format("{0}.{1}", A_1.fileName, i);
	}

	// Token: 0x040044AB RID: 17579
	public static bool IsSaving = false;

	// Token: 0x040044AC RID: 17580
	public static DateTime SaveCreatedTime;

	// Token: 0x040044AD RID: 17581
	private static RealTimeSince TimeSinceLastSave;

	// Token: 0x040044AE RID: 17582
	private static MemoryStream SaveBuffer = new MemoryStream(33554432);

	// Token: 0x040044B0 RID: 17584
	private static Action<Stream> onSaveComplete;

	// Token: 0x040044B1 RID: 17585
	private static object callbackLock = new object();

	// Token: 0x040044B2 RID: 17586
	private static Queue<Stream> saveQueue = new Queue<Stream>();

	// Token: 0x040044B3 RID: 17587
	private static object saveQueueLock = new object();

	// Token: 0x02000B2E RID: 2862
	[JsonModel]
	public class SaveExtraData
	{
		// Token: 0x040044B4 RID: 17588
		public string WipeId;
	}
}
