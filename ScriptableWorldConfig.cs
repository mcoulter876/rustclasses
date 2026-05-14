using System;
using UnityEngine;

// Token: 0x02000AB5 RID: 2741
[CreateAssetMenu(menuName = "Rust/WorldConfig")]
public class ScriptableWorldConfig : ScriptableObject
{
	// Token: 0x040042F3 RID: 17139
	public string[] GameModes;

	// Token: 0x040042F4 RID: 17140
	public bool UndergroundTrains = true;

	// Token: 0x040042F5 RID: 17141
	public bool UnderwaterLabs = true;

	// Token: 0x040042F6 RID: 17142
	public string[] BlacklistedPrefabs;
}
