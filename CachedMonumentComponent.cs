using System;

namespace UnityEngine
{
	// Token: 0x020014DF RID: 5343
	public class CachedMonumentComponent : MonoBehaviour
	{
		// Token: 0x060077EB RID: 30699 RVA: 0x002A3844 File Offset: 0x002A1A44
		public void UpdateMonument(global::MonumentInfo info, Collider collider)
		{
			this.Monument = info;
			this.LastPosition = collider.transform.position;
		}

		// Token: 0x04007279 RID: 29305
		public global::MonumentInfo Monument;

		// Token: 0x0400727A RID: 29306
		public Vector3 LastPosition;
	}
}
