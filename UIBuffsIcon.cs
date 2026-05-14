using System;
using TMPro;
using UnityEngine;

// Token: 0x020010E5 RID: 4325
public abstract class UIBuffsIcon<T, T2> : SingletonComponent<global::UIBuffsIcon<T, T2>> where T : global::BaseModifiers<T2> where T2 : global::BaseCombatEntity
{
	// Token: 0x04006066 RID: 24678
	public TextMeshProUGUI Text;

	// Token: 0x04006067 RID: 24679
	public global::Tooltip ToolTip;

	// Token: 0x04006068 RID: 24680
	public CanvasGroup Group;
}
