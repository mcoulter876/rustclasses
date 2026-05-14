using System;

// Token: 0x02000785 RID: 1925
public interface IAISenses
{
	// Token: 0x06004520 RID: 17696
	bool IsThreat(global::BaseEntity entity);

	// Token: 0x06004521 RID: 17697
	bool IsTarget(global::BaseEntity entity);

	// Token: 0x06004522 RID: 17698
	bool IsFriendly(global::BaseEntity entity);
}
