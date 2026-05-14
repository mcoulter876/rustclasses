using System;
using UnityEngine;

// Token: 0x02000A89 RID: 2697
[CreateAssetMenu(fileName = "NewEntityList", menuName = "Rust/EntityList")]
public class EntityListScriptableObject : ScriptableObject
{
	// Token: 0x0600547C RID: 21628 RVA: 0x001E2E14 File Offset: 0x001E1014
	public bool IsInList(uint prefabId)
	{
		if (this.entities == null)
		{
			return false;
		}
		global::BaseEntity[] array = this.entities;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].prefabID == prefabId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04004242 RID: 16962
	public string AutoPopulateFromAssetLabel;

	// Token: 0x04004243 RID: 16963
	[SerializeField]
	public global::BaseEntity[] entities;

	// Token: 0x04004244 RID: 16964
	public bool blockIfAny;
}
