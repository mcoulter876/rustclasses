using System;
using Facepunch.Sqlite;

// Token: 0x02000B2A RID: 2858
public class RelationshipManagerDB : Database
{
	// Token: 0x170006BB RID: 1723
	// (get) Token: 0x0600566F RID: 22127 RVA: 0x001EAD50 File Offset: 0x001E8F50
	// (set) Token: 0x06005670 RID: 22128 RVA: 0x001EAD58 File Offset: 0x001E8F58
	public ulong lastTeamIndex { get; private set; }

	// Token: 0x06005671 RID: 22129 RVA: 0x001EAD64 File Offset: 0x001E8F64
	public void Initialize()
	{
		if (!base.TableExists("data"))
		{
			base.Execute("CREATE TABLE data (last_team_index INTEGER NOT NULL)");
			base.Execute<int>("INSERT INTO data (last_team_index) VALUES (?)", 0);
			return;
		}
		this.lastTeamIndex = base.Query<ulong>("SELECT last_team_index FROM data");
	}

	// Token: 0x06005672 RID: 22130 RVA: 0x001EAD9C File Offset: 0x001E8F9C
	public ulong IncrementLastTeamIndex()
	{
		string query = "UPDATE data SET last_team_index = ?";
		ulong num = this.lastTeamIndex + 1UL;
		this.lastTeamIndex = num;
		base.Execute<ulong>(query, num);
		return this.lastTeamIndex;
	}
}
