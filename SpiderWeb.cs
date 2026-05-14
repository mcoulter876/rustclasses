using System;
using UnityEngine;

// Token: 0x020003E0 RID: 992
public class SpiderWeb : global::BaseCombatEntity
{
	// Token: 0x0600366B RID: 13931 RVA: 0x00158094 File Offset: 0x00156294
	public bool Fresh()
	{
		return !base.HasFlag(global::BaseEntity.Flags.Reserved1) && !base.HasFlag(global::BaseEntity.Flags.Reserved2) && !base.HasFlag(global::BaseEntity.Flags.Reserved3) && !base.HasFlag(global::BaseEntity.Flags.Reserved4);
	}

	// Token: 0x0600366C RID: 13932 RVA: 0x001580D0 File Offset: 0x001562D0
	public override void ServerInit()
	{
		base.ServerInit();
		if (this.Fresh())
		{
			int num = UnityEngine.Random.Range(0, 4);
			global::BaseEntity.Flags f = global::BaseEntity.Flags.Reserved1;
			if (num == 0)
			{
				f = global::BaseEntity.Flags.Reserved1;
			}
			else if (num == 1)
			{
				f = global::BaseEntity.Flags.Reserved2;
			}
			else if (num == 2)
			{
				f = global::BaseEntity.Flags.Reserved3;
			}
			else if (num == 3)
			{
				f = global::BaseEntity.Flags.Reserved4;
			}
			base.SetFlag(f, true, false, true);
		}
	}
}
