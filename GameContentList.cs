using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020006EC RID: 1772
public class GameContentList : MonoBehaviour
{
	// Token: 0x04003022 RID: 12322
	public global::GameContentList.ResourceType resourceType;

	// Token: 0x04003023 RID: 12323
	public List<UnityEngine.Object> foundObjects;

	// Token: 0x020006ED RID: 1773
	public enum ResourceType
	{
		// Token: 0x04003025 RID: 12325
		Audio,
		// Token: 0x04003026 RID: 12326
		Textures,
		// Token: 0x04003027 RID: 12327
		Models
	}
}
