using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200114F RID: 4431
public class UIIntegerEntry : MonoBehaviour
{
	// Token: 0x14000009 RID: 9
	// (add) Token: 0x06006C29 RID: 27689 RVA: 0x0026E4BC File Offset: 0x0026C6BC
	// (remove) Token: 0x06006C2A RID: 27690 RVA: 0x0026E4F4 File Offset: 0x0026C6F4
	public event Action textChanged;

	// Token: 0x06006C2B RID: 27691 RVA: 0x0026E52C File Offset: 0x0026C72C
	public void OnAmountTextChanged()
	{
		this.textChanged();
	}

	// Token: 0x06006C2C RID: 27692 RVA: 0x0026E53C File Offset: 0x0026C73C
	public void SetAmount(int amount)
	{
		if (amount == this.GetIntAmount())
		{
			return;
		}
		this.textEntry.text = amount.ToString();
	}

	// Token: 0x06006C2D RID: 27693 RVA: 0x0026E55C File Offset: 0x0026C75C
	public int GetIntAmount()
	{
		int result = 0;
		int.TryParse(this.textEntry.text, out result);
		return result;
	}

	// Token: 0x06006C2E RID: 27694 RVA: 0x0026E580 File Offset: 0x0026C780
	public void PlusMinus(int delta)
	{
		this.SetAmount(this.GetIntAmount() + delta);
	}

	// Token: 0x040062EC RID: 25324
	public InputField textEntry;
}
