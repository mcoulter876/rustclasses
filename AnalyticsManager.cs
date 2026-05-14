using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Storage.Blobs;
using Cysharp.Text;
using Facepunch.Models;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x02001626 RID: 5670
	public class AnalyticsManager
	{
		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06007ECB RID: 32459 RVA: 0x002CC4E0 File Offset: 0x002CA6E0
		public DateTime StatsStartTime
		{
			get
			{
				return this.statsStartTime;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06007ECC RID: 32460 RVA: 0x002CC4E8 File Offset: 0x002CA6E8
		public ReadOnlySpan<AnalyticsManager.UploadingTable> Tables
		{
			get
			{
				return this.tables.ListAsReadOnlySpan<AnalyticsManager.UploadingTable>();
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06007ECD RID: 32461 RVA: 0x002CC4F8 File Offset: 0x002CA6F8
		public ReadOnlySpan<AnalyticsManager.IUploader> Uploaders
		{
			get
			{
				return this.uploaders.ListAsReadOnlySpan<AnalyticsManager.IUploader>();
			}
		}

		// Token: 0x06007ECE RID: 32462 RVA: 0x002CC508 File Offset: 0x002CA708
		public AnalyticsManager()
		{
			this.NullUploader = new AnalyticsManager.NullUploaderImpl(default(TimeSpan));
			this.uploaders.Add(this.NullUploader);
			this.ServerFPUploader = new AnalyticsManager.FPUploaderImpl(false);
			this.uploaders.Add(this.ServerFPUploader);
			this.AzureBulkUploader = new AnalyticsManager.AzureBulkUploaderImpl();
			this.uploaders.Add(this.AzureBulkUploader);
			this.ServerUploader = new AnalyticsManager.FallbackUploader(this.AzureBulkUploader, this.ServerFPUploader);
			this.uploaders.Add(this.ServerUploader);
		}

		// Token: 0x06007ECF RID: 32463 RVA: 0x002CC5D0 File Offset: 0x002CA7D0
		public void AddTable(AnalyticsTable table, AnalyticsManager.IUploader uploader)
		{
			Debug.Assert(table != null);
			this.addQueue.Enqueue(new AnalyticsManager.UploadingTable
			{
				Table = table,
				Uploader = uploader
			});
		}

		// Token: 0x06007ED0 RID: 32464 RVA: 0x002CC60C File Offset: 0x002CA80C
		public void StartThead()
		{
			this.keepRunning = true;
			this.thread = new Thread(new ThreadStart(this.DoWork));
			this.thread.Name = "AnalyticsManager.Thread";
			this.thread.Start();
		}

		// Token: 0x06007ED1 RID: 32465 RVA: 0x002CC648 File Offset: 0x002CA848
		public void Shutdown(int msTimeout = 2147483647)
		{
			this.keepRunning = false;
			this.thread.Join(msTimeout);
		}

		// Token: 0x06007ED2 RID: 32466 RVA: 0x002CC660 File Offset: 0x002CA860
		private void DoWork()
		{
			bool flag = true;
			while (flag)
			{
				using (TimeWarning.New("AnalyticsManager.DoWork", 0))
				{
					flag = Volatile.Read(ref this.keepRunning);
					AnalyticsManager.UploadingTable item;
					while (this.addQueue.TryDequeue(out item))
					{
						this.tables.Add(item);
					}
					List<Task> list = (!flag) ? new List<Task>() : null;
					foreach (AnalyticsManager.UploadingTable uploadingTable in this.tables)
					{
						AnalyticsTable table = uploadingTable.Table;
						AnalyticsManager.IUploader uploader = uploadingTable.Uploader;
						AnalyticsManager.IAccumulator accumulatorFor = uploader.GetAccumulatorFor(table);
						if (uploader.Enabled)
						{
							MemoryStream memoryStream = table.Accumulate(accumulatorFor, !flag);
							if (memoryStream != null)
							{
								Task item2 = uploader.Upload(table, memoryStream);
								if (list != null)
								{
									list.Add(item2);
								}
							}
						}
						else
						{
							table.Clear();
							accumulatorFor.Clear();
						}
					}
					if (list != null)
					{
						TimeSpan t = TimeSpan.FromMilliseconds(10000.0);
						DateTime t2 = DateTime.Now + t;
						while (DateTime.Now < t2)
						{
							PlatformService.Instance.Update();
							bool flag2 = true;
							foreach (Task task in list)
							{
								flag2 &= task.IsCompleted;
							}
							if (flag2)
							{
								break;
							}
						}
					}
					if (Volatile.Read(ref this.wantsStatsReset))
					{
						foreach (AnalyticsManager.UploadingTable uploadingTable2 in this.tables)
						{
							uploadingTable2.Table.ResetStats();
							uploadingTable2.Uploader.ResetStats();
						}
						this.wantsStatsReset = false;
						this.statsStartTime = DateTime.Now;
					}
				}
				if (flag)
				{
					Thread.Sleep(100);
				}
			}
		}

		// Token: 0x06007ED3 RID: 32467 RVA: 0x002CC8A0 File Offset: 0x002CAAA0
		public void ResetStats()
		{
			this.wantsStatsReset = true;
		}

		// Token: 0x06007ED4 RID: 32468 RVA: 0x002CC8AC File Offset: 0x002CAAAC
		public AnalyticsManager.TelemStats GatherStats()
		{
			AnalyticsManager.TelemStats telemStats = default(AnalyticsManager.TelemStats);
			foreach (AnalyticsManager.UploadingTable uploadingTable in this.tables)
			{
				telemStats.QueueCount += uploadingTable.Table.QueueCount;
				telemStats.MaxQueueCount = Math.Max(telemStats.MaxQueueCount, uploadingTable.Table.MaxQueueCount);
			}
			foreach (AnalyticsManager.IUploader uploader in this.uploaders)
			{
				telemStats.UploadedSize += uploader.BytesUploaded;
				telemStats.SerializedCount += uploader.ItemsSerialized;
				telemStats.SerializedSize += uploader.BytesSerialized;
			}
			return telemStats;
		}

		// Token: 0x0400794D RID: 31053
		public AnalyticsManager.IUploader NullUploader;

		// Token: 0x0400794E RID: 31054
		public AnalyticsManager.IUploader ServerFPUploader;

		// Token: 0x0400794F RID: 31055
		public AnalyticsManager.IUploader AzureBulkUploader;

		// Token: 0x04007950 RID: 31056
		public AnalyticsManager.IUploader ServerUploader;

		// Token: 0x04007951 RID: 31057
		private List<AnalyticsManager.UploadingTable> tables = new List<AnalyticsManager.UploadingTable>();

		// Token: 0x04007952 RID: 31058
		private ConcurrentQueue<AnalyticsManager.UploadingTable> addQueue = new ConcurrentQueue<AnalyticsManager.UploadingTable>();

		// Token: 0x04007953 RID: 31059
		private List<AnalyticsManager.IUploader> uploaders = new List<AnalyticsManager.IUploader>();

		// Token: 0x04007954 RID: 31060
		private Thread thread;

		// Token: 0x04007955 RID: 31061
		private bool keepRunning;

		// Token: 0x04007956 RID: 31062
		private bool wantsStatsReset;

		// Token: 0x04007957 RID: 31063
		private DateTime statsStartTime = DateTime.Now;

		// Token: 0x04007958 RID: 31064
		private const int ThreadSleepTimeMs = 100;

		// Token: 0x04007959 RID: 31065
		private const int ThreadShutdownUploadWaitTimeMs = 10000;

		// Token: 0x02001627 RID: 5671
		public interface IAccumulator
		{
			// Token: 0x17000AA7 RID: 2727
			// (get) Token: 0x06007ED5 RID: 32469
			int ItemsWritten { get; }

			// Token: 0x17000AA8 RID: 2728
			// (get) Token: 0x06007ED6 RID: 32470
			long BytesWritten { get; }

			// Token: 0x17000AA9 RID: 2729
			// (get) Token: 0x06007ED7 RID: 32471
			bool HasPending { get; }

			// Token: 0x06007ED8 RID: 32472
			void Accumulate(AnalyticsTable table, EventRecord record);

			// Token: 0x06007ED9 RID: 32473
			MemoryStream Consume(AnalyticsTable table);

			// Token: 0x06007EDA RID: 32474
			void Recycle(MemoryStream stream);

			// Token: 0x06007EDB RID: 32475
			void Clear();

			// Token: 0x06007EDC RID: 32476
			void ResetStats();

			// Token: 0x06007EDD RID: 32477
			string ConsumeLogs();
		}

		// Token: 0x02001628 RID: 5672
		private abstract class BaseAccumulator : AnalyticsManager.IAccumulator
		{
			// Token: 0x17000AAA RID: 2730
			// (get) Token: 0x06007EDE RID: 32478
			protected abstract bool ShouldCompress { get; }

			// Token: 0x17000AAB RID: 2731
			// (get) Token: 0x06007EDF RID: 32479 RVA: 0x002CC9A8 File Offset: 0x002CABA8
			public long BytesWritten
			{
				get
				{
					return this.bytesWritten;
				}
			}

			// Token: 0x17000AAC RID: 2732
			// (get) Token: 0x06007EE0 RID: 32480 RVA: 0x002CC9B0 File Offset: 0x002CABB0
			public int ItemsWritten
			{
				get
				{
					return this.itemsWritten;
				}
			}

			// Token: 0x17000AAD RID: 2733
			// (get) Token: 0x06007EE1 RID: 32481 RVA: 0x002CC9B8 File Offset: 0x002CABB8
			public bool HasPending
			{
				get
				{
					return this.buffer != null;
				}
			}

			// Token: 0x06007EE2 RID: 32482 RVA: 0x002CC9C4 File Offset: 0x002CABC4
			public void Accumulate(AnalyticsTable table, EventRecord record)
			{
				if (!this.HasPending)
				{
					this.Start(table);
				}
				this.AccumulateImpl(table, record, ref this.stringBuilder);
				this.stringBuilder.WriteTo((this.compressStream != null) ? this.compressStream : this.buffer);
				if (Analytics.Log)
				{
					this.logString += this.stringBuilder.ToString();
				}
				this.stringBuilder.Clear();
				this.itemsWritten++;
				this.bytesWritten += this.buffer.Length - this.streamLength;
				this.streamLength = this.buffer.Length;
			}

			// Token: 0x06007EE3 RID: 32483 RVA: 0x002CCA84 File Offset: 0x002CAC84
			private void Start(AnalyticsTable table)
			{
				if (this.buffer == null)
				{
					if (!this.availableBuffers.TryDequeue(out this.buffer))
					{
						this.buffer = new MemoryStream(10485760);
					}
					if (this.ShouldCompress)
					{
						this.compressStream = new GZipStream(this.buffer, System.IO.Compression.CompressionLevel.Fastest, true);
					}
				}
				this.stringBuilder = ZString.CreateUtf8StringBuilder();
				this.streamLength = this.buffer.Length;
				this.StartImpl(table, ref this.stringBuilder);
			}

			// Token: 0x06007EE4 RID: 32484 RVA: 0x002CCB00 File Offset: 0x002CAD00
			private void End(AnalyticsTable table)
			{
				this.EndImpl(table, ref this.stringBuilder);
				if (this.stringBuilder.Length > 0)
				{
					this.stringBuilder.WriteTo((this.compressStream != null) ? this.compressStream : this.buffer);
					if (Analytics.Log)
					{
						this.logString += this.stringBuilder.ToString();
					}
				}
				this.stringBuilder.Dispose();
				this.bytesWritten += this.buffer.Length - this.streamLength;
				this.streamLength = 0L;
				if (this.compressStream != null)
				{
					long length = this.buffer.Length;
					this.compressStream.Dispose();
					this.compressStream = null;
					this.bytesWritten += this.buffer.Length - length;
				}
			}

			// Token: 0x06007EE5 RID: 32485 RVA: 0x002CCBE4 File Offset: 0x002CADE4
			protected virtual void StartImpl(AnalyticsTable table, ref Utf8ValueStringBuilder builder)
			{
			}

			// Token: 0x06007EE6 RID: 32486
			protected abstract void AccumulateImpl(AnalyticsTable table, EventRecord record, ref Utf8ValueStringBuilder builder);

			// Token: 0x06007EE7 RID: 32487 RVA: 0x002CCBE8 File Offset: 0x002CADE8
			protected virtual void EndImpl(AnalyticsTable table, ref Utf8ValueStringBuilder builder)
			{
			}

			// Token: 0x06007EE8 RID: 32488 RVA: 0x002CCBEC File Offset: 0x002CADEC
			public MemoryStream Consume(AnalyticsTable table)
			{
				this.End(table);
				MemoryStream memoryStream = this.buffer;
				this.buffer = null;
				memoryStream.Position = 0L;
				return memoryStream;
			}

			// Token: 0x06007EE9 RID: 32489 RVA: 0x002CCC0C File Offset: 0x002CAE0C
			public void Recycle(MemoryStream stream)
			{
				stream.SetLength(0L);
				this.availableBuffers.Enqueue(stream);
			}

			// Token: 0x06007EEA RID: 32490 RVA: 0x002CCC24 File Offset: 0x002CAE24
			public void Clear()
			{
				if (this.HasPending)
				{
					GZipStream gzipStream = this.compressStream;
					if (gzipStream != null)
					{
						gzipStream.Dispose();
					}
					this.compressStream = null;
					this.Recycle(this.buffer);
					this.buffer = null;
					this.stringBuilder.Dispose();
				}
				this.streamLength = 0L;
			}

			// Token: 0x06007EEB RID: 32491 RVA: 0x002CCC78 File Offset: 0x002CAE78
			public void ResetStats()
			{
				this.itemsWritten = 0;
				this.bytesWritten = 0L;
				this.streamLength = 0L;
			}

			// Token: 0x06007EEC RID: 32492 RVA: 0x002CCC94 File Offset: 0x002CAE94
			public string ConsumeLogs()
			{
				string result = this.logString;
				this.logString = string.Empty;
				return result;
			}

			// Token: 0x0400795A RID: 31066
			private const int BufferSize = 10485760;

			// Token: 0x0400795B RID: 31067
			private ConcurrentQueue<MemoryStream> availableBuffers = new ConcurrentQueue<MemoryStream>();

			// Token: 0x0400795C RID: 31068
			private MemoryStream buffer;

			// Token: 0x0400795D RID: 31069
			private GZipStream compressStream;

			// Token: 0x0400795E RID: 31070
			private Utf8ValueStringBuilder stringBuilder;

			// Token: 0x0400795F RID: 31071
			private string logString = string.Empty;

			// Token: 0x04007960 RID: 31072
			private long streamLength;

			// Token: 0x04007961 RID: 31073
			private long bytesWritten;

			// Token: 0x04007962 RID: 31074
			private int itemsWritten;
		}

		// Token: 0x02001629 RID: 5673
		private class CsvAccumulator : AnalyticsManager.BaseAccumulator
		{
			// Token: 0x17000AAE RID: 2734
			// (get) Token: 0x06007EEE RID: 32494 RVA: 0x002CCCC8 File Offset: 0x002CAEC8
			protected override bool ShouldCompress
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06007EEF RID: 32495 RVA: 0x002CCCCC File Offset: 0x002CAECC
			protected override void AccumulateImpl(AnalyticsTable table, EventRecord record, ref Utf8ValueStringBuilder builder)
			{
				record.SerializeAsCSV(ref builder);
				builder.AppendLine();
			}
		}

		// Token: 0x0200162A RID: 5674
		private class JsonAccumulator : AnalyticsManager.BaseAccumulator
		{
			// Token: 0x17000AAF RID: 2735
			// (get) Token: 0x06007EF1 RID: 32497 RVA: 0x002CCCE4 File Offset: 0x002CAEE4
			protected override bool ShouldCompress
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06007EF2 RID: 32498 RVA: 0x002CCCE8 File Offset: 0x002CAEE8
			protected override void StartImpl(AnalyticsTable table, ref Utf8ValueStringBuilder builder)
			{
				builder.Append('[');
				this.writtenCount = 0;
			}

			// Token: 0x06007EF3 RID: 32499 RVA: 0x002CCCFC File Offset: 0x002CAEFC
			protected override void AccumulateImpl(AnalyticsTable table, EventRecord record, ref Utf8ValueStringBuilder builder)
			{
				if (this.writtenCount > 0)
				{
					builder.Append(',');
				}
				record.SerializeAsJson(ref builder, table.UseJsonDataObject);
				this.writtenCount++;
			}

			// Token: 0x06007EF4 RID: 32500 RVA: 0x002CCD2C File Offset: 0x002CAF2C
			protected override void EndImpl(AnalyticsTable table, ref Utf8ValueStringBuilder builder)
			{
				builder.Append(']');
			}

			// Token: 0x04007963 RID: 31075
			private int writtenCount;
		}

		// Token: 0x0200162B RID: 5675
		private class BulkAccumulator : AnalyticsManager.BaseAccumulator
		{
			// Token: 0x17000AB0 RID: 2736
			// (get) Token: 0x06007EF6 RID: 32502 RVA: 0x002CCD40 File Offset: 0x002CAF40
			protected override bool ShouldCompress
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06007EF7 RID: 32503 RVA: 0x002CCD44 File Offset: 0x002CAF44
			protected override void AccumulateImpl(AnalyticsTable table, EventRecord record, ref Utf8ValueStringBuilder builder)
			{
				AnalyticsDocumentMode mode = table.Mode;
				if (mode != AnalyticsDocumentMode.JSON)
				{
					if (mode != AnalyticsDocumentMode.CSV)
					{
						throw new NotImplementedException(string.Format("Not implemented: {0}", table.Mode));
					}
					record.SerializeAsCSV(ref builder);
				}
				else
				{
					record.SerializeAsJson(ref builder, table.UseJsonDataObject);
				}
				builder.AppendLine();
			}
		}

		// Token: 0x0200162C RID: 5676
		public interface IUploader
		{
			// Token: 0x17000AB1 RID: 2737
			// (get) Token: 0x06007EF9 RID: 32505
			bool Enabled { get; }

			// Token: 0x17000AB2 RID: 2738
			// (get) Token: 0x06007EFA RID: 32506
			string Name { get; }

			// Token: 0x17000AB3 RID: 2739
			// (get) Token: 0x06007EFB RID: 32507
			bool IsCompressed { get; }

			// Token: 0x17000AB4 RID: 2740
			// (get) Token: 0x06007EFC RID: 32508
			long BytesUploaded { get; }

			// Token: 0x17000AB5 RID: 2741
			// (get) Token: 0x06007EFD RID: 32509
			int ItemsSerialized { get; }

			// Token: 0x17000AB6 RID: 2742
			// (get) Token: 0x06007EFE RID: 32510
			long BytesSerialized { get; }

			// Token: 0x06007EFF RID: 32511
			AnalyticsManager.IAccumulator GetAccumulatorFor(AnalyticsTable table);

			// Token: 0x06007F00 RID: 32512
			Task Upload(AnalyticsTable table, MemoryStream stream);

			// Token: 0x06007F01 RID: 32513
			void ResetStats();

			// Token: 0x06007F02 RID: 32514
			AnalyticsManager.IUploader Resolve();
		}

		// Token: 0x0200162D RID: 5677
		private class NullUploaderImpl : AnalyticsManager.IUploader
		{
			// Token: 0x06007F03 RID: 32515 RVA: 0x002CCDA4 File Offset: 0x002CAFA4
			public NullUploaderImpl(TimeSpan simulatedUploadTime = default(TimeSpan))
			{
				this.simulatedUploadTime = simulatedUploadTime;
			}

			// Token: 0x17000AB7 RID: 2743
			// (get) Token: 0x06007F04 RID: 32516 RVA: 0x002CCDC0 File Offset: 0x002CAFC0
			public bool Enabled
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000AB8 RID: 2744
			// (get) Token: 0x06007F05 RID: 32517 RVA: 0x002CCDC4 File Offset: 0x002CAFC4
			public string Name
			{
				get
				{
					return "Null";
				}
			}

			// Token: 0x17000AB9 RID: 2745
			// (get) Token: 0x06007F06 RID: 32518 RVA: 0x002CCDCC File Offset: 0x002CAFCC
			public bool IsCompressed
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000ABA RID: 2746
			// (get) Token: 0x06007F07 RID: 32519 RVA: 0x002CCDD0 File Offset: 0x002CAFD0
			public long BytesUploaded
			{
				get
				{
					return this.bytesUploaded;
				}
			}

			// Token: 0x17000ABB RID: 2747
			// (get) Token: 0x06007F08 RID: 32520 RVA: 0x002CCDD8 File Offset: 0x002CAFD8
			public int ItemsSerialized
			{
				get
				{
					return this.accumulator.ItemsWritten;
				}
			}

			// Token: 0x17000ABC RID: 2748
			// (get) Token: 0x06007F09 RID: 32521 RVA: 0x002CCDE8 File Offset: 0x002CAFE8
			public long BytesSerialized
			{
				get
				{
					return this.accumulator.BytesWritten;
				}
			}

			// Token: 0x06007F0A RID: 32522 RVA: 0x002CCDF8 File Offset: 0x002CAFF8
			public AnalyticsManager.IAccumulator GetAccumulatorFor(AnalyticsTable table)
			{
				return this.accumulator;
			}

			// Token: 0x06007F0B RID: 32523 RVA: 0x002CCE00 File Offset: 0x002CB000
			public Task Upload(AnalyticsTable table, MemoryStream stream)
			{
				AnalyticsManager.NullUploaderImpl.<Upload>d__17 <Upload>d__;
				<Upload>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Upload>d__.<>4__this = this;
				<Upload>d__.stream = stream;
				<Upload>d__.<>1__state = -1;
				<Upload>d__.<>t__builder.Start<AnalyticsManager.NullUploaderImpl.<Upload>d__17>(ref <Upload>d__);
				return <Upload>d__.<>t__builder.Task;
			}

			// Token: 0x06007F0C RID: 32524 RVA: 0x002CCE4C File Offset: 0x002CB04C
			public void ResetStats()
			{
				this.bytesUploaded = 0L;
				this.accumulator.ResetStats();
			}

			// Token: 0x06007F0D RID: 32525 RVA: 0x002CCE64 File Offset: 0x002CB064
			public AnalyticsManager.IUploader Resolve()
			{
				return this;
			}

			// Token: 0x04007964 RID: 31076
			private AnalyticsManager.JsonAccumulator accumulator = new AnalyticsManager.JsonAccumulator();

			// Token: 0x04007965 RID: 31077
			private TimeSpan simulatedUploadTime;

			// Token: 0x04007966 RID: 31078
			private long bytesUploaded;
		}

		// Token: 0x0200162F RID: 5679
		private class FPUploaderImpl : AnalyticsManager.IUploader
		{
			// Token: 0x17000ABD RID: 2749
			// (get) Token: 0x06007F10 RID: 32528 RVA: 0x002CD010 File Offset: 0x002CB210
			public bool Enabled
			{
				get
				{
					if (Analytics.DryRun)
					{
						return true;
					}
					bool? flag2;
					if (!this.isClient)
					{
						Manifest manifest = Application.Manifest;
						bool? flag;
						if (manifest == null)
						{
							flag = null;
						}
						else
						{
							FeaturesInfo features = manifest.Features;
							flag = ((features != null) ? new bool?(features.ServerAnalytics) : null);
						}
						flag2 = flag;
						return flag2.GetValueOrDefault();
					}
					Manifest manifest2 = Application.Manifest;
					bool? flag3;
					if (manifest2 == null)
					{
						flag3 = null;
					}
					else
					{
						FeaturesInfo features2 = manifest2.Features;
						flag3 = ((features2 != null) ? new bool?(features2.ClientAnalytics) : null);
					}
					flag2 = flag3;
					return flag2.GetValueOrDefault() && PlatformService.Instance.IsValid;
				}
			}

			// Token: 0x17000ABE RID: 2750
			// (get) Token: 0x06007F11 RID: 32529 RVA: 0x002CD0B4 File Offset: 0x002CB2B4
			public string Name
			{
				get
				{
					if (!this.isClient)
					{
						return "FPApi(server)";
					}
					return "FPApi(client)";
				}
			}

			// Token: 0x17000ABF RID: 2751
			// (get) Token: 0x06007F12 RID: 32530 RVA: 0x002CD0CC File Offset: 0x002CB2CC
			public bool IsCompressed
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000AC0 RID: 2752
			// (get) Token: 0x06007F13 RID: 32531 RVA: 0x002CD0D0 File Offset: 0x002CB2D0
			public long BytesUploaded
			{
				get
				{
					return this.bytesUploaded;
				}
			}

			// Token: 0x17000AC1 RID: 2753
			// (get) Token: 0x06007F14 RID: 32532 RVA: 0x002CD0D8 File Offset: 0x002CB2D8
			public int ItemsSerialized
			{
				get
				{
					int num = 0;
					foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.JsonAccumulator> keyValuePair in this.accumulators)
					{
						AnalyticsTable analyticsTable;
						AnalyticsManager.JsonAccumulator jsonAccumulator;
						keyValuePair.Deconstruct(out analyticsTable, out jsonAccumulator);
						AnalyticsManager.JsonAccumulator jsonAccumulator2 = jsonAccumulator;
						num += jsonAccumulator2.ItemsWritten;
					}
					return num;
				}
			}

			// Token: 0x17000AC2 RID: 2754
			// (get) Token: 0x06007F15 RID: 32533 RVA: 0x002CD140 File Offset: 0x002CB340
			public long BytesSerialized
			{
				get
				{
					long num = 0L;
					foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.JsonAccumulator> keyValuePair in this.accumulators)
					{
						AnalyticsTable analyticsTable;
						AnalyticsManager.JsonAccumulator jsonAccumulator;
						keyValuePair.Deconstruct(out analyticsTable, out jsonAccumulator);
						AnalyticsManager.JsonAccumulator jsonAccumulator2 = jsonAccumulator;
						num += jsonAccumulator2.BytesWritten;
					}
					return num;
				}
			}

			// Token: 0x06007F16 RID: 32534 RVA: 0x002CD1A8 File Offset: 0x002CB3A8
			public FPUploaderImpl(bool isClient)
			{
				this.isClient = isClient;
			}

			// Token: 0x06007F17 RID: 32535 RVA: 0x002CD1D0 File Offset: 0x002CB3D0
			public AnalyticsManager.IAccumulator GetAccumulatorFor(AnalyticsTable table)
			{
				AnalyticsManager.JsonAccumulator result;
				if (this.accumulators.TryGetValue(table, out result))
				{
					return result;
				}
				if (table.Mode != AnalyticsDocumentMode.JSON)
				{
					Debug.LogWarning(string.Format("FPUploader only supports JSON serialization, ignoring {0}'s {1}", table.Name, table.Mode));
				}
				AnalyticsManager.JsonAccumulator jsonAccumulator = new AnalyticsManager.JsonAccumulator();
				this.accumulators.Add(table, jsonAccumulator);
				return jsonAccumulator;
			}

			// Token: 0x06007F18 RID: 32536 RVA: 0x002CD22C File Offset: 0x002CB42C
			public Task Upload(AnalyticsTable table, MemoryStream stream)
			{
				AnalyticsManager.FPUploaderImpl.<Upload>d__19 <Upload>d__;
				<Upload>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Upload>d__.<>4__this = this;
				<Upload>d__.table = table;
				<Upload>d__.stream = stream;
				<Upload>d__.<>1__state = -1;
				<Upload>d__.<>t__builder.Start<AnalyticsManager.FPUploaderImpl.<Upload>d__19>(ref <Upload>d__);
				return <Upload>d__.<>t__builder.Task;
			}

			// Token: 0x06007F19 RID: 32537 RVA: 0x002CD280 File Offset: 0x002CB480
			public void ResetStats()
			{
				this.bytesUploaded = 0L;
				foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.JsonAccumulator> keyValuePair in this.accumulators)
				{
					AnalyticsTable analyticsTable;
					AnalyticsManager.JsonAccumulator jsonAccumulator;
					keyValuePair.Deconstruct(out analyticsTable, out jsonAccumulator);
					jsonAccumulator.ResetStats();
				}
			}

			// Token: 0x06007F1A RID: 32538 RVA: 0x002CD2E8 File Offset: 0x002CB4E8
			public AnalyticsManager.IUploader Resolve()
			{
				return this;
			}

			// Token: 0x0400796C RID: 31084
			private static readonly MediaTypeHeaderValue JsonContentType = new MediaTypeHeaderValue("application/json")
			{
				CharSet = Encoding.UTF8.WebName
			};

			// Token: 0x0400796D RID: 31085
			private Dictionary<AnalyticsTable, AnalyticsManager.JsonAccumulator> accumulators = new Dictionary<AnalyticsTable, AnalyticsManager.JsonAccumulator>();

			// Token: 0x0400796E RID: 31086
			private HttpClient httpClient = new HttpClient();

			// Token: 0x0400796F RID: 31087
			private long bytesUploaded;

			// Token: 0x04007970 RID: 31088
			private bool isClient;
		}

		// Token: 0x02001631 RID: 5681
		private class AzureBulkUploaderImpl : AnalyticsManager.IUploader
		{
			// Token: 0x17000AC3 RID: 2755
			// (get) Token: 0x06007F1E RID: 32542 RVA: 0x002CD760 File Offset: 0x002CB960
			public bool Enabled
			{
				get
				{
					return Analytics.DryRun || this.CanCreateContainerClient();
				}
			}

			// Token: 0x17000AC4 RID: 2756
			// (get) Token: 0x06007F1F RID: 32543 RVA: 0x002CD774 File Offset: 0x002CB974
			public string Name
			{
				get
				{
					return "Azure";
				}
			}

			// Token: 0x17000AC5 RID: 2757
			// (get) Token: 0x06007F20 RID: 32544 RVA: 0x002CD77C File Offset: 0x002CB97C
			public bool IsCompressed
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000AC6 RID: 2758
			// (get) Token: 0x06007F21 RID: 32545 RVA: 0x002CD780 File Offset: 0x002CB980
			public long BytesUploaded
			{
				get
				{
					return this.bytesUploaded;
				}
			}

			// Token: 0x17000AC7 RID: 2759
			// (get) Token: 0x06007F22 RID: 32546 RVA: 0x002CD788 File Offset: 0x002CB988
			public int ItemsSerialized
			{
				get
				{
					int num = 0;
					foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.BulkAccumulator> keyValuePair in this.accumulators)
					{
						AnalyticsTable analyticsTable;
						AnalyticsManager.BulkAccumulator bulkAccumulator;
						keyValuePair.Deconstruct(out analyticsTable, out bulkAccumulator);
						AnalyticsManager.BulkAccumulator bulkAccumulator2 = bulkAccumulator;
						num += bulkAccumulator2.ItemsWritten;
					}
					return num;
				}
			}

			// Token: 0x17000AC8 RID: 2760
			// (get) Token: 0x06007F23 RID: 32547 RVA: 0x002CD7F0 File Offset: 0x002CB9F0
			public long BytesSerialized
			{
				get
				{
					long num = 0L;
					foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.BulkAccumulator> keyValuePair in this.accumulators)
					{
						AnalyticsTable analyticsTable;
						AnalyticsManager.BulkAccumulator bulkAccumulator;
						keyValuePair.Deconstruct(out analyticsTable, out bulkAccumulator);
						AnalyticsManager.BulkAccumulator bulkAccumulator2 = bulkAccumulator;
						num += bulkAccumulator2.BytesWritten;
					}
					return num;
				}
			}

			// Token: 0x06007F24 RID: 32548 RVA: 0x002CD858 File Offset: 0x002CBA58
			public AnalyticsManager.IAccumulator GetAccumulatorFor(AnalyticsTable table)
			{
				AnalyticsManager.BulkAccumulator result;
				if (this.accumulators.TryGetValue(table, out result))
				{
					return result;
				}
				AnalyticsManager.BulkAccumulator bulkAccumulator = new AnalyticsManager.BulkAccumulator();
				this.accumulators.Add(table, bulkAccumulator);
				return bulkAccumulator;
			}

			// Token: 0x06007F25 RID: 32549 RVA: 0x002CD88C File Offset: 0x002CBA8C
			public Task Upload(AnalyticsTable table, MemoryStream stream)
			{
				AnalyticsManager.AzureBulkUploaderImpl.<Upload>d__21 <Upload>d__;
				<Upload>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
				<Upload>d__.<>4__this = this;
				<Upload>d__.table = table;
				<Upload>d__.stream = stream;
				<Upload>d__.<>1__state = -1;
				<Upload>d__.<>t__builder.Start<AnalyticsManager.AzureBulkUploaderImpl.<Upload>d__21>(ref <Upload>d__);
				return <Upload>d__.<>t__builder.Task;
			}

			// Token: 0x06007F26 RID: 32550 RVA: 0x002CD8E0 File Offset: 0x002CBAE0
			private BlobContainerClient CreateContainerClient()
			{
				BlobContainerClient result;
				if (!string.IsNullOrEmpty(Analytics.BulkUploadConnectionString))
				{
					result = new BlobContainerClient(new Uri(Analytics.BulkUploadConnectionString), null);
					this.usedBulkUploadConnectionString = Analytics.BulkUploadConnectionString;
					this.usedBulkContainerUrl = string.Empty;
					this.usedAzureTenantId = string.Empty;
					this.usedAzureClientId = string.Empty;
					this.usedAzureClientSecret = string.Empty;
				}
				else
				{
					if (string.IsNullOrEmpty(Analytics.AzureTenantId) || string.IsNullOrEmpty(Analytics.AzureClientId) || string.IsNullOrEmpty(Analytics.AzureClientSecret))
					{
						Debug.Log("analytics_bulk_container_url set but missing Azure AD credentials, disabling bulk uploader.");
						return null;
					}
					ClientSecretCredential credential = new ClientSecretCredential(Analytics.AzureTenantId, Analytics.AzureClientId, Analytics.AzureClientSecret);
					result = new BlobContainerClient(new Uri(Analytics.BulkContainerUrl), credential, null);
					this.usedBulkUploadConnectionString = string.Empty;
					this.usedBulkContainerUrl = Analytics.BulkContainerUrl;
					this.usedAzureTenantId = Analytics.AzureTenantId;
					this.usedAzureClientId = Analytics.AzureClientId;
					this.usedAzureClientSecret = Analytics.AzureClientSecret;
				}
				return result;
			}

			// Token: 0x06007F27 RID: 32551 RVA: 0x002CD9D8 File Offset: 0x002CBBD8
			private bool CanCreateContainerClient()
			{
				return !string.IsNullOrEmpty(Analytics.BulkUploadConnectionString) || (!string.IsNullOrEmpty(Analytics.BulkContainerUrl) && !string.IsNullOrEmpty(Analytics.AzureTenantId) && !string.IsNullOrEmpty(Analytics.AzureClientId) && !string.IsNullOrEmpty(Analytics.AzureClientSecret));
			}

			// Token: 0x06007F28 RID: 32552 RVA: 0x002CDA28 File Offset: 0x002CBC28
			private bool HasEndpointChanged()
			{
				return Analytics.BulkUploadConnectionString != this.usedBulkUploadConnectionString || Analytics.BulkContainerUrl != this.usedBulkContainerUrl || Analytics.AzureTenantId != this.usedAzureTenantId || Analytics.AzureClientId != this.usedAzureClientId || Analytics.AzureClientSecret != this.usedAzureClientSecret;
			}

			// Token: 0x06007F29 RID: 32553 RVA: 0x002CDA90 File Offset: 0x002CBC90
			public void ResetStats()
			{
				this.bytesUploaded = 0L;
				foreach (KeyValuePair<AnalyticsTable, AnalyticsManager.BulkAccumulator> keyValuePair in this.accumulators)
				{
					AnalyticsTable analyticsTable;
					AnalyticsManager.BulkAccumulator bulkAccumulator;
					keyValuePair.Deconstruct(out analyticsTable, out bulkAccumulator);
					bulkAccumulator.ResetStats();
				}
			}

			// Token: 0x06007F2A RID: 32554 RVA: 0x002CDAF8 File Offset: 0x002CBCF8
			public AnalyticsManager.IUploader Resolve()
			{
				return this;
			}

			// Token: 0x0400797A RID: 31098
			private Dictionary<AnalyticsTable, AnalyticsManager.BulkAccumulator> accumulators = new Dictionary<AnalyticsTable, AnalyticsManager.BulkAccumulator>();

			// Token: 0x0400797B RID: 31099
			private BlobContainerClient containerClient;

			// Token: 0x0400797C RID: 31100
			private long bytesUploaded;

			// Token: 0x0400797D RID: 31101
			private string usedBulkUploadConnectionString = string.Empty;

			// Token: 0x0400797E RID: 31102
			private string usedBulkContainerUrl = string.Empty;

			// Token: 0x0400797F RID: 31103
			private string usedAzureTenantId = string.Empty;

			// Token: 0x04007980 RID: 31104
			private string usedAzureClientId = string.Empty;

			// Token: 0x04007981 RID: 31105
			private string usedAzureClientSecret = string.Empty;
		}

		// Token: 0x02001633 RID: 5683
		public class FallbackUploader : AnalyticsManager.IUploader
		{
			// Token: 0x06007F2E RID: 32558 RVA: 0x002CDE48 File Offset: 0x002CC048
			public FallbackUploader(AnalyticsManager.IUploader primaryUploader, AnalyticsManager.IUploader fallbackUploader)
			{
				this.primaryUploader = primaryUploader;
				this.fallbackUploader = fallbackUploader;
				this.name = primaryUploader.Name + "->" + fallbackUploader.Name;
			}

			// Token: 0x17000AC9 RID: 2761
			// (get) Token: 0x06007F2F RID: 32559 RVA: 0x002CDE7C File Offset: 0x002CC07C
			public bool Enabled
			{
				get
				{
					return this.primaryUploader.Enabled || this.fallbackUploader.Enabled;
				}
			}

			// Token: 0x17000ACA RID: 2762
			// (get) Token: 0x06007F30 RID: 32560 RVA: 0x002CDE98 File Offset: 0x002CC098
			public string Name
			{
				get
				{
					return this.name;
				}
			}

			// Token: 0x17000ACB RID: 2763
			// (get) Token: 0x06007F31 RID: 32561 RVA: 0x002CDEA0 File Offset: 0x002CC0A0
			public bool IsCompressed
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000ACC RID: 2764
			// (get) Token: 0x06007F32 RID: 32562 RVA: 0x002CDEA4 File Offset: 0x002CC0A4
			public long BytesUploaded
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x06007F33 RID: 32563 RVA: 0x002CDEA8 File Offset: 0x002CC0A8
			public int ItemsSerialized
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x06007F34 RID: 32564 RVA: 0x002CDEAC File Offset: 0x002CC0AC
			public long BytesSerialized
			{
				get
				{
					return 0L;
				}
			}

			// Token: 0x06007F35 RID: 32565 RVA: 0x002CDEB0 File Offset: 0x002CC0B0
			public AnalyticsManager.IAccumulator GetAccumulatorFor(AnalyticsTable table)
			{
				if (!this.DisablePrimary && this.primaryUploader.Enabled)
				{
					return this.primaryUploader.GetAccumulatorFor(table);
				}
				return this.fallbackUploader.GetAccumulatorFor(table);
			}

			// Token: 0x06007F36 RID: 32566 RVA: 0x002CDEE0 File Offset: 0x002CC0E0
			public Task Upload(AnalyticsTable table, MemoryStream stream)
			{
				if (!this.DisablePrimary && this.primaryUploader.Enabled)
				{
					return this.primaryUploader.Upload(table, stream);
				}
				return this.fallbackUploader.Upload(table, stream);
			}

			// Token: 0x06007F37 RID: 32567 RVA: 0x002CDF14 File Offset: 0x002CC114
			public void ResetStats()
			{
				this.primaryUploader.ResetStats();
				this.fallbackUploader.ResetStats();
			}

			// Token: 0x06007F38 RID: 32568 RVA: 0x002CDF2C File Offset: 0x002CC12C
			public AnalyticsManager.IUploader Resolve()
			{
				if (this.primaryUploader.Enabled)
				{
					return this.primaryUploader.Resolve();
				}
				return this.fallbackUploader.Resolve();
			}

			// Token: 0x0400798A RID: 31114
			private AnalyticsManager.IUploader primaryUploader;

			// Token: 0x0400798B RID: 31115
			private AnalyticsManager.IUploader fallbackUploader;

			// Token: 0x0400798C RID: 31116
			private string name;

			// Token: 0x0400798D RID: 31117
			public bool DisablePrimary;
		}

		// Token: 0x02001634 RID: 5684
		public struct TelemStats
		{
			// Token: 0x0400798E RID: 31118
			public int SerializedCount;

			// Token: 0x0400798F RID: 31119
			public long SerializedSize;

			// Token: 0x04007990 RID: 31120
			public long UploadedSize;

			// Token: 0x04007991 RID: 31121
			public int QueueCount;

			// Token: 0x04007992 RID: 31122
			public int MaxQueueCount;
		}

		// Token: 0x02001635 RID: 5685
		public struct UploadingTable
		{
			// Token: 0x04007993 RID: 31123
			public AnalyticsTable Table;

			// Token: 0x04007994 RID: 31124
			public AnalyticsManager.IUploader Uploader;
		}
	}
}
