using System;
using UnityEngine;

// Token: 0x02000366 RID: 870
public interface IDetector
{
	// Token: 0x060034C0 RID: 13504
	bool ShouldTrigger();

	// Token: 0x060034C1 RID: 13505
	void OnObjects();

	// Token: 0x060034C2 RID: 13506
	void OnObjectAdded(GameObject obj, Collider col);

	// Token: 0x060034C3 RID: 13507
	void OnEmpty();
}
