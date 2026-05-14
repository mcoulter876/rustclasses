using System;
using UnityEngine;

// Token: 0x020009B8 RID: 2488
[Serializable]
public class ModularCarCodeLockVisuals : MonoBehaviour
{
	// Token: 0x04003E7A RID: 15994
	[SerializeField]
	private GameObject lockedVisuals;

	// Token: 0x04003E7B RID: 15995
	[SerializeField]
	private GameObject unlockedVisuals;

	// Token: 0x04003E7C RID: 15996
	[SerializeField]
	private GameObject blockedVisuals;

	// Token: 0x04003E7D RID: 15997
	[SerializeField]
	private global::GameObjectRef codelockEffectDenied;

	// Token: 0x04003E7E RID: 15998
	[SerializeField]
	private global::GameObjectRef codelockEffectShock;

	// Token: 0x04003E7F RID: 15999
	[SerializeField]
	private float xOffset = 0.91f;

	// Token: 0x04003E80 RID: 16000
	[SerializeField]
	private global::ParticleSystemContainer keycodeDestroyableFX;
}
