using System;
using UnityEngine;

// Token: 0x0200086D RID: 2157
[Serializable]
public class MetabolismAttribute
{
	// Token: 0x17000591 RID: 1425
	// (get) Token: 0x060049BF RID: 18879 RVA: 0x001AEBE8 File Offset: 0x001ACDE8
	public float greatFraction
	{
		get
		{
			return Mathf.Floor(this.Fraction() / 0.1f) / 10f;
		}
	}

	// Token: 0x060049C0 RID: 18880 RVA: 0x001AEC04 File Offset: 0x001ACE04
	public void Reset()
	{
		this.value = Mathf.Clamp(UnityEngine.Random.Range(this.startMin, this.startMax), this.min, this.max);
	}

	// Token: 0x060049C1 RID: 18881 RVA: 0x001AEC30 File Offset: 0x001ACE30
	public float Fraction()
	{
		return Mathf.InverseLerp(this.min, this.max, this.value);
	}

	// Token: 0x060049C2 RID: 18882 RVA: 0x001AEC4C File Offset: 0x001ACE4C
	public float InverseFraction()
	{
		return 1f - this.Fraction();
	}

	// Token: 0x060049C3 RID: 18883 RVA: 0x001AEC5C File Offset: 0x001ACE5C
	public void Add(float val)
	{
		this.value = Mathf.Clamp(this.value + val, this.min, this.max);
	}

	// Token: 0x060049C4 RID: 18884 RVA: 0x001AEC80 File Offset: 0x001ACE80
	public void Subtract(float val)
	{
		this.value = Mathf.Clamp(this.value - val, this.min, this.max);
	}

	// Token: 0x060049C5 RID: 18885 RVA: 0x001AECA4 File Offset: 0x001ACEA4
	public void Set(float val)
	{
		this.value = Mathf.Clamp(val, this.min, this.max);
	}

	// Token: 0x060049C6 RID: 18886 RVA: 0x001AECC0 File Offset: 0x001ACEC0
	public void Increase(float fTarget)
	{
		fTarget = Mathf.Clamp(fTarget, this.min, this.max);
		if (fTarget <= this.value)
		{
			return;
		}
		this.value = fTarget;
	}

	// Token: 0x060049C7 RID: 18887 RVA: 0x001AECE8 File Offset: 0x001ACEE8
	public void MoveTowards(float fTarget, float fRate)
	{
		if (fRate == 0f)
		{
			return;
		}
		this.value = Mathf.Clamp(Mathf.MoveTowards(this.value, fTarget, fRate), this.min, this.max);
	}

	// Token: 0x060049C8 RID: 18888 RVA: 0x001AED18 File Offset: 0x001ACF18
	public bool HasChanged()
	{
		bool result = this.lastValue != this.value;
		this.lastValue = this.value;
		return result;
	}

	// Token: 0x060049C9 RID: 18889 RVA: 0x001AED38 File Offset: 0x001ACF38
	public bool HasGreatlyChanged()
	{
		float greatFraction = this.greatFraction;
		bool result = this.lastGreatFraction != greatFraction;
		this.lastGreatFraction = greatFraction;
		return result;
	}

	// Token: 0x060049CA RID: 18890 RVA: 0x001AED60 File Offset: 0x001ACF60
	public void SetValue(float newValue)
	{
		this.value = newValue;
	}

	// Token: 0x04003607 RID: 13831
	public float startMin;

	// Token: 0x04003608 RID: 13832
	public float startMax;

	// Token: 0x04003609 RID: 13833
	public float min;

	// Token: 0x0400360A RID: 13834
	public float max;

	// Token: 0x0400360B RID: 13835
	public float value;

	// Token: 0x0400360C RID: 13836
	public float lastValue;

	// Token: 0x0400360D RID: 13837
	internal float lastGreatFraction;

	// Token: 0x0400360E RID: 13838
	private const float greatInterval = 0.1f;

	// Token: 0x0200086E RID: 2158
	public enum Type
	{
		// Token: 0x04003610 RID: 13840
		Calories,
		// Token: 0x04003611 RID: 13841
		Hydration,
		// Token: 0x04003612 RID: 13842
		Heartrate,
		// Token: 0x04003613 RID: 13843
		Poison,
		// Token: 0x04003614 RID: 13844
		Radiation,
		// Token: 0x04003615 RID: 13845
		Bleeding,
		// Token: 0x04003616 RID: 13846
		Health,
		// Token: 0x04003617 RID: 13847
		HealthOverTime
	}
}
