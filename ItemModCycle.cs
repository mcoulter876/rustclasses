using System;
using UnityEngine;

// Token: 0x02000C3A RID: 3130
public class ItemModCycle : global::ItemMod
{
	// Token: 0x06005BA0 RID: 23456 RVA: 0x00207494 File Offset: 0x00205694
	public override void OnItemCreated(global::Item itemcreated)
	{
		float timeTaken = this.timerStart;
		itemcreated.onCycle += delegate(global::Item item, float delta)
		{
			if (this.onlyAdvanceTimerWhenPass && !this.CanCycle(item))
			{
				return;
			}
			timeTaken += delta;
			if (timeTaken < this.timeBetweenCycles)
			{
				return;
			}
			timeTaken = 0f;
			if (!this.onlyAdvanceTimerWhenPass && !this.CanCycle(item))
			{
				return;
			}
			this.CustomCycle(item, delta);
		};
	}

	// Token: 0x06005BA1 RID: 23457 RVA: 0x002074CC File Offset: 0x002056CC
	private bool CanCycle(global::Item item)
	{
		global::ItemMod[] array = this.actions;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].CanDoAction(item, item.GetOwnerPlayer()))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005BA2 RID: 23458 RVA: 0x00207504 File Offset: 0x00205704
	public void CustomCycle(global::Item item, float delta)
	{
		global::BasePlayer ownerPlayer = item.GetOwnerPlayer();
		global::ItemMod[] array = this.actions;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].DoAction(item, ownerPlayer);
		}
	}

	// Token: 0x06005BA3 RID: 23459 RVA: 0x00207538 File Offset: 0x00205738
	private void OnValidate()
	{
		if (this.actions == null)
		{
			Debug.LogWarning("ItemModMenuOption: actions is null", base.gameObject);
		}
	}

	// Token: 0x040049BA RID: 18874
	public global::ItemMod[] actions;

	// Token: 0x040049BB RID: 18875
	public float timeBetweenCycles = 1f;

	// Token: 0x040049BC RID: 18876
	public float timerStart;

	// Token: 0x040049BD RID: 18877
	public bool onlyAdvanceTimerWhenPass;
}
