using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001191 RID: 4497
public class ToggleLayer : MonoBehaviour, IClientComponent
{
	// Token: 0x06006CB7 RID: 27831 RVA: 0x002700D8 File Offset: 0x0026E2D8
	protected void OnEnable()
	{
		if (global::MainCamera.mainCamera)
		{
			this.toggleControl.isOn = ((global::MainCamera.mainCamera.cullingMask & this.layer.Mask) != 0);
		}
	}

	// Token: 0x06006CB8 RID: 27832 RVA: 0x0027010C File Offset: 0x0026E30C
	public void OnToggleChanged()
	{
		if (global::MainCamera.mainCamera)
		{
			if (this.toggleControl.isOn)
			{
				global::MainCamera.mainCamera.cullingMask |= this.layer.Mask;
				return;
			}
			global::MainCamera.mainCamera.cullingMask &= ~this.layer.Mask;
		}
	}

	// Token: 0x06006CB9 RID: 27833 RVA: 0x0027016C File Offset: 0x0026E36C
	protected void OnValidate()
	{
		if (this.textControl)
		{
			this.textControl.text = this.layer.Name;
		}
	}

	// Token: 0x0400647D RID: 25725
	public Toggle toggleControl;

	// Token: 0x0400647E RID: 25726
	public TextMeshProUGUI textControl;

	// Token: 0x0400647F RID: 25727
	public global::LayerSelect layer;
}
