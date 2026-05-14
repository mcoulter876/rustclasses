using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading;
using UnityEngine;

namespace Facepunch.Rust
{
	// Token: 0x02001636 RID: 5686
	public class AnalyticsTable
	{
		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06007F39 RID: 32569 RVA: 0x002CDF54 File Offset: 0x002CC154
		public int QueueCount
		{
			get
			{
				return this.queueCount;
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06007F3A RID: 32570 RVA: 0x002CDF5C File Offset: 0x002CC15C
		public int MaxQueueCount
		{
			get
			{
				return this.maxQueueCount;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06007F3B RID: 32571 RVA: 0x002CDF64 File Offset: 0x002CC164
		public bool WantsUpload
		{
			get
			{
				return DateTime.Now > this.nextUploadStamp;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06007F3C RID: 32572 RVA: 0x002CDF78 File Offset: 0x002CC178
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06007F3D RID: 32573 RVA: 0x002CDF80 File Offset: 0x002CC180
		public bool UseJsonDataObject
		{
			get
			{
				return this.useJsonDataObject;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06007F3E RID: 32574 RVA: 0x002CDF88 File Offset: 0x002CC188
		public AnalyticsDocumentMode Mode
		{
			get
			{
				return this.mode;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06007F3F RID: 32575 RVA: 0x002CDF90 File Offset: 0x002CC190
		// (set) Token: 0x06007F40 RID: 32576 RVA: 0x002CDF98 File Offset: 0x002CC198
		public TimeSpan UploadInterval
		{
			get
			{
				return this.uploadInterval;
			}
			set
			{
				this.nextUploadStamp -= this.uploadInterval;
				this.uploadInterval = value;
				this.nextUploadStamp += this.uploadInterval;
			}
		}

		// Token: 0x06007F41 RID: 32577 RVA: 0x002CDFD0 File Offset: 0x002CC1D0
		public AnalyticsTable(string tableName, TimeSpan uploadInterval, AnalyticsDocumentMode mode = AnalyticsDocumentMode.JSON, bool useJsonDataObject = false)
		{
			this.name = tableName;
			this.uploadInterval = uploadInterval;
			this.nextUploadStamp = DateTime.Now + uploadInterval;
			this.mode = mode;
			this.useJsonDataObject = useJsonDataObject;
		}

		// Token: 0x06007F42 RID: 32578 RVA: 0x002CE01C File Offset: 0x002CC21C
		public void Append(EventRecord record)
		{
			this.records.Add(record);
			int num = Interlocked.Increment(ref this.queueCount);
			int num2;
			do
			{
				num2 = this.maxQueueCount;
			}
			while (num > num2 && Interlocked.CompareExchange(ref this.maxQueueCount, num, num2) != num2);
		}

		// Token: 0x06007F43 RID: 32579 RVA: 0x002CE05C File Offset: 0x002CC25C
		public void Clear()
		{
			EventRecord eventRecord;
			while (this.records.TryTake(out eventRecord))
			{
				eventRecord.MarkSubmitted();
				Pool.Free<EventRecord>(ref eventRecord);
			}
			this.queueCount = 0;
		}

		// Token: 0x06007F44 RID: 32580 RVA: 0x002CE090 File Offset: 0x002CC290
		public MemoryStream Accumulate(AnalyticsManager.IAccumulator accumulator, bool forceConsume)
		{
			MemoryStream result;
			using (TimeWarning.New("AnalyticsTable.Accumulate", 0))
			{
				int num = 0;
				EventRecord eventRecord;
				while (this.records.TryTake(out eventRecord))
				{
					accumulator.Accumulate(this, eventRecord);
					eventRecord.MarkSubmitted();
					Pool.Free<EventRecord>(ref eventRecord);
					num++;
				}
				Interlocked.Add(ref this.queueCount, -num);
				MemoryStream memoryStream = null;
				if (accumulator.HasPending)
				{
					if (this.WantsUpload || forceConsume)
					{
						this.UpdateNextUploadTime();
						memoryStream = accumulator.Consume(this);
					}
					if (Analytics.Log)
					{
						string text = accumulator.ConsumeLogs();
						if (!string.IsNullOrEmpty(text))
						{
							Debug.Log(string.Format("{0} appending {1} bytes:\n{2}", this.Name, text.Length, text));
						}
					}
				}
				result = memoryStream;
			}
			return result;
		}

		// Token: 0x06007F45 RID: 32581 RVA: 0x002CE164 File Offset: 0x002CC364
		public void UpdateNextUploadTime()
		{
			this.nextUploadStamp = DateTime.Now + this.uploadInterval;
		}

		// Token: 0x06007F46 RID: 32582 RVA: 0x002CE17C File Offset: 0x002CC37C
		public void ResetStats()
		{
			this.queueCount = 0;
			this.maxQueueCount = 0;
		}

		// Token: 0x04007995 RID: 31125
		private string name;

		// Token: 0x04007996 RID: 31126
		private TimeSpan uploadInterval;

		// Token: 0x04007997 RID: 31127
		private DateTime nextUploadStamp;

		// Token: 0x04007998 RID: 31128
		private AnalyticsDocumentMode mode;

		// Token: 0x04007999 RID: 31129
		private bool useJsonDataObject;

		// Token: 0x0400799A RID: 31130
		private int queueCount;

		// Token: 0x0400799B RID: 31131
		private int maxQueueCount;

		// Token: 0x0400799C RID: 31132
		private ConcurrentBag<EventRecord> records = new ConcurrentBag<EventRecord>();
	}
}
