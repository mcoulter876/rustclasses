using System;
using UnityEngine;

// Token: 0x02000FDF RID: 4063
[CreateAssetMenu(menuName = "Rust/Skin Set Collection")]
public class SkinSetCollection : ScriptableObject
{
	// Token: 0x060069D4 RID: 27092 RVA: 0x002687B4 File Offset: 0x002669B4
	public int GetIndex(float MeshNumber)
	{
		return Mathf.Clamp(Mathf.FloorToInt(MeshNumber * (float)this.Skins.Length), 0, this.Skins.Length - 1);
	}

	// Token: 0x060069D5 RID: 27093 RVA: 0x002687D8 File Offset: 0x002669D8
	public global::SkinSet Get(float MeshNumber)
	{
		return this.Skins[this.GetIndex(MeshNumber)];
	}

	// Token: 0x04005A22 RID: 23074
	public global::SkinSet[] Skins;
}
