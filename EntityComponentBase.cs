using System;
using Network;

// Token: 0x020007F9 RID: 2041
public class EntityComponentBase : global::BaseMonoBehaviour
{
	// Token: 0x060047ED RID: 18413 RVA: 0x001A88DC File Offset: 0x001A6ADC
	public virtual global::BaseEntity GetBaseEntity()
	{
		return null;
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x001A88E0 File Offset: 0x001A6AE0
	public virtual void InitShared()
	{
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x001A88E4 File Offset: 0x001A6AE4
	public virtual void ResetState()
	{
	}

	// Token: 0x060047F0 RID: 18416 RVA: 0x001A88E8 File Offset: 0x001A6AE8
	public virtual void DestroyShared()
	{
	}

	// Token: 0x060047F1 RID: 18417 RVA: 0x001A88EC File Offset: 0x001A6AEC
	public virtual void SaveComponent(global::BaseNetworkable.SaveInfo info)
	{
	}

	// Token: 0x060047F2 RID: 18418 RVA: 0x001A88F0 File Offset: 0x001A6AF0
	public virtual void LoadComponent(global::BaseNetworkable.LoadInfo info)
	{
	}

	// Token: 0x060047F3 RID: 18419 RVA: 0x001A88F4 File Offset: 0x001A6AF4
	public virtual void OnAttacked(global::HitInfo hitInfo)
	{
	}

	// Token: 0x060047F4 RID: 18420 RVA: 0x001A88F8 File Offset: 0x001A6AF8
	public virtual void Hurt(global::HitInfo hitInfo)
	{
	}

	// Token: 0x060047F5 RID: 18421 RVA: 0x001A88FC File Offset: 0x001A6AFC
	public virtual bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		return false;
	}

	// Token: 0x060047F6 RID: 18422 RVA: 0x001A8900 File Offset: 0x001A6B00
	public virtual bool OnDied(global::HitInfo info)
	{
		return true;
	}
}
