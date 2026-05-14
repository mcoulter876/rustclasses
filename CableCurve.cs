using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
	// Token: 0x02001510 RID: 5392
	[Serializable]
	public class CableCurve
	{
		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x0600795D RID: 31069 RVA: 0x002ABAA0 File Offset: 0x002A9CA0
		// (set) Token: 0x0600795E RID: 31070 RVA: 0x002ABAA8 File Offset: 0x002A9CA8
		public bool regenPoints
		{
			get
			{
				return this.m_regen;
			}
			set
			{
				this.m_regen = value;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x0600795F RID: 31071 RVA: 0x002ABAB4 File Offset: 0x002A9CB4
		// (set) Token: 0x06007960 RID: 31072 RVA: 0x002ABABC File Offset: 0x002A9CBC
		public Vector2 start
		{
			get
			{
				return this.m_start;
			}
			set
			{
				if (value != this.m_start)
				{
					this.m_regen = true;
				}
				this.m_start = value;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06007961 RID: 31073 RVA: 0x002ABADC File Offset: 0x002A9CDC
		// (set) Token: 0x06007962 RID: 31074 RVA: 0x002ABAE4 File Offset: 0x002A9CE4
		public Vector2 end
		{
			get
			{
				return this.m_end;
			}
			set
			{
				if (value != this.m_end)
				{
					this.m_regen = true;
				}
				this.m_end = value;
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06007963 RID: 31075 RVA: 0x002ABB04 File Offset: 0x002A9D04
		// (set) Token: 0x06007964 RID: 31076 RVA: 0x002ABB0C File Offset: 0x002A9D0C
		public float slack
		{
			get
			{
				return this.m_slack;
			}
			set
			{
				if (value != this.m_slack)
				{
					this.m_regen = true;
				}
				this.m_slack = Mathf.Max(0f, value);
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06007965 RID: 31077 RVA: 0x002ABB30 File Offset: 0x002A9D30
		// (set) Token: 0x06007966 RID: 31078 RVA: 0x002ABB38 File Offset: 0x002A9D38
		public int steps
		{
			get
			{
				return this.m_steps;
			}
			set
			{
				if (value != this.m_steps)
				{
					this.m_regen = true;
				}
				this.m_steps = Mathf.Max(2, value);
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06007967 RID: 31079 RVA: 0x002ABB58 File Offset: 0x002A9D58
		public Vector2 midPoint
		{
			get
			{
				Vector2 result = Vector2.zero;
				if (this.m_steps == 2)
				{
					return (this.points[0] + this.points[1]) * 0.5f;
				}
				if (this.m_steps > 2)
				{
					int num = this.m_steps / 2;
					if (this.m_steps % 2 == 0)
					{
						result = (this.points[num] + this.points[num + 1]) * 0.5f;
					}
					else
					{
						result = this.points[num];
					}
				}
				return result;
			}
		}

		// Token: 0x06007968 RID: 31080 RVA: 0x002ABBF4 File Offset: 0x002A9DF4
		public CableCurve()
		{
			this.points = CableCurve.emptyCurve;
			this.m_start = Vector2.up;
			this.m_end = Vector2.up + Vector2.right;
			this.m_slack = 0.5f;
			this.m_steps = 20;
			this.m_regen = true;
		}

		// Token: 0x06007969 RID: 31081 RVA: 0x002ABC4C File Offset: 0x002A9E4C
		public CableCurve(Vector2[] inputPoints)
		{
			this.points = inputPoints;
			this.m_start = inputPoints[0];
			this.m_end = inputPoints[1];
			this.m_slack = 0.5f;
			this.m_steps = 20;
			this.m_regen = true;
		}

		// Token: 0x0600796A RID: 31082 RVA: 0x002ABC9C File Offset: 0x002A9E9C
		public CableCurve(List<Vector2> inputPoints)
		{
			this.points = inputPoints.ToArray();
			this.m_start = inputPoints[0];
			this.m_end = inputPoints[1];
			this.m_slack = 0.5f;
			this.m_steps = 20;
			this.m_regen = true;
		}

		// Token: 0x0600796B RID: 31083 RVA: 0x002ABCF0 File Offset: 0x002A9EF0
		public CableCurve(CableCurve v)
		{
			this.points = v.Points();
			this.m_start = v.start;
			this.m_end = v.end;
			this.m_slack = v.slack;
			this.m_steps = v.steps;
			this.m_regen = v.regenPoints;
		}

		// Token: 0x0600796C RID: 31084 RVA: 0x002ABD4C File Offset: 0x002A9F4C
		public Vector2[] Points()
		{
			if (!this.m_regen)
			{
				return this.points;
			}
			if (this.m_steps < 2)
			{
				return CableCurve.emptyCurve;
			}
			float num = Vector2.Distance(this.m_end, this.m_start);
			float num2 = Vector2.Distance(new Vector2(this.m_end.x, this.m_start.y), this.m_start);
			float num3 = num + Mathf.Max(0.0001f, this.m_slack);
			float num4 = 0f;
			float y = this.m_start.y;
			float num5 = num2;
			float y2 = this.end.y;
			if (num5 - num4 == 0f)
			{
				return CableCurve.emptyCurve;
			}
			float num6 = Mathf.Sqrt(Mathf.Pow(num3, 2f) - Mathf.Pow(y2 - y, 2f)) / (num5 - num4);
			int num7 = 30;
			int num8 = 0;
			int num9 = num7 * 10;
			bool flag = false;
			float num10 = 0f;
			float num11 = 100f;
			for (int i = 0; i < num7; i++)
			{
				for (int j = 0; j < 10; j++)
				{
					num8++;
					float num12 = num10 + num11;
					float num13 = (float)Math.Sinh((double)num12) / num12;
					if (!float.IsInfinity(num13))
					{
						if (num13 == num6)
						{
							flag = true;
							num10 = num12;
							break;
						}
						if (num13 > num6)
						{
							break;
						}
						num10 = num12;
						if (num8 > num9)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					break;
				}
				num11 *= 0.1f;
			}
			float num14 = (num5 - num4) / 2f / num10;
			float num15 = (num4 + num5 - num14 * Mathf.Log((num3 + y2 - y) / (num3 - y2 + y))) / 2f;
			float num16 = (y2 + y - num3 * (float)Math.Cosh((double)num10) / (float)Math.Sinh((double)num10)) / 2f;
			this.points = new Vector2[this.m_steps];
			float num17 = (float)(this.m_steps - 1);
			for (int k = 0; k < this.m_steps; k++)
			{
				float num18 = (float)k / num17;
				Vector2 zero = Vector2.zero;
				zero.x = Mathf.Lerp(this.start.x, this.end.x, num18);
				zero.y = num14 * (float)Math.Cosh((double)((num18 * num2 - num15) / num14)) + num16;
				this.points[k] = zero;
			}
			this.m_regen = false;
			return this.points;
		}

		// Token: 0x04007350 RID: 29520
		[SerializeField]
		private Vector2 m_start;

		// Token: 0x04007351 RID: 29521
		[SerializeField]
		private Vector2 m_end;

		// Token: 0x04007352 RID: 29522
		[SerializeField]
		private float m_slack;

		// Token: 0x04007353 RID: 29523
		[SerializeField]
		private int m_steps;

		// Token: 0x04007354 RID: 29524
		[SerializeField]
		private bool m_regen;

		// Token: 0x04007355 RID: 29525
		private static Vector2[] emptyCurve = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(0f, 0f)
		};

		// Token: 0x04007356 RID: 29526
		[SerializeField]
		private Vector2[] points;
	}
}
