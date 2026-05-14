using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;

namespace CompanionServer.Handlers
{
	// Token: 0x0200141B RID: 5147
	public class TeamChat : BasePlayerHandler<AppEmpty>
	{
		// Token: 0x060075B2 RID: 30130 RVA: 0x00296B20 File Offset: 0x00294D20
		public override void Execute()
		{
			global::RelationshipManager.PlayerTeam playerTeam = global::RelationshipManager.ServerInstance.FindPlayersTeam(base.UserId);
			if (playerTeam == null)
			{
				base.SendError("no_team");
				return;
			}
			AppResponse appResponse = Pool.Get<AppResponse>();
			appResponse.teamChat = Pool.Get<AppTeamChat>();
			appResponse.teamChat.messages = Pool.Get<List<AppTeamMessage>>();
			IReadOnlyList<ChatLog.Entry> history = Server.TeamChat.GetHistory(playerTeam.teamID);
			if (history != null)
			{
				foreach (ChatLog.Entry entry in history)
				{
					AppTeamMessage appTeamMessage = Pool.Get<AppTeamMessage>();
					appTeamMessage.steamId = entry.SteamId;
					appTeamMessage.name = entry.Name;
					appTeamMessage.message = entry.Message;
					appTeamMessage.color = entry.Color;
					appTeamMessage.time = entry.Time;
					appResponse.teamChat.messages.Add(appTeamMessage);
				}
			}
			base.Send(appResponse);
		}
	}
}
