using System;
using UnityEngine;

// Token: 0x020007B0 RID: 1968
public class EntityParentSettings : MonoBehaviour
{
	// Token: 0x060045FD RID: 17917 RVA: 0x0019E9E4 File Offset: 0x0019CBE4
	public void TryDetachChildren(global::BaseEntity entity)
	{
		if (!this.DetatchChildrenAfterSpawn)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in entity.children.ToArray())
		{
			baseEntity.SetParent(null, true, false);
			if (this.TriggerPostMapEntitySpawn)
			{
				baseEntity.PostMapEntitySpawn();
			}
		}
	}

	// Token: 0x040032FC RID: 13052
	public bool DetatchChildrenAfterSpawn;

	// Token: 0x040032FD RID: 13053
	public bool SkipDisableCollisionInEditor;

	// Token: 0x040032FE RID: 13054
	public bool TriggerPostMapEntitySpawn;
}
