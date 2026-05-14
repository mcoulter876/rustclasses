using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020011E6 RID: 4582
public class SetMemorySlider : MonoBehaviour
{
	// Token: 0x06006D57 RID: 27991 RVA: 0x00271AF8 File Offset: 0x0026FCF8
	private void Awake()
	{
		base.GetComponent<Slider>().maxValue = (float)Mathf.Min(4096, SystemInfo.systemMemorySize / 8);
	}
}
