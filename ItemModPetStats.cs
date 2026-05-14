using System;
using UnityEngine;

// Token: 0x02000C52 RID: 3154
public class ItemModPetStats : global::ItemMod
{
	// Token: 0x06005BDC RID: 23516 RVA: 0x002082DC File Offset: 0x002064DC
	public void Apply(global::BasePet pet)
	{
		if (pet == null)
		{
			return;
		}
		pet.SetMaxHealth(pet.MaxHealth() + this.MaxHealthModifier);
		if (pet.Brain != null && pet.Brain.Navigator != null)
		{
			pet.Brain.Navigator.Speed += this.SpeedModifier;
		}
		pet.BaseAttackRate += this.AttackRateModifier;
		pet.BaseAttackDamge += this.AttackDamageModifier;
	}

	// Token: 0x04004A04 RID: 18948
	[Tooltip("Speed modifier. Value, not percentage.")]
	public float SpeedModifier;

	// Token: 0x04004A05 RID: 18949
	[Tooltip("HP amount to modify max health by. Value, not percentage.")]
	public float MaxHealthModifier;

	// Token: 0x04004A06 RID: 18950
	[Tooltip("Damage amount to modify base attack damage by. Value, not percentage.")]
	public float AttackDamageModifier;

	// Token: 0x04004A07 RID: 18951
	[Tooltip("Attack rate (seconds) to modify base attack rate by. Value, not percentage.")]
	public float AttackRateModifier;
}
