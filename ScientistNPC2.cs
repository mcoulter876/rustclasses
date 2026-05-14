using System;
using Prefabs.Misc;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001892 RID: 6290
	[global::SoftRequireComponent(typeof(Scientist2FSM))]
	public class ScientistNPC2 : BaseNPC2
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06009157 RID: 37207 RVA: 0x0033B4A4 File Offset: 0x003396A4
		public override bool IsAnimal
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06009158 RID: 37208 RVA: 0x0033B4A8 File Offset: 0x003396A8
		public override string Categorize()
		{
			return "Scientist2";
		}

		// Token: 0x06009159 RID: 37209 RVA: 0x0033B4B0 File Offset: 0x003396B0
		public override void OnAttacked(global::HitInfo info)
		{
			base.OnAttacked(info);
		}

		// Token: 0x0600915A RID: 37210 RVA: 0x0033B4BC File Offset: 0x003396BC
		public override void ScaleDamage(global::HitInfo info)
		{
			base.ScaleDamage(info);
			if (this.canBeHeadshot && info.damageProperties)
			{
				info.damageProperties.ScaleDamage(info);
			}
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x0600915B RID: 37211 RVA: 0x0033B4E8 File Offset: 0x003396E8
		// (set) Token: 0x0600915C RID: 37212 RVA: 0x0033B50C File Offset: 0x0033970C
		public override Vector3 ServerNavMeshPos
		{
			get
			{
				Vector3 serverWorldPosition = this.ServerWorldPosition;
				return this.WorldToNavMeshSpace.MultiplyPoint(serverWorldPosition);
			}
			set
			{
				this.ServerWorldPosition = this.NavMeshToWorldSpace.MultiplyPoint(value);
			}
		}

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x0600915D RID: 37213 RVA: 0x0033B530 File Offset: 0x00339730
		public override Matrix4x4 WorldToNavMeshSpace
		{
			get
			{
				Prefabs.Misc.GhostShip ghostShip = base.GetParentEntity() as Prefabs.Misc.GhostShip;
				if (ghostShip)
				{
					return ghostShip.WorldToNavMeshSpace;
				}
				return base.WorldToNavMeshSpace;
			}
		}

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x0600915E RID: 37214 RVA: 0x0033B560 File Offset: 0x00339760
		public override Matrix4x4 NavMeshToWorldSpace
		{
			get
			{
				Prefabs.Misc.GhostShip ghostShip = base.GetParentEntity() as Prefabs.Misc.GhostShip;
				if (ghostShip)
				{
					return ghostShip.NavMeshToWorldSpace;
				}
				return base.NavMeshToWorldSpace;
			}
		}

		// Token: 0x04008B3C RID: 35644
		public bool canBeHeadshot = true;
	}
}
