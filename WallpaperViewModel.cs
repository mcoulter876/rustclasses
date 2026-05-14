using System;
using UnityEngine;

// Token: 0x020007F5 RID: 2037
public class WallpaperViewModel : MonoBehaviour
{
	// Token: 0x060047E3 RID: 18403 RVA: 0x001A87A0 File Offset: 0x001A69A0
	public void ToggleModels(global::WallpaperSettings.Category mode)
	{
		for (int i = 0; i < this.models.Length; i++)
		{
			this.models[i].SetActive(mode - global::WallpaperSettings.Category.Wall == i);
		}
	}

	// Token: 0x0400345F RID: 13407
	public GameObject[] models;
}
