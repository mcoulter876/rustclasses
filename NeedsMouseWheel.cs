using System;

// Token: 0x0200105C RID: 4188
public class NeedsMouseWheel : ListComponent<global::NeedsMouseWheel>
{
	// Token: 0x06006AB3 RID: 27315 RVA: 0x0026AABC File Offset: 0x00268CBC
	public static bool AnyActive()
	{
		return ListComponent<global::NeedsMouseWheel>.InstanceList.Count > 0;
	}
}
