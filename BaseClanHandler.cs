using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace CompanionServer.Handlers
{
	// Token: 0x020013FD RID: 5117
	public abstract class BaseClanHandler<T> : BasePlayerHandler<T> where T : class
	{
		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x0600754C RID: 30028 RVA: 0x00294DC0 File Offset: 0x00292FC0
		// (set) Token: 0x0600754D RID: 30029 RVA: 0x00294DC8 File Offset: 0x00292FC8
		private protected IClanBackend ClanBackend { protected get; private set; }

		// Token: 0x0600754E RID: 30030 RVA: 0x00294DD4 File Offset: 0x00292FD4
		protected ValueTask<IClan> GetClan()
		{
			BaseClanHandler<T>.<GetClan>d__4 <GetClan>d__;
			<GetClan>d__.<>t__builder = AsyncValueTaskMethodBuilder<IClan>.Create();
			<GetClan>d__.<>4__this = this;
			<GetClan>d__.<>1__state = -1;
			<GetClan>d__.<>t__builder.Start<BaseClanHandler<T>.<GetClan>d__4>(ref <GetClan>d__);
			return <GetClan>d__.<>t__builder.Task;
		}

		// Token: 0x0600754F RID: 30031 RVA: 0x00294E18 File Offset: 0x00293018
		public override void EnterPool()
		{
			base.EnterPool();
			this.ClanBackend = null;
		}

		// Token: 0x06007550 RID: 30032 RVA: 0x00294E28 File Offset: 0x00293028
		public override ValidationResult Validate()
		{
			ValidationResult validationResult = base.Validate();
			if (validationResult == ValidationResult.Success && global::ClanManager.ServerInstance != null)
			{
				this.ClanBackend = global::ClanManager.ServerInstance.Backend;
			}
			return validationResult;
		}

		// Token: 0x06007551 RID: 30033 RVA: 0x00294E50 File Offset: 0x00293050
		protected void SendError(ClanResult result)
		{
			base.SendError(BaseClanHandler<T>.GetErrorString(result));
		}

		// Token: 0x06007552 RID: 30034 RVA: 0x00294E60 File Offset: 0x00293060
		private static string GetErrorString(ClanResult result)
		{
			switch (result)
			{
			case ClanResult.Success:
				throw new ArgumentException("ClanResult.Success is not an error");
			case ClanResult.Timeout:
				return "clan_timeout";
			case ClanResult.NoClan:
				return "clan_no_clan";
			case ClanResult.NotFound:
				return "clan_not_found";
			case ClanResult.NoPermission:
				return "clan_no_permission";
			case ClanResult.InvalidText:
				return "clan_invalid_text";
			case ClanResult.InvalidLogo:
				return "clan_invalid_logo";
			case ClanResult.InvalidColor:
				return "clan_invalid_color";
			case ClanResult.DuplicateName:
				return "clan_duplicate_name";
			case ClanResult.RoleNotEmpty:
				return "clan_role_not_empty";
			case ClanResult.CannotSwapLeader:
				return "clan_cannot_swap_leader";
			case ClanResult.CannotDeleteLeader:
				return "clan_cannot_delete_leader";
			case ClanResult.CannotKickLeader:
				return "clan_cannot_kick_leader";
			case ClanResult.CannotDemoteLeader:
				return "clan_cannot_demote_leader";
			case ClanResult.AlreadyInAClan:
				return "clan_already_in_clan";
			}
			return "clan_fail";
		}
	}
}
