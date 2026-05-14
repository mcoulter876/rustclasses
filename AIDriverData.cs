using System;
using UnityEngine;

// Token: 0x02000538 RID: 1336
public class AIDriverData : global::PrefabAttribute, IServerComponent
{
	// Token: 0x06003D5C RID: 15708 RVA: 0x00176544 File Offset: 0x00174744
	protected override Type GetIndexedType()
	{
		return typeof(global::AIDriverData);
	}

	// Token: 0x04002859 RID: 10329
	public Vector3 FrontLocalPosition;

	// Token: 0x0400285A RID: 10330
	public Vector3 BackLocalPosition;
}
