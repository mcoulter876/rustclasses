using System;
using System.Net;
using Newtonsoft.Json;

// Token: 0x02000FAA RID: 4010
[JsonModel]
public class IPAddressJsonConverter : JsonConverter
{
	// Token: 0x06006938 RID: 26936 RVA: 0x002656C4 File Offset: 0x002638C4
	public override bool CanConvert(Type objectType)
	{
		return objectType == typeof(IPAddress);
	}

	// Token: 0x06006939 RID: 26937 RVA: 0x002656D8 File Offset: 0x002638D8
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		IPAddress ipaddress = value as IPAddress;
		string value2 = (ipaddress != null) ? ipaddress.ToString() : null;
		writer.WriteValue(value2);
	}

	// Token: 0x0600693A RID: 26938 RVA: 0x00265700 File Offset: 0x00263900
	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType != JsonToken.String)
		{
			return null;
		}
		IPAddress result;
		if (!IPAddress.TryParse((string)reader.Value, out result))
		{
			return null;
		}
		return result;
	}
}
