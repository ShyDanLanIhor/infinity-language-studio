using Shyryi.App.Base.Enums;

namespace Shyryi.App.Base.Utils;

public static class HttpVerbUtil
{
    public static HttpMethod ToMethod(this HttpVerb verb)
        => verb switch
        {
            HttpVerb.Get => HttpMethod.Get,
            HttpVerb.Post => HttpMethod.Post,
            HttpVerb.Put => HttpMethod.Put,
            HttpVerb.Patch => HttpMethod.Patch,
            HttpVerb.Delete => HttpMethod.Delete,
            HttpVerb.Head => HttpMethod.Head,
            HttpVerb.Options => HttpMethod.Options,
            HttpVerb.Trace => HttpMethod.Trace,
            _ => throw new ArgumentOutOfRangeException(nameof(verb), verb, null)
        };
}
