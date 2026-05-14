using System;
using UnityEngine;

// Token: 0x02000693 RID: 1683
public class TimedRemoval : MonoBehaviour
{
	// Token: 0x0600415D RID: 16733 RVA: 0x00189A94 File Offset: 0x00187C94
	private void OnEnable()
	{
		UnityEngine.Object.Destroy(this.objectToDestroy, this.removeDelay);
	}

	// Token: 0x04002ECF RID: 11983
	public UnityEngine.Object objectToDestroy;

	// Token: 0x04002ED0 RID: 11984
	public float removeDelay = 1f;
}
