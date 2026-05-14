using System;
using UnityEngine;

// Token: 0x02000FE2 RID: 4066
[CreateAssetMenu(menuName = "Rust/Generic Steam Inventory Category")]
public class SteamInventoryCategory : ScriptableObject
{
	// Token: 0x04005A29 RID: 23081
	[Header("Steam Inventory")]
	public bool canBeSoldToOtherUsers;

	// Token: 0x04005A2A RID: 23082
	public bool canBeTradedWithOtherUsers;

	// Token: 0x04005A2B RID: 23083
	public bool isCommodity;

	// Token: 0x04005A2C RID: 23084
	public global::SteamInventoryCategory.Price price;

	// Token: 0x04005A2D RID: 23085
	public global::SteamInventoryCategory.DropChance dropChance;

	// Token: 0x04005A2E RID: 23086
	public bool CanBeInCrates = true;

	// Token: 0x02000FE3 RID: 4067
	public enum Price
	{
		// Token: 0x04005A30 RID: 23088
		CannotBuy,
		// Token: 0x04005A31 RID: 23089
		VLV25,
		// Token: 0x04005A32 RID: 23090
		VLV50,
		// Token: 0x04005A33 RID: 23091
		VLV75,
		// Token: 0x04005A34 RID: 23092
		VLV100,
		// Token: 0x04005A35 RID: 23093
		VLV150,
		// Token: 0x04005A36 RID: 23094
		VLV200,
		// Token: 0x04005A37 RID: 23095
		VLV250,
		// Token: 0x04005A38 RID: 23096
		VLV300,
		// Token: 0x04005A39 RID: 23097
		VLV350,
		// Token: 0x04005A3A RID: 23098
		VLV400,
		// Token: 0x04005A3B RID: 23099
		VLV450,
		// Token: 0x04005A3C RID: 23100
		VLV500,
		// Token: 0x04005A3D RID: 23101
		VLV550,
		// Token: 0x04005A3E RID: 23102
		VLV600,
		// Token: 0x04005A3F RID: 23103
		VLV650,
		// Token: 0x04005A40 RID: 23104
		VLV700,
		// Token: 0x04005A41 RID: 23105
		VLV750,
		// Token: 0x04005A42 RID: 23106
		VLV800,
		// Token: 0x04005A43 RID: 23107
		VLV850,
		// Token: 0x04005A44 RID: 23108
		VLV900,
		// Token: 0x04005A45 RID: 23109
		VLV950,
		// Token: 0x04005A46 RID: 23110
		VLV1000,
		// Token: 0x04005A47 RID: 23111
		VLV1100,
		// Token: 0x04005A48 RID: 23112
		VLV1200,
		// Token: 0x04005A49 RID: 23113
		VLV1300,
		// Token: 0x04005A4A RID: 23114
		VLV1400,
		// Token: 0x04005A4B RID: 23115
		VLV1500,
		// Token: 0x04005A4C RID: 23116
		VLV1600,
		// Token: 0x04005A4D RID: 23117
		VLV1700,
		// Token: 0x04005A4E RID: 23118
		VLV1800,
		// Token: 0x04005A4F RID: 23119
		VLV1900,
		// Token: 0x04005A50 RID: 23120
		VLV2000,
		// Token: 0x04005A51 RID: 23121
		VLV2500,
		// Token: 0x04005A52 RID: 23122
		VLV3000,
		// Token: 0x04005A53 RID: 23123
		VLV3500,
		// Token: 0x04005A54 RID: 23124
		VLV4000,
		// Token: 0x04005A55 RID: 23125
		VLV4500,
		// Token: 0x04005A56 RID: 23126
		VLV5000,
		// Token: 0x04005A57 RID: 23127
		VLV6000,
		// Token: 0x04005A58 RID: 23128
		VLV7000,
		// Token: 0x04005A59 RID: 23129
		VLV8000,
		// Token: 0x04005A5A RID: 23130
		VLV9000,
		// Token: 0x04005A5B RID: 23131
		VLV10000
	}

	// Token: 0x02000FE4 RID: 4068
	public enum DropChance
	{
		// Token: 0x04005A5D RID: 23133
		NeverDrop,
		// Token: 0x04005A5E RID: 23134
		VeryRare,
		// Token: 0x04005A5F RID: 23135
		Rare,
		// Token: 0x04005A60 RID: 23136
		Common,
		// Token: 0x04005A61 RID: 23137
		VeryCommon,
		// Token: 0x04005A62 RID: 23138
		ExtremelyRare
	}
}
