using System;
using System.Collections.Generic;
using ProtoBuf;
using UnityEngine;

namespace Benchmark
{
	// Token: 0x020019A4 RID: 6564
	[JsonModel]
	public class Building
	{
		// Token: 0x0600949F RID: 38047 RVA: 0x0034AFDC File Offset: 0x003491DC
		public Building(uint id)
		{
			this.Id = id;
			this.BuildingEntities = new List<Building.BuildingEntity>();
			this.SpawnMarkers = new List<Building.SpawnMarker>();
		}

		// Token: 0x060094A0 RID: 38048 RVA: 0x0034B004 File Offset: 0x00349204
		public override string ToString()
		{
			return string.Format("{0}: {1} entities", this.Id, this.BuildingEntities.Count);
		}

		// Token: 0x040090C6 RID: 37062
		public const uint InvalidBuildingId = 0U;

		// Token: 0x040090C7 RID: 37063
		public uint Id;

		// Token: 0x040090C8 RID: 37064
		public List<Building.BuildingEntity> BuildingEntities;

		// Token: 0x040090C9 RID: 37065
		public List<Building.SpawnMarker> SpawnMarkers;

		// Token: 0x020019A5 RID: 6565
		[JsonModel]
		public class Entity
		{
			// Token: 0x060094A1 RID: 38049 RVA: 0x0034B02C File Offset: 0x0034922C
			public virtual void FromProto(ProtoBuf.Entity ent)
			{
				this.NetId = ent.baseNetworkable.uid.Value;
				this.ResPath = global::StringPool.Get(ent.baseNetworkable.prefabID);
				ParentInfo parent = ent.parent;
				this.ParentNetId = ((parent != null) ? parent.uid.Value : 0UL);
				this.Pos = ent.baseEntity.pos;
				this.RotEuler = ent.baseEntity.rot;
				this.SkinID = ent.baseEntity.skinid;
			}

			// Token: 0x040090CA RID: 37066
			public ulong NetId;

			// Token: 0x040090CB RID: 37067
			public string ResPath;

			// Token: 0x040090CC RID: 37068
			public ulong ParentNetId;

			// Token: 0x040090CD RID: 37069
			public Vector3 Pos;

			// Token: 0x040090CE RID: 37070
			public Vector3 RotEuler;

			// Token: 0x040090CF RID: 37071
			public ulong SkinID;
		}

		// Token: 0x020019A6 RID: 6566
		[JsonModel]
		public class BuildingEntity : Building.Entity
		{
			// Token: 0x060094A3 RID: 38051 RVA: 0x0034B0C0 File Offset: 0x003492C0
			public override void FromProto(ProtoBuf.Entity ent)
			{
				base.FromProto(ent);
				if (ent.buildingBlock != null)
				{
					this.Grade = (global::BuildingGrade.Enum)ent.buildingBlock.grade;
					this.Model = ent.buildingBlock.model;
					return;
				}
				this.Grade = global::BuildingGrade.Enum.None;
				this.Model = 0UL;
			}

			// Token: 0x040090D0 RID: 37072
			public global::BuildingGrade.Enum Grade;

			// Token: 0x040090D1 RID: 37073
			public ulong Model;
		}

		// Token: 0x020019A7 RID: 6567
		[JsonModel]
		public class SpawnMarker
		{
			// Token: 0x040090D2 RID: 37074
			public Vector3 Pos;

			// Token: 0x040090D3 RID: 37075
			public Vector3 RotEuler;

			// Token: 0x040090D4 RID: 37076
			public Building.SpawnMarker.SpawnType Type;

			// Token: 0x020019A8 RID: 6568
			[Flags]
			public enum SpawnType
			{
				// Token: 0x040090D6 RID: 37078
				LocalPlayer = 1,
				// Token: 0x040090D7 RID: 37079
				RemotePlayer = 2
			}
		}
	}
}
