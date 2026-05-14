using System;
using UnityEngine;

namespace Sonar
{
	// Token: 0x020014D2 RID: 5330
	public class SonarObject : MonoBehaviour, IClientComponent
	{
		// Token: 0x0400724B RID: 29259
		[SerializeField]
		private SonarObject.SType sonarType;

		// Token: 0x020014D3 RID: 5331
		public enum SType
		{
			// Token: 0x0400724D RID: 29261
			MoonPool,
			// Token: 0x0400724E RID: 29262
			Sub
		}
	}
}
