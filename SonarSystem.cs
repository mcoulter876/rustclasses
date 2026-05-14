using System;
using UnityEngine;

namespace Sonar
{
	// Token: 0x020014D4 RID: 5332
	public class SonarSystem : FacepunchBehaviour
	{
		// Token: 0x0400724F RID: 29263
		[SerializeField]
		private float range = 100f;

		// Token: 0x04007250 RID: 29264
		[SerializeField]
		private float maxDepth = float.PositiveInfinity;

		// Token: 0x04007251 RID: 29265
		[SerializeField]
		private ParticleSystem sonarPS;

		// Token: 0x04007252 RID: 29266
		[SerializeField]
		private ParticleSystem blipPS;

		// Token: 0x04007253 RID: 29267
		[SerializeField]
		private SonarObject us;

		// Token: 0x04007254 RID: 29268
		[SerializeField]
		private Color greenBlip;

		// Token: 0x04007255 RID: 29269
		[SerializeField]
		private Color redBlip;

		// Token: 0x04007256 RID: 29270
		[SerializeField]
		private Color whiteBlip;

		// Token: 0x04007257 RID: 29271
		[SerializeField]
		private global::SoundDefinition sonarBlipSound;

		// Token: 0x04007258 RID: 29272
		[SerializeField]
		private GameObject sonarSoundParent;
	}
}
