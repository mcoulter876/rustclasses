using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x02000C07 RID: 3079
public class ItemDefinition : MonoBehaviour, IEqualityComparer<global::ItemDefinition>
{
	// Token: 0x06005AF4 RID: 23284 RVA: 0x00204F10 File Offset: 0x00203110
	public bool Hidden()
	{
		return this.hidden;
	}

	// Token: 0x17000715 RID: 1813
	// (get) Token: 0x06005AF5 RID: 23285 RVA: 0x00204F18 File Offset: 0x00203118
	public IPlayerItemDefinition[] skins2
	{
		get
		{
			if (this._skins2 != null)
			{
				return this._skins2;
			}
			if (PlatformService.Instance.IsValid && PlatformService.Instance.ItemDefinitions != null)
			{
				string prefabname = base.name;
				this._skins2 = (from x in PlatformService.Instance.ItemDefinitions
				where (x.ItemShortName == this.shortname || x.ItemShortName == prefabname) && x.WorkshopId > 0UL
				select x).ToArray<IPlayerItemDefinition>();
			}
			return this._skins2;
		}
	}

	// Token: 0x06005AF6 RID: 23286 RVA: 0x00204F94 File Offset: 0x00203194
	public void InvalidateWorkshopSkinCache()
	{
		this._skins2 = null;
	}

