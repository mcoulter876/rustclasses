using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

// Token: 0x020012DD RID: 4829
public class ExactArrayPool<T>
{
	// Token: 0x060070A9 RID: 28841 RVA: 0x0027E7B0 File Offset: 0x0027C9B0
	public T[] Rent(int size)
	{
		ConcurrentQueue<T[]> concurrentQueue;
		if (!this._buffers.TryGetValue(size, out concurrentQueue))
		{
			concurrentQueue = new ConcurrentQueue<T[]>();
			this._buffers[size] = concurrentQueue;
		}
		T[] result;
		if (!concurrentQueue.TryDequeue(out result))
		{
			result = new T[size];
		}
		return result;
	}

	// Token: 0x060070AA RID: 28842 RVA: 0x0027E7F4 File Offset: 0x0027C9F4
	public void Return(T[] array)
	{
		ConcurrentQueue<T[]> concurrentQueue;
		if (!this._buffers.TryGetValue(array.Length, out concurrentQueue))
		{
			concurrentQueue = new ConcurrentQueue<T[]>();
			this._buffers[array.Length] = concurrentQueue;
		}
		concurrentQueue.Enqueue(array);
	}

	// Token: 0x04006922 RID: 26914
	private readonly Dictionary<int, ConcurrentQueue<T[]>> _buffers = new Dictionary<int, ConcurrentQueue<T[]>>();
}
