using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200158B RID: 5515
	public class HableCurve
	{
		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06007B3A RID: 31546 RVA: 0x002B7C6C File Offset: 0x002B5E6C
		// (set) Token: 0x06007B3B RID: 31547 RVA: 0x002B7C74 File Offset: 0x002B5E74
		public float whitePoint { get; private set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06007B3C RID: 31548 RVA: 0x002B7C80 File Offset: 0x002B5E80
		// (set) Token: 0x06007B3D RID: 31549 RVA: 0x002B7C88 File Offset: 0x002B5E88
		public float inverseWhitePoint { get; private set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06007B3E RID: 31550 RVA: 0x002B7C94 File Offset: 0x002B5E94
		// (set) Token: 0x06007B3F RID: 31551 RVA: 0x002B7C9C File Offset: 0x002B5E9C
		internal float x0 { get; private set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06007B40 RID: 31552 RVA: 0x002B7CA8 File Offset: 0x002B5EA8
		// (set) Token: 0x06007B41 RID: 31553 RVA: 0x002B7CB0 File Offset: 0x002B5EB0
		internal float x1 { get; private set; }

		// Token: 0x06007B42 RID: 31554 RVA: 0x002B7CBC File Offset: 0x002B5EBC
		public HableCurve()
		{
			for (int i = 0; i < 3; i++)
			{
				this.m_Segments[i] = new HableCurve.Segment();
			}
			this.uniforms = new HableCurve.Uniforms(this);
		}

		// Token: 0x06007B43 RID: 31555 RVA: 0x002B7D00 File Offset: 0x002B5F00
		public float Eval(float x)
		{
			float num = x * this.inverseWhitePoint;
			int num2 = (num < this.x0) ? 0 : ((num < this.x1) ? 1 : 2);
			return this.m_Segments[num2].Eval(num);
		}

		// Token: 0x06007B44 RID: 31556 RVA: 0x002B7D40 File Offset: 0x002B5F40
		public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma)
		{
			HableCurve.DirectParams directParams = default(HableCurve.DirectParams);
			toeLength = Mathf.Pow(Mathf.Clamp01(toeLength), 2.2f);
			toeStrength = Mathf.Clamp01(toeStrength);
			shoulderAngle = Mathf.Clamp01(shoulderAngle);
			shoulderStrength = Mathf.Clamp(shoulderStrength, 1E-05f, 0.99999f);
			shoulderLength = Mathf.Max(0f, shoulderLength);
			gamma = Mathf.Max(1E-05f, gamma);
			float num = toeLength * 0.5f;
			float num2 = (1f - toeStrength) * num;
			float num3 = 1f - num2;
			float num4 = num + num3;
			float num5 = (1f - shoulderStrength) * num3;
			float x = num + num5;
			float y = num2 + num5;
			float num6 = RuntimeUtilities.Exp2(shoulderLength) - 1f;
			float w = num4 + num6;
			directParams.x0 = num;
			directParams.y0 = num2;
			directParams.x1 = x;
			directParams.y1 = y;
			directParams.W = w;
			directParams.gamma = gamma;
			directParams.overshootX = directParams.W * 2f * shoulderAngle * shoulderLength;
			directParams.overshootY = 0.5f * shoulderAngle * shoulderLength;
			this.InitSegments(directParams);
		}

		// Token: 0x06007B45 RID: 31557 RVA: 0x002B7E54 File Offset: 0x002B6054
		private void InitSegments(HableCurve.DirectParams srcParams)
		{
			HableCurve.DirectParams directParams = srcParams;
			this.whitePoint = srcParams.W;
			this.inverseWhitePoint = 1f / srcParams.W;
			directParams.W = 1f;
			directParams.x0 /= srcParams.W;
			directParams.x1 /= srcParams.W;
			directParams.overshootX = srcParams.overshootX / srcParams.W;
			float num;
			float num2;
			this.AsSlopeIntercept(out num, out num2, directParams.x0, directParams.x1, directParams.y0, directParams.y1);
			float gamma = srcParams.gamma;
			HableCurve.Segment segment = this.m_Segments[1];
			segment.offsetX = -(num2 / num);
			segment.offsetY = 0f;
			segment.scaleX = 1f;
			segment.scaleY = 1f;
			segment.lnA = gamma * Mathf.Log(num);
			segment.B = gamma;
			float m = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x0);
			float m2 = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x1);
			directParams.y0 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y0, directParams.gamma));
			directParams.y1 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y1, directParams.gamma));
			directParams.overshootY = Mathf.Pow(1f + directParams.overshootY, directParams.gamma) - 1f;
			this.x0 = directParams.x0;
			this.x1 = directParams.x1;
			HableCurve.Segment segment2 = this.m_Segments[0];
			segment2.offsetX = 0f;
			segment2.offsetY = 0f;
			segment2.scaleX = 1f;
			segment2.scaleY = 1f;
			float lnA;
			float b;
			this.SolveAB(out lnA, out b, directParams.x0, directParams.y0, m);
			segment2.lnA = lnA;
			segment2.B = b;
			HableCurve.Segment segment3 = this.m_Segments[2];
			float x = 1f + directParams.overshootX - directParams.x1;
			float y = 1f + directParams.overshootY - directParams.y1;
			float lnA2;
			float b2;
			this.SolveAB(out lnA2, out b2, x, y, m2);
			segment3.offsetX = 1f + directParams.overshootX;
			segment3.offsetY = 1f + directParams.overshootY;
			segment3.scaleX = -1f;
			segment3.scaleY = -1f;
			segment3.lnA = lnA2;
			segment3.B = b2;
			float num3 = this.m_Segments[2].Eval(1f);
			float num4 = 1f / num3;
			this.m_Segments[0].offsetY *= num4;
			this.m_Segments[0].scaleY *= num4;
			this.m_Segments[1].offsetY *= num4;
			this.m_Segments[1].scaleY *= num4;
			this.m_Segments[2].offsetY *= num4;
			this.m_Segments[2].scaleY *= num4;
		}

		// Token: 0x06007B46 RID: 31558 RVA: 0x002B8170 File Offset: 0x002B6370
		private void SolveAB(out float lnA, out float B, float x0, float y0, float m)
		{
			B = m * x0 / y0;
			lnA = Mathf.Log(y0) - B * Mathf.Log(x0);
		}

		// Token: 0x06007B47 RID: 31559 RVA: 0x002B8190 File Offset: 0x002B6390
		private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1)
		{
			float num = y1 - y0;
			float num2 = x1 - x0;
			if (num2 == 0f)
			{
				m = 1f;
			}
			else
			{
				m = num / num2;
			}
			b = y0 - x0 * m;
		}

		// Token: 0x06007B48 RID: 31560 RVA: 0x002B81C8 File Offset: 0x002B63C8
		private float EvalDerivativeLinearGamma(float m, float b, float g, float x)
		{
			return g * m * Mathf.Pow(m * x + b, g - 1f);
		}

		// Token: 0x04007591 RID: 30097
		private readonly HableCurve.Segment[] m_Segments = new HableCurve.Segment[3];

		// Token: 0x04007592 RID: 30098
		public readonly HableCurve.Uniforms uniforms;

		// Token: 0x0200158C RID: 5516
		private class Segment
		{
			// Token: 0x06007B49 RID: 31561 RVA: 0x002B81E0 File Offset: 0x002B63E0
			public float Eval(float x)
			{
				float num = (x - this.offsetX) * this.scaleX;
				float num2 = 0f;
				if (num > 0f)
				{
					num2 = Mathf.Exp(this.lnA + this.B * Mathf.Log(num));
				}
				return num2 * this.scaleY + this.offsetY;
			}

			// Token: 0x04007593 RID: 30099
			public float offsetX;

			// Token: 0x04007594 RID: 30100
			public float offsetY;

			// Token: 0x04007595 RID: 30101
			public float scaleX;

			// Token: 0x04007596 RID: 30102
			public float scaleY;

			// Token: 0x04007597 RID: 30103
			public float lnA;

			// Token: 0x04007598 RID: 30104
			public float B;
		}

		// Token: 0x0200158D RID: 5517
		private struct DirectParams
		{
			// Token: 0x04007599 RID: 30105
			internal float x0;

			// Token: 0x0400759A RID: 30106
			internal float y0;

			// Token: 0x0400759B RID: 30107
			internal float x1;

			// Token: 0x0400759C RID: 30108
			internal float y1;

			// Token: 0x0400759D RID: 30109
			internal float W;

			// Token: 0x0400759E RID: 30110
			internal float overshootX;

			// Token: 0x0400759F RID: 30111
			internal float overshootY;

			// Token: 0x040075A0 RID: 30112
			internal float gamma;
		}

		// Token: 0x0200158E RID: 5518
		public class Uniforms
		{
			// Token: 0x06007B4B RID: 31563 RVA: 0x002B823C File Offset: 0x002B643C
			internal Uniforms(HableCurve parent)
			{
				this.parent = parent;
			}

			// Token: 0x17000A1C RID: 2588
			// (get) Token: 0x06007B4C RID: 31564 RVA: 0x002B824C File Offset: 0x002B644C
			public Vector4 curve
			{
				get
				{
					return new Vector4(this.parent.inverseWhitePoint, this.parent.x0, this.parent.x1, 0f);
				}
			}

			// Token: 0x17000A1D RID: 2589
			// (get) Token: 0x06007B4D RID: 31565 RVA: 0x002B827C File Offset: 0x002B647C
			public Vector4 toeSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[0];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000A1E RID: 2590
			// (get) Token: 0x06007B4E RID: 31566 RVA: 0x002B82B4 File Offset: 0x002B64B4
			public Vector4 toeSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[0];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000A1F RID: 2591
			// (get) Token: 0x06007B4F RID: 31567 RVA: 0x002B82EC File Offset: 0x002B64EC
			public Vector4 midSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[1];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000A20 RID: 2592
			// (get) Token: 0x06007B50 RID: 31568 RVA: 0x002B8324 File Offset: 0x002B6524
			public Vector4 midSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[1];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000A21 RID: 2593
			// (get) Token: 0x06007B51 RID: 31569 RVA: 0x002B835C File Offset: 0x002B655C
			public Vector4 shoSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[2];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000A22 RID: 2594
			// (get) Token: 0x06007B52 RID: 31570 RVA: 0x002B8394 File Offset: 0x002B6594
			public Vector4 shoSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.m_Segments[2];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x040075A1 RID: 30113
			private HableCurve parent;
		}
	}
}
