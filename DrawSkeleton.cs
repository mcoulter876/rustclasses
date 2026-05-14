using System;
using UnityEngine;

// Token: 0x020006C0 RID: 1728
public class DrawSkeleton : MonoBehaviour
{
	// Token: 0x06004287 RID: 17031 RVA: 0x001911DC File Offset: 0x0018F3DC
	private void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		global::DrawSkeleton.DrawTransform(base.transform);
	}

	// Token: 0x06004288 RID: 17032 RVA: 0x001911F4 File Offset: 0x0018F3F4
	private static void DrawTransform(Transform t)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			Gizmos.DrawLine(t.position, t.GetChild(i).position);
			global::DrawSkeleton.DrawTransform(t.GetChild(i));
		}
	}
}
