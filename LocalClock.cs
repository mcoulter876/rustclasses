using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012B2 RID: 4786
public class LocalClock
{
	// Token: 0x06006F94 RID: 28564 RVA: 0x00279A0C File Offset: 0x00277C0C
	public void Add(float delta, float variance, Action action)
	{
		global::LocalClock.TimedEvent item = default(global::LocalClock.TimedEvent);
		item.time = Time.time + delta + UnityEngine.Random.Range(-variance, variance);
		item.delta = delta;
		item.variance = variance;
		item.action = action;
		this.events.Add(item);
	}

	// Token: 0x06006F95 RID: 28565 RVA: 0x00279A5C File Offset: 0x00277C5C
	public void Tick()
	{
		for (int i = 0; i < this.events.Count; i++)
		{
			global::LocalClock.TimedEvent timedEvent = this.events[i];
			if (Time.time > timedEvent.time)
			{
				float delta = timedEvent.delta;
				float variance = timedEvent.variance;
				timedEvent.action();
				timedEvent.time = Time.time + delta + UnityEngine.Random.Range(-variance, variance);
				this.events[i] = timedEvent;
			}
		}
	}

	// Token: 0x04006882 RID: 26754
	public List<global::LocalClock.TimedEvent> events = new List<global::LocalClock.TimedEvent>();

	// Token: 0x020012B3 RID: 4787
	public struct TimedEvent
	{
		// Token: 0x04006883 RID: 26755
		public float time;

		// Token: 0x04006884 RID: 26756
		public float delta;

		// Token: 0x04006885 RID: 26757
		public float variance;

		// Token: 0x04006886 RID: 26758
		public Action action;
	}
}
