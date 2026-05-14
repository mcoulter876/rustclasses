using System;
using UnityEngine;

// Token: 0x0200044B RID: 1099
public class rottest : MonoBehaviour
{
	// Token: 0x06003851 RID: 14417 RVA: 0x00161698 File Offset: 0x0015F898
	private void Start()
	{
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x0016169C File Offset: 0x0015F89C
	private void Update()
	{
		this.aimDir = new Vector3(0f, 45f * Mathf.Sin(Time.time * 6f), 0f);
		this.UpdateAiming();
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x001616D0 File Offset: 0x0015F8D0
	public void UpdateAiming()
	{
		if (this.aimDir == Vector3.zero)
		{
			return;
		}
		Quaternion quaternion = Quaternion.Euler(0f, this.aimDir.y, 0f);
		if (base.transform.localRotation != quaternion)
		{
			base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, quaternion, Time.deltaTime * 8f);
		}
	}

	// Token: 0x04002437 RID: 9271
	public Transform turretBase;

	// Token: 0x04002438 RID: 9272
	public Vector3 aimDir;
}
