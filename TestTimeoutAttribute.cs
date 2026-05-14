using System;

// Token: 0x0200001C RID: 28
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class TestTimeoutAttribute : Attribute
{
	// Token: 0x17000039 RID: 57
	// (get) Token: 0x06000091 RID: 145 RVA: 0x00003BE0 File Offset: 0x00001DE0
	public float TimeoutSeconds { get; }

	// Token: 0x06000092 RID: 146 RVA: 0x00003BE8 File Offset: 0x00001DE8
	public TestTimeoutAttribute(float timeoutSeconds)
	{
		this.TimeoutSeconds = Math.Max(0.1f, timeoutSeconds);
	}
}
