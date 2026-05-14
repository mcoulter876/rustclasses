using System;
using UnityEngine;

// Token: 0x020006CB RID: 1739
public class ObjectSpam : MonoBehaviour
{
	// Token: 0x060042C5 RID: 17093 RVA: 0x00191AB4 File Offset: 0x0018FCB4
	private void Start()
	{
		for (int i = 0; i < this.amount; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.source);
			gameObject.transform.position = base.transform.position + Vector3Ex.Range(-this.radius, this.radius);
			gameObject.hideFlags = (HideFlags.HideInHierarchy | HideFlags.HideInInspector);
		}
	}

	// Token: 0x04002FB2 RID: 12210
	public GameObject source;

	// Token: 0x04002FB3 RID: 12211
	public int amount = 1000;

	// Token: 0x04002FB4 RID: 12212
	public float radius;
}
