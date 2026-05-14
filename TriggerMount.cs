using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000B7E RID: 2942
public class TriggerMount : global::TriggerBase, IServerComponent
{
	// Token: 0x06005850 RID: 22608 RVA: 0x001F3A68 File Offset: 0x001F1C68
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
		global::BasePlayer basePlayer = baseEntity.ToPlayer();
		if (basePlayer == null || basePlayer.IsNpc)
		{
			return null;
		}
		return baseEntity.gameObject;
	}

	// Token: 0x06005851 RID: 22609 RVA: 0x001F3ABC File Offset: 0x001F1CBC
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		base.OnEntityEnter(ent);
		if (this.entryInfo == null)
		{
			this.entryInfo = new Dictionary<global::BaseEntity, global::TriggerMount.EntryInfo>();
		}
		this.entryInfo.Add(ent, new global::TriggerMount.EntryInfo(Time.time, ent.transform.position));
		base.Invoke(new Action(this.CheckForMount), 3.6f);
	}

	// Token: 0x06005852 RID: 22610 RVA: 0x001F3B1C File Offset: 0x001F1D1C
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		if (ent != null && this.entryInfo != null)
		{
			this.entryInfo.Remove(ent);
		}
		base.OnEntityLeave(ent);
	}

	// Token: 0x06005853 RID: 22611 RVA: 0x001F3B44 File Offset: 0x001F1D44
	private void CheckForMount()
	{
		if (this.entityContents == null || this.entryInfo == null)
		{
			return;
		}
		foreach (KeyValuePair<global::BaseEntity, global::TriggerMount.EntryInfo> keyValuePair in this.entryInfo)
		{
			global::BaseEntity key = keyValuePair.Key;
			if (key.IsValid())
			{
				global::TriggerMount.EntryInfo value = keyValuePair.Value;
				global::BasePlayer basePlayer = key.ToPlayer();
				bool flag = (basePlayer.IsAdmin || basePlayer.IsDeveloper) && basePlayer.IsFlying;
				if (basePlayer != null && basePlayer.IsAlive() && !flag)
				{
					bool flag2 = false;
					if (!basePlayer.isMounted && !basePlayer.IsSleeping() && value.entryTime + 3.5f < Time.time && Vector3.Distance(key.transform.position, value.entryPos) < 0.5f)
					{
						global::BaseVehicle componentInParent = base.GetComponentInParent<global::BaseVehicle>();
						if (componentInParent != null && !componentInParent.IsDead())
						{
							componentInParent.AttemptMount(basePlayer, true);
							flag2 = true;
						}
					}
					if (!flag2)
					{
						value.Set(Time.time, key.transform.position);
						base.Invoke(new Action(this.CheckForMount), 3.6f);
					}
				}
			}
		}
	}

	// Token: 0x04004617 RID: 17943
	private const float MOUNT_DELAY = 3.5f;

	// Token: 0x04004618 RID: 17944
	private const float MAX_MOVE = 0.5f;

	// Token: 0x04004619 RID: 17945
	private Dictionary<global::BaseEntity, global::TriggerMount.EntryInfo> entryInfo;

	// Token: 0x02000B7F RID: 2943
	private class EntryInfo
	{
		// Token: 0x06005855 RID: 22613 RVA: 0x001F3CBC File Offset: 0x001F1EBC
		public EntryInfo(float entryTime, Vector3 entryPos)
		{
			this.entryTime = entryTime;
			this.entryPos = entryPos;
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x001F3CD4 File Offset: 0x001F1ED4
		public void Set(float entryTime, Vector3 entryPos)
		{
			this.entryTime = entryTime;
			this.entryPos = entryPos;
		}

		// Token: 0x0400461A RID: 17946
		public float entryTime;

		// Token: 0x0400461B RID: 17947
		public Vector3 entryPos;
	}
}
