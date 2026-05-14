using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000793 RID: 1939
public class PetCommandList : global::PrefabAttribute
{
	// Token: 0x06004552 RID: 17746 RVA: 0x0019C1F0 File Offset: 0x0019A3F0
	protected override Type GetIndexedType()
	{
		return typeof(global::PetCommandList);
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x0019C1FC File Offset: 0x0019A3FC
	public List<global::PetCommandList.PetCommandDesc> GetCommandDescriptions()
	{
		return this.Commands;
	}

	// Token: 0x0400325A RID: 12890
	public List<global::PetCommandList.PetCommandDesc> Commands;

	// Token: 0x02000794 RID: 1940
	[Serializable]
	public struct PetCommandDesc
	{
		// Token: 0x0400325B RID: 12891
		public global::PetCommandType CommandType;

		// Token: 0x0400325C RID: 12892
		public Translate.Phrase Title;

		// Token: 0x0400325D RID: 12893
		public Translate.Phrase Description;

		// Token: 0x0400325E RID: 12894
		public Sprite Icon;

		// Token: 0x0400325F RID: 12895
		public int CommandIndex;

		// Token: 0x04003260 RID: 12896
		public bool Raycast;

		// Token: 0x04003261 RID: 12897
		public int CommandWheelOrder;
	}
}
