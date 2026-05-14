using System;
using UnityEngine;

// Token: 0x02000ED4 RID: 3796
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class AtmosphereVolumeRenderer : MonoBehaviour
{
	// Token: 0x170007D6 RID: 2006
	// (get) Token: 0x0600658C RID: 25996 RVA: 0x002498D0 File Offset: 0x00247AD0
	private static bool isSupported
	{
		get
		{
			return Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXPlayer;
		}
	}

	// Token: 0x040054B4 RID: 21684
	public FogMode Mode = FogMode.ExponentialSquared;

	// Token: 0x040054B5 RID: 21685
	public bool DistanceFog = true;

	// Token: 0x040054B6 RID: 21686
	public bool HeightFog = true;

	// Token: 0x040054B7 RID: 21687
	public global::AtmosphereVolume Volume;
}
