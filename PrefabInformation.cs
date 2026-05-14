using System;
using UnityEngine;

// Token: 0x02000B15 RID: 2837
public class PrefabInformation : global::PrefabAttribute
{
	// Token: 0x0600562A RID: 22058 RVA: 0x001E9614 File Offset: 0x001E7814
	protected override Type GetIndexedType()
	{
		return typeof(global::PrefabInformation);
	}

	// Token: 0x04004460 RID: 17504
	public global::ItemDefinition associatedItemDefinition;

	// Token: 0x04004461 RID: 17505
	public Translate.Phrase title;

	// Token: 0x04004462 RID: 17506
	public Translate.Phrase description;

	// Token: 0x04004463 RID: 17507
	public Sprite sprite;

	// Token: 0x04004464 RID: 17508
	public bool shownOnDeathScreen;
}
