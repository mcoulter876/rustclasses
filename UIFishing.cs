using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010E8 RID: 4328
public class UIFishing : SingletonComponent<global::UIFishing>
{
	// Token: 0x06006BA0 RID: 27552 RVA: 0x0026D2B4 File Offset: 0x0026B4B4
	private void Start()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x04006080 RID: 24704
	public Slider TensionLine;

	// Token: 0x04006081 RID: 24705
	public Image FillImage;

	// Token: 0x04006082 RID: 24706
	public Gradient FillGradient;
}
