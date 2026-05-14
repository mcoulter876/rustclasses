using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x020012C1 RID: 4801
public static class ThreadUtil
{
	// Token: 0x06007023 RID: 28707 RVA: 0x0027C264 File Offset: 0x0027A464
	public static Task IterateBudgetUnbuffered<T>(IReadOnlyList<T> collection, TimeSpan budget, global::ThreadUtil.ErrorLogging errorLogging, Action<T> callback)
	{
		global::ThreadUtil.<IterateBudgetUnbuffered>d__1<T> <IterateBudgetUnbuffered>d__;
		<IterateBudgetUnbuffered>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<IterateBudgetUnbuffered>d__.collection = collection;
		<IterateBudgetUnbuffered>d__.budget = budget;
		<IterateBudgetUnbuffered>d__.errorLogging = errorLogging;
		<IterateBudgetUnbuffered>d__.callback = callback;
		<IterateBudgetUnbuffered>d__.<>1__state = -1;
		<IterateBudgetUnbuffered>d__.<>t__builder.Start<global::ThreadUtil.<IterateBudgetUnbuffered>d__1<T>>(ref <IterateBudgetUnbuffered>d__);
		return <IterateBudgetUnbuffered>d__.<>t__builder.Task;
	}

	// Token: 0x06007024 RID: 28708 RVA: 0x0027C2C0 File Offset: 0x0027A4C0
	public static Task IterateBudget<T>(IReadOnlyList<T> collection, TimeSpan budget, global::ThreadUtil.ErrorLogging errorLogging, Action<T> callback)
	{
		global::ThreadUtil.<IterateBudget>d__2<T> <IterateBudget>d__;
		<IterateBudget>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<IterateBudget>d__.collection = collection;
		<IterateBudget>d__.budget = budget;
		<IterateBudget>d__.errorLogging = errorLogging;
		<IterateBudget>d__.callback = callback;
		<IterateBudget>d__.<>1__state = -1;
		<IterateBudget>d__.<>t__builder.Start<global::ThreadUtil.<IterateBudget>d__2<T>>(ref <IterateBudget>d__);
		return <IterateBudget>d__.<>t__builder.Task;
	}

	// Token: 0x020012C2 RID: 4802
	public enum ErrorLogging
	{
		// Token: 0x040068BE RID: 26814
		None,
		// Token: 0x040068BF RID: 26815
		LogExceptionAndBreak
	}
}
