using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001193 RID: 4499
public class ToggleTerrainTrees : MonoBehaviour
{
	// Token: 0x06006CBF RID: 27839 RVA: 0x0027020C File Offset: 0x0026E40C
	protected void OnEnable()
	{
		if (Terrain.activeTerrain)
		{
			this.toggleControl.isOn = Terrain.activeTerrain.drawTreesAndFoliage;
		}
	}

	// Token: 0x06006CC0 RID: 27840 RVA: 0x00270230 File Offset: 0x0026E430
	public void OnToggleChanged()
	{
		if (Terrain.activeTerrain)
		{
			Terrain.activeTerrain.drawTreesAndFoliage = this.toggleControl.isOn;
		}
	}

	// Token: 0x06006CC1 RID: 27841 RVA: 0x00270254 File Offset: 0x0026E454
	protected void OnValidate()
	{
		if (this.textControl)
		{
			this.textControl.text = "Terrain Trees";
		}
	}

	// Token: 0x04006482 RID: 25730
	public Toggle toggleControl;

	// Token: 0x04006483 RID: 25731
	public Text textControl;
}
