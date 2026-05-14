using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020012BF RID: 4799
public class SynchronizedClock
{
	// Token: 0x170008B0 RID: 2224
	// (get) Token: 0x0600701F RID: 28703 RVA: 0x0027C128 File Offset: 0x0027A328
	private static float CurrentTime
	{
		get
		{
			return Time.realtimeSinceStartup;
		}
	}

	// Token: 0x06007020 RID: 28704 RVA: 0x0027C130 File Offset: 0x0027A330
	public void Add(float delta, float variance, Action<uint> action)
	{
		global::SynchronizedClock.TimedEvent item = default(global::SynchronizedClock.TimedEvent);
		item.time = global::SynchronizedClock.CurrentTime;
		item.delta = delta;
		item.variance = variance;
		item.action = action;
		this.events.Add(item);
	}

	// Token: 0x06007021 RID: 28705 RVA: 0x0027C178 File Offset: 0x0027A378
	public void Tick()
	{
		for (int i = 0; i < this.events.Count; i++)
		{
			global::SynchronizedClock.TimedEvent timedEvent = this.events[i];
			float time = timedEvent.time;
			float currentTime = global::SynchronizedClock.CurrentTime;
			float delta = timedEvent.delta;
			float num = time - time % delta;
			uint obj = (uint)(time / delta);
			SeedRandom.Wanghash(ref obj);
			SeedRandom.Wanghash(ref obj);
			SeedRandom.Wanghash(ref obj);
			float num2 = SeedRandom.Range(ref obj, -timedEvent.variance, timedEvent.variance);
			float num3 = num + delta + num2;
			if (time < num3 && currentTime >= num3)
			{
				timedEvent.action(obj);
				timedEvent.time = currentTime;
			}
			else if (currentTime > time || currentTime < num - 5f)
			{
				timedEvent.time = currentTime;
			}
			this.events[i] = timedEvent;
		}
	}

	// Token: 0x040068B8 RID: 26808
	public List<global::SynchronizedClock.TimedEvent> events = new List<global::SynchronizedClock.TimedEvent>();

	// Token: 0x020012C0 RID: 4800
	public struct TimedEvent
	{
		// Token: 0x040068B9 RID: 26809
		public float time;

		// Token: 0x040068BA RID: 26810
		public float delta;

		// Token: 0x040068BB RID: 26811
		public float variance;

		// Token: 0x040068BC RID: 26812
		public Action<uint> action;
	}
}
