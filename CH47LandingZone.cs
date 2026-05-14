using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000981 RID: 2433
public class CH47LandingZone : MonoBehaviour
{
	// Token: 0x170005FC RID: 1532
	// (get) Token: 0x06004F8D RID: 20365 RVA: 0x001CD9A8 File Offset: 0x001CBBA8
	public static bool HasAnyLandingZones
	{
		get
		{
			return !global::CH47LandingZone.landingZones.IsNullOrEmpty<global::CH47LandingZone>();
		}
	}

	// Token: 0x06004F8E RID: 20366 RVA: 0x001CD9B8 File Offset: 0x001CBBB8
	public void Awake()
	{
		if (!global::CH47LandingZone.landingZones.Contains(this))
		{
			global::CH47LandingZone.landingZones.Add(this);
		}
	}

	// Token: 0x06004F8F RID: 20367 RVA: 0x001CD9D4 File Offset: 0x001CBBD4
	public static global::CH47LandingZone GetClosest(Vector3 pos)
	{
		float num = float.PositiveInfinity;
		global::CH47LandingZone result = null;
		foreach (global::CH47LandingZone ch47LandingZone in global::CH47LandingZone.landingZones)
		{
			float num2 = Vector3Ex.Distance2D(pos, ch47LandingZone.transform.position);
			if (num2 < num)
			{
				num = num2;
				result = ch47LandingZone;
			}
		}
		return result;
	}

	// Token: 0x06004F90 RID: 20368 RVA: 0x001CDA48 File Offset: 0x001CBC48
	public void OnDestroy()
	{
		if (global::CH47LandingZone.landingZones.Contains(this))
		{
			global::CH47LandingZone.landingZones.Remove(this);
		}
	}

	// Token: 0x06004F91 RID: 20369 RVA: 0x001CDA64 File Offset: 0x001CBC64
	public float TimeSinceLastDrop()
	{
		return Time.time - this.lastDropTime;
	}

	// Token: 0x06004F92 RID: 20370 RVA: 0x001CDA74 File Offset: 0x001CBC74
	public void Used()
	{
		this.lastDropTime = Time.time;
	}

	// Token: 0x06004F93 RID: 20371 RVA: 0x001CDA84 File Offset: 0x001CBC84
	public void OnDrawGizmos()
	{
		Color magenta = Color.magenta;
		magenta.a = 0.25f;
		Gizmos.color = magenta;
		global::GizmosUtil.DrawCircleY(base.transform.position, 6f);
		magenta.a = 1f;
		Gizmos.color = magenta;
		global::GizmosUtil.DrawWireCircleY(base.transform.position, 6f);
	}

	// Token: 0x04003D35 RID: 15669
	public float lastDropTime;

	// Token: 0x04003D36 RID: 15670
	public static List<global::CH47LandingZone> landingZones = new List<global::CH47LandingZone>();

	// Token: 0x04003D37 RID: 15671
	public float dropoffScale = 1f;
}
