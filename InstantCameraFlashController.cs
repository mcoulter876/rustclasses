using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000404 RID: 1028
public class InstantCameraFlashController : MonoBehaviour
{
	// Token: 0x060036EB RID: 14059 RVA: 0x0015ABA4 File Offset: 0x00158DA4
	private void Awake()
	{
		this.DisableFlash();
	}

	// Token: 0x060036EC RID: 14060 RVA: 0x0015ABAC File Offset: 0x00158DAC
	public void EnableFlash()
	{
		foreach (Light light in this.Flash)
		{
			if (light != null)
			{
				light.enabled = true;
			}
		}
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x0015AC08 File Offset: 0x00158E08
	public void DisableFlash()
	{
		foreach (Light light in this.Flash)
		{
			if (light != null)
			{
				light.enabled = false;
			}
		}
	}

	// Token: 0x040022CC RID: 8908
	[SerializeField]
	private List<Light> Flash = new List<Light>();
}
