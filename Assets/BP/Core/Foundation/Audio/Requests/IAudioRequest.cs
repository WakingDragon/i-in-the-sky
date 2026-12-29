namespace BP.Core.Foundation.Audio
{
    //needs to be cast to have a typesafe Resource component
    public interface IAudioRequest
    {
        ClipParams Parameters { get; set; }
        SpatialContext SpatialCtx { get; set; }
    }
}