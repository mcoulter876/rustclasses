using System;

namespace CompanionServer
{
	// Token: 0x020013D7 RID: 5079
	public struct ClanTarget : IEquatable<ClanTarget>
	{
		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06007491 RID: 29841 RVA: 0x00290C78 File Offset: 0x0028EE78
		public readonly long ClanId { get; }

		// Token: 0x06007492 RID: 29842 RVA: 0x00290C80 File Offset: 0x0028EE80
		public ClanTarget(long clanId)
		{
			this.ClanId = clanId;
		}

		// Token: 0x06007493 RID: 29843 RVA: 0x00290C8C File Offset: 0x0028EE8C
		public bool Equals(ClanTarget other)
		{
			return this.ClanId == other.ClanId;
		}

		// Token: 0x06007494 RID: 29844 RVA: 0x00290CA0 File Offset: 0x0028EEA0
		public override bool Equals(object obj)
		{
			if (obj is ClanTarget)
			{
				ClanTarget other = (ClanTarget)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06007495 RID: 29845 RVA: 0x00290CC8 File Offset: 0x0028EEC8
		public override int GetHashCode()
		{
			return (int)this.ClanId;
		}

		// Token: 0x06007496 RID: 29846 RVA: 0x00290CD4 File Offset: 0x0028EED4
		public static bool operator ==(ClanTarget left, ClanTarget right)
		{
			return left.Equals(right);
		}

		// Token: 0x06007497 RID: 29847 RVA: 0x00290CE0 File Offset: 0x0028EEE0
		public static bool operator !=(ClanTarget left, ClanTarget right)
		{
			return !left.Equals(right);
		}
	}
}
