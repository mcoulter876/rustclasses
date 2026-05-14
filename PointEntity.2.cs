using System;

// Token: 0x02000905 RID: 2309
public class PointEntity<T> : global::PointEntity where T : global::PointEntity<T>
{
	// Token: 0x06004D00 RID: 19712 RVA: 0x001BF5E0 File Offset: 0x001BD7E0
	public override void PreInitShared()
	{
		base.PreInitShared();
		if (base.isServer)
		{
			global::PointEntity<T>.ServerInstance = (this as T);
		}
	}

	// Token: 0x06004D01 RID: 19713 RVA: 0x001BF600 File Offset: 0x001BD800
	public override void DestroyShared()
	{
		base.DestroyShared();
		if (base.isServer)
		{
			global::PointEntity<T>.ServerInstance = default(T);
		}
	}

	// Token: 0x04003A3F RID: 14911
	public static T ServerInstance;
}
