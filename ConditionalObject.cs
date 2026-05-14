using System;
using UnityEngine;

namespace Rust.Modular
{
	// Token: 0x02001811 RID: 6161
	[Serializable]
	public class ConditionalObject
	{
		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06008EFE RID: 36606 RVA: 0x0032CEC4 File Offset: 0x0032B0C4
		// (set) Token: 0x06008EFF RID: 36607 RVA: 0x0032CECC File Offset: 0x0032B0CC
		public bool? IsActive { get; private set; }

		// Token: 0x06008F00 RID: 36608 RVA: 0x0032CED8 File Offset: 0x0032B0D8
		public ConditionalObject(GameObject conditionalGO, GameObject ownerGO, int socketsTaken)
		{
			this.gameObject = conditionalGO;
			this.ownerGameObject = ownerGO;
			this.socketSettings = new ConditionalSocketSettings[socketsTaken];
		}

		// Token: 0x06008F01 RID: 36609 RVA: 0x0032CEFC File Offset: 0x0032B0FC
		public void SetActive(bool active)
		{
			if (this.IsActive != null && active == this.IsActive.Value)
			{
				return;
			}
			this.gameObject.SetActive(active);
			this.IsActive = new bool?(active);
		}

		// Token: 0x06008F02 RID: 36610 RVA: 0x0032CF44 File Offset: 0x0032B144
		public void RefreshActive()
		{
			if (this.IsActive == null)
			{
				return;
			}
			this.gameObject.SetActive(this.IsActive.Value);
		}

		// Token: 0x040088CD RID: 35021
		public GameObject gameObject;

		// Token: 0x040088CE RID: 35022
		public GameObject ownerGameObject;

		// Token: 0x040088CF RID: 35023
		public ConditionalSocketSettings[] socketSettings;

		// Token: 0x040088D0 RID: 35024
		public bool restrictOnHealth;

		// Token: 0x040088D1 RID: 35025
		public float healthRestrictionMin;

		// Token: 0x040088D2 RID: 35026
		public float healthRestrictionMax;

		// Token: 0x040088D3 RID: 35027
		public bool restrictOnAdjacent;

		// Token: 0x040088D4 RID: 35028
		public ConditionalObject.AdjacentCondition adjacentRestriction;

		// Token: 0x040088D5 RID: 35029
		public ConditionalObject.AdjacentMatchType adjacentMatch;

		// Token: 0x040088D6 RID: 35030
		public bool restrictOnLockable;

		// Token: 0x040088D7 RID: 35031
		public bool lockableRestriction;

		// Token: 0x02001812 RID: 6162
		public enum AdjacentCondition
		{
			// Token: 0x040088DA RID: 35034
			SameInFront,
			// Token: 0x040088DB RID: 35035
			SameBehind,
			// Token: 0x040088DC RID: 35036
			DifferentInFront,
			// Token: 0x040088DD RID: 35037
			DifferentBehind,
			// Token: 0x040088DE RID: 35038
			BothDifferent,
			// Token: 0x040088DF RID: 35039
			BothSame
		}

		// Token: 0x02001813 RID: 6163
		public enum AdjacentMatchType
		{
			// Token: 0x040088E1 RID: 35041
			GroupOrExact,
			// Token: 0x040088E2 RID: 35042
			ExactOnly,
			// Token: 0x040088E3 RID: 35043
			GroupNotExact
		}
	}
}
