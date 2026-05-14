using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001109 RID: 4361
public class EngineItemInformationPanel : global::ItemInformationPanel
{
	// Token: 0x04006150 RID: 24912
	[SerializeField]
	private Text tier;

	// Token: 0x04006151 RID: 24913
	[SerializeField]
	private Translate.Phrase low;

	// Token: 0x04006152 RID: 24914
	[SerializeField]
	private Translate.Phrase medium;

	// Token: 0x04006153 RID: 24915
	[SerializeField]
	private Translate.Phrase high;

	// Token: 0x04006154 RID: 24916
	[SerializeField]
	private GameObject accelerationRoot;

	// Token: 0x04006155 RID: 24917
	[SerializeField]
	private GameObject topSpeedRoot;

	// Token: 0x04006156 RID: 24918
	[SerializeField]
	private GameObject fuelEconomyRoot;
}
