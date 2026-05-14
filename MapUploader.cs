using System;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02000F4D RID: 3917
public static class MapUploader
{
	// Token: 0x1700080C RID: 2060
	// (get) Token: 0x06006724 RID: 26404 RVA: 0x00255228 File Offset: 0x00253428
	// (set) Token: 0x06006725 RID: 26405 RVA: 0x00255230 File Offset: 0x00253430
	public static bool IsUploaded { get; private set; }

	// Token: 0x1700080D RID: 2061
	// (get) Token: 0x06006726 RID: 26406 RVA: 0x00255238 File Offset: 0x00253438
	// (set) Token: 0x06006727 RID: 26407 RVA: 0x00255240 File Offset: 0x00253440
	public static string OriginalName { get; private set; }

	// Token: 0x1700080E RID: 2062
	// (get) Token: 0x06006728 RID: 26408 RVA: 0x00255248 File Offset: 0x00253448
	// (set) Token: 0x06006729 RID: 26409 RVA: 0x00255250 File Offset: 0x00253450
	public static string OriginalMapFileName { get; private set; }

	// Token: 0x1700080F RID: 2063
	// (get) Token: 0x0600672A RID: 26410 RVA: 0x00255258 File Offset: 0x00253458
	// (set) Token: 0x0600672B RID: 26411 RVA: 0x00255260 File Offset: 0x00253460
	public static string OriginalSaveFileName { get; private set; }

	// Token: 0x17000810 RID: 2064
	// (get) Token: 0x0600672C RID: 26412 RVA: 0x00255268 File Offset: 0x00253468
	// (set) Token: 0x0600672D RID: 26413 RVA: 0x00255270 File Offset: 0x00253470
	public static bool IsImageUploaded { get; private set; }

	// Token: 0x17000811 RID: 2065
	// (get) Token: 0x0600672E RID: 26414 RVA: 0x00255278 File Offset: 0x00253478
	// (set) Token: 0x0600672F RID: 26415 RVA: 0x00255280 File Offset: 0x00253480
	public static string ImageUrl { get; private set; }

	// Token: 0x06006730 RID: 26416 RVA: 0x00255288 File Offset: 0x00253488
	public static Task UploadMap()
	{
		global::MapUploader.<UploadMap>d__25 <UploadMap>d__;
		<UploadMap>d__.<>t__builder = AsyncTaskMethodBuilder.Create();
		<UploadMap>d__.<>1__state = -1;
		<UploadMap>d__.<>t__builder.Start<global::MapUploader.<UploadMap>d__25>(ref <UploadMap>d__);
		return <UploadMap>d__.<>t__builder.Task;
	}

	// Token: 0x06006731 RID: 26417 RVA: 0x002552C4 File Offset: 0x002534C4
	private static Task<string> UploadMapImpl(Stream stream, string mapFileName)
	{
		global::MapUploader.<UploadMapImpl>d__26 <UploadMapImpl>d__;
		<UploadMapImpl>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
		<UploadMapImpl>d__.stream = stream;
		<UploadMapImpl>d__.mapFileName = mapFileName;
		<UploadMapImpl>d__.<>1__state = -1;
		<UploadMapImpl>d__.<>t__builder.Start<global::MapUploader.<UploadMapImpl>d__26>(ref <UploadMapImpl>d__);
		return <UploadMapImpl>d__.<>t__builder.Task;
	}

	// Token: 0x06006732 RID: 26418 RVA: 0x00255310 File Offset: 0x00253510
	public static void UploadMapImage(byte[] image)
	{
		global::MapUploader.<UploadMapImage>d__27 <UploadMapImage>d__;
		<UploadMapImage>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<UploadMapImage>d__.image = image;
		<UploadMapImage>d__.<>1__state = -1;
		<UploadMapImage>d__.<>t__builder.Start<global::MapUploader.<UploadMapImage>d__27>(ref <UploadMapImage>d__);
	}

	// Token: 0x06006733 RID: 26419 RVA: 0x00255348 File Offset: 0x00253548
	private static Task<string> UploadMapImageImpl(byte[] image, string mapFileName)
	{
		global::MapUploader.<UploadMapImageImpl>d__28 <UploadMapImageImpl>d__;
		<UploadMapImageImpl>d__.<>t__builder = AsyncTaskMethodBuilder<string>.Create();
		<UploadMapImageImpl>d__.image = image;
		<UploadMapImageImpl>d__.mapFileName = mapFileName;
		<UploadMapImageImpl>d__.<>1__state = -1;
		<UploadMapImageImpl>d__.<>t__builder.Start<global::MapUploader.<UploadMapImageImpl>d__28>(ref <UploadMapImageImpl>d__);
		return <UploadMapImageImpl>d__.<>t__builder.Task;
	}

	// Token: 0x0400572F RID: 22319
	private static readonly HttpClient Http = new HttpClient();
}
