using System;
using UnityEngine;

// Token: 0x02000552 RID: 1362
public class AimConeUtil
{
	// Token: 0x06003E21 RID: 15905 RVA: 0x0017A280 File Offset: 0x00178480
	public static Vector3 GetModifiedAimConeDirection(float aimCone, Vector3 inputVec, bool anywhereInside = true)
	{
		Quaternion lhs = Quaternion.LookRotation(inputVec);
		aimCone = Mathf.Max(aimCone, 0f);
		Vector2 vector = anywhereInside ? UnityEngine.Random.insideUnitCircle : UnityEngine.Random.insideUnitCircle.normalized;
		return lhs * Quaternion.Euler(vector.x * aimCone * 0.5f, vector.y * aimCone * 0.5f, 0f) * Vector3.forward;
	}

	// Token: 0x06003E22 RID: 15906 RVA: 0x0017A2F0 File Offset: 0x001784F0
	public static Quaternion GetAimConeQuat(float aimCone)
	{
		Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
		return Quaternion.Euler(insideUnitSphere.x * aimCone * 0.5f, insideUnitSphere.y * aimCone * 0.5f, 0f);
	}
}
