using System;
using Facepunch;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200141C RID: 5148
	public class TeamInfo : BasePlayerHandler<AppEmpty>
	{
		// Token: 0x060075B4 RID: 30132 RVA: 0x00296C28 File Offset: 0x00294E28
		public override void Execute()
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(base.UserId);
			AppTeamInfo appTeamInfo;
			if (playerTeam != null)
			{
				appTeamInfo = playerTeam.GetAppTeamInfo(base.UserId);
			}
			else
			{
				appTeamInfo = base.Player.GetAppTeamInfo(base.UserId);
			}
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.teamInfo = appTeamInfo;
			base.Send(appResponse);
		}
	}
}
