using System;
using System.Collections.Generic;
using System.Diagnostics;
using Facepunch;
using Network;

namespace CompanionServer
{
	// Token: 0x020013F6 RID: 5110
	public class SubscriberList<TKey, TMessage> where TKey : IEquatable<TKey>
	{
		// Token: 0x06007522 RID: 29986 RVA: 0x00293928 File Offset: 0x00291B28
		public SubscriberList(IBroadcastSender<TMessage> sender, double? timeoutSeconds = null)
		{
			this._syncRoot = new object();
			this._subscriptions = new Dictionary<TKey, Dictionary<Connection, double>>();
			this._sender = sender;
			this._timeoutSeconds = timeoutSeconds;
			this._lastCleanup = Stopwatch.StartNew();
		}

		// Token: 0x06007523 RID: 29987 RVA: 0x00293960 File Offset: 0x00291B60
		public void Add(TKey key, Connection value)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				if (!this._subscriptions.TryGetValue(key, out dictionary))
				{
					dictionary = new Dictionary<Connection, double>();
					this._subscriptions.Add(key, dictionary);
				}
				dictionary[value] = TimeEx.realtimeSinceStartup;
			}
			this.CleanupExpired();
		}

		// Token: 0x06007524 RID: 29988 RVA: 0x002939D0 File Offset: 0x00291BD0
		public void Remove(TKey key, Connection value)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				if (this._subscriptions.TryGetValue(key, out dictionary))
				{
					dictionary.Remove(value);
					if (dictionary.Count == 0)
					{
						this._subscriptions.Remove(key);
					}
				}
			}
			this.CleanupExpired();
		}

		// Token: 0x06007525 RID: 29989 RVA: 0x00293A40 File Offset: 0x00291C40
		public void Clear(TKey key)
		{
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				if (this._subscriptions.TryGetValue(key, out dictionary))
				{
					dictionary.Clear();
				}
			}
		}

		// Token: 0x06007526 RID: 29990 RVA: 0x00293A90 File Offset: 0x00291C90
		public void Send(TKey key, TMessage message)
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			object syncRoot = this._syncRoot;
			List<Connection> list;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				if (!this._subscriptions.TryGetValue(key, out dictionary))
				{
					return;
				}
				list = Pool.Get<List<Connection>>();
				foreach (KeyValuePair<Connection, double> keyValuePair in dictionary)
				{
					if (this._timeoutSeconds == null || realtimeSinceStartup - keyValuePair.Value < this._timeoutSeconds.Value)
					{
						list.Add(keyValuePair.Key);
					}
				}
			}
			this._sender.BroadcastTo(list, message);
			Pool.FreeUnmanaged<Connection>(ref list);
		}

		// Token: 0x06007527 RID: 29991 RVA: 0x00293B68 File Offset: 0x00291D68
		public bool HasAnySubscribers(TKey key)
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				if (!this._subscriptions.TryGetValue(key, out dictionary))
				{
					return false;
				}
				foreach (KeyValuePair<Connection, double> keyValuePair in dictionary)
				{
					if (this._timeoutSeconds == null || realtimeSinceStartup - keyValuePair.Value < this._timeoutSeconds.Value)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06007528 RID: 29992 RVA: 0x00293C20 File Offset: 0x00291E20
		public bool HasSubscriber(TKey key, Connection target)
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				Dictionary<Connection, double> dictionary;
				double num;
				if (!this._subscriptions.TryGetValue(key, out dictionary) || !dictionary.TryGetValue(target, out num))
				{
					return false;
				}
				if (this._timeoutSeconds == null || realtimeSinceStartup - num < this._timeoutSeconds.Value)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06007529 RID: 29993 RVA: 0x00293CA8 File Offset: 0x00291EA8
		private void CleanupExpired()
		{
			if (this._timeoutSeconds == null || this._lastCleanup.Elapsed.TotalMinutes < 2.0)
			{
				return;
			}
			this._lastCleanup.Restart();
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			List<ValueTuple<TKey, Connection>> list = Pool.Get<List<ValueTuple<TKey, Connection>>>();
			object syncRoot = this._syncRoot;
			lock (syncRoot)
			{
				foreach (KeyValuePair<TKey, Dictionary<Connection, double>> keyValuePair in this._subscriptions)
				{
					foreach (KeyValuePair<Connection, double> keyValuePair2 in keyValuePair.Value)
					{
						if (realtimeSinceStartup - keyValuePair2.Value >= this._timeoutSeconds.Value)
						{
							list.Add(new ValueTuple<TKey, Connection>(keyValuePair.Key, keyValuePair2.Key));
						}
					}
				}
				foreach (ValueTuple<TKey, Connection> valueTuple in list)
				{
					TKey item = valueTuple.Item1;
					Connection item2 = valueTuple.Item2;
					this.Remove(item, item2);
				}
			}
			Pool.FreeUnmanaged<ValueTuple<TKey, Connection>>(ref list);
		}

		// Token: 0x04006E8B RID: 28299
		private readonly object _syncRoot;

		// Token: 0x04006E8C RID: 28300
		private readonly Dictionary<TKey, Dictionary<Connection, double>> _subscriptions;

		// Token: 0x04006E8D RID: 28301
		private readonly IBroadcastSender<TMessage> _sender;

		// Token: 0x04006E8E RID: 28302
		private readonly double? _timeoutSeconds;

		// Token: 0x04006E8F RID: 28303
		private readonly Stopwatch _lastCleanup;
	}
}
