using System;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x02001412 RID: 5138
	public class PromoteToLeader : BasePlayerHandler<AppPromoteToLeader>
	{
		// Token: 0x0600759E RID: 30110 RVA: 0x002963A8 File Offset: 0x002945A8
		public override void Execute()
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(base.UserId);
			if (playerTeam == null)
			{
				base.SendError("no_team");
				return;
			}
			if (playerTeam.teamLeader != base.UserId)
			{
				base.SendError("access_denied");
				return;
			}
			if (playerTeam.teamLeader == base.Proto.steamId)
			{
				base.SendSuccess();
				return;
			}
			if (!playerTeam.members.Contains(base.Proto.steamId))
			{
				base.SendError("not_found");
				return;
			}
			playerTeam.SetTeamLeader(base.Proto.steamId);
			base.SendSuccess();
		}
	}
}
