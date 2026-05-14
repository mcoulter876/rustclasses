using System;
using System.Collections.Generic;
using Facepunch;
using Network;

namespace CompanionServer
{
	// Token: 0x020013D0 RID: 5072
	public class BanList<TKey>
	{
		// Token: 0x06007471 RID: 29809 RVA: 0x00290458 File Offset: 0x0028E658
		public BanList()
		{
			this._bans = new Dictionary<TKey, double>();
		}

		// Token: 0x06007472 RID: 29810 RVA: 0x0029046C File Offset: 0x0028E66C
		public void Ban(TKey key, double timeInSeconds)
		{
			Dictionary<TKey, double> bans = this._bans;
			lock (bans)
			{
				double num = TimeEx.realtimeSinceStartup + timeInSeconds;
				double val;
				if (this._bans.TryGetValue(key, out val))
				{
					num = Math.Max(num, val);
				}
				this._bans[key] = num;
			}
		}

		// Token: 0x06007473 RID: 29811 RVA: 0x002904D4 File Offset: 0x0028E6D4
		public bool IsBanned(TKey key)
		{
			Dictionary<TKey, double> bans = this._bans;
			bool result;
			lock (bans)
			{
				double num;
				if (!this._bans.TryGetValue(key, out num))
				{
					result = false;
				}
				else if (TimeEx.realtimeSinceStartup < num)
				{
					result = true;
				}
				else
				{
					this._bans.Remove(key);
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06007474 RID: 29812 RVA: 0x00290540 File Offset: 0x0028E740
		public void Cleanup()
		{
			double realtimeSinceStartup = TimeEx.realtimeSinceStartup;
			List<TKey> list = Pool.Get<List<TKey>>();
			Dictionary<TKey, double> bans = this._bans;
			lock (bans)
			{
				foreach (KeyValuePair<TKey, double> keyValuePair in this._bans)
				{
					if (realtimeSinceStartup >= keyValuePair.Value)
					{
						list.Add(keyValuePair.Key);
					}
				}
				foreach (TKey key in list)
				{
					this._bans.Remove(key);
				}
			}
			Pool.FreeUnmanaged<TKey>(ref list);
		}

		// Token: 0x04006DE8 RID: 28136
		private readonly Dictionary<TKey, double> _bans;
	}
}
