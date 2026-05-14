using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace TinyJSON
{
	// Token: 0x020013C2 RID: 5058
	public sealed class ProxyObject : Variant, IEnumerable<KeyValuePair<string, Variant>>, IEnumerable
	{
		// Token: 0x0600742A RID: 29738 RVA: 0x0028FD18 File Offset: 0x0028DF18
		public ProxyObject()
		{
			this.dict = new Dictionary<string, Variant>();
		}

		// Token: 0x0600742B RID: 29739 RVA: 0x0028FD2C File Offset: 0x0028DF2C
		IEnumerator<KeyValuePair<string, Variant>> IEnumerable<KeyValuePair<string, Variant>>.GetEnumerator()
		{
			return this.dict.GetEnumerator();
		}

		// Token: 0x0600742C RID: 29740 RVA: 0x0028FD40 File Offset: 0x0028DF40
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.dict.GetEnumerator();
		}

		// Token: 0x0600742D RID: 29741 RVA: 0x0028FD54 File Offset: 0x0028DF54
		public void Add(string key, Variant item)
		{
			this.dict.Add(key, item);
		}

		// Token: 0x0600742E RID: 29742 RVA: 0x0028FD64 File Offset: 0x0028DF64
		public bool TryGetValue(string key, out Variant item)
		{
			return this.dict.TryGetValue(key, out item);
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600742F RID: 29743 RVA: 0x0028FD74 File Offset: 0x0028DF74
		public string TypeHint
		{
			get
			{
				Variant variant;
				if (this.TryGetValue("@type", out variant))
				{
					return variant.ToString(CultureInfo.InvariantCulture);
				}
				return null;
			}
		}

		// Token: 0x17000930 RID: 2352
		public override Variant this[string key]
		{
			get
			{
				return this.dict[key];
			}
			set
			{
				this.dict[key] = value;
			}
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06007432 RID: 29746 RVA: 0x0028FDC0 File Offset: 0x0028DFC0
		public int Count
		{
			get
			{
				return this.dict.Count;
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06007433 RID: 29747 RVA: 0x0028FDD0 File Offset: 0x0028DFD0
		public Dictionary<string, Variant>.KeyCollection Keys
		{
			get
			{
				return this.dict.Keys;
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06007434 RID: 29748 RVA: 0x0028FDE0 File Offset: 0x0028DFE0
		public Dictionary<string, Variant>.ValueCollection Values
		{
			get
			{
				return this.dict.Values;
			}
		}

		// Token: 0x04006DCC RID: 28108
		public const string TypeHintKey = "@type";

		// Token: 0x04006DCD RID: 28109
		private readonly Dictionary<string, Variant> dict;
	}
}
