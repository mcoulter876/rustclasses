using System;

// Token: 0x02000C19 RID: 3097
public class ItemModAnimalEquipment : global::ItemMod
{
	// Token: 0x0400494C RID: 18764
	public global::BaseEntity.Flags WearableFlag;

	// Token: 0x0400494D RID: 18765
	public bool hideHair;

	// Token: 0x0400494E RID: 18766
	public global::ProtectionProperties animalProtection;

	// Token: 0x0400494F RID: 18767
	public global::ProtectionProperties riderProtection;

	// Token: 0x04004950 RID: 18768
	public int additionalInventorySlots;

	// Token: 0x04004951 RID: 18769
	public float speedModifier;

	// Token: 0x04004952 RID: 18770
	public float staminaUseModifier;

	// Token: 0x04004953 RID: 18771
	public global::ItemModAnimalEquipment.SlotType slot;

	// Token: 0x02000C1A RID: 3098
	public enum SlotType
	{
		// Token: 0x04004955 RID: 18773
		Basic,
		// Token: 0x04004956 RID: 18774
		Armor,
		// Token: 0x04004957 RID: 18775
		Saddle,
		// Token: 0x04004958 RID: 18776
		Bit,
		// Token: 0x04004959 RID: 18777
		Feet,
		// Token: 0x0400495A RID: 18778
		SaddleDouble
	}
}
