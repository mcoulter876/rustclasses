using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000CE0 RID: 3296
[CreateAssetMenu(menuName = "Rust/MonumentNotificationSoundConfig")]
public class MonumentNotificationSoundConfig : global::BaseScriptableObject
{
	// Token: 0x17000744 RID: 1860
	// (get) Token: 0x06005E13 RID: 24083 RVA: 0x00214970 File Offset: 0x00212B70
	public static global::MonumentNotificationSoundConfig instance
	{
		get
		{
			if (global::MonumentNotificationSoundConfig._instance == null)
			{
				global::MonumentNotificationSoundConfig._instance = FileSystem.Load<global::MonumentNotificationSoundConfig>("assets/content/sound/monuments/monumentnotificationsoundconfig.asset", true);
			}
			if (global::MonumentNotificationSoundConfig._instance == null)
			{
				Debug.LogError("Failed to load MonumentNotificationSoundConfig");
			}
			return global::MonumentNotificationSoundConfig._instance;
		}
	}

	// Token: 0x04004CD3 RID: 19667
	private static global::MonumentNotificationSoundConfig _instance;

	// Token: 0x04004CD4 RID: 19668
	public List<global::MonumentNotificationSoundConfig.Data> entries = new List<global::MonumentNotificationSoundConfig.Data>();

	// Token: 0x02000CE1 RID: 3297
	public enum MonumentType
	{
		// Token: 0x04004CD6 RID: 19670
		Undefined,
		// Token: 0x04004CD7 RID: 19671
		Excavator,
		// Token: 0x04004CD8 RID: 19672
		SmallOilRig,
		// Token: 0x04004CD9 RID: 19673
		LargeOilRig,
		// Token: 0x04004CDA RID: 19674
		CargoShip
	}

	// Token: 0x02000CE2 RID: 3298
	[Serializable]
	public class Data
	{
		// Token: 0x04004CDB RID: 19675
		[HideInInspector]
		public global::MonumentNotificationSoundConfig.MonumentType MonumentType;

		// Token: 0x04004CDC RID: 19676
		public global::SoundDefinition NotificationSound;
	}
}
