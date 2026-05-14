using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch.Rust;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x0200080A RID: 2058
public class ResourceDispenser : global::EntityComponent<global::BaseEntity>, IServerComponent
{
	// Token: 0x0600481C RID: 18460 RVA: 0x001A8FA0 File Offset: 0x001A71A0
	public void Start()
	{
		this.Initialize();
	}

	// Token: 0x0600481D RID: 18461 RVA: 0x001A8FA8 File Offset: 0x001A71A8
	public void Initialize()
	{
		this.CacheResourceTypeItems();
		this.UpdateFraction();
		this.UpdateRemainingCategories();
		this.CountAllItems();
	}

	// Token: 0x0600481E RID: 18462 RVA: 0x001A8FC4 File Offset: 0x001A71C4
	private void CacheResourceTypeItems()
	{
		if (global::ResourceDispenser.cachedResourceItemTypes == null)
		{
			global::ResourceDispenser.cachedResourceItemTypes = new Dictionary<global::ResourceDispenser.GatherType, HashSet<int>>();
			HashSet<int> hashSet = new HashSet<int>();
			hashSet.Add(global::ItemManager.FindItemDefinition("wood").itemid);
			global::ResourceDispenser.cachedResourceItemTypes.Add(global::ResourceDispenser.GatherType.Tree, hashSet);
			HashSet<int> hashSet2 = new HashSet<int>();
			hashSet2.Add(global::ItemManager.FindItemDefinition("stones").itemid);
			hashSet2.Add(global::ItemManager.FindItemDefinition("sulfur.ore").itemid);
			hashSet2.Add(global::ItemManager.FindItemDefinition("metal.ore").itemid);
			hashSet2.Add(global::ItemManager.FindItemDefinition("hq.metal.ore").itemid);
			global::ResourceDispenser.cachedResourceItemTypes.Add(global::ResourceDispenser.GatherType.Ore, hashSet2);
		}
	}

	// Token: 0x0600481F RID: 18463 RVA: 0x001A9078 File Offset: 0x001A7278
	public void DoGather(global::HitInfo info, global::BaseCorpse corpse = null)
	{
		if (!base.baseEntity.isServer)
		{
			return;
		}
		if (!info.CanGather || info.DidGather)
		{
			return;
		}
		if (this.gatherType == global::ResourceDispenser.GatherType.UNSET)
		{
			Debug.LogWarning("Object :" + base.gameObject.name + ": has unset gathertype!");
			return;
		}
		float num = (info.InitiatorPlayer != null && info.InitiatorPlayer.HasPlayerFlag(global::BasePlayer.PlayerFlags.IsInTutorial)) ? 3f : 1f;
		global::BaseMelee baseMelee = (info.Weapon == null) ? null : (info.Weapon as global::BaseMelee);
		float num2;
		float num3;
		if (baseMelee != null)
		{
			global::ResourceDispenser.GatherPropertyEntry gatherInfoFromIndex = baseMelee.GetGatherInfoFromIndex(this.gatherType);
			num2 = gatherInfoFromIndex.gatherDamage * info.gatherScale * num;
			num3 = gatherInfoFromIndex.destroyFraction;
			if (num2 == 0f)
			{
				return;
			}
			baseMelee.SendPunch(new Vector3(UnityEngine.Random.Range(0.5f, 1f), UnityEngine.Random.Range(-0.25f, -0.5f), 0f) * -30f * (gatherInfoFromIndex.conditionLost / 6f), 0.05f);
			baseMelee.LoseCondition(gatherInfoFromIndex.conditionLost);
			if (!baseMelee.IsValid() || baseMelee.IsBroken())
			{
				return;
			}
			info.DidGather = true;
		}
		else
		{
			num2 = info.damageTypes.Total();
			num3 = 0.5f;
		}
		float num4 = this.fractionRemaining;
		this.GiveResources(info.InitiatorPlayer, num2, num3, info.Weapon);
		this.UpdateFraction();
		float damageAmount;
		if (this.fractionRemaining <= 0f)
		{
			damageAmount = base.baseEntity.MaxHealth();
			if (info.DidGather && num3 < this.maxDestroyFractionForFinishBonus)
			{
				this.AssignFinishBonus(info.InitiatorPlayer, 1f - num3, info.Weapon);
			}
			global::HeadDispenser headDispenser;
			if (base.gameObject.TryGetComponent<global::HeadDispenser>(out headDispenser))
			{
				headDispenser.DispenseHead(info, corpse);
			}
		}
		else
		{
			damageAmount = (num4 - this.fractionRemaining) * base.baseEntity.MaxHealth();
		}
		global::HitInfo hitInfo = new global::HitInfo(info.Initiator, base.baseEntity, Rust.DamageType.Generic, damageAmount, base.transform.position);
		hitInfo.gatherScale = 0f;
		hitInfo.PointStart = info.PointStart;
		hitInfo.PointEnd = info.PointEnd;
		hitInfo.WeaponPrefab = info.WeaponPrefab;
		hitInfo.Weapon = info.Weapon;
		base.baseEntity.OnAttacked(hitInfo);
	}

