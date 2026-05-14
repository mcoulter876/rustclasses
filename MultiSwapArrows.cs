using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x0200130A RID: 4874
public class MultiSwapArrows : MonoBehaviour, IClientComponent
{
	// Token: 0x0600712E RID: 28974 RVA: 0x00280354 File Offset: 0x0027E554
	public void UpdateAmmoType(global::ItemDefinition ammoType, bool hidden = false, int? slotIndex = null)
	{
		if (slotIndex != null)
		{
			int value = slotIndex.Value;
			if (value < 0 || value >= this.arrowSlots.Count)
			{
				Debug.Log("Error in MultiSwapArrows: Slot index out of range");
				return;
			}
			if (this.arrowSlots[value] != null)
			{
				this.arrowSlots[value].UpdateAmmoType(ammoType, hidden);
				return;
			}
		}
		else
		{
			int num = 0;
			foreach (global::SwapArrows swapArrows in this.arrowSlots)
			{
				if (swapArrows != null)
				{
					swapArrows.UpdateAmmoType(ammoType, hidden);
				}
				num++;
			}
		}
	}

	// Token: 0x0600712F RID: 28975 RVA: 0x00280410 File Offset: 0x0027E610
	private void Cleanup()
	{
		foreach (global::SwapArrows swapArrows in this.arrowSlots)
		{
			if (swapArrows != null)
			{
				swapArrows.HideAllArrowHeads();
			}
		}
	}

	// Token: 0x06007130 RID: 28976 RVA: 0x0028046C File Offset: 0x0027E66C
	public void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.Cleanup();
	}

	// Token: 0x06007131 RID: 28977 RVA: 0x0028047C File Offset: 0x0027E67C
	public void OnEnable()
	{
		this.Cleanup();
	}

	// Token: 0x040069C5 RID: 27077
	public List<global::SwapArrows> arrowSlots;
}
