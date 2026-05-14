using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010FA RID: 4346
public class BlueprintHeader : MonoBehaviour
{
	// Token: 0x06006BB8 RID: 27576 RVA: 0x0026D438 File Offset: 0x0026B638
	public void Setup(global::ItemCategory name, int unlocked, int total)
	{
		this.categoryName.text = name.ToString().ToUpper();
		this.unlockCount.text = string.Format("UNLOCKED {0}/{1}", unlocked, total);
	}

	// Token: 0x040060FB RID: 24827
	public Text categoryName;

	// Token: 0x040060FC RID: 24828
	public Text unlockCount;
}
