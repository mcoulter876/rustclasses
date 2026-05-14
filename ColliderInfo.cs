using System;
using UnityEngine;

// Token: 0x02000A70 RID: 2672
public class ColliderInfo : MonoBehaviour
{
	// Token: 0x06005426 RID: 21542 RVA: 0x001E15D8 File Offset: 0x001DF7D8
	public bool HasFlag(global::ColliderInfo.Flags f)
	{
		return (this.flags & f) == f;
	}

	// Token: 0x06005427 RID: 21543 RVA: 0x001E15E8 File Offset: 0x001DF7E8
	public void SetFlag(global::ColliderInfo.Flags f, bool b)
	{
		if (b)
		{
			this.flags |= f;
			return;
		}
		this.flags &= ~f;
	}

	// Token: 0x06005428 RID: 21544 RVA: 0x001E160C File Offset: 0x001DF80C
	public bool Filter(global::HitTest info)
	{
		switch (info.type)
		{
		case global::HitTest.Type.ProjectileEffect:
		case global::HitTest.Type.Projectile:
			if ((this.flags & global::ColliderInfo.Flags.Shootable) == (global::ColliderInfo.Flags)0)
			{
				return false;
			}
			break;
		case global::HitTest.Type.MeleeAttack:
			if ((this.flags & global::ColliderInfo.Flags.Melee) == (global::ColliderInfo.Flags)0)
			{
				return false;
			}
			break;
		case global::HitTest.Type.Use:
			if ((this.flags & global::ColliderInfo.Flags.Usable) == (global::ColliderInfo.Flags)0)
			{
				return false;
			}
			break;
		}
		return true;
	}

	// Token: 0x040041D1 RID: 16849
	public const global::ColliderInfo.Flags FlagsNone = (global::ColliderInfo.Flags)0;

	// Token: 0x040041D2 RID: 16850
	public const global::ColliderInfo.Flags FlagsEverything = (global::ColliderInfo.Flags)(-1);

	// Token: 0x040041D3 RID: 16851
	public const global::ColliderInfo.Flags FlagsDefault = global::ColliderInfo.Flags.Usable | global::ColliderInfo.Flags.Shootable | global::ColliderInfo.Flags.Melee | global::ColliderInfo.Flags.Opaque;

	// Token: 0x040041D4 RID: 16852
	[InspectorFlags]
	public global::ColliderInfo.Flags flags = global::ColliderInfo.Flags.Usable | global::ColliderInfo.Flags.Shootable | global::ColliderInfo.Flags.Melee | global::ColliderInfo.Flags.Opaque;

	// Token: 0x02000A71 RID: 2673
	[Flags]
	public enum Flags
	{
		// Token: 0x040041D6 RID: 16854
		Usable = 1,
		// Token: 0x040041D7 RID: 16855
		Shootable = 2,
		// Token: 0x040041D8 RID: 16856
		Melee = 4,
		// Token: 0x040041D9 RID: 16857
		Opaque = 8,
		// Token: 0x040041DA RID: 16858
		Airflow = 16,
		// Token: 0x040041DB RID: 16859
		OnlyBlockBuildingBlock = 32,
		// Token: 0x040041DC RID: 16860
		Monument = 64,
		// Token: 0x040041DD RID: 16861
		Tunnels = 128,
		// Token: 0x040041DE RID: 16862
		AllowBuildInsideMesh = 256,
		// Token: 0x040041DF RID: 16863
		OnlyBlockDeployables = 512,
		// Token: 0x040041E0 RID: 16864
		OnlyEvaluatePreventBuildingInMonuments = 1024
	}
}
