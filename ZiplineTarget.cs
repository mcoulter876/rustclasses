using System;
using UnityEngine;

// Token: 0x02000325 RID: 805
public class ZiplineTarget : MonoBehaviour
{
	// Token: 0x06003371 RID: 13169 RVA: 0x0014BB94 File Offset: 0x00149D94
	public bool IsValidPosition(Vector3 position)
	{
		float num = Vector3.Dot((position - this.Target.position.WithY(position.y)).normalized, this.Target.forward);
		return num >= this.MonumentConnectionDotMin && num <= this.MonumentConnectionDotMax;
	}

	// Token: 0x06003372 RID: 13170 RVA: 0x0014BBF0 File Offset: 0x00149DF0
	public bool IsValidChainPoint(Vector3 from, Vector3 to)
	{
		float num = Vector3.Dot((from - this.Target.position.WithY(from.y)).normalized, this.Target.forward);
		float num2 = Vector3.Dot((to - this.Target.position.WithY(from.y)).normalized, this.Target.forward);
		if ((num > 0f && num2 > 0f) || (num < 0f && num2 < 0f))
		{
			return false;
		}
		num2 = Mathf.Abs(num2);
		return num2 >= this.MonumentConnectionDotMin && num2 <= this.MonumentConnectionDotMax;
	}

	// Token: 0x04001E5E RID: 7774
	public Transform Target;

	// Token: 0x04001E5F RID: 7775
	public bool IsChainPoint;

	// Token: 0x04001E60 RID: 7776
	public float MonumentConnectionDotMin = 0.2f;

	// Token: 0x04001E61 RID: 7777
	public float MonumentConnectionDotMax = 1f;
}
