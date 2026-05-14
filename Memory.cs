using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.Ai
{
	// Token: 0x0200183D RID: 6205
	public class Memory
	{
		// Token: 0x06008FCF RID: 36815 RVA: 0x0032FBBC File Offset: 0x0032DDBC
		public Memory.SeenInfo Update(global::BaseEntity entity, float score, Vector3 direction, float dot, float distanceSqr, byte lineOfSight, bool updateLastHurtUsTime, float lastHurtUsTime, out Memory.ExtendedInfo extendedInfo)
		{
			return this.Update(entity, entity.ServerPosition, score, direction, dot, distanceSqr, lineOfSight, updateLastHurtUsTime, lastHurtUsTime, out extendedInfo);
		}

		// Token: 0x06008FD0 RID: 36816 RVA: 0x0032FBE4 File Offset: 0x0032DDE4
		public Memory.SeenInfo Update(global::BaseEntity entity, Vector3 position, float score, Vector3 direction, float dot, float distanceSqr, byte lineOfSight, bool updateLastHurtUsTime, float lastHurtUsTime, out Memory.ExtendedInfo extendedInfo)
		{
			extendedInfo = default(Memory.ExtendedInfo);
			bool flag = false;
			for (int i = 0; i < this.AllExtended.Count; i++)
			{
				if (this.AllExtended[i].Entity == entity)
				{
					Memory.ExtendedInfo extendedInfo2 = this.AllExtended[i];
					extendedInfo2.Direction = direction;
					extendedInfo2.Dot = dot;
					extendedInfo2.DistanceSqr = distanceSqr;
					extendedInfo2.LineOfSight = lineOfSight;
					if (updateLastHurtUsTime)
					{
						extendedInfo2.LastHurtUsTime = lastHurtUsTime;
					}
					this.AllExtended[i] = extendedInfo2;
					extendedInfo = extendedInfo2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				if (updateLastHurtUsTime)
				{
					Memory.ExtendedInfo extendedInfo3 = new Memory.ExtendedInfo
					{
						Entity = entity,
						Direction = direction,
						Dot = dot,
						DistanceSqr = distanceSqr,
						LineOfSight = lineOfSight,
						LastHurtUsTime = lastHurtUsTime
					};
					this.AllExtended.Add(extendedInfo3);
					extendedInfo = extendedInfo3;
				}
				else
				{
					Memory.ExtendedInfo extendedInfo4 = new Memory.ExtendedInfo
					{
						Entity = entity,
						Direction = direction,
						Dot = dot,
						DistanceSqr = distanceSqr,
						LineOfSight = lineOfSight
					};
					this.AllExtended.Add(extendedInfo4);
					extendedInfo = extendedInfo4;
				}
			}
			return this.Update(entity, position, score);
		}

		// Token: 0x06008FD1 RID: 36817 RVA: 0x0032FD3C File Offset: 0x0032DF3C
		public Memory.SeenInfo Update(global::BaseEntity ent, float danger = 0f)
		{
			return this.Update(ent, ent.ServerPosition, danger);
		}

		// Token: 0x06008FD2 RID: 36818 RVA: 0x0032FD4C File Offset: 0x0032DF4C
		public Memory.SeenInfo Update(global::BaseEntity ent, Vector3 position, float danger = 0f)
		{
			for (int i = 0; i < this.All.Count; i++)
			{
				if (this.All[i].Entity == ent)
				{
					Memory.SeenInfo seenInfo = this.All[i];
					seenInfo.Position = position;
					seenInfo.Timestamp = Time.realtimeSinceStartup;
					seenInfo.Danger += danger;
					this.All[i] = seenInfo;
					return seenInfo;
				}
			}
			Memory.SeenInfo seenInfo2 = new Memory.SeenInfo
			{
				Entity = ent,
				Position = position,
				Timestamp = Time.realtimeSinceStartup,
				Danger = danger
			};
			this.All.Add(seenInfo2);
			this.Visible.Add(ent);
			return seenInfo2;
		}

		// Token: 0x06008FD3 RID: 36819 RVA: 0x0032FE0C File Offset: 0x0032E00C
		public void AddDanger(Vector3 position, float amount)
		{
			for (int i = 0; i < this.All.Count; i++)
			{
				if (Mathf.Approximately(this.All[i].Position.x, position.x) && Mathf.Approximately(this.All[i].Position.y, position.y) && Mathf.Approximately(this.All[i].Position.z, position.z))
				{
					Memory.SeenInfo value = this.All[i];
					value.Danger = amount;
					this.All[i] = value;
					return;
				}
			}
			this.All.Add(new Memory.SeenInfo
			{
				Position = position,
				Timestamp = Time.realtimeSinceStartup,
				Danger = amount
			});
		}

		// Token: 0x06008FD4 RID: 36820 RVA: 0x0032FEF4 File Offset: 0x0032E0F4
		public Memory.SeenInfo GetInfo(global::BaseEntity entity)
		{
			foreach (Memory.SeenInfo seenInfo in this.All)
			{
				if (seenInfo.Entity == entity)
				{
					return seenInfo;
				}
			}
			return default(Memory.SeenInfo);
		}

		// Token: 0x06008FD5 RID: 36821 RVA: 0x0032FF60 File Offset: 0x0032E160
		public Memory.SeenInfo GetInfo(Vector3 position)
		{
			foreach (Memory.SeenInfo seenInfo in this.All)
			{
				if ((seenInfo.Position - position).sqrMagnitude < 1f)
				{
					return seenInfo;
				}
			}
			return default(Memory.SeenInfo);
		}

		// Token: 0x06008FD6 RID: 36822 RVA: 0x0032FFD8 File Offset: 0x0032E1D8
		public Memory.ExtendedInfo GetExtendedInfo(global::BaseEntity entity)
		{
			foreach (Memory.ExtendedInfo extendedInfo in this.AllExtended)
			{
				if (extendedInfo.Entity == entity)
				{
					return extendedInfo;
				}
			}
			return default(Memory.ExtendedInfo);
		}

		// Token: 0x06008FD7 RID: 36823 RVA: 0x00330044 File Offset: 0x0032E244
		internal void Forget(float maxSecondsOld)
		{
			for (int i = 0; i < this.All.Count; i++)
			{
				float num = Time.realtimeSinceStartup - this.All[i].Timestamp;
				if (num > maxSecondsOld)
				{
					if (this.All[i].Entity != null)
					{
						this.Visible.Remove(this.All[i].Entity);
						for (int j = 0; j < this.AllExtended.Count; j++)
						{
							if (this.AllExtended[j].Entity == this.All[i].Entity)
							{
								this.AllExtended.RemoveAt(j);
								break;
							}
						}
					}
					this.All.RemoveAt(i);
					i--;
				}
				else if (num > 0f)
				{
					float num2 = num / maxSecondsOld;
					if (this.All[i].Danger > 0f)
					{
						Memory.SeenInfo value = this.All[i];
						value.Danger -= num2;
						this.All[i] = value;
					}
					if (num >= 1f)
					{
						for (int k = 0; k < this.AllExtended.Count; k++)
						{
							if (this.AllExtended[k].Entity == this.All[i].Entity)
							{
								Memory.ExtendedInfo value2 = this.AllExtended[k];
								value2.LineOfSight = 0;
								this.AllExtended[k] = value2;
								break;
							}
						}
					}
				}
			}
			for (int l = 0; l < this.Visible.Count; l++)
			{
				if (this.Visible[l] == null)
				{
					this.Visible.RemoveAt(l);
					l--;
				}
			}
			for (int m = 0; m < this.AllExtended.Count; m++)
			{
				if (this.AllExtended[m].Entity == null)
				{
					this.AllExtended.RemoveAt(m);
					m--;
				}
			}
		}

		// Token: 0x040089A0 RID: 35232
		public List<global::BaseEntity> Visible = new List<global::BaseEntity>();

		// Token: 0x040089A1 RID: 35233
		public List<Memory.SeenInfo> All = new List<Memory.SeenInfo>();

		// Token: 0x040089A2 RID: 35234
		public List<Memory.ExtendedInfo> AllExtended = new List<Memory.ExtendedInfo>();

		// Token: 0x0200183E RID: 6206
		public struct SeenInfo
		{
			// Token: 0x040089A3 RID: 35235
			public global::BaseEntity Entity;

			// Token: 0x040089A4 RID: 35236
			public Vector3 Position;

			// Token: 0x040089A5 RID: 35237
			public float Timestamp;

			// Token: 0x040089A6 RID: 35238
			public float Danger;
		}

		// Token: 0x0200183F RID: 6207
		public struct ExtendedInfo
		{
			// Token: 0x040089A7 RID: 35239
			public global::BaseEntity Entity;

			// Token: 0x040089A8 RID: 35240
			public Vector3 Direction;

			// Token: 0x040089A9 RID: 35241
			public float Dot;

			// Token: 0x040089AA RID: 35242
			public float DistanceSqr;

			// Token: 0x040089AB RID: 35243
			public byte LineOfSight;

			// Token: 0x040089AC RID: 35244
			public float LastHurtUsTime;
		}
	}
}
