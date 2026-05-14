using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ConVar;
using Cronos;
using Facepunch;
using Facepunch.Math;
using Newtonsoft.Json;
using ProtoBuf;
using TimeZoneConverter;
using UnityEngine;

// Token: 0x020008C9 RID: 2249
public class WipeTimer : global::BaseEntity
{
	// Token: 0x06004BE5 RID: 19429 RVA: 0x001BA56C File Offset: 0x001B876C
	public override void InitShared()
	{
		base.InitShared();
		if (base.isServer)
		{
			global::WipeTimer.serverinstance = this;
		}
		if (base.isClient)
		{
			global::WipeTimer.clientinstance = this;
		}
	}

	// Token: 0x06004BE6 RID: 19430 RVA: 0x001BA590 File Offset: 0x001B8790
	public override void DestroyShared()
	{
		if (base.isServer)
		{
			global::WipeTimer.serverinstance = null;
		}
		if (base.isClient)
		{
			global::WipeTimer.clientinstance = null;
		}
		base.DestroyShared();
	}

	// Token: 0x06004BE7 RID: 19431 RVA: 0x001BA5B4 File Offset: 0x001B87B4
	public override void ServerInit()
	{
		base.ServerInit();
		this.RecalculateWipeFrequency();
		base.InvokeRepeating(new Action(this.TryAndUpdate), 1f, 4f);
	}

	// Token: 0x06004BE8 RID: 19432 RVA: 0x001BA5E0 File Offset: 0x001B87E0
	public void RecalculateWipeFrequency()
	{
		string tags = ConVar.Server.tags;
		if (tags.Contains("monthly"))
		{
			this.wipeFrequency = global::WipeTimer.WipeFrequency.Monthly;
			return;
		}
		if (tags.Contains("biweekly"))
		{
			this.wipeFrequency = global::WipeTimer.WipeFrequency.BiWeekly;
			return;
		}
		if (tags.Contains("weekly"))
		{
			this.wipeFrequency = global::WipeTimer.WipeFrequency.Weekly;
			return;
		}
		this.wipeFrequency = global::WipeTimer.WipeFrequency.Monthly;
	}

	// Token: 0x06004BE9 RID: 19433 RVA: 0x001BA63C File Offset: 0x001B883C
	public void TryAndUpdate()
	{
		if (ConVar.Server.tags != this.oldTags)
		{
			this.RecalculateWipeFrequency();
			this.oldTags = ConVar.Server.tags;
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06004BEA RID: 19434 RVA: 0x001BA668 File Offset: 0x001B8868
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk && info.msg.landmine == null)
		{
			info.msg.landmine = Facepunch.Pool.Get<ProtoBuf.Landmine>();
			info.msg.landmine.triggeredID = (ulong)this.GetTicksUntilWipe();
		}
	}

	// Token: 0x06004BEB RID: 19435 RVA: 0x001BA6B8 File Offset: 0x001B88B8
	public TimeSpan GetTimeSpanUntilWipe()
	{
		DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow.AddDays((double)global::WipeTimer.daysToAddTest).AddHours((double)global::WipeTimer.hoursToAddTest);
		return this.GetWipeTime(dateTimeOffset) - dateTimeOffset;
	}

	// Token: 0x06004BEC RID: 19436 RVA: 0x001BA6F4 File Offset: 0x001B88F4
	public long GetTicksUntilWipe()
	{
		return this.GetTimeSpanUntilWipe().Ticks;
	}

