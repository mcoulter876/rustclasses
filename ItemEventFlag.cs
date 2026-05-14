using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000BF8 RID: 3064
public class ItemEventFlag : MonoBehaviour, global::IItemUpdate
{
	// Token: 0x06005A0E RID: 23054 RVA: 0x001FF5FC File Offset: 0x001FD7FC
	public virtual void OnItemUpdate(global::Item item)
	{
		bool flag = item.HasFlag(this.flag);
		if (!this.firstRun && flag == this.lastState)
		{
			return;
		}
		if (flag)
		{
			this.onEnabled.Invoke();
		}
		else
		{
			this.onDisable.Invoke();
		}
		this.lastState = flag;
		this.firstRun = false;
	}

	// Token: 0x0400483F RID: 18495
	public global::Item.Flag flag;

	// Token: 0x04004840 RID: 18496
	public UnityEvent onEnabled = new UnityEvent();

	// Token: 0x04004841 RID: 18497
	public UnityEvent onDisable = new UnityEvent();

	// Token: 0x04004842 RID: 18498
	internal bool firstRun = true;

	// Token: 0x04004843 RID: 18499
	internal bool lastState;
}
