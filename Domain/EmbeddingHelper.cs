using System.Runtime.InteropServices;

public static class EmbeddingHelper
{
    public static byte[] ToBytes(ReadOnlyMemory<float> v) =>
        MemoryMarshal.AsBytes(v.Span).ToArray();

    public static float[] ToFloats(byte[] bytes) =>
        MemoryMarshal.Cast<byte, float>(bytes).ToArray();
}