Shader "Unlit/Tutorial04Shader"
{
   Properties
   {
        _MainTex("Texture", 2D) = "white" { }
        _Color("Color", Color) = (1, 1, 1, 1)
        _OutlineThickness("Outline Thickness", Float) = 1
   }

    SubShader
    {
        Cull Off // were not gonna ignore any pixels
        Blend One OneMinusSrcAlpha

        Pass 
        {
            CGPROGRAM
            
            #pragma vertex vertexFunc
            #pragma fragment fragmentFunc
            #include "UnityCG.cginc"

            sampler2D _MainTex;

            struct v2f
            {
                float4 position : SV_POSITION;
                half2 uv : TEXCOORD0;
            };

            v2f vertexFunc(appdata_base v)
            {
                v2f o;
                o.position = UnityObjectToClipPos(v.vertex); // mesh space to camera space
                o.uv = v.texcoord;

                return o;
            }

            //render it on screen
            fixed4 _Color;
            float4 _MainTex_TexelSize;
            float _OutlineThickness;

            fixed4 fragmentFunc(v2f i) : COLOR 
            {
                half4 c = tex2D(_MainTex, i.uv);
                c.rgb *= c.a;
                half4 outlineC = _Color;
                outlineC.a *= ceil(c.a); // ceil rounds up numbers with decimals
                outlineC.rgb *= outlineC.a; 

                // fixed2 is like vector2
                // _MainTex_TexelSize is the size of 1 pixel
                fixed upAlpha = tex2D(_MainTex, i.uv + fixed2(0, _MainTex_TexelSize.y) * _OutlineThickness).a; // checks the alpha of the pixel above the pixel we're currently checking..
                fixed downAlpha = tex2D(_MainTex, i.uv - fixed2(0, _MainTex_TexelSize.y) * _OutlineThickness).a; // checks the alpha of the pixel below the pixel we're currently checking..
                fixed leftAlpha = tex2D(_MainTex, i.uv - fixed2(_MainTex_TexelSize.x, 0) * _OutlineThickness).a; // checks the alpha of the pixel on the left of the pixel we're currently checking..
                fixed rightAlpha = tex2D(_MainTex, i.uv + fixed2(_MainTex_TexelSize.x, 0) * _OutlineThickness).a; // checks the alpha of the pixel on the right of the pixel we're currently checking..

                return lerp(outlineC, c, ceil(upAlpha * downAlpha * rightAlpha * leftAlpha)); // is this value returns 0, it means there a transparent pixel beside the pixel we're currently checking
            }

            ENDCG
        }
    }
}
