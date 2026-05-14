using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace GamePhysicsJobs
{
	// Token: 0x020015AC RID: 5548
	[Preserve]
	public struct RaycastHitComparer : IComparer<RaycastHit>
	{
		// Token: 0x06007BD5 RID: 31701 RVA: 0x002BB5D8 File Offset: 0x002B97D8
		public int Compare(RaycastHit x, RaycastHit y)
		{
			return x.distance.CompareTo(y.distance);
		}
	}
}
