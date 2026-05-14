using System;
using UnityEngine;

namespace UnityStandardAssets.CinematicEffects
{
	// Token: 0x020014AA RID: 5290
	public sealed class MinAttribute : PropertyAttribute
	{
		// Token: 0x06007765 RID: 30565 RVA: 0x002A13EC File Offset: 0x0029F5EC
		public MinAttribute(float min)
		{
			this.min = min;
		}

		// Token: 0x040071AA RID: 29098
		public readonly float min;
	}
}
