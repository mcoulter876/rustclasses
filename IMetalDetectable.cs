using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200046F RID: 1135
public interface IMetalDetectable
{
	// Token: 0x0600390B RID: 14603
	List<Vector3> GetScanLocations();

	// Token: 0x0600390C RID: 14604
	Vector3 GetNearestPosition(Vector3 pos);

	// Token: 0x0600390D RID: 14605
	bool VerifyScanPosition(Vector3 playerPos, Vector3 pos, out Vector3 spotPos);

	// Token: 0x0600390E RID: 14606
	void Detected(Vector3 pos);

	// Token: 0x0600390F RID: 14607
	float GetRadius();

	// Token: 0x06003910 RID: 14608
	bool IsValidSource(global::BasePlayer forPlayer);
}
