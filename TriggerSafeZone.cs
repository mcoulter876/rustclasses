using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B9C RID: 2972
public class TriggerSafeZone : global::TriggerBase
{
	// Token: 0x170006F5 RID: 1781
	// (get) Token: 0x060058E0 RID: 22752 RVA: 0x001F70F4 File Offset: 0x001F52F4
	// (set) Token: 0x060058E1 RID: 22753 RVA: 0x001F70FC File Offset: 0x001F52FC
	public Collider triggerCollider { get; private set; }

	// Token: 0x060058E2 RID: 22754 RVA: 0x001F7108 File Offset: 0x001F5308
	protected override void Awake()
	{
		base.Awake();
		this.triggerCollider = base.GetComponent<Collider>();
		base.InterestLayers |= 512;
	}

	// Token: 0x060058E3 RID: 22755 RVA: 0x001F7138 File Offset: 0x001F5338
	protected void OnEnable()
	{
		global::TriggerSafeZone.allSafeZones.Add(this);
	}

	// Token: 0x060058E4 RID: 22756 RVA: 0x001F7148 File Offset: 0x001F5348
	protected override void OnDisable()
	{
		base.OnDisable();
		global::TriggerSafeZone.allSafeZones.Remove(this);
	}

	// Token: 0x060058E5 RID: 22757 RVA: 0x001F715C File Offset: 0x001F535C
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
		if (baseEntity.isClient)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x060058E6 RID: 22758 RVA: 0x001F71A0 File Offset: 0x001F53A0
	public bool PassesHeightChecks(Vector3 entPos)
	{
		Vector3 position = base.transform.position;
		float num = Mathf.Abs(position.y - entPos.y);
		return (this.maxDepth == -1f || entPos.y >= position.y || num <= this.maxDepth) && (this.maxAltitude == -1f || entPos.y <= position.y || num <= this.maxAltitude);
	}

	// Token: 0x060058E7 RID: 22759 RVA: 0x001F721C File Offset: 0x001F541C
	public float GetSafeLevel(Vector3 pos)
	{
		if (!this.PassesHeightChecks(pos))
		{
			return 0f;
		}
		return 1f;
	}

	// Token: 0x04004692 RID: 18066
	public static List<global::TriggerSafeZone> allSafeZones = new List<global::TriggerSafeZone>();

	// Token: 0x04004693 RID: 18067
	public float maxDepth = 20f;

	// Token: 0x04004694 RID: 18068
	public float maxAltitude = -1f;
}
