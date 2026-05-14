using System;
using Facepunch;

namespace ConVar
{
	// Token: 0x02001794 RID: 6036
	public class Manifest
	{
		// Token: 0x06008BEF RID: 35823 RVA: 0x003200D8 File Offset: 0x0031E2D8
		[ServerVar]
		[ClientVar]
		public static object PrintManifest()
		{
			return Application.Manifest;
		}

		// Token: 0x06008BF0 RID: 35824 RVA: 0x003200E0 File Offset: 0x0031E2E0
		[ClientVar]
		[ServerVar]
		public static object PrintManifestRaw()
		{
			return Manifest.Contents;
		}
	}
}
