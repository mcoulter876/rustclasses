using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200097E RID: 2430
public class CH47DropZone : MonoBehaviour
{
	// Token: 0x06004F54 RID: 20308 RVA: 0x001CC4C4 File Offset: 0x001CA6C4
	public void Awake()
	{
		if (!global::CH47DropZone.dropZones.Contains(this))
		{
			global::CH47DropZone.dropZones.Add(this);
		}
	}

	// Token: 0x06004F55 RID: 20309 RVA: 0x001CC4E0 File Offset: 0x001CA6E0
	public static global::CH47DropZone GetClosest(Vector3 pos)
	{
		float num = float.PositiveInfinity;
		global::CH47DropZone result = null;
		foreach (global::CH47DropZone ch47DropZone in global::CH47DropZone.dropZones)
		{
			float num2 = Vector3Ex.Distance2D(pos, ch47DropZone.transform.position);
			if (num2 < num)
			{
				num = num2;
				result = ch47DropZone;
			}
		}
		return result;
	}

	// Token: 0x06004F56 RID: 20310 RVA: 0x001CC554 File Offset: 0x001CA754
	public void OnDestroy()
	{
		if (global::CH47DropZone.dropZones.Contains(this))
		{
			global::CH47DropZone.dropZones.Remove(this);
		}
	}

	// Token: 0x06004F57 RID: 20311 RVA: 0x001CC570 File Offset: 0x001CA770
	public float TimeSinceLastDrop()
	{
		return Time.time - this.lastDropTime;
	}

	// Token: 0x06004F58 RID: 20312 RVA: 0x001CC580 File Offset: 0x001CA780
	public void Used()
	{
		this.lastDropTime = Time.time;
	}

	// Token: 0x06004F59 RID: 20313 RVA: 0x001CC590 File Offset: 0x001CA790
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(base.transform.position, 5f);
	}

	// Token: 0x04003D16 RID: 15638
	public float lastDropTime;

	// Token: 0x04003D17 RID: 15639
	public static List<global::CH47DropZone> dropZones = new List<global::CH47DropZone>();
}