	// Token: 0x06004BED RID: 19437 RVA: 0x001BA710 File Offset: 0x001B8910
	[ServerVar]
	public static void PrintWipe(ConsoleSystem.Arg arg)
	{
		if (global::WipeTimer.serverinstance == null)
		{
			arg.ReplyWith("WipeTimer not found!");
			return;
		}
		global::WipeTimer.serverinstance.RecalculateWipeFrequency();
		global::WipeTimer.serverinstance.TryAndUpdate();
		TimeZoneInfo timeZone = global::WipeTimer.GetTimeZone();
		string text2;
		string text = TZConvert.TryWindowsToIana(timeZone.Id, out text2) ? text2 : timeZone.Id;
		DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow.AddDays((double)global::WipeTimer.daysToAddTest).AddHours((double)global::WipeTimer.hoursToAddTest);
		DateTimeOffset wipeTime = global::WipeTimer.serverinstance.GetWipeTime(dateTimeOffset);
		TimeSpan timeSpan = wipeTime - dateTimeOffset;
		string cronString = global::WipeTimer.GetCronString(global::WipeTimer.serverinstance.wipeFrequency, (int)(global::WipeTimer.serverinstance.useWipeDayOverride ? global::WipeTimer.serverinstance.wipeDayOfWeekOverride : ((DayOfWeek)global::WipeTimer.wipeDayOfWeek)), global::WipeTimer.wipeHourOfDay);
		CronExpression cronExpression = global::WipeTimer.GetCronExpression(global::WipeTimer.serverinstance.wipeFrequency, (int)(global::WipeTimer.serverinstance.useWipeDayOverride ? global::WipeTimer.serverinstance.wipeDayOfWeekOverride : ((DayOfWeek)global::WipeTimer.wipeDayOfWeek)), global::WipeTimer.wipeHourOfDay);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("Frequency: {0}", global::WipeTimer.serverinstance.wipeFrequency));
		stringBuilder.AppendLine(string.Concat(new string[]
		{
			"Timezone: ",
			timeZone.StandardName,
			" (ID=",
			timeZone.Id,
			", IANA=",
			text,
			")"
		}));
		stringBuilder.AppendLine(string.Format("Wipe day of week: {0}", (DayOfWeek)global::WipeTimer.wipeDayOfWeek));
		stringBuilder.AppendLine(string.Format("Wipe hour: {0}", global::WipeTimer.wipeHourOfDay));
		stringBuilder.AppendLine(string.Format("Test time: {0:O}", dateTimeOffset));
		stringBuilder.AppendLine(string.Format("Wipe time: {0:O}", wipeTime));
		stringBuilder.AppendLine(string.Format("Time until wipe: {0:g}", timeSpan));
		stringBuilder.AppendLine(string.Format("Ticks until wipe: {0}", timeSpan.Ticks));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("Cron: " + cronString);
		stringBuilder.AppendLine("Next 10 occurrences:");
		int num = 0;
		foreach (DateTimeOffset dateTimeOffset2 in cronExpression.GetOccurrences(dateTimeOffset, dateTimeOffset.AddYears(2), timeZone, true, false).Take(10))
		{
			stringBuilder.AppendLine(string.Format("  {0}. {1:O}", num, dateTimeOffset2));
			num++;
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x06004BEE RID: 19438 RVA: 0x001BA9CC File Offset: 0x001B8BCC
	[ServerVar]
	public static void PrintTimeZones(ConsoleSystem.Arg arg)
	{
		List<string> systemTzs = (from z in TimeZoneInfo.GetSystemTimeZones()
		select z.Id).ToList<string>();
		IReadOnlyCollection<string> knownWindowsTimeZoneIds = TZConvert.KnownWindowsTimeZoneIds;
		IReadOnlyCollection<string> knownIanaTimeZoneNames = TZConvert.KnownIanaTimeZoneNames;
		arg.ReplyWith(JsonConvert.SerializeObject(new
		{
			systemTzs = systemTzs,
			windowsTzs = knownWindowsTimeZoneIds,
			ianaTzs = knownIanaTimeZoneNames
		}));
	}

	// Token: 0x06004BEF RID: 19439 RVA: 0x001BAA28 File Offset: 0x001B8C28
	public DateTimeOffset GetWipeTime(DateTimeOffset nowTime)
	{
		if (global::WipeTimer.wipeUnixTimestampOverride > 0L && global::WipeTimer.wipeUnixTimestampOverride > (long)Epoch.Current)
		{
			return Epoch.ToDateTime(global::WipeTimer.wipeUnixTimestampOverride);
		}
		DateTimeOffset result;
		try
		{
			result = (global::WipeTimer.GetCronExpression(this.wipeFrequency, (int)(this.useWipeDayOverride ? this.wipeDayOfWeekOverride : ((DayOfWeek)global::WipeTimer.wipeDayOfWeek)), global::WipeTimer.wipeHourOfDay).GetNextOccurrence(nowTime, global::WipeTimer.GetTimeZone(), false) ?? DateTimeOffset.MaxValue);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			result = DateTimeOffset.MaxValue;
		}
		return result;
	}

	// Token: 0x06004BF0 RID: 19440 RVA: 0x001BAAC8 File Offset: 0x001B8CC8
	private bool HoursUntilWipe(float hours)
	{
		return global::WipeTimer.serverinstance.GetTimeSpanUntilWipe().TotalHours < (double)hours;
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x001BAAF0 File Offset: 0x001B8CF0
	private static CronExpression GetCronExpression(global::WipeTimer.WipeFrequency frequency, int dayOfWeek, float hourOfDay)
	{
		string cronString = global::WipeTimer.GetCronString(frequency, dayOfWeek, hourOfDay);
		if (cronString == global::WipeTimer.cronExprCacheKey && global::WipeTimer.cronExprCache != null)
		{
			return global::WipeTimer.cronExprCache;
		}
		global::WipeTimer.cronExprCache = CronExpression.Parse(cronString);
		global::WipeTimer.cronExprCacheKey = cronString;
		return global::WipeTimer.cronExprCache;
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x001BAB3C File Offset: 0x001B8D3C
	private static string GetCronString(global::WipeTimer.WipeFrequency frequency, int dayOfWeek, float hourOfDay)
	{
		if (!string.IsNullOrWhiteSpace(global::WipeTimer.wipeCronOverride))
		{
			return global::WipeTimer.wipeCronOverride;
		}
		ValueTuple<global::WipeTimer.WipeFrequency, int, float> valueTuple = new ValueTuple<global::WipeTimer.WipeFrequency, int, float>(frequency, dayOfWeek, hourOfDay);
		ValueTuple<global::WipeTimer.WipeFrequency, int, float> valueTuple2 = valueTuple;
		ValueTuple<global::WipeTimer.WipeFrequency, int, float>? valueTuple3 = global::WipeTimer.cronCacheKey;
		bool flag;
		if (valueTuple3 == null)
		{
			flag = false;
		}
		else
		{
			ValueTuple<global::WipeTimer.WipeFrequency, int, float> valueOrDefault = valueTuple3.GetValueOrDefault();
			flag = (valueTuple2.Item1 == valueOrDefault.Item1 && valueTuple2.Item2 == valueOrDefault.Item2 && valueTuple2.Item3 == valueOrDefault.Item3);
		}
		if (flag && global::WipeTimer.cronCache != null)
		{
			return global::WipeTimer.cronCache;
		}
		global::WipeTimer.cronCache = global::WipeTimer.BuildCronString(frequency, dayOfWeek, hourOfDay);
		global::WipeTimer.cronCacheKey = new ValueTuple<global::WipeTimer.WipeFrequency, int, float>?(valueTuple);
		return global::WipeTimer.cronCache;
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x001BABDC File Offset: 0x001B8DDC
	private static string BuildCronString(global::WipeTimer.WipeFrequency frequency, int dayOfWeek, float hourOfDay)
	{
		int num = Mathf.FloorToInt(hourOfDay);
		int num2 = Mathf.FloorToInt((hourOfDay - (float)num) * 60f);
		switch (frequency)
		{
		case global::WipeTimer.WipeFrequency.Monthly:
			return string.Format("{0} {1} * * {2}#1", num2, num, dayOfWeek);
		case global::WipeTimer.WipeFrequency.Weekly:
			return string.Format("{0} {1} * * {2}", num2, num, dayOfWeek);
		case global::WipeTimer.WipeFrequency.BiWeekly:
			return string.Format("{0} {1} 1-7,15-21,29-31 * {2}", num2, num, dayOfWeek);
		default:
			throw new NotSupportedException(string.Format("WipeFrequency {0}", frequency));
		}
	}

	// Token: 0x06004BF4 RID: 19444 RVA: 0x001BAC80 File Offset: 0x001B8E80
	private static TimeZoneInfo GetTimeZone()
	{
		if (string.IsNullOrWhiteSpace(global::WipeTimer.wipeTimezone))
		{
			return TimeZoneInfo.Local;
		}
		if (global::WipeTimer.wipeTimezone == global::WipeTimer.timezoneCacheKey && global::WipeTimer.timezoneCache != null)
		{
			return global::WipeTimer.timezoneCache;
		}
		if (TZConvert.TryGetTimeZoneInfo(global::WipeTimer.wipeTimezone, out global::WipeTimer.timezoneCache))
		{
			global::WipeTimer.timezoneCacheKey = global::WipeTimer.wipeTimezone;
			return global::WipeTimer.timezoneCache;
		}
		return TimeZoneInfo.Local;
	}

	// Token: 0x0400386F RID: 14447
	[ServerVar(Help = "0=sun,1=mon,2=tues,3=wed,4=thur,5=fri,6=sat")]
	public static int wipeDayOfWeek = 4;

	// Token: 0x04003870 RID: 14448
	[ServerVar(Help = "Which hour to wipe? 14.5 = 2:30pm")]
	public static float wipeHourOfDay = 19f;

	// Token: 0x04003871 RID: 14449
	[ServerVar(Help = "The timezone to use for wipes. Defaults to the server's time zone if not set or invalid. Value should be a TZ identifier as seen here: https://en.wikipedia.org/wiki/List_of_tz_database_time_zones")]
	public static string wipeTimezone = "Europe/London";

	// Token: 0x04003872 RID: 14450
	[ServerVar(Help = "Unix timestamp (seconds) for the upcoming wipe. Overrides all other convars if set to a time in the future.")]
	public static long wipeUnixTimestampOverride = 0L;

	// Token: 0x04003873 RID: 14451
	[ServerVar(Help = "Custom cron expression for the wipe schedule. Overrides all other convars (except wipeUnixTimestampOverride) if set. Uses Cronos as a parser: https://github.com/HangfireIO/Cronos/")]
	public static string wipeCronOverride = "";

	// Token: 0x04003874 RID: 14452
	public bool useWipeDayOverride;

	// Token: 0x04003875 RID: 14453
	public DayOfWeek wipeDayOfWeekOverride = DayOfWeek.Thursday;

	// Token: 0x04003876 RID: 14454
	public global::WipeTimer.WipeFrequency wipeFrequency;

	// Token: 0x04003877 RID: 14455
	[ServerVar(Name = "days_to_add_test")]
	public static int daysToAddTest = 0;

	// Token: 0x04003878 RID: 14456
	[ServerVar(Name = "hours_to_add_test")]
	public static float hoursToAddTest = 0f;

	// Token: 0x04003879 RID: 14457
	public static global::WipeTimer serverinstance;

	// Token: 0x0400387A RID: 14458
	public static global::WipeTimer clientinstance;

	// Token: 0x0400387B RID: 14459
	private string oldTags = "";

	// Token: 0x0400387C RID: 14460
	private static string cronExprCacheKey = null;

	// Token: 0x0400387D RID: 14461
	private static CronExpression cronExprCache = null;

	// Token: 0x0400387E RID: 14462
	private static ValueTuple<global::WipeTimer.WipeFrequency, int, float>? cronCacheKey = null;

	// Token: 0x0400387F RID: 14463
	private static string cronCache = null;

	// Token: 0x04003880 RID: 14464
	private static string timezoneCacheKey = null;

	// Token: 0x04003881 RID: 14465
	private static TimeZoneInfo timezoneCache = null;

	// Token: 0x020008CA RID: 2250
	public enum WipeFrequency
	{
		// Token: 0x04003883 RID: 14467
		Monthly,
		// Token: 0x04003884 RID: 14468
		Weekly,
		// Token: 0x04003885 RID: 14469
		BiWeekly
	}
}
