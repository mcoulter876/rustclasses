using System;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001840 RID: 6208
	public class NavmeshPrefabInstantiator : MonoBehaviour
	{
		// Token: 0x06008FD9 RID: 36825 RVA: 0x0033029C File Offset: 0x0032E49C
		private void Start()
		{
			if (this.NavmeshPrefab != null)
			{
				this.NavmeshPrefab.Instantiate(base.transform).SetActive(true);
				UnityEngine.Object.Destroy(this);
			}
		}

		// Token: 0x040089AD RID: 35245
		public global::GameObjectRef NavmeshPrefab;
	}
}
