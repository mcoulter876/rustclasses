using System;

// Token: 0x020012E7 RID: 4839
public class NetworkedProperty<T> where T : IEquatable<T>
{
	// Token: 0x170008C5 RID: 2245
	// (get) Token: 0x060070E3 RID: 28899 RVA: 0x0027F71C File Offset: 0x0027D91C
	// (set) Token: 0x060070E4 RID: 28900 RVA: 0x0027F724 File Offset: 0x0027D924
	public T Value
	{
		get
		{
			return this.val;
		}
		set
		{
			if (!this.val.Equals(value))
			{
				this.val = value;
				if (this.entity.isServer)
				{
					this.entity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				}
			}
		}
	}

	// Token: 0x060070E5 RID: 28901 RVA: 0x0027F75C File Offset: 0x0027D95C
	public NetworkedProperty(global::BaseEntity entity)
	{
		this.entity = entity;
	}

	// Token: 0x060070E6 RID: 28902 RVA: 0x0027F76C File Offset: 0x0027D96C
	public static implicit operator T(global::NetworkedProperty<T> value)
	{
		return value.Value;
	}

	// Token: 0x04006945 RID: 26949
	private T val;

	// Token: 0x04006946 RID: 26950
	private global::BaseEntity entity;
}
