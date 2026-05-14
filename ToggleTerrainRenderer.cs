using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001192 RID: 4498
public class ToggleTerrainRenderer : MonoBehaviour
{
	// Token: 0x06006CBB RID: 27835 RVA: 0x0027019C File Offset: 0x0026E39C
	protected void OnEnable()
	{
		if (Terrain.activeTerrain)
		{
			this.toggleControl.isOn = Terrain.activeTerrain.drawHeightmap;
		}
	}

	// Token: 0x06006CBC RID: 27836 RVA: 0x002701C0 File Offset: 0x0026E3C0
	public void OnToggleChanged()
	{
		if (Terrain.activeTerrain)
		{
			Terrain.activeTerrain.drawHeightmap = this.toggleControl.isOn;
		}
	}

	// Token: 0x06006CBD RID: 27837 RVA: 0x002701E4 File Offset: 0x0026E3E4
	protected void OnValidate()
	{
		if (this.textControl)
		{
			this.textControl.text = "Terrain Renderer";
		}
	}

	// Token: 0x04006480 RID: 25728
	public Toggle toggleControl;

	// Token: 0x04006481 RID: 25729
	public Text textControl;
}
