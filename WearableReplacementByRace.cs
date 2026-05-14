using System;
using UnityEngine;

// Token: 0x02000BC9 RID: 3017
public class WearableReplacementByRace : MonoBehaviour
{
	// Token: 0x06005997 RID: 22935 RVA: 0x001FB790 File Offset: 0x001F9990
	public global::GameObjectRef GetReplacement(int meshIndex)
	{
		int num = Mathf.Clamp(meshIndex, 0, this.replacements.Length - 1);
		return this.replacements[num];
	}

	// Token: 0x0400475D RID: 18269
	public global::GameObjectRef[] replacements;
}
