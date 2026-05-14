using System;
using System.Collections.Generic;
using Facepunch;
using Rust;
using UnityEngine;

// Token: 0x02000389 RID: 905
[CreateAssetMenu(menuName = "Rust/NPC Vending Order")]
public class NPCVendingOrder : ScriptableObject
{
	// Token: 0x06003558 RID: 13656 RVA: 0x00152F58 File Offset: 0x00151158
	public void GetRandomEntries(int count, List<global::NPCVendingOrder.Entry> selectedEntries)
	{
		if (this.orders == null || this.orders.Length == 0 || count <= 0)
		{
			return;
		}
		List<bool> list = Pool.Get<List<bool>>();
		for (int i = 0; i < this.orders.Length; i++)
		{
			list.Add(false);
		}
		float num = 0f;
		count = Mathf.Min(count, this.orders.Length);
		foreach (global::NPCVendingOrder.Entry entry in this.orders)
		{
			num += entry.randomDetails.weight;
		}
		int num2 = 0;
		while (num2 < count && num != 0f)
		{
			float num3 = UnityEngine.Random.Range(0f, num);
			for (int k = 0; k < this.orders.Length; k++)
			{
				global::NPCVendingOrder.Entry entry2 = this.orders[k];
				if (!list[k])
				{
					if (num3 < entry2.randomDetails.weight)
					{
						selectedEntries.Add(entry2);
						list[k] = true;
						num -= entry2.randomDetails.weight;
						break;
					}
					num3 -= entry2.randomDetails.weight;
				}
			}
			num2++;
		}
		Pool.FreeUnmanaged<bool>(ref list);
	}

	// Token: 0x06003559 RID: 13657 RVA: 0x00153084 File Offset: 0x00151284
	[ContextMenu("Print All Orders Info")]
	private void PrintOrdersInfo()
	{
		if (this.orders == null || this.orders.Length == 0)
		{
			Debug.Log("No orders available.");
			return;
		}
		string text = "NPC Vending Orders Info:\n";
		foreach (global::NPCVendingOrder.Entry entry in this.orders)
		{
			string arg = (entry.sellItem != null) ? entry.sellItem.name : "None";
			string arg2 = (entry.currencyItem != null) ? entry.currencyItem.name : "None";
			text = string.Concat(new string[]
			{
				text,
				string.Format("Sell Item: {0}, Amount: {1}, As Blueprint: {2}\n", arg, entry.sellItemAmount, entry.sellItemAsBP),
				string.Format("Currency Item: {0}, Amount: {1}, As Blueprint: {2}\n", arg2, entry.currencyAmount, entry.currencyAsBP),
				string.Format("Refill Amount: {0}, Refill Delay: {1}\n", entry.refillAmount, entry.refillDelay),
				string.Format("Random Details - Use Random: {0}, Weight: {1}\n", entry.randomDetails.useRandom, entry.randomDetails.weight),
				string.Format("Min Price: {0}, Max Price: {1}\n", entry.randomDetails.minPrice, entry.randomDetails.maxPrice),
				string.Format("Very Low Price Chance: {0}, ", entry.randomDetails.veryLowPriceChance),
				string.Format("Very Low Price Min: {0}, Very Low Price Max: {1}\n\n", entry.randomDetails.veryLowPriceMin, entry.randomDetails.veryLowPriceMax)
			});
			text += " ";
		}
		Debug.Log(text);
	}

	// Token: 0x04001FE5 RID: 8165
	public Era[] AllowedEras;

	// Token: 0x04001FE6 RID: 8166
	public global::NPCVendingOrder.Entry[] orders;

	// Token: 0x0200038A RID: 906
	[Serializable]
	public class Entry
	{
		// Token: 0x04001FE7 RID: 8167
		public global::ItemDefinition sellItem;

		// Token: 0x04001FE8 RID: 8168
		public int sellItemAmount;

		// Token: 0x04001FE9 RID: 8169
		public bool sellItemAsBP;

		// Token: 0x04001FEA RID: 8170
		public global::ItemDefinition currencyItem;

		// Token: 0x04001FEB RID: 8171
		public int currencyAmount;

		// Token: 0x04001FEC RID: 8172
		public bool currencyAsBP;

		// Token: 0x04001FED RID: 8173
		public int initialStock = -1;

		// Token: 0x04001FEE RID: 8174
		public int refillAmount = 1;

		// Token: 0x04001FEF RID: 8175
		public float refillDelay = 10f;

		// Token: 0x04001FF0 RID: 8176
		public global::NPCVendingOrder.EntryRandom randomDetails;
	}

	// Token: 0x0200038B RID: 907
	[Serializable]
	public struct EntryRandom
	{
		// Token: 0x0600355C RID: 13660 RVA: 0x00153278 File Offset: 0x00151478
		public int GetRandomPrice()
		{
			int num;
			if (UnityEngine.Random.value < this.veryLowPriceChance)
			{
				num = UnityEngine.Random.Range(this.veryLowPriceMin, this.veryLowPriceMax + 1);
			}
			else
			{
				num = UnityEngine.Random.Range(this.minPrice, this.maxPrice + 1);
			}
			return Mathf.RoundToInt(((float)num + 2.5f) / 5f) * 5;
		}

		// Token: 0x04001FF1 RID: 8177
		public bool useRandom;

		// Token: 0x04001FF2 RID: 8178
		[Tooltip("The higher this number, the more likely this will be chosen")]
		[Range(0f, 1f)]
		public float weight;

		// Token: 0x04001FF3 RID: 8179
		[Tooltip("Minimum price for the currency item")]
		public int minPrice;

		// Token: 0x04001FF4 RID: 8180
		[Tooltip("Maximum price for the currency item")]
		public int maxPrice;

		// Token: 0x04001FF5 RID: 8181
		[Range(0f, 1f)]
		[Tooltip("Chance for a very low price to occur (0 to 1)")]
		public float veryLowPriceChance;

		// Token: 0x04001FF6 RID: 8182
		[Tooltip("Minimum very low price")]
		public int veryLowPriceMin;

		// Token: 0x04001FF7 RID: 8183
		[Tooltip("Maximum very low price")]
		public int veryLowPriceMax;
	}
}
