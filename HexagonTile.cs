using System;
using UnityEngine;

// Token: 0x0200040F RID: 1039
public class HexagonTile : global::BaseCombatEntity, global::IDetector
{
	// Token: 0x06003720 RID: 14112 RVA: 0x0015B690 File Offset: 0x00159890
	public bool ShouldTrigger()
	{
		return true;
	}

	// Token: 0x06003721 RID: 14113 RVA: 0x0015B694 File Offset: 0x00159894
	public void OnObjects()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
	}

	// Token: 0x06003722 RID: 14114 RVA: 0x0015B6A4 File Offset: 0x001598A4
	public void OnObjectAdded(GameObject obj, Collider col)
	{
	}

	// Token: 0x06003723 RID: 14115 RVA: 0x0015B6A8 File Offset: 0x001598A8
	public void OnEmpty()
	{
	}

	// Token: 0x06003724 RID: 14116 RVA: 0x0015B6AC File Offset: 0x001598AC
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x0015B6C4 File Offset: 0x001598C4
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old.HasFlag(global::BaseEntity.Flags.Busy) != next.HasFlag(global::BaseEntity.Flags.Busy) && base.isServer)
		{
			base.Invoke(delegate()
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}, 1.2f);
		}
	}

	// Token: 0x040022F6 RID: 8950
	public GameObject[] variants;

	// Token: 0x040022F7 RID: 8951
	public AnimationCurve tweenCurve;

	// Token: 0x040022F8 RID: 8952
	private MeshRenderer mesh;
}
