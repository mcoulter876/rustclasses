using System;
using System.Collections.Generic;
using System.Diagnostics;
using Facepunch;
using UnityEngine;

// Token: 0x02000A55 RID: 2645
public sealed class ClanAsyncResult<T> : Pool.IPooled
{
	// Token: 0x17000680 RID: 1664
	// (get) Token: 0x060053C1 RID: 21441 RVA: 0x001DF4DC File Offset: 0x001DD6DC
	public bool IsStarted
	{
		get
		{
			return this._sinceStarted.IsRunning;
		}
	}

	// Token: 0x17000681 RID: 1665
	// (get) Token: 0x060053C2 RID: 21442 RVA: 0x001DF4EC File Offset: 0x001DD6EC
	public float Elapsed
	{
		get
		{
			return (float)this._sinceStarted.Elapsed.TotalSeconds;
		}
	}

	// Token: 0x17000682 RID: 1666
	// (get) Token: 0x060053C3 RID: 21443 RVA: 0x001DF510 File Offset: 0x001DD710
	public bool IsComplete
	{
		get
		{
			return this._isComplete;
		}
	}

	// Token: 0x060053C4 RID: 21444 RVA: 0x001DF518 File Offset: 0x001DD718
	public void Start()
	{
		this._sinceStarted.Restart();
	}

	// Token: 0x060053C5 RID: 21445 RVA: 0x001DF528 File Offset: 0x001DD728
	public bool TrySetResult(T result)
	{
		if (this._isComplete)
		{
			return false;
		}
		this._result = result;
		this._isComplete = true;
		this._sinceStarted.Stop();
		foreach (Action<T> action in this._callbacks)
		{
			try
			{
				action(this._result);
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
			}
		}
		this._callbacks.Clear();
		return true;
	}

	// Token: 0x060053C6 RID: 21446 RVA: 0x001DF5C4 File Offset: 0x001DD7C4
	public void OnComplete(Action<T> callback)
	{
		if (callback == null)
		{
			throw new ArgumentNullException("callback");
		}
		if (this._isComplete)
		{
			try
			{
				callback(this._result);
				return;
			}
			catch (Exception exception)
			{
				UnityEngine.Debug.LogException(exception);
				return;
			}
		}
		this._callbacks.Add(callback);
	}

	// Token: 0x060053C7 RID: 21447 RVA: 0x001DF618 File Offset: 0x001DD818
	private void Reset()
	{
		this._callbacks.Clear();
		this._sinceStarted.Reset();
		this._isComplete = false;
		this._result = default(T);
	}

	// Token: 0x060053C8 RID: 21448 RVA: 0x001DF644 File Offset: 0x001DD844
	void Pool.IPooled.EnterPool()
	{
		this.Reset();
	}

	// Token: 0x060053C9 RID: 21449 RVA: 0x001DF64C File Offset: 0x001DD84C
	void Pool.IPooled.LeavePool()
	{
		this.Reset();
	}

	// Token: 0x0400416F RID: 16751
	private readonly List<Action<T>> _callbacks = new List<Action<T>>(4);

	// Token: 0x04004170 RID: 16752
	private readonly Stopwatch _sinceStarted = new Stopwatch();

	// Token: 0x04004171 RID: 16753
	private bool _isComplete;

	// Token: 0x04004172 RID: 16754
	private T _result;
}
