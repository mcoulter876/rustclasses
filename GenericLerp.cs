using System;
using UnityEngine;

namespace Rust.Interpolation
{
	// Token: 0x02001828 RID: 6184
	public class GenericLerp<T> : IDisposable where T : ISnapshot<T>, new()
	{
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06008F57 RID: 36695 RVA: 0x0032DF04 File Offset: 0x0032C104
		private int TimeOffsetInterval
		{
			get
			{
				return global::PositionLerp.TimeOffsetInterval;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06008F58 RID: 36696 RVA: 0x0032DF0C File Offset: 0x0032C10C
		private float LerpTime
		{
			get
			{
				return global::PositionLerp.LerpTime;
			}
		}

		// Token: 0x06008F59 RID: 36697 RVA: 0x0032DF14 File Offset: 0x0032C114
		public GenericLerp(IGenericLerpTarget<T> target, int listCount)
		{
			this.target = target;
			this.interpolator = new Interpolator<T>(listCount);
		}

		// Token: 0x06008F5A RID: 36698 RVA: 0x0032DF68 File Offset: 0x0032C168
		public void Tick()
		{
			if (this.target == null)
			{
				return;
			}
			float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Generic);
			float interpolationSmoothing = this.target.GetInterpolationSmoothing();
			Interpolator<T>.Segment segment = this.interpolator.Query(this.LerpTime, interpolationDelay, 0f, interpolationSmoothing, ref GenericLerp<T>.snapshotPrototype);
			this.target.SetFrom(segment.tick);
		}

		// Token: 0x06008F5B RID: 36699 RVA: 0x0032DFC8 File Offset: 0x0032C1C8
		public void Snapshot(T snapshot)
		{
			float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Generic);
			float interpolationSmoothing = this.target.GetInterpolationSmoothing();
			float num = interpolationDelay + interpolationSmoothing + 1f;
			float num2 = this.LerpTime;
			this.timeOffset0 = Mathf.Min(this.timeOffset0, num2 - snapshot.Time);
			this.timeOffsetCount++;
			if (this.timeOffsetCount >= this.TimeOffsetInterval / 4)
			{
				this.timeOffset3 = this.timeOffset2;
				this.timeOffset2 = this.timeOffset1;
				this.timeOffset1 = this.timeOffset0;
				this.timeOffset0 = float.MaxValue;
				this.timeOffsetCount = 0;
			}
			GenericLerp<T>.timeOffset = Mathx.Min(this.timeOffset0, this.timeOffset1, this.timeOffset2, this.timeOffset3);
			num2 = snapshot.Time + GenericLerp<T>.timeOffset;
			snapshot.Time = num2;
			this.interpolator.Add(snapshot);
			this.interpolator.Cull(num2 - num);
		}

		// Token: 0x06008F5C RID: 36700 RVA: 0x0032E0D0 File Offset: 0x0032C2D0
		public void SnapTo(T snapshot)
		{
			this.interpolator.Clear();
			this.Snapshot(snapshot);
			this.target.SetFrom(snapshot);
		}

		// Token: 0x06008F5D RID: 36701 RVA: 0x0032E0F0 File Offset: 0x0032C2F0
		public void SnapToNow(T snapshot)
		{
			snapshot.Time = this.LerpTime;
			this.interpolator.last = snapshot;
			this.Wipe();
		}

		// Token: 0x06008F5E RID: 36702 RVA: 0x0032E118 File Offset: 0x0032C318
		public void SnapToEnd()
		{
			float interpolationDelay = this.target.GetInterpolationDelay(global::ILerpInfo.LerpType.Generic);
			Interpolator<T>.Segment segment = this.interpolator.Query(this.LerpTime, interpolationDelay, 0f, 0f, ref GenericLerp<T>.snapshotPrototype);
			this.target.SetFrom(segment.tick);
			this.Wipe();
		}

		// Token: 0x06008F5F RID: 36703 RVA: 0x0032E16C File Offset: 0x0032C36C
		public void Dispose()
		{
			this.target = null;
			this.interpolator.Clear();
			this.timeOffset0 = float.MaxValue;
			this.timeOffset1 = float.MaxValue;
			this.timeOffset2 = float.MaxValue;
			this.timeOffset3 = float.MaxValue;
			this.timeOffsetCount = 0;
		}

		// Token: 0x06008F60 RID: 36704 RVA: 0x0032E1C0 File Offset: 0x0032C3C0
		private void Wipe()
		{
			this.interpolator.Clear();
			this.timeOffsetCount = 0;
			this.timeOffset0 = float.MaxValue;
			this.timeOffset1 = float.MaxValue;
			this.timeOffset2 = float.MaxValue;
			this.timeOffset3 = float.MaxValue;
		}

		// Token: 0x04008940 RID: 35136
		private readonly Interpolator<T> interpolator;

		// Token: 0x04008941 RID: 35137
		private IGenericLerpTarget<T> target;

		// Token: 0x04008942 RID: 35138
		private static T snapshotPrototype = Activator.CreateInstance<T>();

		// Token: 0x04008943 RID: 35139
		private static float timeOffset = 0f;

		// Token: 0x04008944 RID: 35140
		private float timeOffset0 = float.MaxValue;

		// Token: 0x04008945 RID: 35141
		private float timeOffset1 = float.MaxValue;

		// Token: 0x04008946 RID: 35142
		private float timeOffset2 = float.MaxValue;

		// Token: 0x04008947 RID: 35143
		private float timeOffset3 = float.MaxValue;

		// Token: 0x04008948 RID: 35144
		private int timeOffsetCount;
	}
}
