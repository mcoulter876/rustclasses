using System;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine.Serialization;

// Token: 0x0200090A RID: 2314
public class ResourceEntity : global::BaseEntity
{
	// Token: 0x06004D0E RID: 19726 RVA: 0x001BF808 File Offset: 0x001BDA08
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.resource == null)
		{
			return;
		}
		this.health = info.msg.resource.health;
	}

	// Token: 0x06004D0F RID: 19727 RVA: 0x001BF838 File Offset: 0x001BDA38
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer && !this.skipDecorComponents)
		{
			global::DecorComponent[] components = global::PrefabAttribute.server.FindAll<global::DecorComponent>(this.prefabID);
			base.transform.ApplyDecorComponentsScaleOnly(components);
		}
	}

	// Token: 0x06004D10 RID: 19728 RVA: 0x001BF878 File Offset: 0x001BDA78
	public override void ServerInit()
	{
		base.ServerInit();
		this.resourceDispenser = base.GetComponent<global::ResourceDispenser>();
		if (this.health == 0f)
		{
			this.health = this.startHealth;
		}
	}

	// Token: 0x06004D11 RID: 19729 RVA: 0x001BF8A8 File Offset: 0x001BDAA8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.resource = Pool.Get<BaseResource>();
			info.msg.resource.health = this.Health();
		}
	}

	// Token: 0x06004D12 RID: 19730 RVA: 0x001BF8E0 File Offset: 0x001BDAE0
	public override float MaxHealth()
	{
		return this.startHealth;
	}

	// Token: 0x06004D13 RID: 19731 RVA: 0x001BF8E8 File Offset: 0x001BDAE8
	public override float Health()
	{
		return this.health;
	}

	// Token: 0x06004D14 RID: 19732 RVA: 0x001BF8F0 File Offset: 0x001BDAF0
	protected virtual void OnHealthChanged()
	{
	}

	// Token: 0x06004D15 RID: 19733 RVA: 0x001BF8F4 File Offset: 0x001BDAF4
	public override void OnAttacked(global::HitInfo info)
	{
		if (base.isServer && !this.isKilled)
		{
			if (Interface.CallHook("OnEntityTakeDamage", this, info) != null)
			{
				return;
			}
			if (this.resourceDispenser != null)
			{
				this.resourceDispenser.OnResourceDispenserAttacked(info);
			}
			if (!info.DidGather)
			{
				if (this.baseProtection)
				{
					this.baseProtection.Scale(info.damageTypes, 1f);
				}
				float num = info.damageTypes.Total();
				this.health -= num;
				if (this.health <= 0f)
				{
					this.OnDied(info);
					return;
				}
				this.OnHealthChanged();
			}
		}
	}

	// Token: 0x06004D16 RID: 19734 RVA: 0x001BF9A4 File Offset: 0x001BDBA4
	public virtual void OnDied(global::HitInfo info)
	{
		this.isKilled = true;
		Interface.CallHook("OnEntityDeath", this, info);
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06004D17 RID: 19735 RVA: 0x001BF9C4 File Offset: 0x001BDBC4
	public override float AntiHackPadding()
	{
		return 1f;
	}

	// Token: 0x04003A4C RID: 14924
	[FormerlySerializedAs("health")]
	public float startHealth;

	// Token: 0x04003A4D RID: 14925
	[FormerlySerializedAs("protection")]
	public global::ProtectionProperties baseProtection;

	// Token: 0x04003A4E RID: 14926
	public float health;

	// Token: 0x04003A4F RID: 14927
	public bool skipDecorComponents;

	// Token: 0x04003A50 RID: 14928
	public global::ResourceDispenser resourceDispenser;

	// Token: 0x04003A51 RID: 14929
	[NonSerialized]
	protected bool isKilled;
}
