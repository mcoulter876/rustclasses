using System;
using UnityEngine;

// Token: 0x02000FC2 RID: 4034
[CreateAssetMenu(menuName = "Rust/Hair Set Collection")]
public class HairSetCollection : ScriptableObject
{
	// Token: 0x0600697A RID: 27002 RVA: 0x002667D0 File Offset: 0x002649D0
	public global::HairSetCollection.HairSetEntry[] GetListByType(global::HairType hairType)
	{
		switch (hairType)
		{
		case global::HairType.Head:
			return this.Head;
		case global::HairType.Eyebrow:
			return this.Eyebrow;
		case global::HairType.Facial:
			return this.Facial;
		case global::HairType.Armpit:
			return this.Armpit;
		case global::HairType.Pubic:
			return this.Pubic;
		default:
			return null;
		}
	}

	// Token: 0x0600697B RID: 27003 RVA: 0x00266820 File Offset: 0x00264A20
	public int GetIndex(global::HairSetCollection.HairSetEntry[] list, float typeNum)
	{
		return Mathf.Clamp(Mathf.FloorToInt(typeNum * (float)list.Length), 0, list.Length - 1);
	}

	// Token: 0x0600697C RID: 27004 RVA: 0x00266838 File Offset: 0x00264A38
	public int GetIndex(global::HairType hairType, float typeNum)
	{
		global::HairSetCollection.HairSetEntry[] listByType = this.GetListByType(hairType);
		return this.GetIndex(listByType, typeNum);
	}

	// Token: 0x0600697D RID: 27005 RVA: 0x00266858 File Offset: 0x00264A58
	public global::HairSetCollection.HairSetEntry Get(global::HairType hairType, float typeNum)
	{
		global::HairSetCollection.HairSetEntry[] listByType = this.GetListByType(hairType);
		return listByType[this.GetIndex(listByType, typeNum)];
	}

	// Token: 0x0400597D RID: 22909
	public global::HairSetCollection.HairSetEntry[] Head;

	// Token: 0x0400597E RID: 22910
	public global::HairSetCollection.HairSetEntry[] Eyebrow;

	// Token: 0x0400597F RID: 22911
	public global::HairSetCollection.HairSetEntry[] Facial;

	// Token: 0x04005980 RID: 22912
	public global::HairSetCollection.HairSetEntry[] Armpit;

	// Token: 0x04005981 RID: 22913
	public global::HairSetCollection.HairSetEntry[] Pubic;

	// Token: 0x02000FC3 RID: 4035
	[Serializable]
	public struct HairSetEntry
	{
		// Token: 0x04005982 RID: 22914
		public global::HairSet HairSet;

		// Token: 0x04005983 RID: 22915
		public global::GameObjectRef HairPrefab;

		// Token: 0x04005984 RID: 22916
		public global::HairDyeCollection HairDyeCollection;
	}
}
