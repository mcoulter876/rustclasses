using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ConVar;
using Rust;
using UnityEngine;

// Token: 0x02000A3D RID: 2621
public class EventSchedule : global::BaseMonoBehaviour
{
	// Token: 0x06005332 RID: 21298 RVA: 0x001DC548 File Offset: 0x001DA748
	[ServerVar(Name = "triggerevent")]
	public static void TriggerEvent(ConsoleSystem.Arg arg)
	{
		string eventName = arg.GetString(0, "");
		string[] source = (from x in global::EventSchedule.enabledEvents
		select x.GetName().ToLower()).ToArray<string>();
		string[] array = (from x in source
		where x.Contains(eventName, CompareOptions.IgnoreCase)
		select x.ToLower()).ToArray<string>();
		if (string.IsNullOrEmpty(eventName) || array.Length == 0)
		{
			arg.ReplyWith("Unknown event - event list:\n\n" + string.Join("\n", source.Select(new Func<string, string>(Path.GetFileNameWithoutExtension)).ToArray<string>()));
			return;
		}
		if (array.Length > 1)
		{
			string text = array.FirstOrDefault((string x) => string.Compare(x, eventName, StringComparison.OrdinalIgnoreCase) == 0);
			if (text != null)
			{
				array[0] = text;
			}
		}
		foreach (global::EventSchedule eventSchedule in global::EventSchedule.enabledEvents)
		{
			if (eventSchedule.GetName() == array[0])
			{
				eventSchedule.Trigger();
				arg.ReplyWith("Triggered " + eventSchedule.GetName());
			}
		}
	}

	// Token: 0x06005333 RID: 21299 RVA: 0x001DC6AC File Offset: 0x001DA8AC
	[ServerVar(Name = "killallevents")]
	public static void KillAllEvents()
	{
		foreach (global::EventSchedule eventSchedule in global::EventSchedule.enabledEvents)
		{
			global::TriggeredEvent[] components = eventSchedule.GetComponents<global::TriggeredEvent>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Kill();
			}
		}
	}

	// Token: 0x06005334 RID: 21300 RVA: 0x001DC714 File Offset: 0x001DA914
	public string GetName()
	{
		return Path.GetFileNameWithoutExtension(base.name);
	}

	// Token: 0x06005335 RID: 21301 RVA: 0x001DC724 File Offset: 0x001DA924
	private void Awake()
	{
		global::EventSchedule.allEvents.Add(this);
		ConVar.Events.UpdateScheduleFromConVars(this);
	}

	// Token: 0x06005336 RID: 21302 RVA: 0x001DC738 File Offset: 0x001DA938
	private void OnDestroy()
	{
		global::EventSchedule.allEvents.Remove(this);
	}

	// Token: 0x06005337 RID: 21303 RVA: 0x001DC748 File Offset: 0x001DA948
	private void OnEnable()
	{
		this.hoursRemaining = UnityEngine.Random.Range(this.minimumHoursBetween, this.maxmumHoursBetween);
		base.InvokeRepeating(new Action(this.RunSchedule), 1f, 1f);
		global::EventSchedule.enabledEvents.Add(this);
	}

	// Token: 0x06005338 RID: 21304 RVA: 0x001DC798 File Offset: 0x001DA998
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		global::EventSchedule.enabledEvents.Remove(this);
		base.CancelInvoke(new Action(this.RunSchedule));
	}

	// Token: 0x06005339 RID: 21305 RVA: 0x001DC7C4 File Offset: 0x001DA9C4
	public virtual void RunSchedule()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (!ConVar.Server.events)
		{
			return;
		}
		this.CountHours();
		if (this.hoursRemaining > 0f)
		{
			return;
		}
		this.Trigger();
	}

	// Token: 0x0600533A RID: 21306 RVA: 0x001DC7F0 File Offset: 0x001DA9F0
	private void Trigger()
	{
		this.hoursRemaining = UnityEngine.Random.Range(this.minimumHoursBetween, this.maxmumHoursBetween);
		global::TriggeredEvent[] components = base.GetComponents<global::TriggeredEvent>();
		if (components.Length == 0)
		{
			return;
		}
		global::TriggeredEvent triggeredEvent = components[UnityEngine.Random.Range(0, components.Length)];
		if (triggeredEvent == null)
		{
			return;
		}
		triggeredEvent.RunEvent();
	}

	// Token: 0x0600533B RID: 21307 RVA: 0x001DC83C File Offset: 0x001DAA3C
	private void CountHours()
	{
		if (!TOD_Sky.Instance)
		{
			return;
		}
		if (this.lastRun != 0L)
		{
			TimeSpan timeSpan = TOD_Sky.Instance.Cycle.DateTime.Subtract(DateTime.FromBinary(this.lastRun));
			this.hoursRemaining -= (float)timeSpan.TotalSeconds / 60f / 60f;
		}
		this.lastRun = TOD_Sky.Instance.Cycle.DateTime.ToBinary();
	}

	// Token: 0x04004117 RID: 16663
	[Tooltip("The minimum amount of hours between events")]
	public float minimumHoursBetween = 12f;

	// Token: 0x04004118 RID: 16664
	[Tooltip("The maximum amount of hours between events")]
	public float maxmumHoursBetween = 24f;

	// Token: 0x04004119 RID: 16665
	[Tooltip("ID to reference this event via convars")]
	public string Key;

	// Token: 0x0400411A RID: 16666
	public static HashSet<global::EventSchedule> allEvents = new HashSet<global::EventSchedule>();

	// Token: 0x0400411B RID: 16667
	public static HashSet<global::EventSchedule> enabledEvents = new HashSet<global::EventSchedule>();

	// Token: 0x0400411C RID: 16668
	public float hoursRemaining;

	// Token: 0x0400411D RID: 16669
	public long lastRun;
}
