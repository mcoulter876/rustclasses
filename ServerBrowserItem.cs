using System;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200119E RID: 4510
public class ServerBrowserItem : MonoBehaviour
{
	// Token: 0x040064C1 RID: 25793
	public TextMeshProUGUI serverName;

	// Token: 0x040064C2 RID: 25794
	public RustFlexText mapName;

	// Token: 0x040064C3 RID: 25795
	public TextMeshProUGUI playerCount;

	// Token: 0x040064C4 RID: 25796
	public TextMeshProUGUI ping;

	// Token: 0x040064C5 RID: 25797
	public TextMeshProUGUI pendingPing;

	// Token: 0x040064C6 RID: 25798
	public Toggle favourited;

	// Token: 0x040064C7 RID: 25799
	public global::ServerBrowserTagList serverTagList;

	// Token: 0x040064C8 RID: 25800
	public Color pingColor;

	// Token: 0x040064C9 RID: 25801
	public Color pingWarningColor;

	// Token: 0x040064CA RID: 25802
	public global::Tooltip pingWarningTooltip;

	// Token: 0x040064CB RID: 25803
	public global::ServerBrowserItem.PremiumGameObject[] PremiumOptions;

	// Token: 0x0200119F RID: 4511
	[Serializable]
	public struct PremiumGameObject
	{
		// Token: 0x040064CC RID: 25804
		public GameObject GameObject;

		// Token: 0x040064CD RID: 25805
		public bool ShowIfEligible;
	}
}
