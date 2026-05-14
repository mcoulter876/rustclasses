using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using UnityEngine;

// Token: 0x020008FC RID: 2300
public class CombatLog
{
	// Token: 0x170005D5 RID: 1493
	// (get) Token: 0x06004CCA RID: 19658 RVA: 0x001BE3B8 File Offset: 0x001BC5B8
	// (set) Token: 0x06004CCB RID: 19659 RVA: 0x001BE3C0 File Offset: 0x001BC5C0
	public float LastActive { get; private set; }

	// Token: 0x06004CCC RID: 19660 RVA: 0x001BE3CC File Offset: 0x001BC5CC
	public CombatLog(global::BasePlayer player)
	{
		this.player = player;
	}

	// Token: 0x06004CCD RID: 19661 RVA: 0x001BE3DC File Offset: 0x001BC5DC
	public void Init()
	{
		this.storage = global::CombatLog.Get(this.player.userID);
		this.LastActive = this.storage.LastOrDefault<global::CombatLog.Event>().time;
	}

	// Token: 0x06004CCE RID: 19662 RVA: 0x001BE410 File Offset: 0x001BC610
	public void Save()
	{
	}

	// Token: 0x06004CCF RID: 19663 RVA: 0x001BE414 File Offset: 0x001BC614
	public void LogInvalid(global::BasePlayer player, global::AttackEntity weapon, string description)
	{
		this.Log(player, weapon, null, description, null, -1, -1f, null);
	}

	// Token: 0x06004CD0 RID: 19664 RVA: 0x001BE434 File Offset: 0x001BC634
	public void LogInvalid(global::HitInfo info, string description)
	{
		this.Log(info.Initiator, info.Weapon, info.HitEntity as global::BaseCombatEntity, description, info.ProjectilePrefab, info.ProjectileID, -1f, info);
	}

	// Token: 0x06004CD1 RID: 19665 RVA: 0x001BE474 File Offset: 0x001BC674
	public void LogAttack(global::HitInfo info, string description, float oldHealth = -1f)
	{
		this.Log(info.Initiator, info.Weapon, info.HitEntity as global::BaseCombatEntity, description, info.ProjectilePrefab, info.ProjectileID, oldHealth, info);
	}

	// Token: 0x06004CD2 RID: 19666 RVA: 0x001BE4B0 File Offset: 0x001BC6B0
	public void Log(global::BaseEntity attacker, global::AttackEntity weapon, global::BaseCombatEntity hitEntity, string description, global::Projectile projectilePrefab = null, int projectileId = -1, float healthOld = -1f, global::HitInfo hitInfo = null)
	{
		global::CombatLog.Event val = default(global::CombatLog.Event);
		float distance = 0f;
		if (hitInfo != null)
		{
			distance = (hitInfo.IsProjectile() ? hitInfo.ProjectileDistance : Vector3.Distance(hitInfo.PointStart, hitInfo.HitPositionWorld));
			global::BasePlayer basePlayer = hitInfo.Initiator as global::BasePlayer;
			if (basePlayer != null && hitInfo.HitEntity != hitInfo.Initiator)
			{
				val.attacker_dead = (basePlayer.IsDead() || basePlayer.IsWounded());
			}
		}
		float health_new = (hitEntity != null) ? hitEntity.Health() : 0f;
		val.time = UnityEngine.Time.realtimeSinceStartup;
		val.attacker_id = ((attacker != null && attacker.net != null) ? attacker.net.ID : default(NetworkableId)).Value;
		val.target_id = ((hitEntity != null && hitEntity.net != null) ? hitEntity.net.ID : default(NetworkableId)).Value;
		val.attacker = ((this.player == attacker) ? "you" : (((attacker != null) ? attacker.ShortPrefabName : null) ?? "N/A"));
		val.target = ((this.player == hitEntity) ? "you" : (((hitEntity != null) ? hitEntity.ShortPrefabName : null) ?? "N/A"));
		val.weapon = ((weapon != null) ? weapon.name : "N/A");
		val.ammo = ((projectilePrefab != null) ? ((projectilePrefab != null) ? projectilePrefab.name : null) : "N/A");
		val.bone = (((hitInfo != null) ? hitInfo.boneName : null) ?? "N/A");
		val.area = ((hitInfo != null) ? hitInfo.boneArea : ((global::HitArea)0));
		val.distance = distance;
		val.health_old = ((healthOld == -1f) ? 0f : healthOld);
		val.health_new = health_new;
		val.info = (description ?? string.Empty);
		val.proj_hits = ((hitInfo != null) ? hitInfo.ProjectileHits : 0);
		val.proj_integrity = ((hitInfo != null) ? hitInfo.ProjectileIntegrity : 0f);
		val.proj_travel = ((hitInfo != null) ? hitInfo.ProjectileTravelTime : 0f);
		val.proj_mismatch = ((hitInfo != null) ? hitInfo.ProjectileTrajectoryMismatch : 0f);
		global::BasePlayer basePlayer2 = attacker as global::BasePlayer;
		global::BasePlayer.FiredProjectile firedProjectile;
		if (basePlayer2 != null && projectilePrefab != null && basePlayer2.firedProjectiles.TryGetValue(projectileId, out firedProjectile))
		{
			val.desync = (int)(firedProjectile.desyncLifeTime * 1000f);
		}
		this.Log(val);
	}

