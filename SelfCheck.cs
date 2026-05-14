using System;
using System.Runtime.InteropServices;
using Facepunch;
using UnityEngine;

// Token: 0x02000A4E RID: 2638
public static class SelfCheck
{
	// Token: 0x06005394 RID: 21396 RVA: 0x001DE524 File Offset: 0x001DC724
	public static bool Run()
	{
		if (FileSystem.Backend.isError)
		{
			return global::SelfCheck.Failed("Asset Bundle Error: " + FileSystem.Backend.loadingError);
		}
		if (FileSystem.Load<global::GameManifest>("Assets/manifest.asset", true) == null)
		{
			return global::SelfCheck.Failed("Couldn't load game manifest - verify your game content!");
		}
		if (!global::SelfCheck.TestRustNative())
		{
			return false;
		}
		if (CommandLine.HasSwitch("-force-feature-level-9-3"))
		{
			return global::SelfCheck.Failed("Invalid command line argument: -force-feature-level-9-3");
		}
		if (CommandLine.HasSwitch("-force-feature-level-10-0"))
		{
			return global::SelfCheck.Failed("Invalid command line argument: -force-feature-level-10-0");
		}
		return !CommandLine.HasSwitch("-force-feature-level-10-1") || global::SelfCheck.Failed("Invalid command line argument: -force-feature-level-10-1");
	}

	// Token: 0x06005395 RID: 21397 RVA: 0x001DE5C4 File Offset: 0x001DC7C4
	private static bool Failed(string Message)
	{
		if (SingletonComponent<global::Bootstrap>.Instance)
		{
			SingletonComponent<global::Bootstrap>.Instance.currentLoadingPhrase = null;
			SingletonComponent<global::Bootstrap>.Instance.ThrowError(Message);
		}
		Debug.LogError("SelfCheck Failed: " + Message);
		return false;
	}

	// Token: 0x06005396 RID: 21398 RVA: 0x001DE5FC File Offset: 0x001DC7FC
	private static bool TestRustNative()
	{
		try
		{
			if (!global::SelfCheck.RustNative_VersionCheck(5))
			{
				return global::SelfCheck.Failed("RustNative is wrong version!");
			}
		}
		catch (DllNotFoundException ex)
		{
			return global::SelfCheck.Failed("RustNative library couldn't load! " + ex.Message);
		}
		return true;
	}

	// Token: 0x06005397 RID: 21399
	[DllImport("RustNative")]
	private static extern bool RustNative_VersionCheck(int version);
}
