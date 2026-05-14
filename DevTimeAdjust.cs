using System;
using UnityEngine;

// Token: 0x020006E8 RID: 1768
public class DevTimeAdjust : MonoBehaviour
{
	// Token: 0x06004322 RID: 17186 RVA: 0x00193B7C File Offset: 0x00191D7C
	private void Start()
	{
		if (!TOD_Sky.Instance)
		{
			return;
		}
		TOD_Sky.Instance.Cycle.Hour = PlayerPrefs.GetFloat("DevTime");
	}

	// Token: 0x06004323 RID: 17187 RVA: 0x00193BA4 File Offset: 0x00191DA4
	private void OnGUI()
	{
		if (!TOD_Sky.Instance)
		{
			return;
		}
		float num = (float)Screen.width * 0.2f;
		Rect position = new Rect((float)Screen.width - (num + 20f), (float)Screen.height - 30f, num, 20f);
		float num2 = TOD_Sky.Instance.Cycle.Hour;
		num2 = GUI.HorizontalSlider(position, num2, 0f, 24f);
		position.y -= 20f;
		GUI.Label(position, "Time Of Day");
		if (num2 != TOD_Sky.Instance.Cycle.Hour)
		{
			TOD_Sky.Instance.Cycle.Hour = num2;
			PlayerPrefs.SetFloat("DevTime", num2);
		}
	}
}
