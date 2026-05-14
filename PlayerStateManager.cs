using System;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000F8F RID: 3983
public class PlayerStateManager
{
	// Token: 0x0600688A RID: 26762 RVA: 0x0025E5AC File Offset: 0x0025C7AC
	public PlayerStateManager(global::UserPersistance persistence)
	{
		this._cache = new MruDictionary<ulong, PlayerState>(10000, new Action<ulong, PlayerState>(this.FreeOldState));
		this._persistence = persistence;
	}

	// Token: 0x0600688B RID: 26763 RVA: 0x0025E5D8 File Offset: 0x0025C7D8
	public PlayerState Get(ulong playerId)
	{
		PlayerState result;
		using (TimeWarning.New("PlayerStateManager.Get", 0))
		{
			PlayerState playerState;
			if (this._cache.TryGetValue(playerId, out playerState))
			{
				result = playerState;
			}
			else
			{
				byte[] playerState2 = this._persistence.GetPlayerState(playerId);
				PlayerState playerState3;
				if (playerState2 != null && playerState2.Length != 0)
				{
					try
					{
						playerState3 = PlayerState.Deserialize(playerState2);
						this.OnPlayerStateLoaded(playerState3);
						this._cache.Add(playerId, playerState3);
						return playerState3;
					}
					catch (Exception arg)
					{
						Debug.LogError(string.Format("Failed to load player state for {0}: {1}", playerId, arg));
					}
				}
				playerState3 = Pool.Get<PlayerState>();
				this._cache.Add(playerId, playerState3);
				result = playerState3;
			}
		}
		return result;
	}

	// Token: 0x0600688C RID: 26764 RVA: 0x0025E698 File Offset: 0x0025C898
	public void Save(ulong playerId)
	{
		PlayerState state;
		if (!this._cache.TryGetValue(playerId, out state))
		{
			return;
		}
		this.SaveState(playerId, state);
	}

	// Token: 0x0600688D RID: 26765 RVA: 0x0025E6C0 File Offset: 0x0025C8C0
	private void SaveState(ulong playerId, PlayerState state)
	{
		using (TimeWarning.New("PlayerStateManager.SaveState", 0))
		{
			try
			{
				byte[] state2 = state.ToProtoBytes();
				this._persistence.SetPlayerState(playerId, state2);
			}
			catch (Exception arg)
			{
				Debug.LogError(string.Format("Failed to save player state for {0}: {1}", playerId, arg));
			}
		}
	}

	// Token: 0x0600688E RID: 26766 RVA: 0x0025E730 File Offset: 0x0025C930
	private void FreeOldState(ulong playerId, PlayerState state)
	{
		this.SaveState(playerId, state);
		state.Dispose();
	}

	// Token: 0x0600688F RID: 26767 RVA: 0x0025E740 File Offset: 0x0025C940
	public void Reset(ulong playerId)
	{
		this._cache.Remove(playerId);
		this._persistence.ResetPlayerState(playerId);
	}

	// Token: 0x06006890 RID: 26768 RVA: 0x0025E75C File Offset: 0x0025C95C
	private void OnPlayerStateLoaded(PlayerState state)
	{
		state.unHostileTimestamp = Math.Min(state.unHostileTimestamp, TimeEx.currentTimestamp + 1800.0);
	}

	// Token: 0x17000834 RID: 2100
	// (get) Token: 0x06006891 RID: 26769 RVA: 0x0025E780 File Offset: 0x0025C980
	// (set) Token: 0x06006892 RID: 26770 RVA: 0x0025E790 File Offset: 0x0025C990
	public int CacheSize
	{
		get
		{
			return this._cache.Capacity;
		}
		set
		{
			this._cache.SetCapacity(value);
		}
	}

	// Token: 0x17000835 RID: 2101
	// (get) Token: 0x06006893 RID: 26771 RVA: 0x0025E7A0 File Offset: 0x0025C9A0
	public int CacheCount
	{
		get
		{
			return this._cache.Count;
		}
	}

	// Token: 0x17000836 RID: 2102
	// (get) Token: 0x06006894 RID: 26772 RVA: 0x0025E7B0 File Offset: 0x0025C9B0
	public long CacheEvictions
	{
		get
		{
			return this._cache.EvictionCount;
		}
	}

	// Token: 0x0400589D RID: 22685
	private readonly MruDictionary<ulong, PlayerState> _cache;

	// Token: 0x0400589E RID: 22686
	private readonly global::UserPersistance _persistence;
}
