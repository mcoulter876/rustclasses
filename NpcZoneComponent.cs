using System;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001873 RID: 6259
	public class NpcZoneComponent : global::EntityComponent<global::BaseEntity>, IServerComponent
	{
		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x060090C2 RID: 37058 RVA: 0x00336868 File Offset: 0x00334A68
		// (set) Token: 0x060090C3 RID: 37059 RVA: 0x00336870 File Offset: 0x00334A70
		public NpcZone zone { get; private set; }

		// Token: 0x060090C4 RID: 37060 RVA: 0x0033687C File Offset: 0x00334A7C
		public override void InitShared()
		{
			if (!base.baseEntity.isServer)
			{
				return;
			}
			this.zone = NpcZone.GetForPoint(base.baseEntity, base.baseEntity.CenterPoint(), false);
			base.InitShared();
		}

		// Token: 0x060090C5 RID: 37061 RVA: 0x003368B0 File Offset: 0x00334AB0
		public void AbandonZone()
		{
			this.hasAbandonnedZone = true;
		}

		// Token: 0x060090C6 RID: 37062 RVA: 0x003368BC File Offset: 0x00334ABC
		public bool IsPointInsideZone(Vector3 point)
		{
			return this.zone == null || this.hasAbandonnedZone || this.zone.IsPointInside(base.baseEntity, point);
		}

		// Token: 0x060090C7 RID: 37063 RVA: 0x003368EC File Offset: 0x00334AEC
		public bool IsInSameZone(global::BaseEntity other)
		{
			if (this.zone == null || other == null)
			{
				return false;
			}
			NpcZoneComponent npcZoneComponent;
			if (other.TryGetComponent<NpcZoneComponent>(out npcZoneComponent))
			{
				return this.zone == npcZoneComponent.zone;
			}
			NpcZone forPoint = NpcZone.GetForPoint(other, other.CenterPoint(), false);
			return this.zone == forPoint;
		}

		// Token: 0x04008AAD RID: 35501
		private bool hasAbandonnedZone;
	}
}
