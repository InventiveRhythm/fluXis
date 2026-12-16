using System.Net.Http;
using WebRequest = osu.Framework.IO.Network.WebRequest;

namespace fluXis.Online.API.Requests.Upload;

public class AssetUploadRequest : APIRequest<string>
{
    protected override string Path => $"/uploads/assets/{type}";
    protected override HttpMethod Method => HttpMethod.Post;
    protected override string ContentType => string.Empty;

    // ReSharper disable once ReplaceWithFieldKeyword // <- this is stupid
    private readonly string type;
    private readonly byte[] file;

    public AssetUploadRequest(string type, byte[] file)
    {
        this.type = type;
        this.file = file;
    }

    protected override WebRequest CreateWebRequest(string url)
    {
        var req = base.CreateWebRequest(url);
        req.AddFile("file", file);
        return req;
    }
}
