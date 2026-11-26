// BoxBlur.hlsl
void Box_Blur_float(UnityTexture2D Tex, UnitySamplerState Samp, float2 UV,
                   float2 TexelSize, float Radius, out float4 Out)
{
    float4 sum = 0;
    int r = (int)Radius;
    int count = 0;

    for (int y = -r; y <= r; y++)
    {
        for (int x = -r; x <= r; x++)
        {
            float2 offset = float2(x, y) * TexelSize;
            sum += SAMPLE_TEXTURE2D_LOD(Tex, Samp, UV + offset, 0);
            count++;
        }
    }
    Out = sum / count;
}