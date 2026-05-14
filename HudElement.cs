using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010B6 RID: 4278
public class HudElement : MonoBehaviour
{
	// Token: 0x06006B34 RID: 27444 RVA: 0x0026B8C4 File Offset: 0x00269AC4
	public void SetValue(float value, float max = 1f)
	{
		using (TimeWarning.New("HudElement.SetValue", 0))
		{
			value = (float)Mathf.CeilToInt(value);
			if (value != this.lastValue || max != this.lastMax)
			{
				this.lastValue = value;
				this.lastMax = max;
				float image = value / max;
				this.SetText(value.ToString("0"));
				this.SetImage(image);
			}
		}
	}

	// Token: 0x06006B35 RID: 27445 RVA: 0x0026B944 File Offset: 0x00269B44
	private void SetText(string v)
	{
		for (int i = 0; i < this.ValueText.Length; i++)
		{
			this.ValueText[i].text = v;
		}
	}

	// Token: 0x06006B36 RID: 27446 RVA: 0x0026B974 File Offset: 0x00269B74
	private void SetImage(float f)
	{
		for (int i = 0; i < this.FilledImage.Length; i++)
		{
			this.FilledImage[i].fillAmount = f;
		}
	}

	// Token: 0x04005F11 RID: 24337
	public Text[] ValueText;

	// Token: 0x04005F12 RID: 24338
	public Image[] FilledImage;

	// Token: 0x04005F13 RID: 24339
	public float lastValue;

	// Token: 0x04005F14 RID: 24340
	private float lastMax;
}
