using System;
using Rust;
using UnityEngine;

// Token: 0x02000C68 RID: 3176
public class ItemModWearable : global::ItemMod
{
	// Token: 0x1700072C RID: 1836
	// (get) Token: 0x06005C19 RID: 23577 RVA: 0x00209A38 File Offset: 0x00207C38
	public global::Wearable targetWearable
	{
		get
		{
			if (this.entityPrefab.isValid)
			{
				return this.entityPrefab.Get().GetComponent<global::Wearable>();
			}
			return null;
		}
	}

	// Token: 0x06005C1A RID: 23578 RVA: 0x00209A5C File Offset: 0x00207C5C
	private void DoPrepare()
	{
		if (!this.entityPrefab.isValid)
		{
			string str = "ItemModWearable: entityPrefab is null! ";
			GameObject gameObject = base.gameObject;
			Debug.LogWarning(str + ((gameObject != null) ? gameObject.ToString() : null), base.gameObject);
		}
		if (this.entityPrefab.isValid && this.targetWearable == null)
		{
			string str2 = "ItemModWearable: entityPrefab doesn't have a Wearable component! ";
			GameObject gameObject2 = base.gameObject;
			Debug.LogWarning(str2 + ((gameObject2 != null) ? gameObject2.ToString() : null), this.entityPrefab.Get());
		}
	}

	// Token: 0x06005C1B RID: 23579 RVA: 0x00209AE4 File Offset: 0x00207CE4
	public override void ModInit()
	{
		if (string.IsNullOrEmpty(this.entityPrefab.resourcePath))
		{
			Debug.LogWarning(((this != null) ? this.ToString() : null) + " - entityPrefab is null or something.. - " + this.entityPrefab.guid);
		}
	}

	// Token: 0x06005C1C RID: 23580 RVA: 0x00209B20 File Offset: 0x00207D20
	public bool ProtectsArea(global::HitArea area)
	{
		return !(this.armorProperties == null) && this.armorProperties.Contains(area);
	}

	// Token: 0x06005C1D RID: 23581 RVA: 0x00209B40 File Offset: 0x00207D40
	public bool ProtectsWholeBody()
	{
		bool flag = this.ProtectsArea(global::HitArea.Head);
		bool flag2 = this.ProtectsArea(global::HitArea.Chest);
		bool flag3 = this.ProtectsArea(global::HitArea.Leg);
		return flag && flag2 && flag3;
	}

	// Token: 0x06005C1E RID: 23582 RVA: 0x00209B6C File Offset: 0x00207D6C
	public bool HasProtections()
	{
		return this.protectionProperties != null;
	}

	// Token: 0x06005C1F RID: 23583 RVA: 0x00209B7C File Offset: 0x00207D7C
	public float GetProtection(global::Item item, Rust.DamageType damageType)
	{
		if (this.protectionProperties == null)
		{
			return 0f;
		}
		float num = this.protectionProperties.Get(damageType);
		float num2 = 0f;
		global::ItemModContainerArmorSlot itemModContainerArmorSlot;
		if (base.TryGetComponent<global::ItemModContainerArmorSlot>(out itemModContainerArmorSlot))
		{
			num2 = itemModContainerArmorSlot.GetProtection(item, damageType);
		}
		return (num + num2) * this.ConditionProtectionScale(item);
	}

	// Token: 0x06005C20 RID: 23584 RVA: 0x00209BCC File Offset: 0x00207DCC
	public float ConditionProtectionScale(global::Item item)
	{
		if (!item.isBroken)
		{
			return 1f;
		}
		return 0.25f;
	}

	// Token: 0x06005C21 RID: 23585 RVA: 0x00209BE4 File Offset: 0x00207DE4
	public void CollectProtection(global::Item item, global::ProtectionProperties protection)
	{
		if (this.protectionProperties != null)
		{
			protection.Add(this.protectionProperties, this.ConditionProtectionScale(item));
		}
		global::ItemModContainerArmorSlot itemModContainerArmorSlot;
		if (base.TryGetComponent<global::ItemModContainerArmorSlot>(out itemModContainerArmorSlot))
		{
			itemModContainerArmorSlot.CollectProtection(item, protection);
		}
	}

