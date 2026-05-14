using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Oxide.Core;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x02001832 RID: 6194
	public class SimpleAIMemory
	{
		// Token: 0x06008F86 RID: 36742 RVA: 0x0032EA0C File Offset: 0x0032CC0C
		public void SetKnown(global::BaseEntity ent, global::BaseEntity owner, global::AIBrainSenses brainSenses)
		{
			if (Interface.CallHook("OnNpcTargetSense", owner, ent, brainSenses) != null)
			{
				return;
			}
			global::IAISenses iaisenses = owner as global::IAISenses;
			global::BasePlayer basePlayer = ent as global::BasePlayer;
			if (basePlayer != null && SimpleAIMemory.PlayerIgnoreList.Contains(basePlayer))
			{
				return;
			}
			bool flag = false;
			if (iaisenses != null && iaisenses.IsThreat(ent))
			{
				flag = true;
				if (brainSenses != null)
				{
					brainSenses.LastThreatTimestamp = UnityEngine.Time.realtimeSinceStartup;
				}
			}
			for (int i = 0; i < this.All.Count; i++)
			{
				if (this.All[i].Entity == ent)
				{
					SimpleAIMemory.SeenInfo seenInfo = this.All[i];
					seenInfo.Position = ent.transform.position;
					seenInfo.Timestamp = Mathf.Max(UnityEngine.Time.realtimeSinceStartup, seenInfo.Timestamp);
					this.All[i] = seenInfo;
					return;
				}
			}
			if (basePlayer != null)
			{
				if (ConVar.AI.ignoreplayers && !basePlayer.IsNpc)
				{
					return;
				}
				this.Players.Add(ent);
			}
			if (iaisenses != null)
			{
				if (iaisenses.IsTarget(ent))
				{
					this.Targets.Add(ent);
				}
				if (iaisenses.IsFriendly(ent))
				{
					this.Friendlies.Add(ent);
				}
				if (flag)
				{
					this.Threats.Add(ent);
				}
			}
			this.All.Add(new SimpleAIMemory.SeenInfo
			{
				Entity = ent,
				Position = ent.transform.position,
				Timestamp = UnityEngine.Time.realtimeSinceStartup
			});
		}

		// Token: 0x06008F87 RID: 36743 RVA: 0x0032EB80 File Offset: 0x0032CD80
		public void SetLOS(global::BaseEntity ent, bool flag)
		{
			if (ent == null)
			{
				return;
			}
			if (flag)
			{
				this.LOS.Add(ent);
				return;
			}
			this.LOS.Remove(ent);
		}

		// Token: 0x06008F88 RID: 36744 RVA: 0x0032EBAC File Offset: 0x0032CDAC
		public bool IsLOS(global::BaseEntity ent)
		{
			return this.LOS.Contains(ent);
		}

		// Token: 0x06008F89 RID: 36745 RVA: 0x0032EBBC File Offset: 0x0032CDBC
		public bool IsPlayerKnown(global::BasePlayer player)
		{
			return this.Players.Contains(player);
		}

		// Token: 0x06008F8A RID: 36746 RVA: 0x0032EBCC File Offset: 0x0032CDCC
		public void Forget(float secondsOld)
		{
			for (int i = 0; i < this.All.Count; i++)
			{
				if (UnityEngine.Time.realtimeSinceStartup - this.All[i].Timestamp >= secondsOld)
				{
					global::BaseEntity entity = this.All[i].Entity;
					if (entity != null)
					{
						if (entity is global::BasePlayer)
						{
							this.Players.Remove(entity);
						}
						this.Targets.Remove(entity);
						this.Threats.Remove(entity);
						this.Friendlies.Remove(entity);
						this.LOS.Remove(entity);
					}
					this.All.RemoveAt(i);
					i--;
				}
			}
		}

		// Token: 0x06008F8B RID: 36747 RVA: 0x0032EC84 File Offset: 0x0032CE84
		public static void AddIgnorePlayer(global::BasePlayer player)
		{
			if (SimpleAIMemory.PlayerIgnoreList.Contains(player))
			{
				return;
			}
			SimpleAIMemory.PlayerIgnoreList.Add(player);
		}

		// Token: 0x06008F8C RID: 36748 RVA: 0x0032ECA0 File Offset: 0x0032CEA0
		public static void RemoveIgnorePlayer(global::BasePlayer player)
		{
			SimpleAIMemory.PlayerIgnoreList.Remove(player);
		}

		// Token: 0x06008F8D RID: 36749 RVA: 0x0032ECB0 File Offset: 0x0032CEB0
		public static void ClearIgnoredPlayers()
		{
			SimpleAIMemory.PlayerIgnoreList.Clear();
		}

		// Token: 0x06008F8E RID: 36750 RVA: 0x0032ECBC File Offset: 0x0032CEBC
		public static string GetIgnoredPlayers()
		{
			string result;
			using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
			{
				textTable.AddColumns(new string[]
				{
					"Name",
					"Steam ID"
				});
				foreach (global::BasePlayer basePlayer in SimpleAIMemory.PlayerIgnoreList)
				{
					textTable.AddRow(new string[]
					{
						basePlayer.displayName,
						basePlayer.userID.ToString()
					});
				}
				result = textTable.ToString();
			}
			return result;
		}

		// Token: 0x04008958 RID: 35160
		public static HashSet<global::BasePlayer> PlayerIgnoreList = new HashSet<global::BasePlayer>();

		// Token: 0x04008959 RID: 35161
		[NonSerialized]
		public List<SimpleAIMemory.SeenInfo> All = new List<SimpleAIMemory.SeenInfo>();

		// Token: 0x0400895A RID: 35162
		[NonSerialized]
		public List<global::BaseEntity> Players = new List<global::BaseEntity>();

		// Token: 0x0400895B RID: 35163
		[NonSerialized]
		public HashSet<global::BaseEntity> LOS = new HashSet<global::BaseEntity>();

		// Token: 0x0400895C RID: 35164
		[NonSerialized]
		public List<global::BaseEntity> Targets = new List<global::BaseEntity>();

		// Token: 0x0400895D RID: 35165
		[NonSerialized]
		public List<global::BaseEntity> Threats = new List<global::BaseEntity>();

		// Token: 0x0400895E RID: 35166
		[NonSerialized]
		public List<global::BaseEntity> Friendlies = new List<global::BaseEntity>();

		// Token: 0x02001833 RID: 6195
		public struct SeenInfo
		{
			// Token: 0x0400895F RID: 35167
			public global::BaseEntity Entity;

			// Token: 0x04008960 RID: 35168
			public Vector3 Position;

			// Token: 0x04008961 RID: 35169
			public float Timestamp;

			// Token: 0x04008962 RID: 35170
			public float Danger;
		}
	}
}
