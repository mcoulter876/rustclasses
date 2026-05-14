using System;
using ConVar;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018F6 RID: 6390
	public class BaseNPC2 : global::BaseCombatEntity
	{
		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06009314 RID: 37652 RVA: 0x00344EE8 File Offset: 0x003430E8
		public override bool IsNpc
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06009315 RID: 37653 RVA: 0x00344EEC File Offset: 0x003430EC
		public virtual bool IsAnimal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06009316 RID: 37654 RVA: 0x00344EF0 File Offset: 0x003430F0
		public override float RealisticMass
		{
			get
			{
				return this.mass;
			}
		}

		// Token: 0x06009317 RID: 37655 RVA: 0x00344EF8 File Offset: 0x003430F8
		public override float AntiHackVelocity()
		{
			return 10f;
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06009318 RID: 37656 RVA: 0x00344F00 File Offset: 0x00343100
		public string displayName
		{
			get
			{
				global::PrefabInformation prefabInformation = null;
				if (base.isServer)
				{
					prefabInformation = global::PrefabAttribute.server.Find<global::PrefabInformation>(this.prefabID);
				}
				if (prefabInformation == null)
				{
					if (ConVar.AI.logIssues)
					{
						Debug.LogError("PrefabInformation not found for " + this.Categorize() + ")");
					}
					return "NPC";
				}
				return prefabInformation.title.english;
			}
		}

		// Token: 0x06009319 RID: 37657 RVA: 0x00344F64 File Offset: 0x00343164
		public override void InitShared()
		{
			base.InitShared();
			if (!base.isServer)
			{
				return;
			}
			this.startHealth *= ConVar.AI.npcHealthMultiplier;
			this.startHealth = Mathf.Max(1f, this.startHealth);
			global::BaseEntity.Query.Server.AddBrain(this);
		}

		// Token: 0x0600931A RID: 37658 RVA: 0x00344FB4 File Offset: 0x003431B4
		public override void OnAttacked(global::HitInfo info)
		{
			base.OnAttacked(info);
			if (base.isServer && info.InitiatorPlayer && !info.damageTypes.IsMeleeType())
			{
				info.InitiatorPlayer.LifeStoryShotHit(info.Weapon);
			}
		}

		// Token: 0x0600931B RID: 37659 RVA: 0x00344FF0 File Offset: 0x003431F0
		public override void DestroyShared()
		{
			base.DestroyShared();
			if (!base.isServer)
			{
				return;
			}
			if (Application.isQuitting)
			{
				return;
			}
			global::BaseEntity.Query.Server.RemoveBrain(this);
		}

		// Token: 0x04008C94 RID: 35988
		[SerializeField]
		private float mass = 45f;
	}
}
