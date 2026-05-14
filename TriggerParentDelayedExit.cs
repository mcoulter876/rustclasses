using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000B8D RID: 2957
public class TriggerParentDelayedExit : global::TriggerParent
{
	// Token: 0x060058A2 RID: 22690 RVA: 0x001F5D2C File Offset: 0x001F3F2C
	internal override void OnEntityEnter(global::BaseEntity ent)
	{
		ListDictionary<global::BaseEntity, global::TriggerParentDelayedExit.TrackedEntityData> listDictionary = this.entityContentsWaitingForLeave;
		if (listDictionary != null && listDictionary.Contains(ent))
		{
			this.entityContentsWaitingForLeave.Remove(ent);
		}
		base.OnEntityEnter(ent);
	}

	// Token: 0x060058A3 RID: 22691 RVA: 0x001F5D58 File Offset: 0x001F3F58
	internal override void OnEntityLeave(global::BaseEntity ent)
	{
		if (global::TriggerParentDelayedExit.disable_delayed_exit)
		{
			base.OnEntityLeave(ent);
			return;
		}
		if (ent.IsForceUpdatingTriggers)
		{
			base.OnEntityLeave(ent);
			return;
		}
		global::BasePlayer basePlayer = ent as global::BasePlayer;
		if (basePlayer != null && (basePlayer.IsDead() || this.PlayerCanReparent(basePlayer)))
		{
			base.OnEntityLeave(ent);
			return;
		}
		if (this.entityContentsWaitingForLeave == null)
		{
			this.entityContentsWaitingForLeave = new ListDictionary<global::BaseEntity, global::TriggerParentDelayedExit.TrackedEntityData>();
		}
		if (!this.entityContentsWaitingForLeave.Contains(ent))
		{
			this.entityContentsWaitingForLeave.Add(ent, new global::TriggerParentDelayedExit.TrackedEntityData
			{
				SinceTriggerPhysicsExit = 0f
			});
		}
		else
		{
			this.entityContentsWaitingForLeave[ent] = new global::TriggerParentDelayedExit.TrackedEntityData
			{
				SinceTriggerPhysicsExit = 0f
			};
		}
		if (this.UpdateTick == null)
		{
			this.UpdateTick = new Action(this.TickLeaveContents);
		}
		if (!base.IsInvoking(this.UpdateTick))
		{
			base.InvokeRepeating(this.UpdateTick, 0f, 0f);
		}
	}

	// Token: 0x060058A4 RID: 22692 RVA: 0x001F5E54 File Offset: 0x001F4054
	internal override void OnEmpty()
	{
		base.OnEmpty();
		if (!base.IsBeingDisabled)
		{
			return;
		}
		if (this.entityContentsWaitingForLeave == null)
		{
			return;
		}
		foreach (KeyValuePair<global::BaseEntity, global::TriggerParentDelayedExit.TrackedEntityData> keyValuePair in this.entityContentsWaitingForLeave)
		{
			global::BaseEntity baseEntity;
			global::TriggerParentDelayedExit.TrackedEntityData trackedEntityData;
			keyValuePair.Deconstruct(out baseEntity, out trackedEntityData);
			global::BaseEntity ent = baseEntity;
			base.OnEntityLeave(ent);
		}
		this.entityContentsWaitingForLeave = null;
		base.CancelInvoke(this.UpdateTick);
	}

	// Token: 0x060058A5 RID: 22693 RVA: 0x001F5EDC File Offset: 0x001F40DC
	private bool PlayerCanReparent(global::BasePlayer p)
	{
		global::TriggerParent triggerParent = p.FindSuitableParent();
		return triggerParent && triggerParent != this;
	}

	// Token: 0x060058A6 RID: 22694 RVA: 0x001F5F04 File Offset: 0x001F4104
	private void TickLeaveContents()
	{
		BufferList<global::BaseEntity> keys = this.entityContentsWaitingForLeave.Keys;
		BufferList<global::TriggerParentDelayedExit.TrackedEntityData> values = this.entityContentsWaitingForLeave.Values;
		for (int i = 0; i < this.entityContentsWaitingForLeave.Count; i++)
		{
			global::BaseEntity baseEntity = keys[i];
			if (baseEntity == null)
			{
				this.entityContentsWaitingForLeave.RemoveAt(i);
				i--;
			}
			else if (global::TriggerParentDelayedExit.disable_delayed_exit)
			{
				this.<TickLeaveContents>g__RemoveTickedEnt|8_0(baseEntity, ref i);
			}
			else
			{
				global::TriggerParentDelayedExit.TrackedEntityData trackedEntityData = values[i];
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && this.PlayerCanReparent(basePlayer))
				{
					this.<TickLeaveContents>g__RemoveTickedEnt|8_0(baseEntity, ref i);
				}
				else if (!this.ShouldParent(baseEntity, false))
				{
					this.<TickLeaveContents>g__RemoveTickedEnt|8_0(baseEntity, ref i);
				}
				else if (!this.doClippingCheck && this.IsClipping(baseEntity) && !(baseEntity is global::BaseCorpse))
				{
					this.<TickLeaveContents>g__RemoveTickedEnt|8_0(baseEntity, ref i);
				}
				else if (trackedEntityData.SinceTriggerPhysicsExit > 1f)
				{
					this.<TickLeaveContents>g__RemoveTickedEnt|8_0(baseEntity, ref i);
				}
				else
				{
					values[i] = trackedEntityData;
				}
			}
		}
		if (this.entityContentsWaitingForLeave.Count == 0)
		{
			this.entityContentsWaitingForLeave = null;
			base.CancelInvoke(this.UpdateTick);
		}
	}

	// Token: 0x060058A8 RID: 22696 RVA: 0x001F6034 File Offset: 0x001F4234
	[CompilerGenerated]
	private void <TickLeaveContents>g__RemoveTickedEnt|8_0(global::BaseEntity ent, ref int i)
	{
		base.OnEntityLeave(ent);
		this.entityContentsWaitingForLeave.RemoveAt(i);
		i--;
	}

	// Token: 0x04004663 RID: 18019
	[ServerVar(Help = "Makes TriggerParentDelayedExit act as a TriggerParent again")]
	public static bool disable_delayed_exit;

	// Token: 0x04004664 RID: 18020
	private ListDictionary<global::BaseEntity, global::TriggerParentDelayedExit.TrackedEntityData> entityContentsWaitingForLeave;

	// Token: 0x04004665 RID: 18021
	private Action UpdateTick;

	// Token: 0x02000B8E RID: 2958
	private struct TrackedEntityData
	{
		// Token: 0x04004666 RID: 18022
		public TimeSince SinceTriggerPhysicsExit;
	}
}
