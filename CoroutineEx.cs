using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Facepunch;
using Rust;

namespace UnityEngine
{
	// Token: 0x020014E5 RID: 5349
	public static class CoroutineEx
	{
		// Token: 0x06007803 RID: 30723 RVA: 0x002A3EC8 File Offset: 0x002A20C8
		public static WaitForSeconds waitForSeconds(float seconds)
		{
			WaitForSeconds waitForSeconds;
			if (!CoroutineEx.waitForSecondsBuffer.TryGetValue(seconds, out waitForSeconds))
			{
				waitForSeconds = new WaitForSeconds(seconds);
				CoroutineEx.waitForSecondsBuffer.Add(seconds, waitForSeconds);
			}
			return waitForSeconds;
		}

		// Token: 0x06007804 RID: 30724 RVA: 0x002A3EF8 File Offset: 0x002A20F8
		public static WaitForSecondsRealtimeEx waitForSecondsRealtime(float seconds)
		{
			WaitForSecondsRealtimeEx waitForSecondsRealtimeEx = Pool.Get<WaitForSecondsRealtimeEx>();
			waitForSecondsRealtimeEx.WaitTime = seconds;
			return waitForSecondsRealtimeEx;
		}

		// Token: 0x06007805 RID: 30725 RVA: 0x002A3F08 File Offset: 0x002A2108
		public static IEnumerator Combine(params IEnumerator[] coroutines)
		{
			for (;;)
			{
				bool flag = true;
				foreach (IEnumerator enumerator in coroutines)
				{
					if (enumerator != null && enumerator.MoveNext())
					{
						flag = false;
					}
				}
				if (flag)
				{
					break;
				}
				yield return CoroutineEx.waitForEndOfFrame;
			}
			yield break;
			yield break;
		}

		// Token: 0x06007806 RID: 30726 RVA: 0x002A3F18 File Offset: 0x002A2118
		public static Task AsTask(this IEnumerator coroutine)
		{
			CoroutineEx.<>c__DisplayClass6_0 CS$<>8__locals1 = new CoroutineEx.<>c__DisplayClass6_0();
			CS$<>8__locals1.coroutine = coroutine;
			if (CS$<>8__locals1.coroutine == null)
			{
				return Task.CompletedTask;
			}
			CS$<>8__locals1.tcs = new TaskCompletionSource<object>();
			Global.Runner.StartCoroutine(CS$<>8__locals1.<AsTask>g__RunImpl|0());
			return CS$<>8__locals1.tcs.Task;
		}

		// Token: 0x0400727B RID: 29307
		public static WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

		// Token: 0x0400727C RID: 29308
		public static WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();

		// Token: 0x0400727D RID: 29309
		private static Dictionary<float, WaitForSeconds> waitForSecondsBuffer = new Dictionary<float, WaitForSeconds>();
	}
}
