using System;
using Development.Attributes;
using UnityEngine;

// Token: 0x02001254 RID: 4692
[Development.Attributes.ResetStaticFields]
public class LightLOD : MonoBehaviour, global::ILOD, IClientComponent
{
	// Token: 0x06006E61 RID: 28257 RVA: 0x002744F8 File Offset: 0x002726F8
	protected void OnValidate()
	{
		global::LightEx.CheckConflict(base.gameObject);
	}

	// Token: 0x040067C5 RID: 26565
	public float DistanceBias;

	// Token: 0x040067C6 RID: 26566
	public bool ToggleLight;

	// Token: 0x040067C7 RID: 26567
	public bool ToggleShadows = true;
}
