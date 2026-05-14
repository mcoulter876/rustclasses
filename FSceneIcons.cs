using System;
using UnityEngine;

// Token: 0x0200134C RID: 4940
public static class FSceneIcons
{
	// Token: 0x060071BF RID: 29119 RVA: 0x00282DB8 File Offset: 0x00280FB8
	public static void SetGizmoIconEnabled(MonoBehaviour beh, bool on)
	{
		if (beh == null)
		{
			return;
		}
		global::FSceneIcons.SetGizmoIconEnabled(beh.GetType(), on);
	}

	// Token: 0x060071C0 RID: 29120 RVA: 0x00282DD0 File Offset: 0x00280FD0
	public static void SetGizmoIconEnabled(Type type, bool on)
	{
	}
}
