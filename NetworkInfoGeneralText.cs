using System;
using Network;
using TMPro;
using UnityEngine;

// Token: 0x020006CA RID: 1738
public class NetworkInfoGeneralText : MonoBehaviour
{
	// Token: 0x060042C1 RID: 17089 RVA: 0x00191A3C File Offset: 0x0018FC3C
	private void Update()
	{
		this.UpdateText();
	}

	// Token: 0x060042C2 RID: 17090 RVA: 0x00191A44 File Offset: 0x0018FC44
	private void UpdateText()
	{
		string str = "";
		if (Net.sv != null)
		{
			str += "Server\n";
			str += Net.sv.GetDebug(null);
			str += "\n";
		}
		this.text.text = str;
	}

	// Token: 0x060042C3 RID: 17091 RVA: 0x00191A94 File Offset: 0x0018FC94
	private static string ChannelStat(int window, int left)
	{
		return string.Format("{0}/{1}", left, window);
	}

	// Token: 0x04002FB1 RID: 12209
	public TextMeshProUGUI text;
}
