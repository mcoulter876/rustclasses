using System;
using UnityEngine;

// Token: 0x020009A4 RID: 2468
public class MLRSAmmoIcon : MonoBehaviour
{
	// Token: 0x06005017 RID: 20503 RVA: 0x001CF330 File Offset: 0x001CD530
	protected void Awake()
	{
		this.SetState(false);
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x001CF33C File Offset: 0x001CD53C
	public void SetState(bool filled)
	{
		this.fill.SetActive(filled);
	}

	// Token: 0x04003E06 RID: 15878
	[SerializeField]
	private GameObject fill;
}