	// Token: 0x06004CD3 RID: 19667 RVA: 0x001BE77C File Offset: 0x001BC97C
	private void Log(global::CombatLog.Event val)
	{
		this.LastActive = UnityEngine.Time.realtimeSinceStartup;
		if (this.storage == null)
		{
			return;
		}
		this.storage.Enqueue(val);
		int num = Mathf.Max(0, ConVar.Server.combatlogsize);
		while (this.storage.Count > num)
		{
			this.storage.Dequeue();
		}
	}

	// Token: 0x06004CD4 RID: 19668 RVA: 0x001BE7D4 File Offset: 0x001BC9D4
	public string Get(int count, NetworkableId filterByAttacker = default(NetworkableId), bool json = false, bool isAdmin = false, ulong requestingUser = 0UL)
	{
		if (this.storage == null)
		{
			return string.Empty;
		}
		if (this.storage.Count == 0 && !json)
		{
			return "Combat log empty.";
		}
		string result;
		using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
		{
			textTable.ShouldPadColumns = !json;
			textTable.AddColumn("time");
			textTable.AddColumn("attacker");
			if (isAdmin)
			{
				textTable.AddColumn("id");
			}
			textTable.AddColumn("target");
			if (isAdmin)
			{
				textTable.AddColumn("id");
			}
			textTable.AddColumn("weapon");
			textTable.AddColumn("ammo");
			textTable.AddColumn("area");
			textTable.AddColumn("distance");
			textTable.AddColumn("old_hp");
			textTable.AddColumn("new_hp");
			textTable.AddColumn("info");
			textTable.AddColumn("hits");
			textTable.AddColumn("integrity");
			textTable.AddColumn("travel");
			textTable.AddColumn("mismatch");
			textTable.AddColumn("desync");
			int num = this.storage.Count - count;
			int num2 = (this.player.IsAdmin || this.player.IsDeveloper) ? 0 : ConVar.Server.combatlogdelay;
			int num3 = 0;
			global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
			foreach (global::CombatLog.Event @event in this.storage)
			{
				if (num > 0)
				{
					num--;
				}
				else if ((!filterByAttacker.IsValid || @event.attacker_id == filterByAttacker.Value) && (!(activeGameMode != null) || activeGameMode.returnValidCombatlog || isAdmin || @event.proj_hits <= 0))
				{
					float num4 = UnityEngine.Time.realtimeSinceStartup - @event.time;
					if (num4 >= (float)num2)
					{
						string text = num4.ToString("0.00s");
						ulong num5 = @event.attacker_id;
						string text2 = num5.ToString();
						string text3 = @event.attacker;
						if (text3 == "player" && !isAdmin)
						{
							text3 = "player_" + text2;
						}
						num5 = @event.target_id;
						string text4 = num5.ToString();
						string text5 = @event.target;
						if (text5 == "player" && !isAdmin)
						{
							text5 = "player_" + text4;
						}
						string weapon = @event.weapon;
						string ammo = @event.ammo;
						string text6 = global::HitAreaUtil.Format(@event.area).ToLower();
						float num6 = @event.distance;
						string text7 = num6.ToString("0.0m");
						num6 = @event.health_old;
						string text8 = num6.ToString("0.0");
						num6 = @event.health_new;
						string text9 = num6.ToString("0.0");
						string text10 = @event.info;
						if (!this.player.IsDestroyed && this.player.userID == requestingUser && @event.attacker_dead)
						{
							text10 = "you died first (" + text10 + ")";
						}
						int num7 = @event.proj_hits;
						string text11 = num7.ToString();
						num6 = @event.proj_integrity;
						string text12 = num6.ToString("0.00");
						num6 = @event.proj_travel;
						string text13 = num6.ToString("0.00s");
						num6 = @event.proj_mismatch;
						string text14 = num6.ToString("0.00m");
						num7 = @event.desync;
						string text15 = num7.ToString();
						if (isAdmin)
						{
							textTable.AddRow(new string[]
							{
								text,
								text3,
								text2,
								text5,
								text4,
								weapon,
								ammo,
								text6,
								text7,
								text8,
								text9,
								text10,
								text11,
								text12,
								text13,
								text14,
								text15
							});
						}
						else
						{
							textTable.AddRow(new string[]
							{
								text,
								text3,
								text5,
								weapon,
								ammo,
								text6,
								text7,
								text8,
								text9,
								text10,
								text11,
								text12,
								text13,
								text14,
								text15
							});
						}
					}
					else
					{
						num3++;
					}
				}
			}
			string text16;
			if (json)
			{
				text16 = textTable.ToJson(true);
			}
			else
			{
				text16 = textTable.ToString();
				if (num3 > 0)
				{
					text16 = string.Concat(new string[]
					{
						text16,
						"+ ",
						num3.ToString(),
						" ",
						(num3 > 1) ? "events" : "event"
					});
					text16 = string.Concat(new string[]
					{
						text16,
						" in the last ",
						num2.ToString(),
						" ",
						(num2 > 1) ? "seconds" : "second"
					});
				}
			}
			result = text16;
		}
		return result;
	}

