using System;

// Token: 0x020004F9 RID: 1273
public class AIPoint : global::BaseMonoBehaviour
{
	// Token: 0x06003C06 RID: 15366 RVA: 0x00170074 File Offset: 0x0016E274
	public bool InUse()
	{
		return this.currentUser != null;
	}

	// Token: 0x06003C07 RID: 15367 RVA: 0x00170084 File Offset: 0x0016E284
	public bool IsUsedBy(global::BaseEntity user)
	{
		return this.InUse() && !(user == null) && user == this.currentUser;
	}

	// Token: 0x06003C08 RID: 15368 RVA: 0x001700A8 File Offset: 0x0016E2A8
	public bool CanBeUsedBy(global::BaseEntity user)
	{
		return (user != null && this.currentUser == user) || !this.InUse();
	}

	// Token: 0x06003C09 RID: 15369 RVA: 0x001700CC File Offset: 0x0016E2CC
	public void SetUsedBy(global::BaseEntity user, float duration = 5f)
	{
		this.currentUser = user;
		base.CancelInvoke(new Action(this.ClearUsed));
		base.Invoke(new Action(this.ClearUsed), duration);
	}

	// Token: 0x06003C0A RID: 15370 RVA: 0x001700FC File Offset: 0x0016E2FC
	public void SetUsedBy(global::BaseEntity user)
	{
		this.currentUser = user;
	}

	// Token: 0x06003C0B RID: 15371 RVA: 0x00170108 File Offset: 0x0016E308
	public void ClearUsed()
	{
		this.currentUser = null;
	}

	// Token: 0x06003C0C RID: 15372 RVA: 0x00170114 File Offset: 0x0016E314
	public void ClearIfUsedBy(global::BaseEntity user)
	{
		if (this.currentUser == user)
		{
			this.ClearUsed();
		}
	}

	// Token: 0x040026F5 RID: 9973
	private global::BaseEntity currentUser;
}
