using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C23 RID: 3107
public class ItemModCatapultBoulder : MonoBehaviour
{
	// Token: 0x0400496E RID: 18798
	[SerializeField]
	public List<global::ItemModCatapultBoulder.ProjectileSettings> projectileSettings = new List<global::ItemModCatapultBoulder.ProjectileSettings>();

	// Token: 0x0400496F RID: 18799
	public float spreadAngle = 6f;

	// Token: 0x02000C24 RID: 3108
	[Serializable]
	public struct ProjectileSettings
	{
		// Token: 0x04004970 RID: 18800
		public global::GameObjectRef prefab;

		// Token: 0x04004971 RID: 18801
		public int count;

		// Token: 0x04004972 RID: 18802
		public float gravityModifier;
	}
}
