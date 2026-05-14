using System;
using System.Collections;
using Network;

// Token: 0x02000F3C RID: 3900
public static class Auth_EAC
{
	// Token: 0x060066B4 RID: 26292 RVA: 0x00252320 File Offset: 0x00250520
	public static IEnumerator Run(Connection connection)
	{
		connection.authStatusEAC = string.Empty;
		if (!connection.active)
		{
			yield break;
		}
		if (connection.rejected)
		{
			yield break;
		}
		global::EACServer.OnJoinGame(connection);
		while (connection.active && !connection.rejected && connection.authStatusEAC == string.Empty)
		{
			yield return null;
		}
		yield break;
	}
}
