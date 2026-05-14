using System;
using UnityEngine;

// Token: 0x02000C15 RID: 3093
public class ItemMod : MonoBehaviour
{
	// Token: 0x06005B1A RID: 23322 RVA: 0x002054FC File Offset: 0x002036FC
	public virtual void ModInit()
	{
		this.siblingMods = base.GetComponents<global::ItemMod>();
	}

	// Token: 0x06005B1B RID: 23323 RVA: 0x0020550C File Offset: 0x0020370C
	public virtual void OnItemCreated(global::Item item)
	{
	}

	// Token: 0x06005B1C RID: 23324 RVA: 0x00205510 File Offset: 0x00203710
	public virtual void OnVirginItem(global::Item item, global::BasePlayer creatingPlayer)
	{
	}

	// Token: 0x06005B1D RID: 23325 RVA: 0x00205514 File Offset: 0x00203714
	public virtual void ServerCommand(global::Item item, string command, global::BasePlayer player)
	{
	}

	// Token: 0x06005B1E RID: 23326 RVA: 0x00205518 File Offset: 0x00203718
	public virtual void DoAction(global::Item item, global::BasePlayer player)
	{
	}

	// Token: 0x06005B1F RID: 23327 RVA: 0x0020551C File Offset: 0x0020371C
	public virtual void OnRemove(global::Item item)
	{
	}

	// Token: 0x06005B20 RID: 23328 RVA: 0x00205520 File Offset: 0x00203720
	public virtual void OnParentChanged(global::Item item)
	{
	}

	// Token: 0x06005B21 RID: 23329 RVA: 0x00205524 File Offset: 0x00203724
	public virtual void CollectedForCrafting(global::Item item, global::BasePlayer crafter)
	{
	}

	// Token: 0x06005B22 RID: 23330 RVA: 0x00205528 File Offset: 0x00203728
	public virtual void ReturnedFromCancelledCraft(global::Item item, global::BasePlayer crafter)
	{
	}

	// Token: 0x06005B23 RID: 23331 RVA: 0x0020552C File Offset: 0x0020372C
	public virtual void OnAttacked(global::Item item, global::HitInfo info)
	{
	}

	// Token: 0x06005B24 RID: 23332 RVA: 0x00205530 File Offset: 0x00203730
	public virtual void OnChanged(global::Item item)
	{
	}

	// Token: 0x06005B25 RID: 23333 RVA: 0x00205534 File Offset: 0x00203734
	public virtual bool CanDoAction(global::Item item, global::BasePlayer player)
	{
		global::ItemMod[] array = this.siblingMods;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].Passes(item))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005B26 RID: 23334 RVA: 0x00205564 File Offset: 0x00203764
	public virtual bool Passes(global::Item item)
	{
		return true;
	}

	// Token: 0x06005B27 RID: 23335 RVA: 0x00205568 File Offset: 0x00203768
	public virtual void OnRemovedFromWorld(global::Item item)
	{
	}

	// Token: 0x06005B28 RID: 23336 RVA: 0x0020556C File Offset: 0x0020376C
	public virtual void OnMovedToWorld(global::Item item)
	{
	}

	// Token: 0x04004948 RID: 18760
	protected global::ItemMod[] siblingMods;
}