	// Token: 0x06004820 RID: 18464 RVA: 0x001A92F4 File Offset: 0x001A74F4
	public void AssignFinishBonus(global::BasePlayer player, float fraction, global::AttackEntity weapon)
	{
		if (this.forceFullFinishBonus)
		{
			fraction = 1f;
		}
		base.SendMessage("FinishBonusAssigned", SendMessageOptions.DontRequireReceiver);
		if (fraction <= 0f)
		{
			return;
		}
		if (this.finishBonus != null)
		{
			foreach (global::ItemAmount itemAmount in this.finishBonus)
			{
				int num = Mathf.CeilToInt((float)((int)itemAmount.amount) * Mathf.Clamp01(fraction));
				int num2 = this.CalculateGatherBonus(player, itemAmount, (float)num);
				global::Item item = global::ItemManager.Create(itemAmount.itemDef, num + num2, 0UL, true);
				if (item != null)
				{
					object obj = Interface.CallHook("OnDispenserBonus", this, player, item);
					if (obj is global::Item)
					{
						item = (global::Item)obj;
					}
					this.ApplyItemOwnership(player, item);
					Facepunch.Rust.Analytics.Azure.OnGatherItem(item.info.shortname, item.amount, base.baseEntity, player, weapon);
					Interface.CallHook("OnDispenserBonusReceived", this, player, item);
					while (item.amount > item.MaxStackable())
					{
						global::Item item2 = item.SplitItem(item.MaxStackable());
						player.GiveItem(item2, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
					}
					player.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
				}
			}
		}
	}

	// Token: 0x06004821 RID: 18465 RVA: 0x001A9440 File Offset: 0x001A7640
	public void OnResourceDispenserAttacked(global::HitInfo info)
	{
		this.DoGather(info, null);
	}

	// Token: 0x06004822 RID: 18466 RVA: 0x001A944C File Offset: 0x001A764C
	private void GiveResources(global::BasePlayer entity, float gatherDamage, float destroyFraction, global::AttackEntity attackWeapon)
	{
		if (!entity.IsValid())
		{
			return;
		}
		if (gatherDamage <= 0f)
		{
			return;
		}
		global::ItemAmount itemAmount = null;
		int i = this.containedItems.Count;
		int num = UnityEngine.Random.Range(0, this.containedItems.Count);
		while (i > 0)
		{
			if (num >= this.containedItems.Count)
			{
				num = 0;
			}
			if (this.containedItems[num].amount > 0f)
			{
				itemAmount = this.containedItems[num];
				break;
			}
			num++;
			i--;
		}
		if (itemAmount == null)
		{
			return;
		}
		this.GiveResourceFromItem(entity, itemAmount, gatherDamage, destroyFraction, attackWeapon);
		this.UpdateVars();
		if (entity)
		{
			Debug.Assert(attackWeapon.GetItem() != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " has no Item");
			Debug.Assert(attackWeapon.ownerItemUID.IsValid, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " ownerItemUID is 0");
			Debug.Assert(attackWeapon.GetParentEntity() != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " GetParentEntity is null");
			Debug.Assert(attackWeapon.GetParentEntity().IsValid(), "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " GetParentEntity is not valid");
			Debug.Assert(attackWeapon.GetParentEntity().ToPlayer() != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " GetParentEntity is not a player");
			Debug.Assert(!attackWeapon.GetParentEntity().ToPlayer().IsDead(), "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " GetParentEntity is not valid");
			global::BasePlayer ownerPlayer = attackWeapon.GetOwnerPlayer();
			Debug.Assert(ownerPlayer != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " ownerPlayer is null");
			Debug.Assert(ownerPlayer == entity, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " ownerPlayer is not player");
			if (ownerPlayer != null)
			{
				Debug.Assert(ownerPlayer.inventory != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " ownerPlayer inventory is null");
				Debug.Assert(ownerPlayer.inventory.FindItemByUID(attackWeapon.ownerItemUID) != null, "Attack Weapon " + ((attackWeapon != null) ? attackWeapon.ToString() : null) + " FindItemByUID is null");
			}
		}
	}

	// Token: 0x06004823 RID: 18467 RVA: 0x001A96DC File Offset: 0x001A78DC
	public void DestroyFraction(float fraction)
	{
		foreach (global::ItemAmount itemAmount in this.containedItems)
		{
			if (itemAmount.amount > 0f)
			{
				itemAmount.amount -= fraction / this.categoriesRemaining;
			}
		}
		this.UpdateVars();
	}

	// Token: 0x06004824 RID: 18468 RVA: 0x001A9750 File Offset: 0x001A7950
	private void GiveResourceFromItem(global::BasePlayer entity, global::ItemAmount itemAmt, float gatherDamage, float destroyFraction, global::AttackEntity attackWeapon)
	{
		if (itemAmt.amount == 0f)
		{
			return;
		}
		float num = Mathf.Min(gatherDamage, base.baseEntity.Health()) / base.baseEntity.MaxHealth();
		float num2 = itemAmt.startAmount / this.startingItemCounts;
		float num3 = Mathf.Clamp(itemAmt.startAmount * num / num2, 0f, itemAmt.amount);
		num3 = Mathf.Round(num3);
		float num4 = num3 * destroyFraction * 2f;
		if (itemAmt.amount <= num3 + num4)
		{
			float num5 = (num3 + num4) / itemAmt.amount;
			num3 /= num5;
			num4 /= num5;
		}
		itemAmt.amount -= Mathf.Floor(num3);
		itemAmt.amount -= Mathf.Floor(num4);
		if (num3 < 1f)
		{
			num3 = ((UnityEngine.Random.Range(0f, 1f) <= num3) ? 1f : 0f);
			itemAmt.amount = 0f;
		}
		if (itemAmt.amount < 0f)
		{
			itemAmt.amount = 0f;
		}
		if (num3 >= 1f)
		{
			int num6 = this.CalculateGatherBonus(entity, itemAmt, num3);
			int iAmount = Mathf.FloorToInt(num3) + num6;
			global::Item item = global::ItemManager.CreateByItemID(itemAmt.itemid, iAmount, 0UL);
			if (Interface.CallHook("OnDispenserGather", this, entity, item) != null)
			{
				return;
			}
			if (item == null)
			{
				return;
			}
			this.ApplyItemOwnership(entity, item);
			this.OverrideOwnership(item, attackWeapon);
			Facepunch.Rust.Analytics.Azure.OnGatherItem(item.info.shortname, item.amount, base.baseEntity, entity, attackWeapon);
			Interface.CallHook("OnDispenserGathered", this, entity, item);
			while (item.amount > item.MaxStackable())
			{
				global::Item item2 = item.SplitItem(item.MaxStackable());
				entity.GiveItem(item2, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
			}
			entity.GiveItem(item, global::BaseEntity.GiveItemReason.ResourceHarvested, global::GiveItemOptions.BackpackOverflow);
		}
	}

	// Token: 0x06004825 RID: 18469 RVA: 0x001A9918 File Offset: 0x001A7B18
	private void ApplyItemOwnership(global::BasePlayer player, global::Item item)
	{
		if (this.OwnershipPhrase != null && !string.IsNullOrEmpty(this.OwnershipPhrase.token))
		{
			item.SetItemOwnership(player, this.OwnershipPhrase.token);
			return;
		}
		item.SetItemOwnership(player, global::ItemOwnershipPhrases.GatheredPhrase);
	}

	// Token: 0x06004826 RID: 18470 RVA: 0x001A9958 File Offset: 0x001A7B58
	private int CalculateGatherBonus(global::BaseEntity entity, global::ItemAmount item, float amountToGive)
	{
		if (entity == null)
		{
			return 0;
		}
		global::BasePlayer basePlayer = entity.ToPlayer();
		if (basePlayer == null)
		{
			return 0;
		}
		if (basePlayer.modifiers == null)
		{
			return 0;
		}
		amountToGive = (float)Mathf.FloorToInt(amountToGive);
		float num = 1f;
		global::Modifier.ModifierType type;
		switch (this.gatherType)
		{
		case global::ResourceDispenser.GatherType.Tree:
			type = global::Modifier.ModifierType.Wood_Yield;
			break;
		case global::ResourceDispenser.GatherType.Ore:
			type = global::Modifier.ModifierType.Ore_Yield;
			break;
		case global::ResourceDispenser.GatherType.Flesh:
			type = global::Modifier.ModifierType.Harvesting;
			break;
		default:
			return 0;
		}
		if (!this.IsProducedItemOfGatherType(item))
		{
			return 0;
		}
		num += basePlayer.modifiers.GetValue(type, 0f);
		float num2 = basePlayer.modifiers.GetVariableValue(type, 0f);
		float num3 = (num > 1f) ? Mathf.Max(amountToGive * num - amountToGive, 0f) : 0f;
		num2 += num3;
		int num4 = 0;
		if (num2 >= 1f)
		{
			num4 = (int)num2;
			num2 -= (float)num4;
		}
		basePlayer.modifiers.SetVariableValue(type, num2);
		return num4;
	}

	// Token: 0x06004827 RID: 18471 RVA: 0x001A9A48 File Offset: 0x001A7C48
	private bool IsProducedItemOfGatherType(global::ItemAmount item)
	{
		if (this.gatherType == global::ResourceDispenser.GatherType.Tree)
		{
			return global::ResourceDispenser.cachedResourceItemTypes[global::ResourceDispenser.GatherType.Tree].Contains(item.itemid);
		}
		if (this.gatherType == global::ResourceDispenser.GatherType.Ore)
		{
			return global::ResourceDispenser.cachedResourceItemTypes[global::ResourceDispenser.GatherType.Ore].Contains(item.itemid);
		}
		return this.gatherType == global::ResourceDispenser.GatherType.Flesh && item.startAmount > 1f;
	}

	// Token: 0x06004828 RID: 18472 RVA: 0x001A9AAC File Offset: 0x001A7CAC
	public virtual bool OverrideOwnership(global::Item item, global::AttackEntity weapon)
	{
		return false;
	}

	// Token: 0x06004829 RID: 18473 RVA: 0x001A9AB0 File Offset: 0x001A7CB0
	private void UpdateVars()
	{
		this.UpdateFraction();
		this.UpdateRemainingCategories();
	}

	// Token: 0x0600482A RID: 18474 RVA: 0x001A9AC0 File Offset: 0x001A7CC0
	public void UpdateRemainingCategories()
	{
		int num = 0;
		using (List<global::ItemAmount>.Enumerator enumerator = this.containedItems.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.amount > 0f)
				{
					num++;
				}
			}
		}
		this.categoriesRemaining = (float)num;
	}

	// Token: 0x0600482B RID: 18475 RVA: 0x001A9B28 File Offset: 0x001A7D28
	public void CountAllItems()
	{
		this.startingItemCounts = this.containedItems.Sum((global::ItemAmount x) => x.startAmount);
	}

	// Token: 0x0600482C RID: 18476 RVA: 0x001A9B5C File Offset: 0x001A7D5C
	private void UpdateFraction()
	{
		float num = this.containedItems.Sum((global::ItemAmount x) => x.startAmount);
		float num2 = this.containedItems.Sum((global::ItemAmount x) => x.amount);
		if (num == 0f)
		{
			this.fractionRemaining = 0f;
			return;
		}
		this.fractionRemaining = num2 / num;
	}

	// Token: 0x0600482D RID: 18477 RVA: 0x001A9BDC File Offset: 0x001A7DDC
	public bool HasItemToDispense(global::ItemDefinition def)
	{
		if (def == null)
		{
			return false;
		}
		foreach (global::ItemAmount itemAmount in this.containedItems)
		{
			if (itemAmount.itemDef == def && itemAmount.amount > 0f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04003498 RID: 13464
	public Translate.Phrase OwnershipPhrase;

	// Token: 0x04003499 RID: 13465
	public global::ResourceDispenser.GatherType gatherType = global::ResourceDispenser.GatherType.UNSET;

	// Token: 0x0400349A RID: 13466
	public List<global::ItemAmount> containedItems;

	// Token: 0x0400349B RID: 13467
	public float maxDestroyFractionForFinishBonus = 0.2f;

	// Token: 0x0400349C RID: 13468
	public List<global::ItemAmount> finishBonus;

	// Token: 0x0400349D RID: 13469
	public bool forceFullFinishBonus;

	// Token: 0x0400349E RID: 13470
	public float fractionRemaining = 1f;

	// Token: 0x0400349F RID: 13471
	private float categoriesRemaining;

	// Token: 0x040034A0 RID: 13472
	private float startingItemCounts;

	// Token: 0x040034A1 RID: 13473
	private static Dictionary<global::ResourceDispenser.GatherType, HashSet<int>> cachedResourceItemTypes;

	// Token: 0x0200080B RID: 2059
	public enum GatherType
	{
		// Token: 0x040034A3 RID: 13475
		Tree,
		// Token: 0x040034A4 RID: 13476
		Ore,
		// Token: 0x040034A5 RID: 13477
		Flesh,
		// Token: 0x040034A6 RID: 13478
		UNSET,
		// Token: 0x040034A7 RID: 13479
		LAST
	}

	// Token: 0x0200080C RID: 2060
	[Serializable]
	public class GatherPropertyEntry
	{
		// Token: 0x040034A8 RID: 13480
		public float gatherDamage;

		// Token: 0x040034A9 RID: 13481
		public float destroyFraction;

		// Token: 0x040034AA RID: 13482
		public float conditionLost;
	}

	// Token: 0x0200080D RID: 2061
	[Serializable]
	public class GatherProperties
	{
		// Token: 0x06004830 RID: 18480 RVA: 0x001A9C88 File Offset: 0x001A7E88
		public float GetProficiency()
		{
			float num = 0f;
			for (int i = 0; i < 3; i++)
			{
				global::ResourceDispenser.GatherPropertyEntry fromIndex = this.GetFromIndex(i);
				float num2 = fromIndex.gatherDamage * fromIndex.destroyFraction;
				if (num2 > 0f)
				{
					num += fromIndex.gatherDamage / num2;
				}
			}
			return num;
		}

		// Token: 0x06004831 RID: 18481 RVA: 0x001A9CD4 File Offset: 0x001A7ED4
		public bool Any()
		{
			for (int i = 0; i < 3; i++)
			{
				global::ResourceDispenser.GatherPropertyEntry fromIndex = this.GetFromIndex(i);
				if (fromIndex.gatherDamage > 0f || fromIndex.conditionLost > 0f)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004832 RID: 18482 RVA: 0x001A9D14 File Offset: 0x001A7F14
		public global::ResourceDispenser.GatherPropertyEntry GetFromIndex(int index)
		{
			return this.GetFromIndex((global::ResourceDispenser.GatherType)index);
		}

		// Token: 0x06004833 RID: 18483 RVA: 0x001A9D20 File Offset: 0x001A7F20
		public global::ResourceDispenser.GatherPropertyEntry GetFromIndex(global::ResourceDispenser.GatherType index)
		{
			switch (index)
			{
			case global::ResourceDispenser.GatherType.Tree:
				return this.Tree;
			case global::ResourceDispenser.GatherType.Ore:
				return this.Ore;
			case global::ResourceDispenser.GatherType.Flesh:
				return this.Flesh;
			default:
				return null;
			}
		}

		// Token: 0x040034AB RID: 13483
		public global::ResourceDispenser.GatherPropertyEntry Tree;

		// Token: 0x040034AC RID: 13484
		public global::ResourceDispenser.GatherPropertyEntry Ore;

		// Token: 0x040034AD RID: 13485
		public global::ResourceDispenser.GatherPropertyEntry Flesh;

		// Token: 0x040034AE RID: 13486
		public bool ProduceHeadItem;
	}
}
