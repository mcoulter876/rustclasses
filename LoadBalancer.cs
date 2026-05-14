using System;
using System.Collections.Generic;
using System.Diagnostics;
using Rust;
using UnityEngine;

// Token: 0x02001256 RID: 4694
[DefaultExecutionOrder(-1275)]
public class LoadBalancer : SingletonComponent<global::LoadBalancer>
{
	// Token: 0x06006E64 RID: 28260 RVA: 0x00274538 File Offset: 0x00272738
	protected void LateUpdate()
	{
		if (Rust.Application.isReceiving)
		{
			return;
		}
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isUnloadingWorld)
		{
			return;
		}
		if (global::LoadBalancer.Paused)
		{
			return;
		}
		int num = global::LoadBalancer.Count();
		float t = Mathf.InverseLerp(1000f, 100000f, (float)num);
		float num2 = Mathf.SmoothStep(1f, 100f, t);
		this.watch.Reset();
		this.watch.Start();
		for (int i = 0; i < this.queues.Length; i++)
		{
			Queue<global::DeferredAction> queue = this.queues[i];
			while (queue.Count > 0)
			{
				queue.Dequeue().Action();
				if (this.watch.Elapsed.TotalMilliseconds > (double)num2)
				{
					return;
				}
			}
		}
	}

	// Token: 0x06006E65 RID: 28261 RVA: 0x002745F4 File Offset: 0x002727F4
	public static int Count()
	{
		if (!SingletonComponent<global::LoadBalancer>.Instance)
		{
			return 0;
		}
		Queue<global::DeferredAction>[] array = SingletonComponent<global::LoadBalancer>.Instance.queues;
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			num += array[i].Count;
		}
		return num;
	}

	// Token: 0x06006E66 RID: 28262 RVA: 0x00274638 File Offset: 0x00272838
	public static void ProcessAll()
	{
		if (!SingletonComponent<global::LoadBalancer>.Instance)
		{
			global::LoadBalancer.CreateInstance();
		}
		foreach (Queue<global::DeferredAction> queue in SingletonComponent<global::LoadBalancer>.Instance.queues)
		{
			while (queue.Count > 0)
			{
				queue.Dequeue().Action();
			}
		}
	}

	// Token: 0x06006E67 RID: 28263 RVA: 0x0027468C File Offset: 0x0027288C
	public static void Enqueue(global::DeferredAction action)
	{
		if (!SingletonComponent<global::LoadBalancer>.Instance)
		{
			global::LoadBalancer.CreateInstance();
		}
		SingletonComponent<global::LoadBalancer>.Instance.queues[action.Index].Enqueue(action);
	}

	// Token: 0x06006E68 RID: 28264 RVA: 0x002746B8 File Offset: 0x002728B8
	private static void CreateInstance()
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "LoadBalancer";
		gameObject.AddComponent<global::LoadBalancer>();
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
	}

	// Token: 0x040067CB RID: 26571
	public static bool Paused;

	// Token: 0x040067CC RID: 26572
	private const float MinMilliseconds = 1f;

	// Token: 0x040067CD RID: 26573
	private const float MaxMilliseconds = 100f;

	// Token: 0x040067CE RID: 26574
	private const int MinBacklog = 1000;

	// Token: 0x040067CF RID: 26575
	private const int MaxBacklog = 100000;

	// Token: 0x040067D0 RID: 26576
	private Queue<global::DeferredAction>[] queues = new Queue<global::DeferredAction>[]
	{
		new Queue<global::DeferredAction>(),
		new Queue<global::DeferredAction>(),
		new Queue<global::DeferredAction>(),
		new Queue<global::DeferredAction>(),
		new Queue<global::DeferredAction>()
	};

	// Token: 0x040067D1 RID: 26577
	private Stopwatch watch = Stopwatch.StartNew();
}
