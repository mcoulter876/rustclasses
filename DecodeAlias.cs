using System;

namespace TinyJSON
{
	// Token: 0x020013BA RID: 5050
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true)]
	public class DecodeAlias : Attribute
	{
		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060073F8 RID: 29688 RVA: 0x0028EEBC File Offset: 0x0028D0BC
		// (set) Token: 0x060073F9 RID: 29689 RVA: 0x0028EEC4 File Offset: 0x0028D0C4
		public string[] Names { get; private set; }

		// Token: 0x060073FA RID: 29690 RVA: 0x0028EED0 File Offset: 0x0028D0D0
		public DecodeAlias(params string[] names)
		{
			this.Names = names;
		}

		// Token: 0x060073FB RID: 29691 RVA: 0x0028EEE0 File Offset: 0x0028D0E0
		public bool Contains(string name)
		{
			return Array.IndexOf<string>(this.Names, name) > -1;
		}
	}
}
