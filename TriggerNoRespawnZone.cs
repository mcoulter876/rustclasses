using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B80 RID: 2944
[RequireComponent(typeof(SphereCollider))]
public class TriggerNoRespawnZone : global::TriggerBase
{
	// Token: 0x06005857 RID: 22615 RVA: 0x001F3CE4 File Offset: 0x001F1EE4
	protected override void Awake()
	{
		base.Awake();
		this.sphereCollider = base.GetComponent<SphereCollider>();
		this.radiusSqr = this.sphereCollider.radius * this.sphereCollider.radius;
	}

	// Token: 0x06005858 RID: 22616 RVA: 0x001F3D18 File Offset: 0x001F1F18
	protected void OnEnable()
	{
		global::TriggerNoRespawnZone.allNRZones.Add(this);
	}

	// Token: 0x06005859 RID: 22617 RVA: 0x001F3D28 File Offset: 0x001F1F28
	protected override void OnDisable()
	{
		base.OnDisable();
		global::TriggerNoRespawnZone.allNRZones.Remove(this);
	}

	// Token: 0x0600585A RID: 22618 RVA: 0x001F3D3C File Offset: 0x001F1F3C
	internal override GameObject InterestedInObject(GameObject obj)
	{
		obj = base.InterestedInObject(obj);
		if (obj == null)
		{
			return null;
		}
		global::BasePlayer basePlayer = obj.ToBaseEntity(false) as global::BasePlayer;
		if (basePlayer == null)
		{
			return null;
		}
		if (basePlayer.isClient)
		{
			return null;
		}
		return basePlayer.gameObject;
	}

	// Token: 0x0600585B RID: 22619 RVA: 0x001F3D88 File Offset: 0x001F1F88
	public static bool InAnyNoRespawnZone(Vector3 theirPos)
	{
		for (int i = 0; i < global::TriggerNoRespawnZone.allNRZones.Count; i++)
		{
			if (global::TriggerNoRespawnZone.allNRZones[i].InNoRespawnZone(theirPos, true))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600585C RID: 22620 RVA: 0x001F3DC4 File Offset: 0x001F1FC4
	public bool InNoRespawnZone(Vector3 theirPos, bool checkRadius)
	{
		Vector3 vector = base.transform.position + this.sphereCollider.center;
		if (checkRadius && Vector3.SqrMagnitude(vector - theirPos) > this.radiusSqr)
		{
			return false;
		}
		float num = Mathf.Abs(vector.y - theirPos.y);
		return (this.maxDepth == -1f || theirPos.y >= vector.y || num <= this.maxDepth) && (this.maxAltitude == -1f || theirPos.y <= vector.y || num <= this.maxAltitude);
	}

	// Token: 0x0400461C RID: 17948
	public static List<global::TriggerNoRespawnZone> allNRZones = new List<global::TriggerNoRespawnZone>();

	// Token: 0x0400461D RID: 17949
	public float maxDepth = 20f;

	// Token: 0x0400461E RID: 17950
	public float maxAltitude = -1f;

	// Token: 0x0400461F RID: 17951
	private SphereCollider sphereCollider;

	// Token: 0x04004620 RID: 17952
	private float radiusSqr;
}
