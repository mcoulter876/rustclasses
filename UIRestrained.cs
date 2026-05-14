using System;
using UnityEngine.UI;

// Token: 0x020010ED RID: 4333
public class UIRestrained : SingletonComponent<global::UIRestrained>
{
	// Token: 0x06006BA7 RID: 27559 RVA: 0x0026D308 File Offset: 0x0026B508
	private void Start()
	{
		this.SetActive(false);
		this.SetProgress(0f);
	}

	// Token: 0x06006BA8 RID: 27560 RVA: 0x0026D31C File Offset: 0x0026B51C
	public void SetActive(bool state)
	{
		base.gameObject.SetActive(state);
	}

	// Token: 0x06006BA9 RID: 27561 RVA: 0x0026D32C File Offset: 0x0026B52C
	public void SetProgress(global::Item handcuffItem)
	{
		if (handcuffItem == null)
		{
			this.SetProgress(0f);
			return;
		}
		this.SetProgress(1f - handcuffItem.condition / handcuffItem.maxCondition);
	}

	// Token: 0x06006BAA RID: 27562 RVA: 0x0026D358 File Offset: 0x0026B558
	public void SetProgress(float progress)
	{
		this.Fill.fillAmount = progress;
	}

	// Token: 0x04006099 RID: 24729
	public Image Fill;
}
