using System;
using Network;

// Token: 0x02000CE8 RID: 3304
public class NetworkCryptographyServer : global::NetworkCryptography
{
	// Token: 0x06005E23 RID: 24099 RVA: 0x00214E10 File Offset: 0x00213010
	protected override void EncryptionHandler(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst)
	{
		if (connection.encryptionLevel > 1U)
		{
			global::EACServer.Encrypt(connection, src, ref dst);
			return;
		}
		global::Craptography.XOR(2621U, src, ref dst);
	}

	// Token: 0x06005E24 RID: 24100 RVA: 0x00214E30 File Offset: 0x00213030
	protected override void DecryptionHandler(Connection connection, ArraySegment<byte> src, ref ArraySegment<byte> dst)
	{
		if (connection.encryptionLevel > 1U)
		{
			global::EACServer.Decrypt(connection, src, ref dst);
			return;
		}
		global::Craptography.XOR(2621U, src, ref dst);
	}
}
