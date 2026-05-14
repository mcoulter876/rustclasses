using System;
using UnityEngine;

// Token: 0x020012A7 RID: 4775
public static class GameObjectUtil
{
	// Token: 0x06006F79 RID: 28537 RVA: 0x00278DA8 File Offset: 0x00276FA8
	public static void GlobalBroadcast(string messageName, object param = null)
	{
		Transform[] rootObjects = global::TransformUtil.GetRootObjects();
		for (int i = 0; i < rootObjects.Length; i++)
		{
			rootObjects[i].BroadcastMessage(messageName, param, SendMessageOptions.DontRequireReceiver);
		}
	}
}
