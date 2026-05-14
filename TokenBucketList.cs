using System;
using System.Collections.Generic;
using Facepunch;

namespace CompanionServer
{
	// Token: 0x020013FA RID: 5114
	public class TokenBucketList<TKey> : ITokenBucketSettings
	{
		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06007538 RID: 30008 RVA: 0x00294364 File Offset: 0x00292564
		public double MaxTokens { get; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06007539 RID: 30009 RVA: 0x0029436C File Offset: 0x0029256C
		public double TokensPerSec { get; }

		// Token: 0x0600753A RID: 30010 RVA: 0x00294374 File Offset: 0x00292574
		public TokenBucketList(double maxTokens, double tokensPerSec)
		{
			this._buckets = new Dictionary<TKey, TokenBucket>();
			this.MaxTokens = maxTokens;
			this.TokensPerSec = tokensPerSec;
		}

		// Token: 0x0600753B RID: 30011 RVA: 0x00294398 File Offset: 0x00292598
		public TokenBucket Get(TKey key)
		{
			TokenBucket result;
			if (this._buckets.TryGetValue(key, out result))
			{
				return result;
			}
			TokenBucket tokenBucket = Pool.Get<TokenBucket>();
			tokenBucket.Settings = this;
			tokenBucket.Reset();
			this._buckets.Add(key, tokenBucket);
			return tokenBucket;
		}

		// Token: 0x0600753C RID: 30012 RVA: 0x002943D8 File Offset: 0x002925D8
		public void Cleanup()
		{
			List<TKey> list = Pool.Get<List<TKey>>();
			foreach (KeyValuePair<TKey, TokenBucket> keyValuePair in this._buckets)
			{
				if (keyValuePair.Value.IsFull)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (TKey key in list)
			{
				TokenBucket tokenBucket;
				if (this._buckets.TryGetValue(key, out tokenBucket))
				{
					Pool.Free<TokenBucket>(ref tokenBucket);
					this._buckets.Remove(key);
				}
			}
			Pool.FreeUnmanaged<TKey>(ref list);
		}

		// Token: 0x04006E93 RID: 28307
		private readonly Dictionary<TKey, TokenBucket> _buckets;
	}
}
