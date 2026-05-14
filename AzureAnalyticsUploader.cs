using System;
using System.Collections.Concurrent;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using ConVar;
using Cysharp.Text;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x02001639 RID: 5689
	public class AzureAnalyticsUploader : Facepunch.Pool.IPooled
	{
		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06007F48 RID: 32584 RVA: 0x002CE19C File Offset: 0x002CC39C
		// (set) Token: 0x06007F49 RID: 32585 RVA: 0x002CE1A4 File Offset: 0x002CC3A4
		public TimeSpan LoopDelay { get; set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06007F4A RID: 32586 RVA: 0x002CE1B0 File Offset: 0x002CC3B0
		// (set) Token: 0x06007F4B RID: 32587 RVA: 0x002CE1B8 File Offset: 0x002CC3B8
		public DateTime Expiry { get; private set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06007F4C RID: 32588 RVA: 0x002CE1C4 File Offset: 0x002CC3C4
		// (set) Token: 0x06007F4D RID: 32589 RVA: 0x002CE1CC File Offset: 0x002CC3CC
		public bool StrictMode { get; set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06007F4E RID: 32590 RVA: 0x002CE1D8 File Offset: 0x002CC3D8
		// (set) Token: 0x06007F4F RID: 32591 RVA: 0x002CE1E0 File Offset: 0x002CC3E0
		public AnalyticsDocumentMode DocumentMode { get; private set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06007F50 RID: 32592 RVA: 0x002CE1EC File Offset: 0x002CC3EC
		// (set) Token: 0x06007F51 RID: 32593 RVA: 0x002CE1F4 File Offset: 0x002CC3F4
		public bool UseJsonDataObject { get; set; }

		// Token: 0x06007F52 RID: 32594 RVA: 0x002CE200 File Offset: 0x002CC400
		public AzureAnalyticsUploader()
		{
			this.Writer = ZString.CreateUtf8StringBuilder();
		}

		// Token: 0x06007F53 RID: 32595 RVA: 0x002CE240 File Offset: 0x002CC440
		public void EnterPool()
		{
			this.disposed = true;
		}

		// Token: 0x06007F54 RID: 32596 RVA: 0x002CE24C File Offset: 0x002CC44C
		private void Initialize()
		{
			this.LoopDelay = TimeSpan.FromMilliseconds(250.0);
			this.Expiry = DateTime.MinValue;
			this.StrictMode = false;
			this.UseJsonDataObject = false;
			this.DocumentMode = AnalyticsDocumentMode.JSON;
			this.EmptyUploadQueue();
			this._blobClient = null;
			this.Stream = null;
			this.ZipStream = null;
			this.disposed = false;
		}

		// Token: 0x06007F55 RID: 32597 RVA: 0x002CE2B0 File Offset: 0x002CC4B0
		public void LeavePool()
		{
			this.Initialize();
		}

		// Token: 0x06007F56 RID: 32598 RVA: 0x002CE2B8 File Offset: 0x002CC4B8
		public bool TryFlush()
		{
			if (this.Expiry >= DateTime.UtcNow)
			{
				return false;
			}
			this.disposed = true;
			return true;
		}

		// Token: 0x06007F57 RID: 32599 RVA: 0x002CE2D8 File Offset: 0x002CC4D8
		public static AzureAnalyticsUploader Create(string table, TimeSpan timeout, AnalyticsDocumentMode mode = AnalyticsDocumentMode.JSON)
		{
			AzureAnalyticsUploader azureAnalyticsUploader;
			if (AzureAnalyticsUploader.UsePooling)
			{
				azureAnalyticsUploader = Facepunch.Pool.Get<AzureAnalyticsUploader>();
			}
			else
			{
				azureAnalyticsUploader = new AzureAnalyticsUploader();
				azureAnalyticsUploader.Initialize();
			}
			azureAnalyticsUploader.Expiry = DateTime.UtcNow + timeout;
			azureAnalyticsUploader.DocumentMode = mode;
			if (string.IsNullOrEmpty(Analytics.GetContainerUrl()))
			{
				Debug.Log("No analytics_bulk_container_url or analytics_bulk_connection_string set, disabling bulk uploader.");
				azureAnalyticsUploader.disposed = true;
				return azureAnalyticsUploader;
			}
			string str = (mode == AnalyticsDocumentMode.JSON) ? ".json" : ".csv";
			string blobName = Path.Combine(table, ConVar.Server.server_id, Guid.NewGuid().ToString("N") + str + ".gz");
			BlobContainerClient blobContainerClient;
			if (!string.IsNullOrEmpty(Analytics.BulkUploadConnectionString))
			{
				blobContainerClient = new BlobContainerClient(new Uri(Analytics.BulkUploadConnectionString), null);
			}
			else
			{
				if (string.IsNullOrEmpty(Analytics.AzureTenantId) || string.IsNullOrEmpty(Analytics.AzureClientId) || string.IsNullOrEmpty(Analytics.AzureClientSecret))
				{
					Debug.Log("analytics_bulk_container_url set but missing Azure AD credentials, disabling bulk uploader.");
					azureAnalyticsUploader.disposed = true;
					return azureAnalyticsUploader;
				}
				if (AzureAnalyticsUploader.Credential == null)
				{
					AzureAnalyticsUploader.Credential = new ClientSecretCredential(Analytics.AzureTenantId, Analytics.AzureClientId, Analytics.AzureClientSecret);
				}
				blobContainerClient = new BlobContainerClient(new Uri(Analytics.BulkContainerUrl), AzureAnalyticsUploader.Credential, null);
			}
			azureAnalyticsUploader._blobClient = blobContainerClient.GetBlobClient(blobName);
			Task.Run(new Func<Task>(azureAnalyticsUploader.UploadThread));
			return azureAnalyticsUploader;
		}

		// Token: 0x06007F58 RID: 32600 RVA: 0x002CE420 File Offset: 0x002CC620
		public void Append(EventRecord record)
		{
			if (!this.disposed)
			{
				this.queue.Enqueue(record);
				return;
			}
			if (this.StrictMode)
			{
				throw new Exception("Trying to append to a disposed uploader: make sure to dispose the uploader properly!");
			}
			record.MarkSubmitted();
			Facepunch.Pool.Free<EventRecord>(ref record);
		}

		// Token: 0x06007F59 RID: 32601 RVA: 0x002CE458 File Offset: 0x002CC658
		private Task CreateBlobAsync()
		{
			AzureAnalyticsUploader.<CreateBlobAsync>d__37 <CreateBlobAsync>d__;
			<CreateBlobAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<CreateBlobAsync>d__.<>4__this = this;
			<CreateBlobAsync>d__.<>1__state = -1;
			<CreateBlobAsync>d__.<>t__builder.Start<AzureAnalyticsUploader.<CreateBlobAsync>d__37>(ref <CreateBlobAsync>d__);
			return <CreateBlobAsync>d__.<>t__builder.Task;
		}

		// Token: 0x06007F5A RID: 32602 RVA: 0x002CE49C File Offset: 0x002CC69C
		private Task UploadThread()
		{
			AzureAnalyticsUploader.<UploadThread>d__38 <UploadThread>d__;
			<UploadThread>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<UploadThread>d__.<>4__this = this;
			<UploadThread>d__.<>1__state = -1;
			<UploadThread>d__.<>t__builder.Start<AzureAnalyticsUploader.<UploadThread>d__38>(ref <UploadThread>d__);
			return <UploadThread>d__.<>t__builder.Task;
		}

		// Token: 0x06007F5B RID: 32603 RVA: 0x002CE4E0 File Offset: 0x002CC6E0
		private void EmptyUploadQueue()
		{
			EventRecord eventRecord;
			while (this.queue.TryDequeue(out eventRecord))
			{
				eventRecord.MarkSubmitted();
				Facepunch.Pool.Free<EventRecord>(ref eventRecord);
			}
		}

		// Token: 0x06007F5C RID: 32604 RVA: 0x002CE50C File Offset: 0x002CC70C
		private Task DisposeStreamsAsync()
		{
			AzureAnalyticsUploader.<DisposeStreamsAsync>d__40 <DisposeStreamsAsync>d__;
			<DisposeStreamsAsync>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
			<DisposeStreamsAsync>d__.<>4__this = this;
			<DisposeStreamsAsync>d__.<>1__state = -1;
			<DisposeStreamsAsync>d__.<>t__builder.Start<AzureAnalyticsUploader.<DisposeStreamsAsync>d__40>(ref <DisposeStreamsAsync>d__);
			return <DisposeStreamsAsync>d__.<>t__builder.Task;
		}

		// Token: 0x040079A0 RID: 31136
		public static bool UsePooling = false;

		// Token: 0x040079A1 RID: 31137
		public static int SmallBufferSendLimit = 16384;

		// Token: 0x040079A2 RID: 31138
		public static ClientSecretCredential Credential;

		// Token: 0x040079A8 RID: 31144
		private ConcurrentQueue<EventRecord> queue = new ConcurrentQueue<EventRecord>();

		// Token: 0x040079A9 RID: 31145
		private BlobClient _blobClient;

		// Token: 0x040079AA RID: 31146
		private Stream Stream;

		// Token: 0x040079AB RID: 31147
		private GZipStream ZipStream;

		// Token: 0x040079AC RID: 31148
		private Utf8ValueStringBuilder Writer;

		// Token: 0x040079AD RID: 31149
		private bool disposed;

		// Token: 0x040079AE RID: 31150
		private BlobOpenWriteOptions blobWriteOptions = new BlobOpenWriteOptions
		{
			HttpHeaders = new BlobHttpHeaders
			{
				ContentEncoding = "gzip"
			}
		};
	}
}
