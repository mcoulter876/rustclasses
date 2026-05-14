using System;

// Token: 0x02000FDC RID: 4060
[Serializable]
public class SkinReplacement
{
	// Token: 0x04005A0C RID: 23052
	public global::SkinReplacement.SkinType skinReplacementType;

	// Token: 0x04005A0D RID: 23053
	public global::GameObjectRef targetReplacement;

	// Token: 0x02000FDD RID: 4061
	public enum SkinType
	{
		// Token: 0x04005A0F RID: 23055
		NONE,
		// Token: 0x04005A10 RID: 23056
		Hands,
		// Token: 0x04005A11 RID: 23057
		Head,
		// Token: 0x04005A12 RID: 23058
		Feet,
		// Token: 0x04005A13 RID: 23059
		Torso,
		// Token: 0x04005A14 RID: 23060
		Legs
	}
}
