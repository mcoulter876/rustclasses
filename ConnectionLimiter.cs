using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using ConVar;
using Facepunch;

namespace CompanionServer
{
	// Token: 0x020013D9 RID: 5081
	public class ConnectionLimiter
	{
		// Token: 0x060074AE RID: 29870 RVA: 0x0029141C File Offset: 0x0028F61C
		public ConnectionLimiter()
		{
			this._sync = new object();
			this._addressCounts = new Dictionary<IPAddress, int>();
			this._overallCount = 0;
		}

		// Token: 0x060074AF RID: 29871 RVA: 0x00291444 File Offset: 0x0028F644
		public bool TryAdd(IPAddress address)
		{
			if (address == null)
			{
				return false;
			}
			object sync = this._sync;
			bool result;
			lock (sync)
			{
				if (this._overallCount >= ConVar.App.maxconnections)
				{
					result = false;
				}
				else
				{
					int num;
					if (this._addressCounts.TryGetValue(address, out num))
					{
						if (num >= ConVar.App.maxconnectionsperip)
						{
							return false;
						}
						this._addressCounts[address] = num + 1;
					}
					else
					{
						this._addressCounts.Add(address, 1);
					}
					this._overallCount++;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060074B0 RID: 29872 RVA: 0x002914E0 File Offset: 0x0028F6E0
		public void Remove(IPAddress address)
		{
			if (address == null)
			{
				return;
			}
			object sync = this._sync;
			lock (sync)
			{
				int num;
				if (this._addressCounts.TryGetValue(address, out num))
				{
					if (num <= 1)
					{
						this._addressCounts.Remove(address);
					}
					else
					{
						this._addressCounts[address] = num - 1;
					}
					this._overallCount--;
				}
			}
		}

		// Token: 0x060074B1 RID: 29873 RVA: 0x00291560 File Offset: 0x0028F760
		public void Clear()
		{
			object sync = this._sync;
			lock (sync)
			{
				this._addressCounts.Clear();
				this._overallCount = 0;
			}
		}

		// Token: 0x060074B2 RID: 29874 RVA: 0x002915AC File Offset: 0x0028F7AC
		public override string ToString()
		{
			string result;
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"IP",
					"connections"
				});
				object sync = this._sync;
				lock (sync)
				{
					foreach (KeyValuePair<IPAddress, int> keyValuePair in from t in this._addressCounts
					orderby t.Value descending
					select t)
					{
						textTable.AddRow(new string[]
						{
							keyValuePair.Key.ToString(),
							keyValuePair.Value.ToString()
						});
					}
					result = string.Format("{0}\n{1} total", textTable, this._overallCount);
				}
			}
			return result;
		}

		// Token: 0x04006E09 RID: 28169
		private readonly object _sync;

		// Token: 0x04006E0A RID: 28170
		private readonly Dictionary<IPAddress, int> _addressCounts;

		// Token: 0x04006E0B RID: 28171
		private int _overallCount;
	}
}
