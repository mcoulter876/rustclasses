using System;
using Network;
using UnityEngine;

// Token: 0x02000255 RID: 597
public class NPCHumanoidAnimController : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x06002735 RID: 10037 RVA: 0x000F79B8 File Offset: 0x000F5BB8
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("NPCHumanoidAnimController.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x06002736 RID: 10038 RVA: 0x000F79F8 File Offset: 0x000F5BF8
	// (set) Token: 0x06002737 RID: 10039 RVA: 0x000F7A1C File Offset: 0x000F5C1C
	public bool IsAiming
	{
		get
		{
			return base.baseEntity.flags.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
		set
		{
			base.baseEntity.SetFlag(global::BaseEntity.Flags.Reserved3, value, false, true);
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x06002738 RID: 10040 RVA: 0x000F7A34 File Offset: 0x000F5C34
	// (set) Token: 0x06002739 RID: 10041 RVA: 0x000F7A58 File Offset: 0x000F5C58
	public bool IsRelaxed
	{
		get
		{
			return base.baseEntity.flags.HasFlag(global::BaseEntity.Flags.Reserved4);
		}
		set
		{
			base.baseEntity.SetFlag(global::BaseEntity.Flags.Reserved4, value, false, true);
		}
	}

	// Token: 0x170002A2 RID: 674
	// (get) Token: 0x0600273A RID: 10042 RVA: 0x000F7A70 File Offset: 0x000F5C70
	// (set) Token: 0x0600273B RID: 10043 RVA: 0x000F7A94 File Offset: 0x000F5C94
	public bool IsCrouching
	{
		get
		{
			return base.baseEntity.flags.HasFlag(global::BaseEntity.Flags.Reserved5);
		}
		set
		{
			base.baseEntity.SetFlag(global::BaseEntity.Flags.Reserved5, value, false, true);
		}
	}

	// Token: 0x04001552 RID: 5458
	public const global::BaseEntity.Flags FLAG_IS_AIMING = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001553 RID: 5459
	private const global::BaseEntity.Flags FLAG_IS_RELAXED = global::BaseEntity.Flags.Reserved4;

	// Token: 0x04001554 RID: 5460
	private const global::BaseEntity.Flags FLAG_IS_CROUCHING = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001555 RID: 5461
	public Animator animator;

	// Token: 0x04001556 RID: 5462
	public Animator weaponAnimator;
}
