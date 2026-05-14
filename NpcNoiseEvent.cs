using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018EF RID: 6383
	public readonly struct NpcNoiseEvent : IEquatable<NpcNoiseEvent>
	{
		// Token: 0x060092BE RID: 37566 RVA: 0x003430B0 File Offset: 0x003412B0
		public NpcNoiseEvent(int id, global::BaseEntity initiator, Vector3 position, Vector3 initiatorPosition, NpcNoiseIntensity intensity, double eventTime)
		{
			this.Id = id;
			this.Initiator = initiator;
			this.NoisePosition = position;
			this.GuessedInitiatorPosition = initiatorPosition;
			this.Intensity = intensity;
			this.EventTime = eventTime;
		}

		// Token: 0x060092BF RID: 37567 RVA: 0x003430E0 File Offset: 0x003412E0
		public bool Equals(NpcNoiseEvent other)
		{
			return this.Id == other.Id && this.EventTime.Equals(other.EventTime) && this.Initiator == other.Initiator && this.Intensity == other.Intensity && this.NoisePosition.Equals(other.NoisePosition) && this.GuessedInitiatorPosition.Equals(other.GuessedInitiatorPosition);
		}

		// Token: 0x060092C0 RID: 37568 RVA: 0x00343160 File Offset: 0x00341360
		public override int GetHashCode()
		{
			return this.Id;
		}

		// Token: 0x060092C1 RID: 37569 RVA: 0x00343168 File Offset: 0x00341368
		public override bool Equals(object obj)
		{
			if (obj is NpcNoiseEvent)
			{
				NpcNoiseEvent other = (NpcNoiseEvent)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x060092C2 RID: 37570 RVA: 0x00343190 File Offset: 0x00341390
		public static bool operator ==(NpcNoiseEvent left, NpcNoiseEvent right)
		{
			return left.Equals(right);
		}

		// Token: 0x060092C3 RID: 37571 RVA: 0x0034319C File Offset: 0x0034139C
		public static bool operator !=(NpcNoiseEvent left, NpcNoiseEvent right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04008C53 RID: 35923
		public readonly int Id;

		// Token: 0x04008C54 RID: 35924
		public readonly global::BaseEntity Initiator;

		// Token: 0x04008C55 RID: 35925
		public readonly Vector3 NoisePosition;

		// Token: 0x04008C56 RID: 35926
		public readonly Vector3 GuessedInitiatorPosition;

		// Token: 0x04008C57 RID: 35927
		public readonly NpcNoiseIntensity Intensity;

		// Token: 0x04008C58 RID: 35928
		public readonly double EventTime;
	}
}
