using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200093B RID: 2363
[CreateAssetMenu(menuName = "Rust/TrappableWildlife")]
[Serializable]
public class TrappableWildlife : ScriptableObject
{
	// Token: 0x04003B29 RID: 15145
	public global::GameObjectRef worldObject;

	// Token: 0x04003B2A RID: 15146
	public global::ItemDefinition inventoryObject;

	// Token: 0x04003B2B RID: 15147
	public int minToCatch;

	// Token: 0x04003B2C RID: 15148
	public int maxToCatch;

	// Token: 0x04003B2D RID: 15149
	public List<global::TrappableWildlife.BaitType> baitTypes;

	// Token: 0x04003B2E RID: 15150
	public int caloriesForInterest = 20;

	// Token: 0x04003B2F RID: 15151
	public float successRate = 1f;

	// Token: 0x04003B30 RID: 15152
	public float xpScale = 1f;

	// Token: 0x0200093C RID: 2364
	[Serializable]
	public class BaitType
	{
		// Token: 0x04003B31 RID: 15153
		public float successRate = 1f;

		// Token: 0x04003B32 RID: 15154
		public global::ItemDefinition bait;

		// Token: 0x04003B33 RID: 15155
		public int minForInterest = 1;

		// Token: 0x04003B34 RID: 15156
		public int maxToConsume = 1;
	}
}
