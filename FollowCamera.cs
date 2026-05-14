using System;
using UnityEngine;

// Token: 0x02000655 RID: 1621
public class FollowCamera : MonoBehaviour, IClientComponent
{
	// Token: 0x060040B8 RID: 16568 RVA: 0x00187760 File Offset: 0x00185960
	private void LateUpdate()
	{
		if (global::MainCamera.mainCamera == null)
		{
			return;
		}
		base.transform.position = global::MainCamera.position;
	}
}
