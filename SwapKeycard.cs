using System;
using UnityEngine;

// Token: 0x0200131B RID: 4891
public class SwapKeycard : MonoBehaviour
{
	// Token: 0x06007158 RID: 29016 RVA: 0x00280B40 File Offset: 0x0027ED40
	public void UpdateAccessLevel(int level)
	{
		GameObject[] array = this.accessLevels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
		if (level > 0 && this.accessLevels.Length >= level)
		{
			this.accessLevels[level - 1].SetActive(true);
		}
	}

	// Token: 0x06007159 RID: 29017 RVA: 0x00280B8C File Offset: 0x0027ED8C
	public void SetRootActive(int index)
	{
		for (int i = 0; i < this.accessLevels.Length; i++)
		{
			this.accessLevels[i].SetActive(i == index);
		}
	}

	// Token: 0x04006A06 RID: 27142
	public GameObject[] accessLevels;
}
