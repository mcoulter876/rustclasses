using System;

namespace CompanionServer
{
	// Token: 0x020013D3 RID: 5075
	public readonly struct CameraTarget : IEquatable<CameraTarget>
	{
		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06007483 RID: 29827 RVA: 0x00290ABC File Offset: 0x0028ECBC
		public NetworkableId EntityId { get; }

		// Token: 0x06007484 RID: 29828 RVA: 0x00290AC4 File Offset: 0x0028ECC4
		public CameraTarget(NetworkableId entityId)
		{
			this.EntityId = entityId;
		}

		// Token: 0x06007485 RID: 29829 RVA: 0x00290AD0 File Offset: 0x0028ECD0
		public bool Equals(CameraTarget other)
		{
			return this.EntityId == other.EntityId;
		}

		// Token: 0x06007486 RID: 29830 RVA: 0x00290AE4 File Offset: 0x0028ECE4
		public override bool Equals(object obj)
		{
			if (obj is CameraTarget)
			{
				CameraTarget other = (CameraTarget)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06007487 RID: 29831 RVA: 0x00290B0C File Offset: 0x0028ED0C
		public override int GetHashCode()
		{
			return this.EntityId.GetHashCode();
		}

		// Token: 0x06007488 RID: 29832 RVA: 0x00290B30 File Offset: 0x0028ED30
		public static bool operator ==(CameraTarget left, CameraTarget right)
		{
			return left.Equals(right);
		}

		// Token: 0x06007489 RID: 29833 RVA: 0x00290B3C File Offset: 0x0028ED3C
		public static bool operator !=(CameraTarget left, CameraTarget right)
		{
			return !left.Equals(right);
		}
	}
}
