using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020004A7 RID: 1191
public class ToolgunScreen : MonoBehaviour
{
	// Token: 0x060039BA RID: 14778 RVA: 0x00166A64 File Offset: 0x00164C64
	public void SetScreenText(string newText)
	{
		bool flag = string.IsNullOrEmpty(newText);
		this.blockInfoText.gameObject.SetActive(!flag);
		this.noBlockText.gameObject.SetActive(flag);
		this.blockInfoText.text = newText;
	}

	// Token: 0x040025E7 RID: 9703
	public Text blockInfoText;

	// Token: 0x040025E8 RID: 9704
	public Text noBlockText;
}
