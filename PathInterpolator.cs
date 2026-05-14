using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012BB RID: 4795
public class PathInterpolator
{
	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x06006FF1 RID: 28657 RVA: 0x0027B0E0 File Offset: 0x002792E0
	// (set) Token: 0x06006FF2 RID: 28658 RVA: 0x0027B0E8 File Offset: 0x002792E8
	public int MinIndex { get; set; }

	// Token: 0x170008A8 RID: 2216
	// (get) Token: 0x06006FF3 RID: 28659 RVA: 0x0027B0F4 File Offset: 0x002792F4
	// (set) Token: 0x06006FF4 RID: 28660 RVA: 0x0027B0FC File Offset: 0x002792FC
	public int MaxIndex { get; set; }

	// Token: 0x170008A9 RID: 2217
	// (get) Token: 0x06006FF5 RID: 28661 RVA: 0x0027B108 File Offset: 0x00279308
	// (set) Token: 0x06006FF6 RID: 28662 RVA: 0x0027B110 File Offset: 0x00279310
	public virtual float Length { get; private set; }

	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x06006FF7 RID: 28663 RVA: 0x0027B11C File Offset: 0x0027931C
	// (set) Token: 0x06006FF8 RID: 28664 RVA: 0x0027B124 File Offset: 0x00279324
	public virtual float StepSize { get; private set; }

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x06006FF9 RID: 28665 RVA: 0x0027B130 File Offset: 0x00279330
	// (set) Token: 0x06006FFA RID: 28666 RVA: 0x0027B138 File Offset: 0x00279338
	public bool Circular { get; private set; }

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x06006FFB RID: 28667 RVA: 0x0027B144 File Offset: 0x00279344
	public int DefaultMinIndex
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x06006FFC RID: 28668 RVA: 0x0027B148 File Offset: 0x00279348
	public int DefaultMaxIndex
	{
		get
		{
			return this.Points.Length - 1;
		}
	}

	// Token: 0x170008AE RID: 2222
	// (get) Token: 0x06006FFD RID: 28669 RVA: 0x0027B154 File Offset: 0x00279354
	public float StartOffset
	{
		get
		{
			return this.Length * (float)(this.MinIndex - this.DefaultMinIndex) / (float)(this.DefaultMaxIndex - this.DefaultMinIndex);
		}
	}

	// Token: 0x170008AF RID: 2223
	// (get) Token: 0x06006FFE RID: 28670 RVA: 0x0027B17C File Offset: 0x0027937C
	public float EndOffset
	{
		get
		{
			return this.Length * (float)(this.DefaultMaxIndex - this.MaxIndex) / (float)(this.DefaultMaxIndex - this.DefaultMinIndex);
		}
	}

	// Token: 0x06006FFF RID: 28671 RVA: 0x0027B1A4 File Offset: 0x002793A4
	public PathInterpolator(Vector3[] points)
	{
		if (points.Length < 2)
		{
			throw new ArgumentException("Point list too short.");
		}
		this.Points = points;
		this.MinIndex = this.DefaultMinIndex;
		this.MaxIndex = this.DefaultMaxIndex;
		this.Circular = (Vector3.Distance(points[0], points[points.Length - 1]) < 0.1f);
	}

	// Token: 0x06007000 RID: 28672 RVA: 0x0027B20C File Offset: 0x0027940C
	public PathInterpolator(Vector3[] points, Vector3[] tangents) : this(points)
	{
		if (tangents.Length != points.Length)
		{
			throw new ArgumentException("Points and tangents lengths must match. Points: " + points.Length.ToString() + " Tangents: " + tangents.Length.ToString());
		}
		this.Tangents = tangents;
		this.RecalculateLength();
		this.initialized = true;
	}

	// Token: 0x06007001 RID: 28673 RVA: 0x0027B268 File Offset: 0x00279468
	public void RecalculateTangents()
	{
		if (this.Tangents == null || this.Tangents.Length != this.Points.Length)
		{
			this.Tangents = new Vector3[this.Points.Length];
		}
		for (int i = 0; i < this.Points.Length; i++)
		{
			int num = i - 1;
			int num2 = i + 1;
			if (num < 0)
			{
				num = (this.Circular ? (this.Points.Length - 2) : 0);
			}
			if (num2 > this.Points.Length - 1)
			{
				num2 = (this.Circular ? 1 : (this.Points.Length - 1));
			}
			Vector3 b = this.Points[num];
			Vector3 a = this.Points[num2];
			this.Tangents[i] = (a - b).normalized;
		}
		this.RecalculateLength();
		this.initialized = true;
	}

	// Token: 0x06007002 RID: 28674 RVA: 0x0027B348 File Offset: 0x00279548
	public void RecalculateLength()
	{
		float num = 0f;
		for (int i = 0; i < this.Points.Length - 1; i++)
		{
			Vector3 b = this.Points[i];
			Vector3 a = this.Points[i + 1];
			num += (a - b).magnitude;
		}
		this.Length = num;
		this.StepSize = num / (float)this.Points.Length;
	}

