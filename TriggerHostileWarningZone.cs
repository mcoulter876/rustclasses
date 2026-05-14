using System;
using UnityEngine;

// Token: 0x02000B77 RID: 2935
public class TriggerHostileWarningZone : global::TriggerBase
{
	// Token: 0x170006EA RID: 1770
	// (get) Token: 0x06005830 RID: 22576 RVA: 0x001F3258 File Offset: 0x001F1458
	// (set) Token: 0x06005831 RID: 22577 RVA: 0x001F3260 File Offset: 0x001F1460
	public Collider triggerCollider { get; private set; }

	// Token: 0x06005832 RID: 22578 RVA: 0x001F326C File Offset: 0x001F146C
	protected override void Awake()
	{
		base.Awake();
		this.triggerCollider = base.GetComponent<Collider>();
	}

	// Token: 0x06005833 RID: 22579 RVA: 0x001F3280 File Offset: 0x001F1480
	protected void OnEnable()
	{
		this.ResizeTrigger();
	}

	// Token: 0x06005834 RID: 22580 RVA: 0x001F3288 File Offset: 0x001F1488
	public void ResizeTrigger()
	{
		if (this.TargetGameObject == null)
		{
			return;
		}
		global::BaseEntity baseEntity = this.TargetGameObject.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return;
		}
		global::IHostileWarningEntity hostileWarningEntity = baseEntity as global::IHostileWarningEntity;
		if (hostileWarningEntity != null)
		{
			SphereCollider sphereCollider = this.triggerCollider as SphereCollider;
			if (sphereCollider != null)
			{
				sphereCollider.radius = hostileWarningEntity.WarningRange();
			}
		}
	}

	// Token: 0x06005835 RID: 22581 RVA: 0x001F32E8 File Offset: 0x001F14E8
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BaseEntity baseEntity = obj.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06005836 RID: 22582 RVA: 0x001F3324 File Offset: 0x001F1524
	public bool WarningEnabled(global::BaseEntity forEntity)
	{
		if (this.TargetGameObject == null)
		{
			return true;
		}
		global::BaseEntity baseEntity = this.TargetGameObject.ToBaseEntity(false);
		if (baseEntity == null)
		{
			return true;
		}
		global::IHostileWarningEntity hostileWarningEntity = baseEntity as global::IHostileWarningEntity;
		return hostileWarningEntity == null || hostileWarningEntity.WarningEnabled(forEntity);
	}

	// Token: 0x040045FA RID: 17914
	public GameObject TargetGameObject;
}
