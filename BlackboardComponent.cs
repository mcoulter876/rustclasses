using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x020018C0 RID: 6336
	public class BlackboardComponent : global::EntityComponent<global::BaseEntity>, IServerComponent
	{
		// Token: 0x060091FA RID: 37370 RVA: 0x0033FF64 File Offset: 0x0033E164
		public override void InitShared()
		{
			base.InitShared();
			base.InvokeRepeating("CleanExpiredFacts", UnityEngine.Random.value, 1f);
		}

		// Token: 0x060091FB RID: 37371 RVA: 0x0033FF84 File Offset: 0x0033E184
		public void Add(string value, float duration = 30f)
		{
			if (!this.addedFacts.TryAdd(value, 1))
			{
				return;
			}
			this.factExpirationTimes[value] = Time.time + duration;
		}

		// Token: 0x060091FC RID: 37372 RVA: 0x0033FFAC File Offset: 0x0033E1AC
		public void Increment(string value, float duration = 30f)
		{
			int num;
			if (!this.addedFacts.TryGetValue(value, out num))
			{
				num = 0;
			}
			num++;
			this.addedFacts[value] = num;
			this.factExpirationTimes[value] = Time.time + duration;
		}

		// Token: 0x060091FD RID: 37373 RVA: 0x0033FFF0 File Offset: 0x0033E1F0
		public void Remove(string value)
		{
			if (!this.addedFacts.Remove(value))
			{
				return;
			}
			this.factExpirationTimes.Remove(value);
		}

		// Token: 0x060091FE RID: 37374 RVA: 0x00340010 File Offset: 0x0033E210
		public void Clear()
		{
			this.addedFacts.Clear();
			this.factExpirationTimes.Clear();
		}

		// Token: 0x060091FF RID: 37375 RVA: 0x00340028 File Offset: 0x0033E228
		public bool Has(string value)
		{
			return this.addedFacts.ContainsKey(value);
		}

		// Token: 0x06009200 RID: 37376 RVA: 0x00340038 File Offset: 0x0033E238
		public bool Count(string value, out int count)
		{
			return this.addedFacts.TryGetValue(value, out count);
		}

		// Token: 0x06009201 RID: 37377 RVA: 0x00340048 File Offset: 0x0033E248
		public void CleanExpiredFacts()
		{
			using (TimeWarning.New("BlackboardComponent.CleanExpiredFacts", 0))
			{
				float time = Time.time;
				using (PooledList<string> pooledList = Pool.Get<PooledList<string>>())
				{
					foreach (KeyValuePair<string, int> keyValuePair in this.addedFacts)
					{
						string text;
						int num;
						keyValuePair.Deconstruct(out text, out num);
						string text2 = text;
						if (this.factExpirationTimes[text2] < time)
						{
							pooledList.Add(text2);
						}
					}
					foreach (string value in pooledList)
					{
						this.Remove(value);
					}
				}
			}
		}

		// Token: 0x04008BF7 RID: 35831
		private const float factDuration = 30f;

		// Token: 0x04008BF8 RID: 35832
		private Dictionary<string, int> addedFacts = new Dictionary<string, int>();

		// Token: 0x04008BF9 RID: 35833
		private Dictionary<string, float> factExpirationTimes = new Dictionary<string, float>();
	}
}