	// Token: 0x06007003 RID: 28675 RVA: 0x0027B3B8 File Offset: 0x002795B8
	public void Resample(float distance)
	{
		float num = 0f;
		for (int i = 0; i < this.Points.Length - 1; i++)
		{
			Vector3 b = this.Points[i];
			Vector3 a = this.Points[i + 1];
			num += (a - b).magnitude;
		}
		int num2 = Mathf.RoundToInt(num / distance);
		if (num2 < 2)
		{
			return;
		}
		distance = num / (float)(num2 - 1);
		List<Vector3> list = new List<Vector3>(num2);
		float num3 = 0f;
		for (int j = 0; j < this.Points.Length - 1; j++)
		{
			int num4 = j;
			int num5 = j + 1;
			Vector3 vector = this.Points[num4];
			Vector3 vector2 = this.Points[num5];
			float num6 = (vector2 - vector).magnitude;
			if (num4 == 0)
			{
				list.Add(vector);
			}
			while (num3 + num6 > distance)
			{
				float num7 = distance - num3;
				float t = num7 / num6;
				Vector3 vector3 = Vector3.Lerp(vector, vector2, t);
				list.Add(vector3);
				vector = vector3;
				num3 = 0f;
				num6 -= num7;
			}
			num3 += num6;
			if (num5 == this.Points.Length - 1 && num3 > distance * 0.5f)
			{
				list.Add(vector2);
			}
		}
		if (list.Count < 2)
		{
			return;
		}
		this.Points = list.ToArray();
		this.MinIndex = this.DefaultMinIndex;
		this.MaxIndex = this.DefaultMaxIndex;
		this.initialized = false;
	}

	// Token: 0x06007004 RID: 28676 RVA: 0x0027B538 File Offset: 0x00279738
	public void Smoothen(int iterations, Func<int, float> filter = null)
	{
		this.Smoothen(iterations, Vector3.one, filter);
	}

	// Token: 0x06007005 RID: 28677 RVA: 0x0027B548 File Offset: 0x00279748
	public void Smoothen(int iterations, Vector3 multipliers, Func<int, float> filter = null)
	{
		for (int i = 0; i < iterations; i++)
		{
			for (int j = this.MinIndex + (this.Circular ? 0 : 1); j <= this.MaxIndex - 1; j += 2)
			{
				this.SmoothenIndex(j, multipliers, filter);
			}
			for (int k = this.MinIndex + (this.Circular ? 1 : 2); k <= this.MaxIndex - 1; k += 2)
			{
				this.SmoothenIndex(k, multipliers, filter);
			}
		}
		this.initialized = false;
	}

	// Token: 0x06007006 RID: 28678 RVA: 0x0027B5C4 File Offset: 0x002797C4
	private void SmoothenIndex(int i, Vector3 multipliers, Func<int, float> filter = null)
	{
		int num = i - 1;
		int num2 = i + 1;
		if (i == 0)
		{
			num = this.Points.Length - 2;
		}
		Vector3 a = this.Points[num];
		Vector3 vector = this.Points[i];
		Vector3 b = this.Points[num2];
		Vector3 vector2 = (a + vector + vector + b) * 0.25f;
		if (filter != null)
		{
			multipliers *= filter(i);
		}
		if (multipliers != Vector3.one)
		{
			vector2.x = Mathf.LerpUnclamped(vector.x, vector2.x, multipliers.x);
			vector2.y = Mathf.LerpUnclamped(vector.y, vector2.y, multipliers.y);
			vector2.z = Mathf.LerpUnclamped(vector.z, vector2.z, multipliers.z);
		}
		this.Points[i] = vector2;
		if (i == 0)
		{
			this.Points[this.Points.Length - 1] = this.Points[0];
		}
	}

	// Token: 0x06007007 RID: 28679 RVA: 0x0027B6E0 File Offset: 0x002798E0
	public void Straighten(int diStart, int diEnd)
	{
		Vector3 a = this.Points[diStart];
		Vector3 b = this.Points[diEnd];
		Vector3 a2 = this.Tangents[diStart];
		Vector3 b2 = this.Tangents[diEnd];
		float num = 1f / (float)(diEnd - diStart);
		for (int i = diStart + 1; i <= diEnd - 1; i++)
		{
			float t = (float)(i - diStart) * num;
			this.Points[i] = Vector3.Lerp(a, b, t);
			this.Tangents[i] = Vector3.Slerp(a2, b2, t);
		}
	}

	// Token: 0x06007008 RID: 28680 RVA: 0x0027B778 File Offset: 0x00279978
	public Vector3 GetStartPoint()
	{
		return this.Points[this.MinIndex];
	}

	// Token: 0x06007009 RID: 28681 RVA: 0x0027B78C File Offset: 0x0027998C
	public Vector3 GetEndPoint()
	{
		return this.Points[this.MaxIndex];
	}

	// Token: 0x0600700A RID: 28682 RVA: 0x0027B7A0 File Offset: 0x002799A0
	public Vector3 GetStartTangent()
	{
		if (!this.initialized)
		{
			throw new Exception("Tangents have not been calculated yet or are outdated.");
		}
		return this.Tangents[this.MinIndex];
	}

