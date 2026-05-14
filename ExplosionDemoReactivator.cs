using System;
using UnityEngine;

// Token: 0x02001362 RID: 4962
public class ExplosionDemoReactivator : MonoBehaviour
{
	// Token: 0x060071F7 RID: 29175 RVA: 0x00283F74 File Offset: 0x00282174
	private void Start()
	{
		base.InvokeRepeating("Reactivate", 0f, this.TimeDelayToReactivate);
	}

	// Token: 0x060071F8 RID: 29176 RVA: 0x00283F8C File Offset: 0x0028218C
	private void Reactivate()
	{
		foreach (Transform transform in base.GetComponentsInChildren<Transform>())
		{
			transform.gameObject.SetActive(false);
			transform.gameObject.SetActive(true);
		}
	}

	// Token: 0x04006B5E RID: 27486
	public float TimeDelayToReactivate = 3f;
}