	// Token: 0x06005C22 RID: 23586 RVA: 0x00209C24 File Offset: 0x00207E24
	private bool IsHeadgear()
	{
		global::Wearable component = this.entityPrefab.Get().GetComponent<global::Wearable>();
		return component != null && (component.occupationOver & (global::Wearable.OccupationSlots.HeadTop | global::Wearable.OccupationSlots.Face | global::Wearable.OccupationSlots.HeadBack)) != (global::Wearable.OccupationSlots)0;
	}

	// Token: 0x06005C23 RID: 23587 RVA: 0x00209C58 File Offset: 0x00207E58
	public bool IsFootwear()
	{
		global::Wearable component = this.entityPrefab.Get().GetComponent<global::Wearable>();
		return component != null && (component.occupationOver & (global::Wearable.OccupationSlots.LeftFoot | global::Wearable.OccupationSlots.RightFoot)) != (global::Wearable.OccupationSlots)0;
	}

	// Token: 0x06005C24 RID: 23588 RVA: 0x00209C90 File Offset: 0x00207E90
	public override void OnAttacked(global::Item item, global::HitInfo info)
	{
		if (!item.hasCondition)
		{
			return;
		}
		float num = 0f;
		for (int i = 0; i < 28; i++)
		{
			Rust.DamageType damageType = (Rust.DamageType)i;
			if (info.damageTypes.Has(damageType))
			{
				num += Mathf.Clamp(info.damageTypes.types[i] * this.GetProtection(item, damageType), 0f, item.condition);
				if (num >= item.condition)
				{
					break;
				}
			}
		}
		item.LoseCondition(num);
		if (item != null && item.isBroken && item.GetOwnerPlayer() && this.IsHeadgear() && info.damageTypes.Total() >= item.GetOwnerPlayer().health)
		{
			item.Drop(item.GetOwnerPlayer().transform.position + new Vector3(0f, 1.8f, 0f), item.GetOwnerPlayer().GetInheritedDropVelocity() + Vector3.up * 3f, default(Quaternion)).SetAngularVelocity(UnityEngine.Random.rotation.eulerAngles * 5f);
		}
	}

	// Token: 0x06005C25 RID: 23589 RVA: 0x00209DBC File Offset: 0x00207FBC
	public bool CanExistWith(global::ItemModWearable wearable)
	{
		if (wearable == null)
		{
			return true;
		}
		global::Wearable targetWearable = this.targetWearable;
		global::Wearable targetWearable2 = wearable.targetWearable;
		return (targetWearable.occupationOver & targetWearable2.occupationOver) == (global::Wearable.OccupationSlots)0 && (targetWearable.occupationUnder & targetWearable2.occupationUnder) == (global::Wearable.OccupationSlots)0;
	}

	// Token: 0x04004A5E RID: 19038
	public global::GameObjectRef entityPrefab = new global::GameObjectRef();

	// Token: 0x04004A5F RID: 19039
	public global::GameObjectRef entityPrefabFemale = new global::GameObjectRef();

	// Token: 0x04004A60 RID: 19040
	public global::ProtectionProperties protectionProperties;

	// Token: 0x04004A61 RID: 19041
	public global::ArmorProperties armorProperties;

	// Token: 0x04004A62 RID: 19042
	public global::ClothingMovementProperties movementProperties;

	// Token: 0x04004A63 RID: 19043
	public global::UIBlackoutOverlay.blackoutType occlusionType = global::UIBlackoutOverlay.blackoutType.NONE;

	// Token: 0x04004A64 RID: 19044
	public bool blocksAiming;

	// Token: 0x04004A65 RID: 19045
	public bool emissive;

	// Token: 0x04004A66 RID: 19046
	public float accuracyBonus;

	// Token: 0x04004A67 RID: 19047
	public bool blocksEquipping;

	// Token: 0x04004A68 RID: 19048
	public float eggVision;

	// Token: 0x04004A69 RID: 19049
	public float weight;

	// Token: 0x04004A6A RID: 19050
	public bool equipOnRightClick = true;

	// Token: 0x04004A6B RID: 19051
	public bool equipOnPickup;

	// Token: 0x04004A6C RID: 19052
	public bool npcOnly;

	// Token: 0x04004A6D RID: 19053
	public global::GameObjectRef breakEffect = new global::GameObjectRef();

	// Token: 0x04004A6E RID: 19054
	public bool preventsMounting;

	// Token: 0x04004A6F RID: 19055
	public bool preventsMap;

	// Token: 0x04004A70 RID: 19056
	public bool blockFromMannequin;

	// Token: 0x04004A71 RID: 19057
	public global::GameObjectRef viewmodelAddition;
}
