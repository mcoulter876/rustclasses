using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010AF RID: 4271
public class GameStat : MonoBehaviour
{
	// Token: 0x04005EDA RID: 24282
	public float refreshTime = 5f;

	// Token: 0x04005EDB RID: 24283
	public Text title;

	// Token: 0x04005EDC RID: 24284
	public Text globalStat;

	// Token: 0x04005EDD RID: 24285
	public Text localStat;

	// Token: 0x04005EDE RID: 24286
	private long globalValue;

	// Token: 0x04005EDF RID: 24287
	private long localValue;

	// Token: 0x04005EE0 RID: 24288
	private float secondsSinceRefresh;

	// Token: 0x04005EE1 RID: 24289
	private float secondsUntilUpdate;

	// Token: 0x04005EE2 RID: 24290
	private float secondsUntilChange;

	// Token: 0x04005EE3 RID: 24291
	public global::GameStat.Stat[] stats;

	// Token: 0x020010B0 RID: 4272
	[Serializable]
	public struct Stat
	{
		// Token: 0x04005EE4 RID: 24292
		public string statName;

		// Token: 0x04005EE5 RID: 24293
		public string statTitle;
	}
}
