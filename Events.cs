using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ConVar
{
	// Token: 0x02001771 RID: 6001
	[ConsoleSystem.Factory("events")]
	public class Events : ConsoleSystem
	{
		// Token: 0x06008AE5 RID: 35557 RVA: 0x0031A64C File Offset: 0x0031884C
		private static Events.PendingEventChange GetPendingChanges(string id, bool create)
		{
			Events.PendingEventChange pendingEventChange = Events.TargetChanges.FirstOrDefault((Events.PendingEventChange c) => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
			if (pendingEventChange == null && create)
			{
				pendingEventChange = new Events.PendingEventChange(id);
				Events.TargetChanges.Add(pendingEventChange);
			}
			return pendingEventChange;
		}

		// Token: 0x06008AE6 RID: 35558 RVA: 0x0031A6A0 File Offset: 0x003188A0
		private static void ApplyAllChanges()
		{
			foreach (Events.PendingEventChange targetState in Events.TargetChanges)
			{
				Events.UpdateServerEvent(targetState);
			}
			Events.TargetChanges.RemoveAll((Events.PendingEventChange c) => c.Invalid);
		}

		// Token: 0x06008AE7 RID: 35559 RVA: 0x0031A71C File Offset: 0x0031891C
		public static void UpdateServerEvent(Events.PendingEventChange targetState)
		{
			if (targetState.Id == "bradley")
			{
				Bradley.enabled = (targetState.Enabled ?? Bradley.enabled);
				Bradley.respawnDelayMinutes = (targetState.MinHours ?? (targetState.MaxHours ?? Bradley.respawnDelayMinutes));
				return;
			}
			if (!Events.HasAnyEvents())
			{
				return;
			}
			global::EventSchedule eventSchedule = Events.FindEventById(targetState.Id);
			if (eventSchedule == null)
			{
				Debug.LogWarning("Unknown event '" + targetState.Id + "' when applying settings to server events");
				targetState.Invalid = true;
				return;
			}
			Events.UpdateScheduleFromConVars(eventSchedule);
		}

		// Token: 0x06008AE8 RID: 35560 RVA: 0x0031A7E0 File Offset: 0x003189E0
		public static void UpdateScheduleFromConVars(global::EventSchedule schedule)
		{
			Events.PendingEventChange pendingChanges = Events.GetPendingChanges(schedule.Key, false);
			if (pendingChanges == null)
			{
				return;
			}
			schedule.enabled = (pendingChanges.Enabled ?? schedule.enabled);
			schedule.minimumHoursBetween = (pendingChanges.MinHours ?? schedule.minimumHoursBetween);
			schedule.maxmumHoursBetween = (pendingChanges.MaxHours ?? schedule.maxmumHoursBetween);
		}

		// Token: 0x06008AE9 RID: 35561 RVA: 0x0031A870 File Offset: 0x00318A70
		[ServerVar]
		public static void print_server_events(ConsoleSystem.Arg arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (global::EventSchedule eventSchedule in global::EventSchedule.allEvents)
			{
				if (string.IsNullOrEmpty(eventSchedule.Key))
				{
					stringBuilder.AppendLine("WARNING: Missing event key for prefab '" + eventSchedule.gameObject.name + "'");
				}
				else
				{
					stringBuilder.AppendLine(eventSchedule.Key ?? "");
					stringBuilder.AppendLine(string.Format("  - enabled: {0}", eventSchedule.enabled));
					stringBuilder.AppendLine(string.Format("  - min hours: {0}", eventSchedule.minimumHoursBetween));
					stringBuilder.AppendLine(string.Format("  - max hours: {0}", eventSchedule.maxmumHoursBetween));
					stringBuilder.AppendLine();
				}
			}
			arg.ReplyWith(stringBuilder.ToString());
		}

		// Token: 0x06008AEA RID: 35562 RVA: 0x0031A974 File Offset: 0x00318B74
		[ServerVar]
		public static void set_event_enabled(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Usage: set_event_enabled <event_name> <true|false>");
				return;
			}
			string @string = arg.GetString(0, "");
			bool @bool = arg.GetBool(1, false);
			Events.GetPendingChanges(@string, true).Enabled = new bool?(@bool);
			Events.ApplyAllChanges();
			arg.ReplyWith((@bool ? "Enabled" : "Disabled") + " event '" + @string + "'");
		}

		// Token: 0x06008AEB RID: 35563 RVA: 0x0031A9E8 File Offset: 0x00318BE8
		[ServerVar]
		public static void set_event_min_delay(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Usage: set_event_max_delay <event_name> <float>");
				return;
			}
			string @string = arg.GetString(0, "");
			float @float = arg.GetFloat(1, 0f);
			Events.GetPendingChanges(@string, true).MinHours = new float?(@float);
			Events.ApplyAllChanges();
			arg.ReplyWith(string.Format("Set minimum delay for '{0}' to {1} in-game hours", @string, @float));
		}

		// Token: 0x06008AEC RID: 35564 RVA: 0x0031AA54 File Offset: 0x00318C54
		[ServerVar]
		public static void set_event_max_delay(ConsoleSystem.Arg arg)
		{
			if (!arg.HasArgs(2))
			{
				arg.ReplyWith("Usage: set_event_max_delay <event_name> <float>");
				return;
			}
			string @string = arg.GetString(0, "");
			float @float = arg.GetFloat(1, 0f);
			Events.GetPendingChanges(@string, true).MaxHours = new float?(@float);
			Events.ApplyAllChanges();
			arg.ReplyWith(string.Format("Set maximum delay for '{0}' to {1} in-game hours", @string, @float));
		}

		// Token: 0x06008AED RID: 35565 RVA: 0x0031AAC0 File Offset: 0x00318CC0
		private static bool HasAnyEvents()
		{
			return global::EventSchedule.allEvents.Count > 0;
		}

		// Token: 0x06008AEE RID: 35566 RVA: 0x0031AAD0 File Offset: 0x00318CD0
		private static global::EventSchedule FindEventById(string key)
		{
			return global::EventSchedule.allEvents.FirstOrDefault((global::EventSchedule e) => e.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0400859E RID: 34206
		private const string BradleyEventId = "bradley";

		// Token: 0x0400859F RID: 34207
		private static List<Events.PendingEventChange> TargetChanges = new List<Events.PendingEventChange>();

		// Token: 0x02001772 RID: 6002
		public class PendingEventChange
		{
			// Token: 0x06008AF1 RID: 35569 RVA: 0x0031AB14 File Offset: 0x00318D14
			public PendingEventChange(string id)
			{
				this.Id = id;
			}

			// Token: 0x040085A0 RID: 34208
			public string Id;

			// Token: 0x040085A1 RID: 34209
			public float? MinHours;

			// Token: 0x040085A2 RID: 34210
			public float? MaxHours;

			// Token: 0x040085A3 RID: 34211
			public bool? Enabled;

			// Token: 0x040085A4 RID: 34212
			public bool Invalid;
		}
	}
}
