using System;

// Token: 0x02000790 RID: 1936
public interface IAIAttack
{
	// Token: 0x06004541 RID: 17729
	void AttackTick(float delta, global::BaseEntity target, bool targetIsLOS);

	// Token: 0x06004542 RID: 17730
	global::BaseEntity GetBestTarget();

	// Token: 0x06004543 RID: 17731
	bool CanAttack(global::BaseEntity entity);

	// Token: 0x06004544 RID: 17732
	float EngagementRange();

	// Token: 0x06004545 RID: 17733
	bool IsTargetInRange(global::BaseEntity entity, out float dist);

	// Token: 0x06004546 RID: 17734
	bool CanSeeTarget(global::BaseEntity entity);

	// Token: 0x06004547 RID: 17735
	float GetAmmoFraction();

	// Token: 0x06004548 RID: 17736
	bool NeedsToReload();

	// Token: 0x06004549 RID: 17737
	bool Reload();

	// Token: 0x0600454A RID: 17738
	float CooldownDuration();

	// Token: 0x0600454B RID: 17739
	bool IsOnCooldown();

	// Token: 0x0600454C RID: 17740
	bool StartAttacking(global::BaseEntity entity);

	// Token: 0x0600454D RID: 17741
	void StopAttacking();
}
