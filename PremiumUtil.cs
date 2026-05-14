using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Newtonsoft.Json;

// Token: 0x02000F90 RID: 3984
public static class PremiumUtil
{
	// Token: 0x06006895 RID: 26773 RVA: 0x0025E7C0 File Offset: 0x0025C9C0
	public static Task<global::PremiumUtil.PremiumCheckResult> CheckIfPlayerIsPremium(ulong steamId)
	{
		global::PremiumUtil.<CheckIfPlayerIsPremium>d__5 <CheckIfPlayerIsPremium>d__;
		<CheckIfPlayerIsPremium>d__.<>t__builder = AsyncTaskMethodBuilder<global::PremiumUtil.PremiumCheckResult>.Create();
		<CheckIfPlayerIsPremium>d__.steamId = steamId;
		<CheckIfPlayerIsPremium>d__.<>1__state = -1;
		<CheckIfPlayerIsPremium>d__.<>t__builder.Start<global::PremiumUtil.<CheckIfPlayerIsPremium>d__5>(ref <CheckIfPlayerIsPremium>d__);
		return <CheckIfPlayerIsPremium>d__.<>t__builder.Task;
	}

	// Token: 0x06006896 RID: 26774 RVA: 0x0025E804 File Offset: 0x0025CA04
	public static Task<Dictionary<ulong, bool>> CheckIfPlayersArePremium(List<ulong> steamIds)
	{
		global::PremiumUtil.<CheckIfPlayersArePremium>d__7 <CheckIfPlayersArePremium>d__;
		<CheckIfPlayersArePremium>d__.<>t__builder = AsyncTaskMethodBuilder<Dictionary<ulong, bool>>.Create();
		<CheckIfPlayersArePremium>d__.steamIds = steamIds;
		<CheckIfPlayersArePremium>d__.<>1__state = -1;
		<CheckIfPlayersArePremium>d__.<>t__builder.Start<global::PremiumUtil.<CheckIfPlayersArePremium>d__7>(ref <CheckIfPlayersArePremium>d__);
		return <CheckIfPlayersArePremium>d__.<>t__builder.Task;
	}

	// Token: 0x0400589F RID: 22687
	public const string KickReason = "premium_account_required";

	// Token: 0x040058A0 RID: 22688
	public static readonly Translate.Phrase KickPhrase = new Translate.Phrase("premium.kick_phrase", "Your account must have premium status to play on this server.");

	// Token: 0x040058A1 RID: 22689
	public static string PremiumStatusEndpoint = "https://rust-premium.facepunch.com/api/premium/status";

	// Token: 0x040058A2 RID: 22690
	private static readonly HttpClient Http = new HttpClient();

	// Token: 0x02000F91 RID: 3985
	public struct PremiumCheckResult
	{
		// Token: 0x06006898 RID: 26776 RVA: 0x0025E874 File Offset: 0x0025CA74
		public PremiumCheckResult(bool isPremium, string failReason = null)
		{
			this.IsPremium = isPremium;
			this.FailReason = failReason;
			this.Exception = false;
			this.ShowException = true;
		}

		// Token: 0x040058A3 RID: 22691
		public bool IsPremium;

		// Token: 0x040058A4 RID: 22692
		public bool Exception;

		// Token: 0x040058A5 RID: 22693
		public bool ShowException;

		// Token: 0x040058A6 RID: 22694
		public string FailReason;
	}

	// Token: 0x02000F92 RID: 3986
	[JsonModel]
	public class PremiumStatusResult
	{
		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06006899 RID: 26777 RVA: 0x0025E894 File Offset: 0x0025CA94
		[JsonIgnore]
		public bool IsPremium
		{
			get
			{
				return this.ValueUsdCents >= this.RequiredValueUsdCents && this.RequiredValueUsdCents != 0L;
			}
		}

		// Token: 0x040058A7 RID: 22695
		public long RequiredValueUsdCents;

		// Token: 0x040058A8 RID: 22696
		public long ValueUsdCents;

		// Token: 0x040058A9 RID: 22697
		[JsonIgnore]
		public bool Exception;
	}

	// Token: 0x02000F93 RID: 3987
	[JsonModel]
	private class PremiumCheckRequest
	{
		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600689B RID: 26779 RVA: 0x0025E8B8 File Offset: 0x0025CAB8
		// (set) Token: 0x0600689C RID: 26780 RVA: 0x0025E8C0 File Offset: 0x0025CAC0
		public List<ulong> SteamIds { get; set; }
	}

	// Token: 0x02000F94 RID: 3988
	[JsonModel]
	private class PremiumCheckResponse
	{
		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x0600689E RID: 26782 RVA: 0x0025E8D4 File Offset: 0x0025CAD4
		// (set) Token: 0x0600689F RID: 26783 RVA: 0x0025E8DC File Offset: 0x0025CADC
		public Dictionary<ulong, bool> Results { get; set; }
	}
}
