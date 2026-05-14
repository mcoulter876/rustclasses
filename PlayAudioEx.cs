using System;
using UnityEngine;

// Token: 0x02000671 RID: 1649
public class PlayAudioEx : MonoBehaviour
{
	// Token: 0x06004101 RID: 16641 RVA: 0x00188400 File Offset: 0x00186600
	private void Start()
	{
	}

	// Token: 0x06004102 RID: 16642 RVA: 0x00188404 File Offset: 0x00186604
	private void OnEnable()
	{
		AudioSource component = base.GetComponent<AudioSource>();
		if (component)
		{
			component.PlayDelayed(this.delay);
		}
	}

	// Token: 0x04002E1C RID: 11804
	public float delay;
}
