using System;
using ConVar;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001841 RID: 6209
	public class ScientistSpawner : global::SpawnGroup
	{
		// Token: 0x06008FDB RID: 36827 RVA: 0x003302CC File Offset: 0x0032E4CC
		protected override void Spawn(int numToSpawn)
		{
			if (!ConVar.AI.npc_enable)
			{
				return;
			}
			if (base.currentPopulation == this.maxPopulation)
			{
				this._lastSpawnCallHadMaxAliveMembers = true;
				this._lastSpawnCallHadAliveMembers = true;
				return;
			}
			if (this._lastSpawnCallHadMaxAliveMembers)
			{
				this._nextForcedRespawn = UnityEngine.Time.time + 2200f;
			}
			if (UnityEngine.Time.time < this._nextForcedRespawn)
			{
				if (base.currentPopulation == 0 && this._lastSpawnCallHadAliveMembers)
				{
					this._lastSpawnCallHadMaxAliveMembers = false;
					this._lastSpawnCallHadAliveMembers = false;
					return;
				}
				if (base.currentPopulation > 0)
				{
					this._lastSpawnCallHadMaxAliveMembers = false;
					this._lastSpawnCallHadAliveMembers = (base.currentPopulation > 0);
					return;
				}
			}
			this._lastSpawnCallHadMaxAliveMembers = false;
			this._lastSpawnCallHadAliveMembers = (base.currentPopulation > 0);
			base.Spawn(numToSpawn);
		}

		// Token: 0x06008FDC RID: 36828 RVA: 0x00330380 File Offset: 0x0032E580
		protected override void PostSpawnProcess(global::BaseEntity entity, global::BaseSpawnPoint spawnPoint)
		{
		}

		// Token: 0x06008FDD RID: 36829 RVA: 0x00330384 File Offset: 0x0032E584
		protected override void OnDrawGizmos()
		{
			base.OnDrawGizmos();
			if (this.LookAtInterestPointsStationary != null && this.LookAtInterestPointsStationary.Length != 0)
			{
				Gizmos.color = Color.magenta - new Color(0f, 0f, 0f, 0.5f);
				foreach (Transform transform in this.LookAtInterestPointsStationary)
				{
					if (transform != null)
					{
						Gizmos.DrawSphere(transform.position, 0.1f);
						Gizmos.DrawLine(base.transform.position, transform.position);
					}
				}
			}
		}

		// Token: 0x040089AE RID: 35246
		[Header("Scientist Spawner")]
		public bool Mobile = true;

		// Token: 0x040089AF RID: 35247
		public bool NeverMove;

		// Token: 0x040089B0 RID: 35248
		public bool SpawnHostile;

		// Token: 0x040089B1 RID: 35249
		public bool OnlyAggroMarkedTargets = true;

		// Token: 0x040089B2 RID: 35250
		public bool IsPeacekeeper = true;

		// Token: 0x040089B3 RID: 35251
		public bool IsBandit;

		// Token: 0x040089B4 RID: 35252
		public bool IsMilitaryTunnelLab;

		// Token: 0x040089B5 RID: 35253
		public WaypointSet Waypoints;

		// Token: 0x040089B6 RID: 35254
		public Transform[] LookAtInterestPointsStationary;

		// Token: 0x040089B7 RID: 35255
		public Vector2 RadioEffectRepeatRange = new Vector2(10f, 15f);

		// Token: 0x040089B8 RID: 35256
		public global::Model Model;

		// Token: 0x040089B9 RID: 35257
		[SerializeField]
		private AiLocationManager _mgr;

		// Token: 0x040089BA RID: 35258
		private float _nextForcedRespawn = float.PositiveInfinity;

		// Token: 0x040089BB RID: 35259
		private bool _lastSpawnCallHadAliveMembers;

		// Token: 0x040089BC RID: 35260
		private bool _lastSpawnCallHadMaxAliveMembers;
	}
}
