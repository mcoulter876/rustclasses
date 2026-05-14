using System;
using UnityEngine.Assertions;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02001598 RID: 5528
	[Serializable]
	public sealed class Spline
	{
		// Token: 0x06007BAE RID: 31662 RVA: 0x002BA1EC File Offset: 0x002B83EC
		public Spline(AnimationCurve curve, float zeroValue, bool loop, Vector2 bounds)
		{
			Assert.IsNotNull<AnimationCurve>(curve);
			this.curve = curve;
			this.m_ZeroValue = zeroValue;
			this.m_Loop = loop;
			this.m_Range = bounds.magnitude;
			this.cachedData = new float[128];
		}

		// Token: 0x06007BAF RID: 31663 RVA: 0x002BA240 File Offset: 0x002B8440
		public void Cache(int frame)
		{
			if (frame == this.frameCount)
			{
				return;
			}
			int length = this.curve.length;
			if (this.m_Loop && length > 1)
			{
				if (this.m_InternalLoopingCurve == null)
				{
					this.m_InternalLoopingCurve = new AnimationCurve();
				}
				Keyframe key = this.curve[length - 1];
				key.time -= this.m_Range;
				Keyframe key2 = this.curve[0];
				key2.time += this.m_Range;
				this.m_InternalLoopingCurve.keys = this.curve.keys;
				this.m_InternalLoopingCurve.AddKey(key);
				this.m_InternalLoopingCurve.AddKey(key2);
			}
			for (int i = 0; i < 128; i++)
			{
				this.cachedData[i] = this.Evaluate((float)i * 0.0078125f, length);
			}
			this.frameCount = Time.renderedFrameCount;
		}

		// Token: 0x06007BB0 RID: 31664 RVA: 0x002BA330 File Offset: 0x002B8530
		public float Evaluate(float t, int length)
		{
			if (length == 0)
			{
				return this.m_ZeroValue;
			}
			if (!this.m_Loop || length == 1)
			{
				return this.curve.Evaluate(t);
			}
			return this.m_InternalLoopingCurve.Evaluate(t);
		}

		// Token: 0x06007BB1 RID: 31665 RVA: 0x002BA364 File Offset: 0x002B8564
		public float Evaluate(float t)
		{
			return this.Evaluate(t, this.curve.length);
		}

		// Token: 0x06007BB2 RID: 31666 RVA: 0x002BA378 File Offset: 0x002B8578
		public override int GetHashCode()
		{
			return 17 * 23 + this.curve.GetHashCode();
		}

		// Token: 0x04007648 RID: 30280
		public const int k_Precision = 128;

		// Token: 0x04007649 RID: 30281
		public const float k_Step = 0.0078125f;

		// Token: 0x0400764A RID: 30282
		public AnimationCurve curve;

		// Token: 0x0400764B RID: 30283
		[SerializeField]
		private bool m_Loop;

		// Token: 0x0400764C RID: 30284
		[SerializeField]
		private float m_ZeroValue;

		// Token: 0x0400764D RID: 30285
		[SerializeField]
		private float m_Range;

		// Token: 0x0400764E RID: 30286
		private AnimationCurve m_InternalLoopingCurve;

		// Token: 0x0400764F RID: 30287
		private int frameCount = -1;

		// Token: 0x04007650 RID: 30288
		public float[] cachedData;
	}
}
