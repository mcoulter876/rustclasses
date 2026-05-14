using System;
using UnityEngine;

// Token: 0x02000617 RID: 1559
public class AnimationEventForward : MonoBehaviour
{
	// Token: 0x0600403F RID: 16447 RVA: 0x0018518C File Offset: 0x0018338C
	public void Event(string type)
	{
		this.targetObject.SendMessage(type);
	}

	// Token: 0x04002CCD RID: 11469
	public GameObject targetObject;
}
