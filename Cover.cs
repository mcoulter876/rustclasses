using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001862 RID: 6242
	[Serializable]
	public struct Cover : IEquatable<Cover>
	{
		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06009060 RID: 36960 RVA: 0x003342CC File Offset: 0x003324CC
		public bool NeedDucking
		{
			get
			{
				return this.peeks.HasFlag(Cover.Peeks.Up);
			}
		}

		// Token: 0x06009061 RID: 36961 RVA: 0x003342E4 File Offset: 0x003324E4
		public Cover(Vector3 position, float yaw, Cover.Peeks peeks)
		{
			this.position = position;
			this.yaw = yaw;
			this.peeks = peeks;
		}

		// Token: 0x06009062 RID: 36962 RVA: 0x003342FC File Offset: 0x003324FC
		public bool ProtectsFrom(Vector3 threatLocation)
		{
			Vector3 vector = threatLocation - this.position;
			return Mathf.Abs(Mathf.DeltaAngle(Mathf.Atan2(vector.x, vector.z) * 57.29578f, this.yaw)) <= 50f;
		}

		// Token: 0x06009063 RID: 36963 RVA: 0x00334348 File Offset: 0x00332548
		public Cover.Peeks GetAnyPeek()
		{
			if (this.peeks.HasFlag(Cover.Peeks.Left))
			{
				return Cover.Peeks.Left;
			}
			if (this.peeks.HasFlag(Cover.Peeks.Right))
			{
				return Cover.Peeks.Right;
			}
			if (this.peeks.HasFlag(Cover.Peeks.Up))
			{
				return Cover.Peeks.Up;
			}
			return Cover.Peeks.None;
		}

		// Token: 0x06009064 RID: 36964 RVA: 0x003343A4 File Offset: 0x003325A4
		public Cover.Peeks GetFirstUnoccludedPeek(Vector3 target, global::BaseEntity entity = null)
		{
			if (this.peeks.HasFlag(Cover.Peeks.Left) && !this.IsPeekOccluded(Cover.Peeks.Left, target, entity))
			{
				return Cover.Peeks.Left;
			}
			if (this.peeks.HasFlag(Cover.Peeks.Right) && !this.IsPeekOccluded(Cover.Peeks.Right, target, entity))
			{
				return Cover.Peeks.Right;
			}
			if (this.peeks.HasFlag(Cover.Peeks.Up) && !this.IsPeekOccluded(Cover.Peeks.Up, target, entity))
			{
				return Cover.Peeks.Up;
			}
			return Cover.Peeks.None;
		}

		// Token: 0x06009065 RID: 36965 RVA: 0x00334424 File Offset: 0x00332624
		public bool IsPeekOccluded(Cover.Peeks peek, Vector3 target, global::BaseEntity entity = null)
		{
			bool result;
			using (TimeWarning.New("Cover.IsPeekOccluded", 0))
			{
				Vector3 peekLocation = this.GetPeekLocation(peek);
				Vector3 a = target - peekLocation;
				float magnitude = a.magnitude;
				Vector3 direction = a / magnitude;
				RaycastHit raycastHit;
				result = global::GamePhysics.Trace(new Ray(peekLocation, direction), 0f, out raycastHit, magnitude, 1486954497, QueryTriggerInteraction.Ignore, null);
			}
			return result;
		}

		// Token: 0x06009066 RID: 36966 RVA: 0x0033449C File Offset: 0x0033269C
		public Vector3 GetPeekLocation(Cover.Peeks peek)
		{
			Vector3 forward = this.GetForward();
			Vector3 a = new Vector3(forward.z, 0f, -forward.x);
			Vector3 vector = this.position + global::PlayerEyes.EyeOffset;
			if (peek.HasFlag(Cover.Peeks.Right))
			{
				vector += a * 1f;
			}
			if (peek.HasFlag(Cover.Peeks.Left))
			{
				vector -= a * 1f;
			}
			return vector;
		}

		// Token: 0x06009067 RID: 36967 RVA: 0x00334528 File Offset: 0x00332728
		public Vector3 GetPeekGroundLocation(Cover.Peeks peek)
		{
			return this.GetPeekLocation(peek) - global::PlayerEyes.EyeOffset;
		}

		// Token: 0x06009068 RID: 36968 RVA: 0x0033453C File Offset: 0x0033273C
		public Vector3 GetForward()
		{
			return new Vector3(Mathf.Sin(this.yaw * 0.017453292f), 0f, Mathf.Cos(this.yaw * 0.017453292f));
		}

		// Token: 0x06009069 RID: 36969 RVA: 0x0033456C File Offset: 0x0033276C
		public bool Equals(Cover other)
		{
			return this.position == other.position;
		}

		// Token: 0x0600906A RID: 36970 RVA: 0x00334580 File Offset: 0x00332780
		public override bool Equals(object obj)
		{
			if (obj is Cover)
			{
				Cover other = (Cover)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0600906B RID: 36971 RVA: 0x003345A8 File Offset: 0x003327A8
		public override int GetHashCode()
		{
			return this.position.GetHashCode();
		}

		// Token: 0x0600906C RID: 36972 RVA: 0x003345BC File Offset: 0x003327BC
		public static bool operator ==(Cover left, Cover right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600906D RID: 36973 RVA: 0x003345C8 File Offset: 0x003327C8
		public static bool operator !=(Cover left, Cover right)
		{
			return !(left == right);
		}

		// Token: 0x04008A68 RID: 35432
		public Vector3 position;

		// Token: 0x04008A69 RID: 35433
		public float yaw;

		// Token: 0x04008A6A RID: 35434
		public Cover.Peeks peeks;

		// Token: 0x04008A6B RID: 35435
		public const float sidePeekLength = 1f;

		// Token: 0x04008A6C RID: 35436
		private const int ShotTestLayer = 1486954497;

		// Token: 0x02001863 RID: 6243
		[Flags]
		public enum Peeks
		{
			// Token: 0x04008A6E RID: 35438
			None = 0,
			// Token: 0x04008A6F RID: 35439
			Left = 1,
			// Token: 0x04008A70 RID: 35440
			Right = 2,
			// Token: 0x04008A71 RID: 35441
			Up = 4,
			// Token: 0x04008A72 RID: 35442
			Sides = 3,
			// Token: 0x04008A73 RID: 35443
			All = 7
		}
	}
}
