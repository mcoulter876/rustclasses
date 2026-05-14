using System;
using Rust;

// Token: 0x020009FF RID: 2559
public interface IEngineControllerUser : IEntity
{
	// Token: 0x060051C5 RID: 20933
	bool HasFlag(global::BaseEntity.Flags f);

	// Token: 0x060051C6 RID: 20934
	bool IsDead();

	// Token: 0x060051C7 RID: 20935
	void SetFlag(global::BaseEntity.Flags f, bool b, bool recursive = false, bool networkupdate = true);

	// Token: 0x060051C8 RID: 20936
	void Invoke(Action action, float time);

	// Token: 0x060051C9 RID: 20937
	void CancelInvoke(Action action);

	// Token: 0x060051CA RID: 20938
	void OnEngineStartFailed();

	// Token: 0x060051CB RID: 20939
	bool MeetsEngineRequirements();
}
