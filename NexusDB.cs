using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Facepunch.Sqlite;

// Token: 0x02000F75 RID: 3957
public class NexusDB : Database
{
	// Token: 0x17000822 RID: 2082
	// (get) Token: 0x060067E4 RID: 26596 RVA: 0x002598D4 File Offset: 0x00257AD4
	// (set) Token: 0x060067E5 RID: 26597 RVA: 0x002598DC File Offset: 0x00257ADC
	public int JournalCount { get; private set; }

	// Token: 0x17000823 RID: 2083
	// (get) Token: 0x060067E6 RID: 26598 RVA: 0x002598E8 File Offset: 0x00257AE8
	// (set) Token: 0x060067E7 RID: 26599 RVA: 0x002598F0 File Offset: 0x00257AF0
	public DateTimeOffset? OldestJournal { get; private set; }

	// Token: 0x17000824 RID: 2084
	// (get) Token: 0x060067E8 RID: 26600 RVA: 0x002598FC File Offset: 0x00257AFC
	// (set) Token: 0x060067E9 RID: 26601 RVA: 0x00259904 File Offset: 0x00257B04
	public int TransferredCount { get; private set; }

	// Token: 0x060067EA RID: 26602 RVA: 0x00259910 File Offset: 0x00257B10
	public void Initialize()
	{
		if (!base.TableExists("seen"))
		{
			base.Execute("CREATE TABLE seen (id BLOB PRIMARY KEY)");
		}
		if (!base.TableExists("journal"))
		{
			base.Execute("CREATE TABLE journal (id BLOB PRIMARY KEY, time INTEGER, data BLOB)");
		}
		else
		{
			this.JournalCount = base.Query<int>("SELECT COUNT(*) FROM journal");
			if (this.JournalCount > 0)
			{
				long seconds = base.Query<long>("SELECT MIN(time) FROM journal");
				this.OldestJournal = new DateTimeOffset?(DateTimeOffset.FromUnixTimeSeconds(seconds));
			}
			else
			{
				this.OldestJournal = null;
			}
		}
		if (!base.TableExists("transferred"))
		{
			base.Execute("CREATE TABLE transferred (id INTEGER PRIMARY KEY)");
			return;
		}
		this.TransferredCount = base.Query<int>("SELECT COUNT(*) FROM transferred");
	}

	// Token: 0x060067EB RID: 26603 RVA: 0x002599C4 File Offset: 0x00257BC4
	public bool Seen(Guid id)
	{
		base.Execute<Guid>("INSERT INTO seen(id) VALUES(?) ON CONFLICT DO NOTHING", id);
		return base.AffectedRows > 0;
	}

	// Token: 0x060067EC RID: 26604 RVA: 0x002599DC File Offset: 0x00257BDC
	public bool SeenJournaled(Guid id, byte[] data)
	{
		long arg = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		base.BeginTransaction();
		bool result;
		try
		{
			base.Execute<Guid>("INSERT INTO seen(id) VALUES(?) ON CONFLICT DO NOTHING", id);
			if (base.AffectedRows <= 0)
			{
				base.Commit();
				result = false;
			}
			else
			{
				base.Execute<Guid, long, byte[]>("INSERT INTO journal(id, time, data) VALUES(?, ?, ?)", id, arg, data);
				int journalCount = this.JournalCount;
				this.JournalCount = journalCount + 1;
				if (this.OldestJournal == null)
				{
					this.OldestJournal = new DateTimeOffset?(DateTimeOffset.UtcNow);
				}
				base.Commit();
				result = true;
			}
		}
		catch
		{
			base.Rollback();
			throw;
		}
		return result;
	}

	// Token: 0x060067ED RID: 26605 RVA: 0x00259A80 File Offset: 0x00257C80
	[return: TupleElementNames(new string[]
	{
		"Id",
		"Time",
		"Data"
	})]
	public List<ValueTuple<Guid, long, byte[]>> ReadJournal()
	{
		IntPtr stmHandle = base.Prepare("SELECT id, time, data FROM journal ORDER BY time ASC");
		return base.ExecuteAndReadQueryResults<ValueTuple<Guid, long, byte[]>>(stmHandle, new Func<IntPtr, ValueTuple<Guid, long, byte[]>>(global::NexusDB.ReadJournalRow)).ToList<ValueTuple<Guid, long, byte[]>>();
	}

	// Token: 0x060067EE RID: 26606 RVA: 0x00259AB4 File Offset: 0x00257CB4
	private static ValueTuple<Guid, long, byte[]> ReadJournalRow(IntPtr stmHandle)
	{
		Guid columnValue = Database.GetColumnValue<Guid>(stmHandle, 0);
		long columnValue2 = Database.GetColumnValue<long>(stmHandle, 1);
		byte[] columnValue3 = Database.GetColumnValue<byte[]>(stmHandle, 2);
		return new ValueTuple<Guid, long, byte[]>(columnValue, columnValue2, columnValue3);
	}

	// Token: 0x060067EF RID: 26607 RVA: 0x00259AE0 File Offset: 0x00257CE0
	public void ClearJournal()
	{
		base.Execute("DELETE FROM journal");
		this.JournalCount = 0;
		this.OldestJournal = null;
	}

	// Token: 0x060067F0 RID: 26608 RVA: 0x00259B10 File Offset: 0x00257D10
	public void MarkTransferred(HashSet<NetworkableId> entityIds)
	{
		if (entityIds == null || entityIds.Count == 0)
		{
			return;
		}
		IntPtr stmHandle = base.Prepare("INSERT INTO transferred(id) VALUES(?) ON CONFLICT DO NOTHING");
		try
		{
			base.BeginTransaction();
			try
			{
				foreach (NetworkableId networkableId in entityIds)
				{
					Database.Bind<ulong>(stmHandle, 1, networkableId.Value);
					base.ExecuteQuery(stmHandle);
				}
				base.Commit();
				this.TransferredCount += entityIds.Count;
			}
			catch
			{
				base.Rollback();
				throw;
			}
		}
		finally
		{
			base.Complete(stmHandle);
		}
	}

	// Token: 0x060067F1 RID: 26609 RVA: 0x00259BD0 File Offset: 0x00257DD0
	public List<NetworkableId> ReadTransferred()
	{
		IntPtr stmHandle = base.Prepare("SELECT id FROM transferred");
		return base.ExecuteAndReadQueryResults<NetworkableId>(stmHandle, (IntPtr h) => new NetworkableId((ulong)Database.GetColumnValue<uint>(h, 0))).ToList<NetworkableId>();
	}

	// Token: 0x060067F2 RID: 26610 RVA: 0x00259C14 File Offset: 0x00257E14
	public void ClearTransferred()
	{
		base.Execute("DELETE FROM transferred");
		this.TransferredCount = 0;
	}
}
