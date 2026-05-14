using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000345 RID: 837
public class ComputerMenu : global::UIDialog
{
	// Token: 0x04001EDD RID: 7901
	public RectTransform bookmarkContainer;

	// Token: 0x04001EDE RID: 7902
	public GameObject bookmarkPrefab;

	// Token: 0x04001EDF RID: 7903
	public List<global::RCBookmarkEntry> activeEntries = new List<global::RCBookmarkEntry>();
}
