using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Facepunch.Sqlite;
using Ionic.Crc;
using ProtoBuf;
using UnityEngine.Assertions;

// Token: 0x02000FAF RID: 4015
public class FileStorage : IDisposable
{
	// Token: 0x06006948 RID: 26952 RVA: 0x00265860 File Offset: 0x00263A60
	protected FileStorage(string name, bool server)
	{
		if (server)
		{
			string path = ConVar.Server.filesStorageFolder + "/" + name + ".db";
			this.db = new global::FileStorage.FileDatabase();
			this.db.Open(path, true);
			if (!this.db.TableExists("data"))
			{
				this.db.Execute("CREATE TABLE data ( crc INTEGER PRIMARY KEY, data BLOB, updated INTEGER, entid INTEGER, filetype INTEGER, part INTEGER )");
				this.db.Execute("CREATE INDEX IF NOT EXISTS entindex ON data ( entid )");
			}
		}
	}

	// Token: 0x06006949 RID: 26953 RVA: 0x002658F4 File Offset: 0x00263AF4
	~FileStorage()
	{
		this.Dispose();
	}

	// Token: 0x0600694A RID: 26954 RVA: 0x00265920 File Offset: 0x00263B20
	public void Dispose()
	{
		if (this.db != null)
		{
			this.db.Close();
			this.db = null;
		}
	}

	// Token: 0x0600694B RID: 26955 RVA: 0x0026593C File Offset: 0x00263B3C
	private uint GetCRC(byte[] data, global::FileStorage.Type type)
	{
		uint crc32Result;
		using (TimeWarning.New("FileStorage.GetCRC", 0))
		{
			this.crc.Reset();
			this.crc.SlurpBlock(data, 0, data.Length);
			this.crc.UpdateCRC((byte)type);
			crc32Result = (uint)this.crc.Crc32Result;
		}
		return crc32Result;
	}

	// Token: 0x0600694C RID: 26956 RVA: 0x002659A8 File Offset: 0x00263BA8
	public uint Store(byte[] data, global::FileStorage.Type type, NetworkableId entityID, uint numID = 0U)
	{
		uint result;
		using (TimeWarning.New("FileStorage.Store", 0))
		{
			uint num = this.GetCRC(data, type);
			if (this.db != null)
			{
				this.db.Execute<int, byte[], long, int, int>("INSERT OR REPLACE INTO data ( crc, data, entid, filetype, part ) VALUES ( ?, ?, ?, ?, ? )", (int)num, data, (long)entityID.Value, (int)type, (int)numID);
			}
			this._cache.Remove(num);
			this._cache.Add(num, new global::FileStorage.CacheData
			{
				data = data,
				entityID = entityID,
				numID = numID
			});
			result = num;
		}
		return result;
	}

	// Token: 0x0600694D RID: 26957 RVA: 0x00265A40 File Offset: 0x00263C40
	public byte[] Get(uint crc, global::FileStorage.Type type, NetworkableId entityID, uint numID = 0U)
	{
		byte[] result;
		using (TimeWarning.New("FileStorage.Get", 0))
		{
			global::FileStorage.CacheData cacheData;
			if (this._cache.TryGetValue(crc, out cacheData))
			{
				Assert.IsTrue(cacheData.data != null, "FileStorage cache contains a null texture");
				result = cacheData.data;
			}
			else if (this.db == null)
			{
				result = null;
			}
			else
			{
				byte[] array = this.db.Query<byte[], int, int, int, int>("SELECT data FROM data WHERE crc = ? AND filetype = ? AND entid = ? AND part = ? LIMIT 1", (int)crc, (int)type, (int)entityID.Value, (int)numID);
				if (array == null)
				{
					result = null;
				}
				else
				{
					this._cache.Remove(crc);
					this._cache.Add(crc, new global::FileStorage.CacheData
					{
						data = array,
						entityID = entityID,
						numID = 0U
					});
					result = array;
				}
			}
		}
		return result;
	}

	// Token: 0x0600694E RID: 26958 RVA: 0x00265B08 File Offset: 0x00263D08
	public void Remove(uint crc, global::FileStorage.Type type, NetworkableId entityID)
	{
		using (TimeWarning.New("FileStorage.Remove", 0))
		{
			if (this.db != null)
			{
				this.db.Execute<int, int, long>("DELETE FROM data WHERE crc = ? AND filetype = ? AND entid = ?", (int)crc, (int)type, (long)entityID.Value);
			}
			this._cache.Remove(crc);
		}
	}

	// Token: 0x0600694F RID: 26959 RVA: 0x00265B6C File Offset: 0x00263D6C
	public void RemoveExact(uint crc, global::FileStorage.Type type, NetworkableId entityID, uint numid)
	{
		using (TimeWarning.New("FileStorage.RemoveExact", 0))
		{
			if (this.db != null)
			{
				this.db.Execute<int, int, long, int>("DELETE FROM data WHERE crc = ? AND filetype = ? AND entid = ? AND part = ?", (int)crc, (int)type, (long)entityID.Value, (int)numid);
			}
			this._cache.Remove(crc);
		}
	}

