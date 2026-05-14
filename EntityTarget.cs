using System;

namespace CompanionServer
{
	// Token: 0x020013DB RID: 5083
	public readonly struct EntityTarget : IEquatable<EntityTarget>
	{
		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060074B6 RID: 29878 RVA: 0x002916E0 File Offset: 0x0028F8E0
		public NetworkableId EntityId { get; }

		// Token: 0x060074B7 RID: 29879 RVA: 0x002916E8 File Offset: 0x0028F8E8
		public EntityTarget(NetworkableId entityId)
		{
			this.EntityId = entityId;
		}

		// Token: 0x060074B8 RID: 29880 RVA: 0x002916F4 File Offset: 0x0028F8F4
		public bool Equals(EntityTarget other)
		{
			return this.EntityId == other.EntityId;
		}

		// Token: 0x060074B9 RID: 29881 RVA: 0x00291708 File Offset: 0x0028F908
		public override bool Equals(object obj)
		{
			if (obj is EntityTarget)
			{
				EntityTarget other = (EntityTarget)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x060074BA RID: 29882 RVA: 0x00291730 File Offset: 0x0028F930
		public override int GetHashCode()
		{
			return this.EntityId.GetHashCode();
		}

		// Token: 0x060074BB RID: 29883 RVA: 0x00291754 File Offset: 0x0028F954
		public static bool operator ==(EntityTarget left, EntityTarget right)
		{
			return left.Equals(right);
		}

		// Token: 0x060074BC RID: 29884 RVA: 0x00291760 File Offset: 0x0028F960
		public static bool operator !=(EntityTarget left, EntityTarget right)
		{
			return !left.Equals(right);
		}
	}
}
