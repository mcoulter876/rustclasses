using System;
using UnityEngine;

// Token: 0x02000675 RID: 1653
public class PlayerModelHairCap : MonoBehaviour
{
	// Token: 0x0600410C RID: 16652 RVA: 0x00188684 File Offset: 0x00186884
	public void SetupHairCap(global::SkinSetCollection skin, float hairNum, float meshNum, MaterialPropertyBlock block)
	{
		int index = skin.GetIndex(meshNum);
		global::SkinSet skinSet = skin.Skins[index];
		if (skinSet == null || skinSet.HairCollection == null)
		{
			return;
		}
		for (int i = 0; i < 5; i++)
		{
			if ((this.hairCapMask & (global::HairCapMask)(1 << i)) != (global::HairCapMask)0)
			{
				float typeNum;
				float seed;
				global::PlayerModelHair.GetRandomVariation(hairNum, i, index, out typeNum, out seed);
				global::HairType hairType = (global::HairType)i;
				global::HairSetCollection.HairSetEntry hairSetEntry = skinSet.HairCollection.Get(hairType, typeNum);
				if (!(hairSetEntry.HairSet == null))
				{
					global::HairDyeCollection hairDyeCollection = hairSetEntry.HairDyeCollection;
					if (!(hairDyeCollection == null))
					{
						global::HairDye hairDye = hairDyeCollection.Get(seed);
						if (hairDye != null)
						{
							hairDye.ApplyCap(hairDyeCollection, hairType, block);
						}
					}
				}
			}
		}
	}

	// Token: 0x04002E28 RID: 11816
	[InspectorFlags]
	public global::HairCapMask hairCapMask;
}
