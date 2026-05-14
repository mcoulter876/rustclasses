using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

// Token: 0x020012C8 RID: 4808
public class TickInterpolatorCache
{
	// Token: 0x170008B3 RID: 2227
	// (get) Token: 0x0600703A RID: 28730 RVA: 0x0027C99C File Offset: 0x0027AB9C
	public global::TickInterpolatorCache.ReadOnlyState ReadOnly
	{
		get
		{
			return new global::TickInterpolatorCache.ReadOnlyState(this.playerSegments.AsReadOnly(), this.playerInfos.AsReadOnly(), this.bufferSize);
		}
	}

	// Token: 0x0600703B RID: 28731 RVA: 0x0027C9C0 File Offset: 0x0027ABC0
	public TickInterpolatorCache(int capacity = 32)
	{
		this.playerSegments = new NativeArray<global::TickInterpolator.Segment>(this.bufferSize * capacity, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		this.playerInfos = new NativeArray<global::TickInterpolatorCache.PlayerInfo>(capacity, Allocator.Persistent, NativeArrayOptions.ClearMemory);
	}

	// Token: 0x0600703C RID: 28732 RVA: 0x0027C9F4 File Offset: 0x0027ABF4
	public void Dispose()
	{
		ref this.playerSegments.SafeDispose<global::TickInterpolator.Segment>();
		ref this.playerInfos.SafeDispose<global::TickInterpolatorCache.PlayerInfo>();
	}

	// Token: 0x0600703D RID: 28733 RVA: 0x0027CA0C File Offset: 0x0027AC0C
	public void ReplacePlayer(int index)
	{
		this.playerInfos[index] = default(global::TickInterpolatorCache.PlayerInfo);
	}

	// Token: 0x0600703E RID: 28734 RVA: 0x0027CA30 File Offset: 0x0027AC30
	public void AddTick(global::BasePlayer player, Vector3 point)
	{
		int stableIndex = player.StableIndex;
		int num = player.StableIndex * this.bufferSize;
		ref global::TickInterpolatorCache.PlayerInfo ptr = ref UnsafeUtility.ArrayElementAsRef<global::TickInterpolatorCache.PlayerInfo>(this.playerInfos.GetUnsafePtr<global::TickInterpolatorCache.PlayerInfo>(), stableIndex);
		int num2 = ptr.Count + 1;
		ptr.Count = num2;
		int num3 = num2;
		Vector3 point2 = this.playerSegments[num + num3 - 1].point;
		global::TickInterpolator.Segment segment = new global::TickInterpolator.Segment(point2, point);
		ptr.Length += segment.length;
		if (num3 >= this.bufferSize)
		{
			this.GrowSegments(this.playerInfos.Length);
		}
		this.playerSegments[num + num3] = segment;
	}

	// Token: 0x0600703F RID: 28735 RVA: 0x0027CAD0 File Offset: 0x0027ACD0
	public void Reset(global::BasePlayer player, Vector3 point)
	{
		int stableIndex = player.StableIndex;
		ref global::TickInterpolatorCache.PlayerInfo ptr = ref UnsafeUtility.ArrayElementAsRef<global::TickInterpolatorCache.PlayerInfo>(this.playerInfos.GetUnsafePtr<global::TickInterpolatorCache.PlayerInfo>(), stableIndex);
		ptr.Count = 0;
		ptr.Length = 0f;
		int index = player.StableIndex * this.bufferSize;
		this.playerSegments[index] = new global::TickInterpolator.Segment(point);
	}

	// Token: 0x06007040 RID: 28736 RVA: 0x0027CB28 File Offset: 0x0027AD28
	public void Expand(int newCap)
	{
		int length = this.playerInfos.Length;
		if (newCap > length)
		{
			ref this.playerInfos.Expand(newCap, NativeArrayOptions.ClearMemory, true, false);
			this.GrowSegments(length);
		}
	}

	// Token: 0x06007041 RID: 28737 RVA: 0x0027CB5C File Offset: 0x0027AD5C
	public static Vector3 GetStartPoint(global::TickInterpolatorCache.ReadOnlyState state, int playerIndex)
	{
		return state.Segments[playerIndex * state.BufferSize].point;
	}

	// Token: 0x06007042 RID: 28738 RVA: 0x0027CB84 File Offset: 0x0027AD84
	public static Vector3 GetEndPoint(global::TickInterpolatorCache.ReadOnlyState state, int playerIndex)
	{
		global::TickInterpolatorCache.PlayerInfo info = state.Infos[playerIndex];
		return global::TickInterpolatorCache.GetEndPoint(state, playerIndex, info);
	}

	// Token: 0x06007043 RID: 28739 RVA: 0x0027CBAC File Offset: 0x0027ADAC
	public static Vector3 GetEndPoint(global::TickInterpolatorCache.ReadOnlyState state, int playerIndex, global::TickInterpolatorCache.PlayerInfo info)
	{
		return state.Segments[playerIndex * state.BufferSize + info.Count].point;
	}

	// Token: 0x06007044 RID: 28740 RVA: 0x0027CBDC File Offset: 0x0027ADDC
	public void TransformEntries(int playerIndex, in Matrix4x4 matrix)
	{
		global::TickInterpolatorCache.PlayerInfo info = this.playerInfos[playerIndex];
		this.TransformEntries(playerIndex, info, matrix);
	}

	// Token: 0x06007045 RID: 28741 RVA: 0x0027CC00 File Offset: 0x0027AE00
	public unsafe void TransformEntries(int playerIndex, global::TickInterpolatorCache.PlayerInfo info, in Matrix4x4 matrix)
	{
		NativeArray<global::TickInterpolator.Segment> subArray = this.playerSegments.GetSubArray(playerIndex * this.bufferSize, info.Count + 1);
		void* unsafePtr = subArray.GetUnsafePtr<global::TickInterpolator.Segment>();
		for (int i = 0; i < subArray.Length; i++)
		{
			ref global::TickInterpolator.Segment ptr = ref UnsafeUtility.ArrayElementAsRef<global::TickInterpolator.Segment>(unsafePtr, i);
			ref global::TickInterpolator.Segment ptr2 = ref ptr;
			Matrix4x4 matrix4x = matrix;
			ptr2.point = matrix4x.MultiplyPoint3x4(ptr.point);
		}
	}

	// Token: 0x06007046 RID: 28742 RVA: 0x0027CC68 File Offset: 0x0027AE68
	public static global::TickInterpolatorCache.PlayerTickIterator GetPlayerTickIterator(global::TickInterpolatorCache.ReadOnlyState state, int playerIndex)
	{
		return new global::TickInterpolatorCache.PlayerTickIterator(state, playerIndex);
	}

	// Token: 0x06007047 RID: 28743 RVA: 0x0027CC74 File Offset: 0x0027AE74
	private void GrowSegments(int oldPlayerCap)
	{
		int length = this.playerInfos.Length;
		int num = this.bufferSize;
		if (length == oldPlayerCap)
		{
			this.bufferSize += 4;
		}
		NativeArray<global::TickInterpolator.Segment> nativeArray = new NativeArray<global::TickInterpolator.Segment>(length * this.bufferSize, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		for (int i = 0; i < oldPlayerCap; i++)
		{
			int count = this.playerInfos[i].Count;
			if (count > 0)
			{
				NativeArray<global::TickInterpolator.Segment> subArray = this.playerSegments.GetSubArray(i * num, count + 1);
				NativeArray<global::TickInterpolator.Segment> subArray2 = nativeArray.GetSubArray(i * this.bufferSize, count + 1);
				subArray.CopyTo(subArray2);
			}
			else
			{
				nativeArray[i * this.bufferSize] = this.playerSegments[i * num];
			}
		}
		this.playerSegments.Dispose();
		this.playerSegments = nativeArray;
	}

	// Token: 0x040068DA RID: 26842
	private NativeArray<global::TickInterpolator.Segment> playerSegments;

	// Token: 0x040068DB RID: 26843
	private NativeArray<global::TickInterpolatorCache.PlayerInfo> playerInfos;

	// Token: 0x040068DC RID: 26844
	private int bufferSize = 9;

	// Token: 0x020012C9 RID: 4809
	public struct PlayerInfo
	{
		// Token: 0x040068DD RID: 26845
		public int Count;

		// Token: 0x040068DE RID: 26846
		public float Length;
	}

	// Token: 0x020012CA RID: 4810
	public struct ReadOnlyState
	{
		// Token: 0x06007048 RID: 28744 RVA: 0x0027CD40 File Offset: 0x0027AF40
		public ReadOnlyState(NativeArray<global::TickInterpolator.Segment>.ReadOnly playerSegments, NativeArray<global::TickInterpolatorCache.PlayerInfo>.ReadOnly playerInfos, int bufferSize)
		{
			this.Segments = playerSegments;
			this.Infos = playerInfos;
			this.BufferSize = bufferSize;
		}

		// Token: 0x040068DF RID: 26847
		public readonly NativeArray<global::TickInterpolator.Segment>.ReadOnly Segments;

		// Token: 0x040068E0 RID: 26848
		public readonly NativeArray<global::TickInterpolatorCache.PlayerInfo>.ReadOnly Infos;

		// Token: 0x040068E1 RID: 26849
		public readonly int BufferSize;
	}

	// Token: 0x020012CB RID: 4811
	public struct PlayerTickIterator
	{
		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06007049 RID: 28745 RVA: 0x0027CD58 File Offset: 0x0027AF58
		public Vector3 CurrentPoint
		{
			get
			{
				return this.currPoint;
			}
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x0600704A RID: 28746 RVA: 0x0027CD60 File Offset: 0x0027AF60
		public Vector3 StartPoint
		{
			get
			{
				return global::TickInterpolatorCache.GetStartPoint(this.state, this.playerIndex);
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x0600704B RID: 28747 RVA: 0x0027CD74 File Offset: 0x0027AF74
		public Vector3 EndPoint
		{
			get
			{
				return global::TickInterpolatorCache.GetEndPoint(this.state, this.playerIndex);
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x0600704C RID: 28748 RVA: 0x0027CD88 File Offset: 0x0027AF88
		public float Length
		{
			get
			{
				return this.state.Infos[this.playerIndex].Length;
			}
		}

		// Token: 0x0600704D RID: 28749 RVA: 0x0027CDB4 File Offset: 0x0027AFB4
		public PlayerTickIterator(global::TickInterpolatorCache.ReadOnlyState state, int playerIndex)
		{
			this.state = state;
			this.playerIndex = playerIndex;
			this.segmentIndex = 0;
			this.currPoint = global::TickInterpolatorCache.GetStartPoint(state, playerIndex);
		}

		// Token: 0x0600704E RID: 28750 RVA: 0x0027CDD8 File Offset: 0x0027AFD8
		public bool MoveNext(float distance)
		{
			float num = 0f;
			int num2 = this.playerIndex * this.state.BufferSize + 1;
			while (num < distance && this.HasNext())
			{
				global::TickInterpolator.Segment segment = this.state.Segments[num2 + this.segmentIndex];
				this.currPoint = segment.point;
				num += segment.length;
				this.segmentIndex++;
			}
			return num > 0f;
		}

		// Token: 0x0600704F RID: 28751 RVA: 0x0027CE58 File Offset: 0x0027B058
		public void Reset()
		{
			this.segmentIndex = 0;
			this.currPoint = this.StartPoint;
		}

		// Token: 0x06007050 RID: 28752 RVA: 0x0027CE70 File Offset: 0x0027B070
		public bool HasNext()
		{
			return this.segmentIndex < this.state.Infos[this.playerIndex].Count;
		}

		// Token: 0x040068E2 RID: 26850
		private readonly global::TickInterpolatorCache.ReadOnlyState state;

		// Token: 0x040068E3 RID: 26851
		private readonly int playerIndex;

		// Token: 0x040068E4 RID: 26852
		private Vector3 currPoint;

		// Token: 0x040068E5 RID: 26853
		private int segmentIndex;
	}
}
