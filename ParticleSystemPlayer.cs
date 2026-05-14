using System;
using UnityEngine;

// Token: 0x02001269 RID: 4713
public class ParticleSystemPlayer : MonoBehaviour, global::IOnParentDestroying
{
	// Token: 0x06006E96 RID: 28310 RVA: 0x00274ECC File Offset: 0x002730CC
	protected void OnEnable()
	{
		base.GetComponent<ParticleSystem>().enableEmission = true;
	}

	// Token: 0x06006E97 RID: 28311 RVA: 0x00274EDC File Offset: 0x002730DC
	public void OnParentDestroying()
	{
		base.GetComponent<ParticleSystem>().enableEmission = false;
	}
}
