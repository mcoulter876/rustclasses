using System;

// Token: 0x02000A40 RID: 2624
public class EventScheduleWipeOffset : global::EventSchedule
{
	// Token: 0x06005345 RID: 21317 RVA: 0x001DC950 File Offset: 0x001DAB50
	public override void RunSchedule()
	{
		if (global::WipeTimer.serverinstance == null)
		{
			return;
		}
		if (global::WipeTimer.serverinstance.GetTimeSpanUntilWipe().TotalHours > (double)global::EventScheduleWipeOffset.hoursBeforeWipeRealtime)
		{
			return;
		}
		base.RunSchedule();
	}

	// Token: 0x04004122 RID: 16674
	[ServerVar(Name = "event_hours_before_wipe")]
	public static float hoursBeforeWipeRealtime = 24f;
}