	// Token: 0x06005AF7 RID: 23287 RVA: 0x00204FA0 File Offset: 0x002031A0
	public bool IsAllowed(EraRestriction targetRestriction)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		return (!(activeGameMode != null) || activeGameMode.IsAllowed(this, targetRestriction)) && this.IsAllowedInEra(targetRestriction);
	}

	// Token: 0x06005AF8 RID: 23288 RVA: 0x00204FD0 File Offset: 0x002031D0
	public bool IsAllowed(EraRestriction targetRestriction, Era serverEra)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		return (!(activeGameMode != null) || activeGameMode.IsAllowed(this, targetRestriction)) && this.IsAllowedInEra(targetRestriction, serverEra);
	}

	// Token: 0x06005AF9 RID: 23289 RVA: 0x00205004 File Offset: 0x00203204
	public bool IsAllowedInEra(EraRestriction targetRestriction)
	{
		return ConVar.Server.Era == Era.None || this.IsAllowedInEra(targetRestriction, ConVar.Server.Era);
	}

	// Token: 0x06005AFA RID: 23290 RVA: 0x0020501C File Offset: 0x0020321C
	private bool IsAllowedInEra(EraRestriction targetRestriction, Era serverEra)
	{
		if (serverEra == Era.None)
		{
			return true;
		}
		if (this.isRedirectOf != null)
		{
			return this.isRedirectOf.IsAllowedInEra(targetRestriction);
		}
		Era era = this.era;
		return era == Era.None || era == Era.Any || (this.era <= serverEra && (targetRestriction == EraRestriction.Default || this.eraRestrictions == EraRestriction.Default || (this.eraRestrictions & targetRestriction) == this.eraRestrictions));
	}

	// Token: 0x06005AFB RID: 23291 RVA: 0x00205088 File Offset: 0x00203288
	public static ulong FindSkin(int itemID, int skinID)
	{
		global::ItemDefinition itemDefinition = global::ItemManager.FindItemDefinition(itemID);
		if (itemDefinition == null)
		{
			return 0UL;
		}
		IPlayerItemDefinition itemDefinition2 = PlatformService.Instance.GetItemDefinition(skinID);
		if (itemDefinition2 != null)
		{
			ulong workshopDownload = itemDefinition2.WorkshopDownload;
			if (workshopDownload != 0UL)
			{
				string itemShortName = itemDefinition2.ItemShortName;
				if (itemShortName == itemDefinition.shortname || itemShortName == itemDefinition.name)
				{
					return workshopDownload;
				}
			}
		}
		for (int i = 0; i < itemDefinition.skins.Length; i++)
		{
			if (itemDefinition.skins[i].id == skinID)
			{
				return (ulong)((long)skinID);
			}
		}
		return 0UL;
	}

	// Token: 0x06005AFC RID: 23292 RVA: 0x00205118 File Offset: 0x00203318
	public float GetWorldModelMass()
	{
		if (this._worldModelMass != 0f)
		{
			return this._worldModelMass;
		}
		global::GameObjectRef gameObjectRef = this.worldModelPrefab;
		GameObject gameObject = (gameObjectRef != null) ? gameObjectRef.Get() : null;
		if (gameObject != null)
		{
			global::WorldModel component = gameObject.GetComponent<global::WorldModel>();
			if (component != null && component.mass != 0f)
			{
				this._worldModelMass = component.mass;
				return this._worldModelMass;
			}
		}
		this._worldModelMass = 1f;
		return this._worldModelMass;
	}

	// Token: 0x17000716 RID: 1814
	// (get) Token: 0x06005AFD RID: 23293 RVA: 0x00205198 File Offset: 0x00203398
	public global::ItemBlueprint Blueprint
	{
		get
		{
			if (this._blueprint == null)
			{
				this._blueprint = base.GetComponent<global::ItemBlueprint>();
			}
			return this._blueprint;
		}
	}

	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06005AFE RID: 23294 RVA: 0x002051B4 File Offset: 0x002033B4
	public int craftingStackable
	{
		get
		{
			return Mathf.Max(10, this.stackable);
		}
	}

	// Token: 0x06005AFF RID: 23295 RVA: 0x002051C4 File Offset: 0x002033C4
	public bool HasFlag(global::ItemDefinition.Flag f)
	{
		return (this.flags & f) == f;
	}

	// Token: 0x06005B00 RID: 23296 RVA: 0x002051D4 File Offset: 0x002033D4
	public void Initialize(List<global::ItemDefinition> itemList)
	{
		if (this.itemMods != null)
		{
			Debug.LogError("Item Definition Initializing twice: " + base.name);
		}
		this.skins = global::ItemSkinDirectory.ForItem(this);
		this.itemMods = base.GetComponentsInChildren<global::ItemMod>(true);
		global::ItemMod[] array = this.itemMods;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ModInit();
		}
		this.Children = (from x in itemList
		where x.Parent == this
		select x).ToArray<global::ItemDefinition>();
		this.ItemModWearable = base.GetComponent<global::ItemModWearable>();
		this.ItemModBurnable = base.GetComponent<global::ItemModBurnable>();
		this.ItemModCookable = base.GetComponent<global::ItemModCookable>();
		this.isHoldable = (base.GetComponent<global::ItemModEntity>() != null);
		this.isUsable = (base.GetComponent<global::ItemModEntity>() != null || base.GetComponent<global::ItemModConsume>() != null);
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x06005B01 RID: 23297 RVA: 0x002052AC File Offset: 0x002034AC
	public bool isWearable
	{
		get
		{
			return this.ItemModWearable != null;
		}
	}

	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x06005B02 RID: 23298 RVA: 0x002052BC File Offset: 0x002034BC
	// (set) Token: 0x06005B03 RID: 23299 RVA: 0x002052C4 File Offset: 0x002034C4
	public global::ItemModWearable ItemModWearable { get; set; }

	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x06005B04 RID: 23300 RVA: 0x002052D0 File Offset: 0x002034D0
	// (set) Token: 0x06005B05 RID: 23301 RVA: 0x002052D8 File Offset: 0x002034D8
	public global::ItemModBurnable ItemModBurnable { get; set; }

	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x06005B06 RID: 23302 RVA: 0x002052E4 File Offset: 0x002034E4
	// (set) Token: 0x06005B07 RID: 23303 RVA: 0x002052EC File Offset: 0x002034EC
	public global::ItemModCookable ItemModCookable { get; set; }

	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x06005B08 RID: 23304 RVA: 0x002052F8 File Offset: 0x002034F8
	// (set) Token: 0x06005B09 RID: 23305 RVA: 0x00205300 File Offset: 0x00203500
	public bool isHoldable { get; private set; }

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x06005B0A RID: 23306 RVA: 0x0020530C File Offset: 0x0020350C
	// (set) Token: 0x06005B0B RID: 23307 RVA: 0x00205314 File Offset: 0x00203514
	public bool isUsable { get; private set; }

	// Token: 0x1700071E RID: 1822
	// (get) Token: 0x06005B0C RID: 23308 RVA: 0x00205320 File Offset: 0x00203520
	public bool HasSkins
	{
		get
		{
			return (this.skins2 != null && this.skins2.Length != 0) || (this.skins != null && this.skins.Length != 0);
		}
	}

	// Token: 0x1700071F RID: 1823
	// (get) Token: 0x06005B0D RID: 23309 RVA: 0x0020534C File Offset: 0x0020354C
	// (set) Token: 0x06005B0E RID: 23310 RVA: 0x00205354 File Offset: 0x00203554
	public bool CraftableWithSkin { get; private set; }

	// Token: 0x06005B0F RID: 23311 RVA: 0x00205360 File Offset: 0x00203560
	public global::GameObjectRef GetWorldModel(int amount)
	{
		if (this.worldModelOverrides == null || this.worldModelOverrides.Length == 0)
		{
			return this.worldModelPrefab;
		}
		for (int i = this.worldModelOverrides.Length - 1; i >= 0; i--)
		{
			if (amount >= this.worldModelOverrides[i].minStackSize)
			{
				return this.worldModelOverrides[i].worldModel;
			}
		}
		return this.worldModelPrefab;
	}

	// Token: 0x06005B10 RID: 23312 RVA: 0x002053C8 File Offset: 0x002035C8
	public int GetWorldModelIndex(int amount)
	{
		if (this.worldModelOverrides == null || this.worldModelOverrides.Length == 0)
		{
			return -1;
		}
		for (int i = this.worldModelOverrides.Length - 1; i >= 0; i--)
		{
			if (amount >= this.worldModelOverrides[i].minStackSize)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06005B11 RID: 23313 RVA: 0x00205414 File Offset: 0x00203614
	public bool SupportsItemOwnership()
	{
		return this.stackable == 1 || (this.supportsStackableOwnership && ConVar.Inventory.stackable_item_ownership);
	}

	// Token: 0x06005B12 RID: 23314 RVA: 0x00205430 File Offset: 0x00203630
	public bool Equals(global::ItemDefinition x, global::ItemDefinition y)
	{
		return x != null && y != null && x.itemid == y.itemid;
	}

	// Token: 0x06005B13 RID: 23315 RVA: 0x0020544C File Offset: 0x0020364C
	public int GetHashCode(global::ItemDefinition obj)
	{
		return obj.itemid;
	}

	// Token: 0x040048B9 RID: 18617
	[ReadOnly]
	[Header("Item")]
	public int itemid;

	// Token: 0x040048BA RID: 18618
	[Tooltip("The shortname should be unique. A hash will be generated from it to identify the item type. If this name changes at any point it will make all saves incompatible")]
	public string shortname;

	// Token: 0x040048BB RID: 18619
	public Era era;

	// Token: 0x040048BC RID: 18620
	public EraRestriction eraRestrictions;

	// Token: 0x040048BD RID: 18621
	public global::ItemDefinition.LootDistributionModifierType lootDistributionType;

	// Token: 0x040048BE RID: 18622
	[Header("Appearance")]
	public Translate.Phrase displayName;

	// Token: 0x040048BF RID: 18623
	public Translate.Phrase displayDescription;

	// Token: 0x040048C0 RID: 18624
	public Sprite iconSprite;

	// Token: 0x040048C1 RID: 18625
	public global::ItemCategory category;

	// Token: 0x040048C2 RID: 18626
	public global::ItemSelectionPanel selectionPanel;

	// Token: 0x040048C3 RID: 18627
	[Header("Appearance - Vehicle Item")]
	public bool vehicleItem;

	// Token: 0x040048C4 RID: 18628
	public global::VehicleCategory vehicleCategory = global::VehicleCategory.Misc;

	// Token: 0x040048C5 RID: 18629
	[Header("Containment")]
	public int maxDraggable;

	// Token: 0x040048C6 RID: 18630
	public global::ItemContainer.ContentsType itemType = global::ItemContainer.ContentsType.Generic;

	// Token: 0x040048C7 RID: 18631
	public global::ItemDefinition.AmountType amountType;

	// Token: 0x040048C8 RID: 18632
	[InspectorFlags]
	public global::ItemSlot occupySlots = global::ItemSlot.None;

	// Token: 0x040048C9 RID: 18633
	public int stackable;

	// Token: 0x040048CA RID: 18634
	public int volume;

	// Token: 0x040048CB RID: 18635
	public float baseRadioactivity;

	// Token: 0x040048CC RID: 18636
	public bool quickDespawn;

	// Token: 0x040048CD RID: 18637
	public bool blockStealingInSafeZone;

	// Token: 0x040048CE RID: 18638
	[Tooltip("Should this item be blocked from being burried and found by other players? Off by default to allow most items.")]
	public bool allowBurying;

	// Token: 0x040048CF RID: 18639
	public global::BasePlayer.TutorialItemAllowance tutorialAllowance;

	// Token: 0x040048D0 RID: 18640
	[Tooltip("If true, this item will support item ownership even if it's stacksize is >1")]
	public bool supportsStackableOwnership;

	// Token: 0x040048D1 RID: 18641
	[Tooltip("How rare this item is and how much it costs to research")]
	[Header("Spawn Tables")]
	public Rarity rarity;

	// Token: 0x040048D2 RID: 18642
	public Rarity despawnRarity;

	// Token: 0x040048D3 RID: 18643
	public bool spawnAsBlueprint;

	// Token: 0x040048D4 RID: 18644
	[Header("Sounds")]
	public global::SoundDefinition inventoryGrabSound;

	// Token: 0x040048D5 RID: 18645
	public global::SoundDefinition inventoryDropSound;

	// Token: 0x040048D6 RID: 18646
	public global::SoundDefinition physImpactSoundDef;

	// Token: 0x040048D7 RID: 18647
	public global::ItemDefinition.Condition condition;

	// Token: 0x040048D8 RID: 18648
	[Header("Misc")]
	public bool hidden;

	// Token: 0x040048D9 RID: 18649
	[InspectorFlags]
	public global::ItemDefinition.Flag flags;

	// Token: 0x040048DA RID: 18650
	public bool hideSelectedPanel;

	// Token: 0x040048DB RID: 18651
	[Tooltip("User can craft this item on any server if they have this steam item")]
	public global::SteamInventoryItem steamItem;

	// Token: 0x040048DC RID: 18652
	[Tooltip("User can craft this item if they have this DLC purchased")]
	public global::SteamDLCItem steamDlc;

	// Token: 0x040048DD RID: 18653
	[Tooltip("Can only craft this item if the parent is craftable (tech tree)")]
	public global::ItemDefinition Parent;

	// Token: 0x040048DE RID: 18654
	[Header("World Model")]
	public global::GameObjectRef worldModelPrefab;

	// Token: 0x040048DF RID: 18655
	public global::ItemDefinition.OverrideWorldModel[] worldModelOverrides;

	// Token: 0x040048E0 RID: 18656
	public bool treatAsComponentForRepairs;

	// Token: 0x040048E1 RID: 18657
	public bool AlignWorldModelOnDrop;

	// Token: 0x040048E2 RID: 18658
	public Vector3 WorldModelDropOffset;

	// Token: 0x040048E3 RID: 18659
	public bool AdjustCenterOfMassOnDrop;

	// Token: 0x040048E4 RID: 18660
	public Vector3 DropCenterOfMass;

	// Token: 0x040048E5 RID: 18661
	public global::ItemDefinition isRedirectOf;

	// Token: 0x040048E6 RID: 18662
	public global::ItemDefinition.RedirectVendingBehaviour redirectVendingBehaviour;

	// Token: 0x040048E7 RID: 18663
	[NonSerialized]
	public global::ItemMod[] itemMods;

	// Token: 0x040048E8 RID: 18664
	public global::BaseEntity.TraitFlag Traits;

	// Token: 0x040048E9 RID: 18665
	[NonSerialized]
	public global::ItemSkinDirectory.Skin[] skins;

	// Token: 0x040048EA RID: 18666
	[NonSerialized]
	public IPlayerItemDefinition[] _skins2;

	// Token: 0x040048EB RID: 18667
	private float _worldModelMass;

	// Token: 0x040048EC RID: 18668
	[Tooltip("Panel to show in the inventory menu when selected")]
	public GameObject panel;

	// Token: 0x040048ED RID: 18669
	private global::ItemBlueprint _blueprint;

	// Token: 0x040048F4 RID: 18676
	[NonSerialized]
	public global::ItemDefinition[] Children = new global::ItemDefinition[0];

	// Token: 0x02000C08 RID: 3080
	[Flags]
	public enum LootDistributionModifierType
	{
		// Token: 0x040048F6 RID: 18678
		None = 0,
		// Token: 0x040048F7 RID: 18679
		Firearm = 1,
		// Token: 0x040048F8 RID: 18680
		FirearmAmmunition = 2,
		// Token: 0x040048F9 RID: 18681
		Unused = -2147483648
	}

	// Token: 0x02000C09 RID: 3081
	[Serializable]
	public struct Condition
	{
		// Token: 0x040048FA RID: 18682
		public bool enabled;

		// Token: 0x040048FB RID: 18683
		[Tooltip("The maximum condition this item type can have, new items will start with this value")]
		public float max;

		// Token: 0x040048FC RID: 18684
		[Tooltip("If false then item will destroy when condition reaches 0")]
		public bool repairable;

		// Token: 0x040048FD RID: 18685
		[Tooltip("If true, never lose max condition when repaired")]
		public bool maintainMaxCondition;

		// Token: 0x040048FE RID: 18686
		public bool ovenCondition;

		// Token: 0x040048FF RID: 18687
		public global::ItemDefinition.Condition.WorldSpawnCondition foundCondition;

		// Token: 0x04004900 RID: 18688
		public bool hideConditionBar;

		// Token: 0x04004901 RID: 18689
		public global::GameObjectRef breakEffect;

		// Token: 0x02000C0A RID: 3082
		[Serializable]
		public class WorldSpawnCondition
		{
			// Token: 0x04004902 RID: 18690
			public float fractionMin = 1f;

			// Token: 0x04004903 RID: 18691
			public float fractionMax = 1f;
		}
	}

	// Token: 0x02000C0B RID: 3083
	[Serializable]
	public struct OverrideWorldModel
	{
		// Token: 0x04004904 RID: 18692
		public global::GameObjectRef worldModel;

		// Token: 0x04004905 RID: 18693
		public int minStackSize;
	}

	// Token: 0x02000C0C RID: 3084
	public enum RedirectVendingBehaviour
	{
		// Token: 0x04004907 RID: 18695
		NoListing,
		// Token: 0x04004908 RID: 18696
		ListAsUniqueItem
	}

	// Token: 0x02000C0D RID: 3085
	[Flags]
	public enum Flag
	{
		// Token: 0x0400490A RID: 18698
		NoDropping = 1,
		// Token: 0x0400490B RID: 18699
		NotStraightToBelt = 2,
		// Token: 0x0400490C RID: 18700
		NotAllowedInBelt = 4,
		// Token: 0x0400490D RID: 18701
		Backpack = 8
	}

	// Token: 0x02000C0E RID: 3086
	public enum AmountType
	{
		// Token: 0x0400490F RID: 18703
		Count,
		// Token: 0x04004910 RID: 18704
		Millilitre,
		// Token: 0x04004911 RID: 18705
		Feet,
		// Token: 0x04004912 RID: 18706
		Genetics,
		// Token: 0x04004913 RID: 18707
		OxygenSeconds,
		// Token: 0x04004914 RID: 18708
		Frequency,
		// Token: 0x04004915 RID: 18709
		Generic,
		// Token: 0x04004916 RID: 18710
		BagLimit,
		// Token: 0x04004917 RID: 18711
		ShelterLimit,
		// Token: 0x04004918 RID: 18712
		ContentCount,
		// Token: 0x04004919 RID: 18713
		TurretLimit,
		// Token: 0x0400491A RID: 18714
		NucleusGrades,
		// Token: 0x0400491B RID: 18715
		BBSLimit
	}
}
