using System;
using ConVar;
using UnityEngine;

// Token: 0x0200062F RID: 1583
public class CameraSettings : MonoBehaviour, IClientComponent
{
	// Token: 0x06004065 RID: 16485 RVA: 0x00185DD0 File Offset: 0x00183FD0
	private void OnEnable()
	{
		this.cam = base.GetComponent<Camera>();
	}

	// Token: 0x06004066 RID: 16486 RVA: 0x00185DE0 File Offset: 0x00183FE0
	private void Update()
	{
		this.cam.farClipPlane = Mathf.Clamp(ConVar.Graphics.drawdistance, 500f, 2500f);
	}

	// Token: 0x04002D2B RID: 11563
	private Camera cam;
}
