using System;
using UnityEngine;

// Token: 0x02000AD6 RID: 2774
public class LevelInfo : SingletonComponent<global::LevelInfo>
{
	// Token: 0x040043AA RID: 17322
	public string shortName;

	// Token: 0x040043AB RID: 17323
	public string displayName;

	// Token: 0x040043AC RID: 17324
	[TextArea]
	public string description;

	// Token: 0x040043AD RID: 17325
	[Tooltip("A background image to be shown when loading the map")]
	public Texture2D image;

	// Token: 0x040043AE RID: 17326
	[Tooltip("You should incrememnt this version when you make changes to the map that will invalidate old saves")]
	[Space(10f)]
	public int version = 1;
}
