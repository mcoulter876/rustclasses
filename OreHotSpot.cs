using System;

// Token: 0x020003F9 RID: 1017
public class OreHotSpot : global::BaseCombatEntity, global::ILOD
{
	// Token: 0x060036C2 RID: 14018 RVA: 0x00159AE0 File Offset: 0x00157CE0
	public void OreOwner(global::OreResourceEntity newOwner)
	{
		this.owner = newOwner;
	}

	// Token: 0x060036C3 RID: 14019 RVA: 0x00159AEC File Offset: 0x00157CEC
	public override void ServerInit()
	{
		base.ServerInit();
	}

	// Token: 0x060036C4 RID: 14020 RVA: 0x00159AF4 File Offset: 0x00157CF4
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (base.isClient)
		{
			return;
		}
		if (this.owner)
		{
			this.owner.OnAttacked(info);
		}
	}

	// Token: 0x060036C5 RID: 14021 RVA: 0x00159B20 File Offset: 0x00157D20
	public override void OnDied(global::HitInfo info)
	{
		this.FireFinishEffect();
		base.OnDied(info);
	}

	// Token: 0x060036C6 RID: 14022 RVA: 0x00159B30 File Offset: 0x00157D30
	public void FireFinishEffect()
	{
		if (this.finishEffect.isValid)
		{
			global::Effect.server.Run(this.finishEffect.resourcePath, base.transform.position, base.transform.forward, null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x04002275 RID: 8821
	public float visualDistance = 20f;

	// Token: 0x04002276 RID: 8822
	public global::GameObjectRef visualEffect;

	// Token: 0x04002277 RID: 8823
	public global::GameObjectRef finishEffect;

	// Token: 0x04002278 RID: 8824
	public global::GameObjectRef damageEffect;

	// Token: 0x04002279 RID: 8825
	public global::OreResourceEntity owner;
}