	// Token: 0x06004CD5 RID: 19669 RVA: 0x001BED00 File Offset: 0x001BCF00
	public static Queue<global::CombatLog.Event> Get(ulong id)
	{
		Queue<global::CombatLog.Event> queue;
		if (global::CombatLog.players.TryGetValue(id, out queue))
		{
			return queue;
		}
		queue = new Queue<global::CombatLog.Event>();
		global::CombatLog.players.Add(id, queue);
		return queue;
	}

	// Token: 0x04003A0C RID: 14860
	private const string selfname = "you";

	// Token: 0x04003A0D RID: 14861
	private const string noname = "N/A";

	// Token: 0x04003A0E RID: 14862
	private global::BasePlayer player;

	// Token: 0x04003A0F RID: 14863
	private Queue<global::CombatLog.Event> storage;

	// Token: 0x04003A11 RID: 14865
	private static Dictionary<ulong, Queue<global::CombatLog.Event>> players = new Dictionary<ulong, Queue<global::CombatLog.Event>>();

	// Token: 0x020008FD RID: 2301
	public struct Event
	{
		// Token: 0x04003A12 RID: 14866
		public float time;

		// Token: 0x04003A13 RID: 14867
		public ulong attacker_id;

		// Token: 0x04003A14 RID: 14868
		public ulong target_id;

		// Token: 0x04003A15 RID: 14869
		public string attacker;

		// Token: 0x04003A16 RID: 14870
		public string target;

		// Token: 0x04003A17 RID: 14871
		public string weapon;

		// Token: 0x04003A18 RID: 14872
		public string ammo;

		// Token: 0x04003A19 RID: 14873
		public string bone;

		// Token: 0x04003A1A RID: 14874
		public global::HitArea area;

		// Token: 0x04003A1B RID: 14875
		public float distance;

		// Token: 0x04003A1C RID: 14876
		public float health_old;

		// Token: 0x04003A1D RID: 14877
		public float health_new;

		// Token: 0x04003A1E RID: 14878
		public string info;

		// Token: 0x04003A1F RID: 14879
		public int proj_hits;

		// Token: 0x04003A20 RID: 14880
		public float proj_integrity;

		// Token: 0x04003A21 RID: 14881
		public float proj_travel;

		// Token: 0x04003A22 RID: 14882
		public float proj_mismatch;

		// Token: 0x04003A23 RID: 14883
		public int desync;

		// Token: 0x04003A24 RID: 14884
		public bool attacker_dead;
	}
}
