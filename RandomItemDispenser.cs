using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000908 RID: 2312
public class RandomItemDispenser : global::PrefabAttribute, IServerComponent
{
	// Token: 0x06004D0A RID: 19722 RVA: 0x001BF6EC File Offset: 0x001BD8EC
	protected override Type GetIndexedType()
	{
		return typeof(global::RandomItemDispenser);
	}

	// Token: 0x06004D0B RID: 19723 RVA: 0x001BF6F8 File Offset: 0x001BD8F8
	public void DistributeItems(global::BasePlayer forPlayer, Vector3 distributorPosition)
	{
		foreach (global::RandomItemDispenser.RandomItemChance randomItemChance in this.Chances)
		{
			if (!(forPlayer != null) || !forPlayer.IsInTutorial || !randomItemChance.IgnoreInTutorial)
			{
				bool flag = this.TryAward(randomItemChance, forPlayer, distributorPosition);
				if (this.OnlyAwardOne && flag)
				{
					break;
				}
			}
		}
	}

	// Token: 0x06004D0C RID: 19724 RVA: 0x001BF750 File Offset: 0x001BD950
	private bool TryAward(global::RandomItemDispenser.RandomItemChance itemChance, global::BasePlayer forPlayer, Vector3 distributorPosition)
	{
		if (Interface.CallHook("OnRandomItemAward", this, itemChance, forPlayer, distributorPosition) != null)
		{
			return false;
		}
		float num = UnityEngine.Random.Range(0f, 1f);
		if (itemChance.Chance >= num)
		{
			global::Item item = global::ItemManager.Create(itemChance.Item, itemChance.Amount, 0UL, true);
			if (item != null)
			{
				item.SetItemOwnership(forPlayer, global::ItemOwnershipPhrases.GatheredPhrase);
				if (forPlayer)
				{
					forPlayer.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.None);
				}
				else
				{
					item.Drop(distributorPosition + Vector3.up * 0.5f, Vector3.up, default(Quaternion));
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x04003A46 RID: 14918
	public global::RandomItemDispenser.RandomItemChance[] Chances;

	// Token: 0x04003A47 RID: 14919
	public bool OnlyAwardOne = true;

	// Token: 0x02000909 RID: 2313
	[Serializable]
	public struct RandomItemChance
	{
		// Token: 0x04003A48 RID: 14920
		public global::ItemDefinition Item;

		// Token: 0x04003A49 RID: 14921
		public int Amount;

		// Token: 0x04003A4A RID: 14922
		[Range(0f, 1f)]
		public float Chance;

		// Token: 0x04003A4B RID: 14923
		public bool IgnoreInTutorial;
	}
}
