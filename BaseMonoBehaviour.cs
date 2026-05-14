using System;
using Development.Attributes;

// Token: 0x0200123E RID: 4670
[Development.Attributes.ResetStaticFields]
public abstract class BaseMonoBehaviour : FacepunchBehaviour
{
	// Token: 0x06006E1D RID: 28189 RVA: 0x00273930 File Offset: 0x00271B30
	public virtual bool IsDebugging()
	{
		return false;
	}

	// Token: 0x06006E1E RID: 28190 RVA: 0x00273934 File Offset: 0x00271B34
	public virtual string GetLogColor()
	{
		return "yellow";
	}

	// Token: 0x06006E1F RID: 28191 RVA: 0x0027393C File Offset: 0x00271B3C
	public void LogEntry(global::RustLog.EntryType log, int level, string fmtString)
	{
		if (!this.IsDebugging() && global::RustLog.GetLevel(log) < level)
		{
			return;
		}
		this.LogImpl(log, level, fmtString);
	}

	// Token: 0x06006E20 RID: 28192 RVA: 0x0027395C File Offset: 0x00271B5C
	public void LogEntry<T1>(global::RustLog.EntryType log, int level, string fmtString, T1 arg1)
	{
		if (!this.IsDebugging() && global::RustLog.GetLevel(log) < level)
		{
			return;
		}
		string message = string.Format(fmtString, arg1);
		this.LogImpl(log, level, message);
	}

	// Token: 0x06006E21 RID: 28193 RVA: 0x00273994 File Offset: 0x00271B94
	public void LogEntry<T1, T2>(global::RustLog.EntryType log, int level, string fmtString, T1 arg1, T2 arg2)
	{
		if (!this.IsDebugging() && global::RustLog.GetLevel(log) < level)
		{
			return;
		}
		string message = string.Format(fmtString, arg1, arg2);
		this.LogImpl(log, level, message);
	}

	// Token: 0x06006E22 RID: 28194 RVA: 0x002739D4 File Offset: 0x00271BD4
	public void LogEntry<T1, T2, T3>(global::RustLog.EntryType log, int level, string fmtString, T1 arg1, T2 arg2, T3 arg3)
	{
		if (!this.IsDebugging() && global::RustLog.GetLevel(log) < level)
		{
			return;
		}
		string message = string.Format(fmtString, arg1, arg2, arg3);
		this.LogImpl(log, level, message);
	}

	// Token: 0x06006E23 RID: 28195 RVA: 0x00273A18 File Offset: 0x00271C18
	protected virtual string GetLogIdentity()
	{
		return string.Format("{0} (InstID: {1:x})", this, base.gameObject.GetInstanceID());
	}

	// Token: 0x06006E24 RID: 28196 RVA: 0x00273A38 File Offset: 0x00271C38
	private void LogImpl(global::RustLog.EntryType entryType, int level, string message)
	{
		string msgFormat = "<color={0}>{1}</color>: {2}";
		global::RustLog.Log<string, string, string>(entryType, level, base.gameObject, msgFormat, this.GetLogColor(), this.GetLogIdentity(), message);
	}
}
