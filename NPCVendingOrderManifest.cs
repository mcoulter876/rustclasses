using System;
using UnityEngine;

// Token: 0x0200038C RID: 908
[CreateAssetMenu(menuName = "Rust/NPCVendingOrderManifest")]
public class NPCVendingOrderManifest : ScriptableObject
{
	// Token: 0x0600355D RID: 13661 RVA: 0x001532D4 File Offset: 0x001514D4
	public int GetIndex(global::NPCVendingOrder sample)
	{
		if (sample == null)
		{
			return -1;
		}
		for (int i = 0; i < this.orderList.Length; i++)
		{
			global::NPCVendingOrder y = this.orderList[i];
			if (sample == y)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x0600355E RID: 13662 RVA: 0x00153314 File Offset: 0x00151514
	public global::NPCVendingOrder GetFromIndex(int index)
	{
		if (this.orderList == null)
		{
			return null;
		}
		if (index < 0)
		{
			return null;
		}
		if (index >= this.orderList.Length)
		{
			return null;
		}
		return this.orderList[index];
	}

	// Token: 0x04001FF8 RID: 8184
	public global::NPCVendingOrder[] orderList;
}
