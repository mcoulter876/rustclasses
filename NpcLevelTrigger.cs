using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x0200186F RID: 6255
	public class NpcLevelTrigger : global::TriggerBase, IServerComponent
	{
		// Token: 0x06009095 RID: 37013 RVA: 0x00335C0C File Offset: 0x00333E0C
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
			if (!baseEntity.IsNonNpcPlayer())
			{
				return null;
			}
			if (baseEntity.isClient)
			{
				return null;
			}
			return baseEntity.gameObject;
		}

		// Token: 0x06009096 RID: 37014 RVA: 0x00335C5C File Offset: 0x00333E5C
		internal override void OnEntityEnter(global::BaseEntity ent)
		{
			base.OnEntityEnter(ent);
			global::BasePlayer item;
			if (ent.ToNonNpcPlayer(out item))
			{
				this.playersInside.Add(item);
			}
		}

		// Token: 0x06009097 RID: 37015 RVA: 0x00335C88 File Offset: 0x00333E88
		internal override void OnEntityLeave(global::BaseEntity ent)
		{
			base.OnEntityLeave(ent);
			global::BasePlayer item;
			if (ent.ToNonNpcPlayer(out item))
			{
				this.playersInside.Remove(item);
			}
		}

		// Token: 0x06009098 RID: 37016 RVA: 0x00335CB4 File Offset: 0x00333EB4
		private void OnDrawGizmosSelected()
		{
			if (base.transform.parent == null)
			{
				return;
			}
			NpcLevelScript npcLevelScript;
			if (!base.transform.parent.TryGetComponent<NpcLevelScript>(out npcLevelScript))
			{
				return;
			}
			npcLevelScript.OnDrawGizmosSelected();
		}

		// Token: 0x06009099 RID: 37017 RVA: 0x00335CF0 File Offset: 0x00333EF0
		private void OnValidate()
		{
			if (base.transform.parent == null)
			{
				return;
			}
			NpcLevelScript npcLevelScript;
			if (!base.transform.parent.TryGetComponent<NpcLevelScript>(out npcLevelScript))
			{
				return;
			}
			if (!npcLevelScript.linkedTriggers.Contains(this))
			{
				npcLevelScript.linkedTriggers.Add(this);
			}
		}

		// Token: 0x04008A93 RID: 35475
		private HashSet<global::BasePlayer> playersInside = new HashSet<global::BasePlayer>();
	}
}
