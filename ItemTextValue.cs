using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001120 RID: 4384
public class ItemTextValue : MonoBehaviour
{
	// Token: 0x06006BE6 RID: 27622 RVA: 0x0026D738 File Offset: 0x0026B938
	public void SetValue(float val, int numDecimals = 0, string overrideText = "")
	{
		val = val * this.multiplier + this.addition;
		this.text.text = ((overrideText == "") ? string.Format("{0}{1:n" + numDecimals.ToString() + "}", (val > 0f && this.signed) ? "+" : "", val) : overrideText);
		if (!string.IsNullOrEmpty(this.affix))
		{
			this.text.text = this.affix + this.text.text;
		}
		if (this.asPercentage)
		{
			Text text = this.text;
			text.text += " %";
		}
		if (this.suffix != "" && !float.IsPositiveInfinity(val))
		{
			Text text2 = this.text;
			text2.text += this.suffix;
		}
		bool flag = val > 0f;
		if (this.negativestat)
		{
			flag = !flag;
		}
		if (this.useColors)
		{
			this.text.color = (flag ? this.good : this.bad);
		}
	}

	// Token: 0x06006BE7 RID: 27623 RVA: 0x0026D874 File Offset: 0x0026BA74
	public void SetValue(TimeSpan time)
	{
		this.text.text = time.ToShortString();
	}

	// Token: 0x06006BE8 RID: 27624 RVA: 0x0026D888 File Offset: 0x0026BA88
	public void SetValue(string display)
	{
		this.text.text = display;
		if (!string.IsNullOrEmpty(this.affix))
		{
			this.text.text = this.affix + this.text.text;
		}
		bool flag = true;
		if (this.negativestat)
		{
			flag = !flag;
		}
		if (this.useColors)
		{
			this.text.color = (flag ? this.good : this.bad);
		}
	}

	// Token: 0x040061C9 RID: 25033
	public Text text;

	// Token: 0x040061CA RID: 25034
	public Color bad;

	// Token: 0x040061CB RID: 25035
	public Color good;

	// Token: 0x040061CC RID: 25036
	public bool negativestat;

	// Token: 0x040061CD RID: 25037
	public bool asPercentage;

	// Token: 0x040061CE RID: 25038
	public bool useColors = true;

	// Token: 0x040061CF RID: 25039
	public bool signed = true;

	// Token: 0x040061D0 RID: 25040
	public string affix;

	// Token: 0x040061D1 RID: 25041
	public string suffix;

	// Token: 0x040061D2 RID: 25042
	public float multiplier = 1f;

	// Token: 0x040061D3 RID: 25043
	public float addition;
}
