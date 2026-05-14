using System;
using UnityEngine;

// Token: 0x02000852 RID: 2130
[CreateAssetMenu(menuName = "Rust/Growable Gene Properties")]
public class GrowableGeneProperties : ScriptableObject
{
	// Token: 0x04003588 RID: 13704
	[ArrayIndexIsEnum(enumType = typeof(global::GrowableGenetics.GeneType))]
	public global::GrowableGeneProperties.GeneWeight[] Weights = new global::GrowableGeneProperties.GeneWeight[5];

	// Token: 0x02000853 RID: 2131
	[Serializable]
	public struct GeneWeight
	{
		// Token: 0x04003589 RID: 13705
		public float BaseWeight;

		// Token: 0x0400358A RID: 13706
		public float[] SlotWeights;

		// Token: 0x0400358B RID: 13707
		public float CrossBreedingWeight;
	}
}
