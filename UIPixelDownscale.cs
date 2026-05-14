using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001218 RID: 4632
public class UIPixelDownscale : MonoBehaviour
{
	// Token: 0x06006DD6 RID: 28118 RVA: 0x002730E4 File Offset: 0x002712E4
	private void Awake()
	{
		if (this.CanvasScaler == null)
		{
			this.CanvasScaler = base.GetComponent<CanvasScaler>();
			if (this.CanvasScaler == null)
			{
				Debug.LogError(base.GetType().Name + " is attached to a gameobject that is missing a canvas scaler");
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	// Token: 0x06006DD7 RID: 28119 RVA: 0x00273140 File Offset: 0x00271340
	private void Update()
	{
		if ((float)Screen.width < this.CanvasScaler.referenceResolution.x || (float)Screen.height < this.CanvasScaler.referenceResolution.y)
		{
			this.CanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
			return;
		}
		this.CanvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
	}

	// Token: 0x04006723 RID: 26403
	public CanvasScaler CanvasScaler;
}
