using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000FAD RID: 4013
[CreateAssetMenu(menuName = "Rust/Building Grade")]
public class BuildingGrade : ScriptableObject
{
	// Token: 0x0400591B RID: 22811
	public global::BuildingGrade.Enum type;

	// Token: 0x0400591C RID: 22812
	public ulong skin;

	// Token: 0x0400591D RID: 22813
	public bool enabledInStandalone;

	// Token: 0x0400591E RID: 22814
	[Tooltip("Will bypass the inventory check if this is enabled, allowing anyone to craft this item, enabledInStandalone will still need to be true")]
	public bool alwaysUnlock;

	// Token: 0x0400591F RID: 22815
	public float baseHealth;

	// Token: 0x04005920 RID: 22816
	public List<global::ItemAmount> baseCost;

	// Token: 0x04005921 RID: 22817
	public PhysicMaterial physicMaterial;

	// Token: 0x04005922 RID: 22818
	public global::ProtectionProperties damageProtecton;

	// Token: 0x04005923 RID: 22819
	public bool supportsColourChange;

	// Token: 0x04005924 RID: 22820
	public global::BaseEntity.Menu.Option upgradeMenu;

	// Token: 0x02000FAE RID: 4014
	public enum Enum
	{
		// Token: 0x04005926 RID: 22822
		None = -1,
		// Token: 0x04005927 RID: 22823
		Twigs,
		// Token: 0x04005928 RID: 22824
		Wood,
		// Token: 0x04005929 RID: 22825
		Stone,
		// Token: 0x0400592A RID: 22826
		Metal,
		// Token: 0x0400592B RID: 22827
		TopTier,
		// Token: 0x0400592C RID: 22828
		Count
	}
}
