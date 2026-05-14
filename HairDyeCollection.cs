using System;
using UnityEngine;

// Token: 0x02000FBE RID: 4030
[CreateAssetMenu(menuName = "Rust/Hair Dye Collection")]
public class HairDyeCollection : ScriptableObject
{
	// Token: 0x06006973 RID: 26995 RVA: 0x0026667C File Offset: 0x0026487C
	public global::HairDye Get(float seed)
	{
		if (this.Variations.Length != 0)
		{
			return this.Variations[Mathf.Clamp(Mathf.FloorToInt(seed * (float)this.Variations.Length), 0, this.Variations.Length - 1)];
		}
		return null;
	}

	// Token: 0x0400596F RID: 22895
	public Texture capMask;

	// Token: 0x04005970 RID: 22896
	public bool applyCap;

	// Token: 0x04005971 RID: 22897
	public global::HairDye[] Variations;
}