	// Token: 0x06006950 RID: 26960 RVA: 0x00265BD0 File Offset: 0x00263DD0
	public void RemoveEntityNum(NetworkableId entityid, uint numid)
	{
		using (TimeWarning.New("FileStorage.RemoveEntityNum", 0))
		{
			if (this.db != null)
			{
				this.db.Execute<long, int>("DELETE FROM data WHERE entid = ? AND part = ?", (long)entityid.Value, (int)numid);
			}
			IEnumerable<KeyValuePair<uint, global::FileStorage.CacheData>> cache = this._cache;
			Func<KeyValuePair<uint, global::FileStorage.CacheData>, bool> <>9__0;
			Func<KeyValuePair<uint, global::FileStorage.CacheData>, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((KeyValuePair<uint, global::FileStorage.CacheData> x) => x.Value.entityID == entityid && x.Value.numID == numid));
			}
			foreach (uint key in (from x in cache.Where(predicate)
			select x.Key).ToArray<uint>())
			{
				this._cache.Remove(key);
			}
		}
	}

	// Token: 0x06006951 RID: 26961 RVA: 0x00265CB8 File Offset: 0x00263EB8
	public void RemoveAllByEntity(NetworkableId entityid)
	{
		using (TimeWarning.New("FileStorage.RemoveAllByEntity", 0))
		{
			if (this.db != null)
			{
				this.db.Execute<long>("DELETE FROM data WHERE entid = ?", (long)entityid.Value);
			}
			IEnumerable<KeyValuePair<uint, global::FileStorage.CacheData>> cache = this._cache;
			Func<KeyValuePair<uint, global::FileStorage.CacheData>, bool> <>9__0;
			Func<KeyValuePair<uint, global::FileStorage.CacheData>, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((KeyValuePair<uint, global::FileStorage.CacheData> x) => x.Value.entityID == entityid));
			}
			foreach (uint key in (from x in cache.Where(predicate)
			select x.Key).ToArray<uint>())
			{
				this._cache.Remove(key);
			}
		}
	}

	// Token: 0x06006952 RID: 26962 RVA: 0x00265D94 File Offset: 0x00263F94
	public void ReassignEntityId(NetworkableId oldId, NetworkableId newId)
	{
		using (TimeWarning.New("FileStorage.ReassignEntityId", 0))
		{
			if (this.db != null)
			{
				this.db.Execute<long, long>("UPDATE data SET entid = ? WHERE entid = ?", (long)newId.Value, (long)oldId.Value);
			}
		}
	}

	// Token: 0x06006953 RID: 26963 RVA: 0x00265DF0 File Offset: 0x00263FF0
	public IEnumerable<AssociatedFiles.AssociatedFile> QueryAllByEntity(NetworkableId entityID)
	{
		return this.db.QueryAll(entityID);
	}

	// Token: 0x0400592D RID: 22829
	private global::FileStorage.FileDatabase db;

	// Token: 0x0400592E RID: 22830
	private CRC32 crc = new CRC32();

	// Token: 0x0400592F RID: 22831
	private MruDictionary<uint, global::FileStorage.CacheData> _cache = new MruDictionary<uint, global::FileStorage.CacheData>(1000, null);

	// Token: 0x04005930 RID: 22832
	public static global::FileStorage server = new global::FileStorage("sv.files." + 281.ToString(), true);

	// Token: 0x02000FB0 RID: 4016
	private class CacheData
	{
		// Token: 0x04005931 RID: 22833
		public byte[] data;

		// Token: 0x04005932 RID: 22834
		public NetworkableId entityID;

		// Token: 0x04005933 RID: 22835
		public uint numID;
	}

	// Token: 0x02000FB1 RID: 4017
	public enum Type
	{
		// Token: 0x04005935 RID: 22837
		png,
		// Token: 0x04005936 RID: 22838
		jpg,
		// Token: 0x04005937 RID: 22839
		ogg,
		// Token: 0x04005938 RID: 22840
		sculpt
	}

	// Token: 0x02000FB2 RID: 4018
	private class FileDatabase : Facepunch.Sqlite.Database
	{
		// Token: 0x06006956 RID: 26966 RVA: 0x00265E38 File Offset: 0x00264038
		public IEnumerable<AssociatedFiles.AssociatedFile> QueryAll(NetworkableId entityID)
		{
			IntPtr stmHandle = base.Prepare("SELECT filetype, crc, part, data FROM data WHERE entid = ?");
			Facepunch.Sqlite.Database.Bind<ulong>(stmHandle, 1, entityID.Value);
			return base.ExecuteAndReadQueryResults<AssociatedFiles.AssociatedFile>(stmHandle, new Func<IntPtr, AssociatedFiles.AssociatedFile>(global::FileStorage.FileDatabase.ReadAssociatedFileRow));
		}

		// Token: 0x06006957 RID: 26967 RVA: 0x00265E74 File Offset: 0x00264074
		private static AssociatedFiles.AssociatedFile ReadAssociatedFileRow(IntPtr stmHandle)
		{
			AssociatedFiles.AssociatedFile associatedFile = Facepunch.Pool.Get<AssociatedFiles.AssociatedFile>();
			associatedFile.type = Facepunch.Sqlite.Database.GetColumnValue<int>(stmHandle, 0);
			associatedFile.crc = (uint)Facepunch.Sqlite.Database.GetColumnValue<int>(stmHandle, 1);
			associatedFile.numID = (uint)Facepunch.Sqlite.Database.GetColumnValue<int>(stmHandle, 2);
			associatedFile.data = Facepunch.Sqlite.Database.GetColumnValue<byte[]>(stmHandle, 3);
			return associatedFile;
		}
	}
}
