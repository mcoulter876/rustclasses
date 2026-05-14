using System;
using System.Diagnostics;
using Facepunch.Rust;
using UnityEngine;

// Token: 0x020012CD RID: 4813
public struct Timing
{
	// Token: 0x06007055 RID: 28757 RVA: 0x0027CFB4 File Offset: 0x0027B1B4
	public static global::Timing Start(string name)
	{
		return new global::Timing(name);
	}

	// Token: 0x06007056 RID: 28758 RVA: 0x0027CFBC File Offset: 0x0027B1BC
	public void End()
	{
		if (this.sw.Elapsed.TotalSeconds > 0.30000001192092896)
		{
			UnityEngine.Debug.Log("[" + this.sw.Elapsed.TotalSeconds.ToString("0.0") + "s] " + this.name);
			Facepunch.Rust.PerformanceLogging server = Facepunch.Rust.PerformanceLogging.server;
			if (server == null)
			{
				return;
			}
			server.SetTiming(this.name, this.sw.Elapsed);
		}
	}

	// Token: 0x06007057 RID: 28759 RVA: 0x0027D044 File Offset: 0x0027B244
	public Timing(string name)
	{
		this.sw = Stopwatch.StartNew();
		this.name = name;
	}

	// Token: 0x040068ED RID: 26861
	private Stopwatch sw;

	// Token: 0x040068EE RID: 26862
	private string name;
}