	// Token: 0x0600700B RID: 28683 RVA: 0x0027B7C8 File Offset: 0x002799C8
	public Vector3 GetEndTangent()
	{
		if (!this.initialized)
		{
			throw new Exception("Tangents have not been calculated yet or are outdated.");
		}
		return this.Tangents[this.MaxIndex];
	}

	// Token: 0x0600700C RID: 28684 RVA: 0x0027B7F0 File Offset: 0x002799F0
	public Vector3 GetPointByIndex(int i)
	{
		if (!this.Circular)
		{
			return this.Points[Mathf.Clamp(i, 0, this.Points.Length - 1)];
		}
		return this.Points[(i % this.Points.Length + this.Points.Length) % this.Points.Length];
	}

	// Token: 0x0600700D RID: 28685 RVA: 0x0027B84C File Offset: 0x00279A4C
	public Vector3 GetTangentByIndex(int i)
	{
		return (this.GetPoint(i + 1) - this.GetPoint(i - 1)).normalized;
	}

	// Token: 0x0600700E RID: 28686 RVA: 0x0027B878 File Offset: 0x00279A78
	public int GetPrevIndex(float distance)
	{
		return Mathf.FloorToInt(distance / this.Length * (float)(this.Points.Length - 1));
	}

	// Token: 0x0600700F RID: 28687 RVA: 0x0027B894 File Offset: 0x00279A94
	public int GetNextIndex(float distance)
	{
		return Mathf.CeilToInt(distance / this.Length * (float)(this.Points.Length - 1));
	}

	// Token: 0x06007010 RID: 28688 RVA: 0x0027B8B0 File Offset: 0x00279AB0
	public Vector3 GetPoint(int index)
	{
		if (this.Length == 0f)
		{
			return this.GetStartPoint();
		}
		if (index <= this.MinIndex)
		{
			return this.GetStartPoint();
		}
		if (index >= this.MaxIndex)
		{
			return this.GetEndPoint();
		}
		return this.Points[index];
	}

	// Token: 0x06007011 RID: 28689 RVA: 0x0027B900 File Offset: 0x00279B00
	public Vector3 GetPoint(float distance)
	{
		if (this.Length == 0f)
		{
			return this.GetStartPoint();
		}
		float num = distance / this.Length * (float)(this.Points.Length - 1);
		int num2 = (int)num;
		if (num <= (float)this.MinIndex)
		{
			return this.GetStartPoint();
		}
		if (num >= (float)this.MaxIndex)
		{
			return this.GetEndPoint();
		}
		Vector3 a = this.Points[num2];
		Vector3 b = this.Points[num2 + 1];
		float t = num - (float)num2;
		return Vector3.Lerp(a, b, t);
	}

	// Token: 0x06007012 RID: 28690 RVA: 0x0027B984 File Offset: 0x00279B84
	public virtual Vector3 GetTangent(float distance)
	{
		if (!this.initialized)
		{
			throw new Exception("Tangents have not been calculated yet or are outdated.");
		}
		if (this.Length == 0f)
		{
			return this.GetStartPoint();
		}
		float num = distance / this.Length * (float)(this.Tangents.Length - 1);
		int num2 = (int)num;
		if (num <= (float)this.MinIndex)
		{
			return this.GetStartTangent();
		}
		if (num >= (float)this.MaxIndex)
		{
			return this.GetEndTangent();
		}
		Vector3 a = this.Tangents[num2];
		Vector3 b = this.Tangents[num2 + 1];
		float t = num - (float)num2;
		return Vector3.Slerp(a, b, t);
	}

	// Token: 0x06007013 RID: 28691 RVA: 0x0027BA1C File Offset: 0x00279C1C
	public virtual Vector3 GetPointCubicHermite(float distance)
	{
		if (!this.initialized)
		{
			throw new Exception("Tangents have not been calculated yet or are outdated.");
		}
		if (this.Length == 0f)
		{
			return this.GetStartPoint();
		}
		float num = distance / this.Length * (float)(this.Points.Length - 1);
		int num2 = (int)num;
		if (num <= (float)this.MinIndex)
		{
			return this.GetStartPoint();
		}
		if (num >= (float)this.MaxIndex)
		{
			return this.GetEndPoint();
		}
		Vector3 a = this.Points[num2];
		Vector3 a2 = this.Points[num2 + 1];
		Vector3 a3 = this.Tangents[num2] * this.StepSize;
		Vector3 a4 = this.Tangents[num2 + 1] * this.StepSize;
		float num3 = num - (float)num2;
		float num4 = num3 * num3;
		float num5 = num3 * num4;
		return (2f * num5 - 3f * num4 + 1f) * a + (num5 - 2f * num4 + num3) * a3 + (-2f * num5 + 3f * num4) * a2 + (num5 - num4) * a4;
	}

	// Token: 0x040068AD RID: 26797
	public Vector3[] Points;

	// Token: 0x040068AE RID: 26798
	public Vector3[] Tangents;

	// Token: 0x040068B4 RID: 26804
	protected bool initialized;
}
