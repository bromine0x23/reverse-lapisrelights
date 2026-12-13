/* Game-accurate toon & outline shaders for Lapis Re:LiGHTs (`Lapis/Character/*`).
 *
 * Reconstructed from 1.5.0 GLES3 shader disassembly (see docs/logic/rendering.md):
 *  - Half-Lambert + smoothstep(_Ramp) cel diffuse with min(ramp, _ShadeTex.a) AO
 *  - Face: head-up lighting + _MaskTex.a forehead bangs shade + _MainTex.a cheek blush
 *  - Eye: vertex-color dual layer + rotating/oscillating HDR highlight
 *  - Hair: smoothstep(N·H)^_Shinness * _SpecularTex + tangent-extruded outline
 *  - Body Base / Feature / Sparkle / Enemy: stepped specular, Kajiya-Kay / Circle
 *    anisotropy, 3x3 UV cellular hash sparkle, emission
 *  - Fresnel Rim: clamp(y * pow(1 - N·V, z) + x, 0, 1) * w * max(N·L, 0)
 *    tinted by mix(diffuse, _RimColor, _SceneRim)
 *  - Single-pass custom pixel light (PIXELLIGHT1)
 *  - 4-tier Shader LOD (400 / 300 / 200 / 100)
 *  - Clip-space aspect-compensated outline with vertex color R (width) / G (Z bias)
 *    and _MainTex * lerp(1, _OutlineColor.rgb, _OutlineColor.a) tinting
 */

export const vertexShader = /* glsl */ `
#include <common>
#include <color_pars_vertex>
#include <skinning_pars_vertex>
#include <morphtarget_pars_vertex>

#ifdef USE_TANGENT
  varying vec3 vWorldTangent;
  varying vec3 vWorldBitangent;
#endif

varying vec2 vUv;
varying vec3 vWorldNormal;
varying vec3 vWorldPosition;
varying vec4 vVertexColor;
varying vec3 vObjectUp;
varying vec4 vScreenPos;

void main() {
  #ifdef USE_UV1
    vUv = uv1;
  #else
    vUv = uv;
  #endif

  #if defined( USE_COLOR_ALPHA )
    vVertexColor = color;
  #elif defined( USE_COLOR )
    vVertexColor = vec4( color, 1.0 );
  #else
    vVertexColor = vec4( 1.0 );
  #endif

  #include <beginnormal_vertex>
  #include <morphnormal_vertex>
  #include <skinbase_vertex>
  #include <skinnormal_vertex>

  #include <begin_vertex>
  #include <morphtarget_vertex>
  #include <skinning_vertex>

  vec4 worldPosition = modelMatrix * vec4( transformed, 1.0 );
  vWorldPosition = worldPosition.xyz;
  vWorldNormal = normalize( mat3( modelMatrix ) * objectNormal );
  vObjectUp = normalize( mat3( modelMatrix ) * vec3( 0.0, 1.0, 0.0 ) );

  #ifdef USE_TANGENT
    vWorldTangent = normalize( mat3( modelMatrix ) * objectTangent );
    vWorldBitangent = normalize( cross( vWorldNormal, vWorldTangent ) * tangent.w );
  #endif

  vec4 clipPos = projectionMatrix * viewMatrix * worldPosition;
  vScreenPos = clipPos;
  gl_Position = clipPos;
}
`;

export const fragmentShader = /* glsl */ `
#include <common>

uniform sampler2D uMainTex;
uniform sampler2D uShadeTex;
uniform sampler2D uMaskTex;
uniform sampler2D uSpecTex;
uniform sampler2D uFeatureTex;

uniform vec4 uColor;
uniform float uCutoff;
uniform float uOpacity;
uniform float uTime;
uniform float uShaderLOD;

// Main directional light & scene ambient
uniform vec3 uLightDir;
uniform vec3 uLightColor;
uniform vec3 uAmbientColor;
uniform float uLightPower;
uniform float uLightRadiance;

// Cel shading & material controls
uniform float uRamp;
uniform float uRampSoftness;
uniform float uShadeStrength;
uniform float uAOStrength;

// Rim light (Oz.Graphics.ShaderSettings)
uniform vec4 uRimParam;
uniform vec3 uRimColor;
uniform float uSceneRim;
uniform float uRimStrength;

// Specular / Aniso / Sparkle / Emission
uniform vec4 uSpecularColor;
uniform float uShininess;
uniform float uSpecularRamp;
uniform float uAnisoMode;
uniform float uAnisoOffset;
uniform vec4 uSparkleParam;
uniform vec3 uEmission;

// Face & Eye
uniform vec3 uCheekColor;
uniform float uCheekPower;
uniform float uForeheadShade;
uniform float uRotAng;
uniform float uHighLight;
uniform float uBrightness;
uniform float uAmplitude;
uniform float uPeriod;

// Custom single-pass pixel light (LightSettings: PIXELLIGHT1)
uniform float uPixelLightEnabled;
uniform vec4 uPixelLightPos; // w < 0: directional (-xyz); w >= 0: point (xyz, range=w)
uniform vec4 uPixelLightCol;

varying vec2 vUv;
varying vec3 vWorldNormal;
varying vec3 vWorldPosition;
varying vec4 vVertexColor;
varying vec3 vObjectUp;
varying vec4 vScreenPos;

#ifdef USE_TANGENT
  varying vec3 vWorldTangent;
  varying vec3 vWorldBitangent;
#endif

// Game's smoothstep ramp: smoothstep(0.5 * ramp, 1.0 - 0.5 * ramp, value)
// uRampSoftness scales (1 - ramp) so the UI slider can still tune softness cleanly.
float evalRamp( float value, float ramp ) {
  float width = max( ( 1.0 - clamp( ramp, 0.0, 0.995 ) ) * uRampSoftness, 0.002 );
  float t = clamp( ( value - ( 0.5 - 0.5 * width ) ) / width, 0.0, 1.0 );
  return t * t * ( 3.0 - 2.0 * t );
}

// Game's Fresnel rim term: clamp(y * pow(1 - N·V, z) + x, 0, 1) * w * max(N·L, 0)
float evalRimFactor( vec3 N, vec3 V, vec3 L ) {
  float ndotv = clamp( dot( N, V ), 0.0, 1.0 );
  float fresnel = pow( max( 1.0 - ndotv, 1e-4 ), max( uRimParam.z, 0.1 ) );
  float rim = clamp( uRimParam.y * fresnel + uRimParam.x, 0.0, 1.0 );
  return rim * uRimParam.w * max( dot( N, L ), 0.0 ) * uRimStrength;
}

// Game's single-pass custom pixel light (LightSettings.cs)
vec3 evalPixelLight( vec3 N, vec3 worldPos ) {
  if ( uPixelLightEnabled < 0.5 || uShaderLOD < 250.0 ) return vec3( 0.0 );
  vec3 plDir;
  float atten = 1.0;
  if ( uPixelLightPos.w < 0.0 ) {
    plDir = normalize( -uPixelLightPos.xyz );
  } else {
    vec3 toLight = uPixelLightPos.xyz - worldPos;
    float dist = length( toLight );
    plDir = dist > 1e-4 ? toLight / dist : vec3( 0.0, 1.0, 0.0 );
    float range = max( uPixelLightPos.w, 0.001 );
    atten = clamp( 1.0 - dist / range, 0.0, 1.0 );
    atten *= atten;
  }
  float ndl = max( dot( N, plDir ), 0.0 );
  return uPixelLightCol.rgb * uPixelLightCol.a * ndl * atten;
}

// 3x3 cellular hash sparkle (Lapis/Character/Body Feature Sparkle)
vec3 evalSparkle( vec3 baseColor, vec2 uv, float mask, float ndl, vec3 lightCol ) {
  if ( mask <= 0.001 || uSparkleParam.w <= 0.001 ) return baseColor;
  float res = max( uSparkleParam.x, 1.0 );
  float size = uSparkleParam.y * 0.0075;
  float freq = uSparkleParam.z;
  float screenX = vScreenPos.x / max( abs( vScreenPos.w ), 1e-4 );
  float phase = ( screenX * freq + ( uv.x * res + ndl ) ) * freq;
  float twinkle = max( sin( phase ), 0.0 ) * mask * uSparkleParam.w;
  if ( twinkle <= 0.001 ) return baseColor;

  vec2 cellUv = fract( uv * res );
  vec3 accum = baseColor;
  for ( int ix = -1; ix <= 1; ix++ ) {
    for ( int iy = -1; iy <= 1; iy++ ) {
      vec2 offset = vec2( float( ix ), float( iy ) );
      vec3 p3 = floor( uv.xyx * res + offset.xyx );
      p3 = fract( p3 * vec3( 0.1031, 0.1030, 0.0973 ) );
      p3 += dot( p3, p3.yzx + 19.19 );
      vec2 rnd = fract( ( p3.zy ) * ( p3.yz + p3.xx ) );
      vec2 diff = cellUv - rnd - offset;
      float d = length( diff );
      if ( d > 1e-5 && ( size / d ) > 0.1 ) {
        accum += lightCol * twinkle;
      }
    }
  }
  return accum;
}

void main() {
  vec4 base = texture2D( uMainTex, vUv );
  float alpha = base.a * uColor.a * uOpacity;

  #if defined( ALPHA_CUTOUT )
    if ( alpha < uCutoff ) discard;
  #endif

  vec3 N = normalize( vWorldNormal );
  vec3 V = normalize( cameraPosition - vWorldPosition );
  vec3 L = normalize( uLightDir );
  vec3 lightCol = uLightColor * uLightPower * uLightRadiance;

  // LOD 100 (Low): flat MainTex * LightColor * LightRadiance * Color
  if ( uShaderLOD < 150.0 ) {
    vec3 flatCol = base.rgb * lightCol * uColor.rgb;
    #if defined( ALPHA_BLEND )
      gl_FragColor = vec4( flatCol, alpha );
    #else
      gl_FragColor = vec4( flatCol, 1.0 );
    #endif
    #include <tonemapping_fragment>
    #include <colorspace_fragment>
    return;
  }

  // ------------------------------------------------------------------ Eye
  #if defined( KIND_EYE )
    float rot = uRotAng + uAmplitude * sin( uTime * uPeriod );
    float sRot = sin( rot );
    float cRot = cos( rot );
    vec2 centered = vUv - vec2( 0.5 );
    vec2 rotUv = vec2(
      centered.x * cRot - centered.y * sRot,
      centered.x * sRot + centered.y * cRot
    ) + vec2( 0.5 );
    float hlAlpha = texture2D( uMainTex, rotUv ).a;

    #if defined( HAS_VERTEX_COLOR )
      // Exact game dual-layer eye: vertexColor.r == 0 is iris, != 0 is highlight quad
      if ( hlAlpha * uHighLight - vVertexColor.r + 0.5 < 0.0 ) discard;
      float isHighlight = vVertexColor.r * vVertexColor.r > 1e-6 ? 1.0 : 0.0;
      vec3 eyeRgb = mix( base.rgb, vec3( uBrightness ), isHighlight );
    #else
      // Fallback for legacy GLBs exported without COLOR_0: blend rotated highlight
      float hlMask = smoothstep( 0.45, 0.65, hlAlpha * uHighLight );
      vec3 eyeRgb = mix( base.rgb, vec3( uBrightness ), hlMask * 0.85 );
    #endif

    vec3 eyeLit = eyeRgb * ( lightCol + evalPixelLight( N, vWorldPosition ) );
    vec3 eyeOut = eyeLit * uColor.rgb;
    gl_FragColor = vec4( eyeOut, 1.0 );

  // ------------------------------------------------------------------ Brow
  #elif defined( KIND_BROW )
    vec3 browCol = base.rgb * ( lightCol + evalPixelLight( N, vWorldPosition ) ) * uColor.rgb;
    gl_FragColor = vec4( browCol, 1.0 );

  // ------------------------------------------------------------------ Effect / Unlit
  #elif defined( KIND_EFFECT )
    vec3 fxCol = base.rgb * uColor.rgb;
    float fxAlpha = clamp( alpha, 0.0, 1.0 );
    gl_FragColor = vec4( fxCol, fxAlpha );

  // ------------------------------------------------------------------ Face
  #elif defined( KIND_FACE )
    // Cheek blush: (1 - MainTex.a) * _CheekPower -> _CheekColor
    vec3 faceAlbedo = mix( base.rgb, uCheekColor.rgb, ( 1.0 - base.a ) * uCheekPower );

    // Head-up lighting + forehead bangs shade (_MaskTex.a)
    float upHalf = max( dot( L, normalize( vObjectUp ) ) * 0.5 + 0.5, 0.0 );
    float upLit = sqrt( upHalf );
    float maskA = 1.0;
    #if defined( HAS_MASK )
      maskA = texture2D( uMaskTex, vUv ).a;
    #endif
    float fh = clamp( ( uForeheadShade - maskA ) * 20.0, 0.0, 1.0 );
    fh = fh * fh * ( 3.0 - 2.0 * fh );

    vec4 faceShade = vec4( 1.0 );
    #if defined( HAS_SHADE )
      faceShade = texture2D( uShadeTex, vUv );
    #endif
    vec3 shadeRgb = mix( vec3( 1.0 ), faceShade.rgb, uShadeStrength );
    vec3 shadeTint = mix( shadeRgb, shadeRgb * shadeRgb, ( 1.0 - upLit ) * fh );
    float faceAO = mix( 1.0, faceShade.a, uAOStrength );
    float faceLit = min( upLit, ( 1.0 - fh ) * faceAO );

    vec3 faceDiff = mix( faceAlbedo * shadeTint, faceAlbedo, faceLit );

    // Rim light (LOD >= 300)
    if ( uShaderLOD >= 250.0 ) {
      float rim = evalRimFactor( N, V, L );
      vec3 rimTint = mix( faceDiff, uRimColor, uSceneRim );
      faceDiff += rimTint * rim;
    }

    vec3 faceFinal = faceDiff * ( mix( uAmbientColor, lightCol, 0.5 + 0.5 * faceLit ) + evalPixelLight( N, vWorldPosition ) ) * uColor.rgb;
    gl_FragColor = vec4( faceFinal, 1.0 );

  // ------------------------------------------------ Hair / Body / Enemy
  #else
  #if defined( HAS_FEATURE )
    vec4 feature = texture2D( uFeatureTex, vUv );
    float effectiveRamp = feature.r;
  #else
    float effectiveRamp = uRamp;
  #endif

  float ndl = dot( N, L );
  float halfLambert = ndl * 0.5 + 0.5;
  float rampVal = evalRamp( halfLambert, effectiveRamp );

  vec3 shadeRgb = vec3( 1.0 );
  float ao = 1.0;
  #if defined( HAS_SHADE )
    vec4 shadeTex = texture2D( uShadeTex, vUv );
    shadeRgb = mix( vec3( 1.0 ), shadeTex.rgb, uShadeStrength );
    ao = mix( 1.0, shadeTex.a, uAOStrength );
  #endif

  // Game formula: shadowMask = min(rampFactor, ShadeTex.a)
  // Baked AO smoothly pushes crevices into ShadeTex.rgb instead of grey/black.
  float shadowMask = min( rampVal, ao );

  vec3 mainRgb = base.rgb;
  #if defined( KIND_SPARKLE ) && defined( HAS_FEATURE )
    if ( uShaderLOD >= 350.0 ) {
      mainRgb = evalSparkle( mainRgb, vUv, feature.g, ndl, lightCol );
    }
  #endif

  vec3 diffuse = mix( mainRgb * shadeRgb, mainRgb, shadowMask );
  vec3 litColor = diffuse;

  // Specular & Rim (LOD >= 300 for Hair/Feature/Enemy; LOD >= 400 for Body Base)
  bool enableDetail = ( uShaderLOD >= 350.0 );
  #if defined( KIND_HAIR ) || defined( KIND_ENEMY ) || defined( HAS_FEATURE )
    enableDetail = ( uShaderLOD >= 250.0 );
  #endif

  if ( enableDetail ) {
    vec3 H = normalize( L + V );

    // --- Hair Specular: pow(smoothstep(0, 1, clamp(N·H, 0.01, 1)), _Shinness) * _SpecularTex
    #if defined( KIND_HAIR )
      float nh = clamp( dot( N, H ), 0.01, 1.0 );
      nh = nh * nh * ( 3.0 - 2.0 * nh );
      float hairSpec = pow( nh, max( uShininess, 0.1 ) );
      vec3 specSample = vec3( 0.0 );
      #if defined( HAS_SPECULAR )
        specSample = texture2D( uSpecTex, vUv ).rgb;
      #endif
      litColor += specSample * hairSpec;

    // --- Body Feature / Sparkle Specular + Anisotropy + Emission
    #elif defined( HAS_FEATURE )
      vec4 specTex = vec4( 0.0 );
      #if defined( HAS_SPECULAR )
        specTex = texture2D( uSpecTex, vUv );
      #endif
      float specPow = max( specTex.a * 128.0, 1.0 );
      float specTerm = 0.0;
      #if !defined( KIND_SPARKLE )
        if ( feature.g > 0.5 && uAnisoMode > 0.5 ) {
          #ifdef USE_TANGENT
            vec3 anisoDir = normalize( vWorldBitangent + N * uAnisoOffset );
          #else
            vec3 anisoDir = normalize( cross( N, vec3( 1.0, 0.0, 0.0 ) ) + N * uAnisoOffset );
          #endif
          float tdh = dot( anisoDir, H );
          float sinTH = sqrt( max( 1.0 - tdh * tdh, 0.0 ) );
          float dirAtten = smoothstep( -1.0, 0.0, tdh );
          specTerm = dirAtten * pow( max( sinTH, 0.01 ), specPow );
        } else
      #endif
      {
        float nh = max( dot( N, H ), 0.01 );
        specTerm = evalRamp( pow( nh, specPow ), effectiveRamp );
      }
      litColor += specTex.rgb * specTerm;

    // --- Body Base / Enemy Specular
    #else
      float nh = max( dot( N, H ), 0.01 );
      float rawSpec = pow( nh, max( uShininess * 128.0, 1.0 ) );
      float steppedSpec = evalRamp( rawSpec, uSpecularRamp );
      litColor += ( mainRgb + uSpecularColor.rgb ) * uSpecularColor.a * steppedSpec;
    #endif

    // --- Fresnel Rim Light
    float rim = evalRimFactor( N, V, L );
    #if defined( HAS_FEATURE )
      rim *= feature.b;
    #endif
    vec3 rimTint = mix( diffuse, uRimColor, uSceneRim );
    litColor += rimTint * rim;
  }

  // Light modulation + custom single-pass pixel light
  vec3 envLight = mix( uAmbientColor, lightCol, 0.45 + 0.55 * shadowMask );
  vec3 finalRgb = litColor * ( envLight + evalPixelLight( N, vWorldPosition ) ) * uColor.rgb;

  #if defined( HAS_FEATURE )
    finalRgb += uEmission * feature.a;
  #endif

  #if defined( ALPHA_BLEND )
    gl_FragColor = vec4( finalRgb, alpha );
  #else
    gl_FragColor = vec4( finalRgb, 1.0 );
  #endif
  #endif

  #include <tonemapping_fragment>
  #include <colorspace_fragment>
}
`;

export const outlineVertexShader = /* glsl */ `
#include <common>
#include <color_pars_vertex>
#include <skinning_pars_vertex>
#include <morphtarget_pars_vertex>

uniform float uOutlineWidth;
uniform float uOutlineDepthBias;
uniform float uAspect;
varying vec2 vUv;

void main() {
  #ifdef USE_UV1
    vUv = uv1;
  #else
    vUv = uv;
  #endif

  #if defined( USE_COLOR_ALPHA )
    vec4 vCol = color;
  #elif defined( USE_COLOR )
    vec4 vCol = vec4( color, 1.0 );
  #else
    vec4 vCol = vec4( 1.0 );
  #endif

  #include <beginnormal_vertex>
  #include <morphnormal_vertex>
  #include <skinbase_vertex>
  #include <skinnormal_vertex>

  // Hair outline extrudes along baked smooth normals stored in TANGENT.xyz
  vec3 extrudeNormal = objectNormal;
  #if defined( OUTLINE_USE_TANGENT ) && defined( USE_TANGENT )
    if ( dot( objectTangent, objectTangent ) > 1e-6 ) {
      extrudeNormal = normalize( objectTangent );
    }
  #endif

  #include <begin_vertex>
  #include <morphtarget_vertex>
  #include <skinning_vertex>

  // Game's clip-space normal extrusion: constant screen width + aspect compensation
  vec4 clipPos = projectionMatrix * modelViewMatrix * vec4( transformed, 1.0 );
  vec3 viewNormal = normalize( normalMatrix * extrudeNormal );
  vec3 projNormal = ( projectionMatrix * vec4( viewNormal, 0.0 ) ).xyz;
  float len = length( projNormal );
  if ( len > 1e-5 ) {
    vec2 dir = ( projNormal.xy / len ) * clipPos.w;
    // Aspect-ratio compensation matching unity_CameraInvProjection in game GLSL
    float invAspect = 1.0 / max( uAspect, 0.001 );
    if ( invAspect < 1.0 ) {
      dir.x *= invAspect;
    } else {
      dir.y /= invAspect;
    }
    #if defined( HAS_VERTEX_COLOR )
      float widthMask = vCol.r;
    #else
      float widthMask = 1.0;
    #endif
    clipPos.xy += dir * uOutlineWidth * widthMask;
  }

  // Vertex color G controls Z pushback: (1.0 - vCol.g) * 0.0007
  #if defined( HAS_VERTEX_COLOR )
    float zPush = clamp( 1.0 - vCol.g, 0.0, 1.0 ) * 0.0007 + uOutlineDepthBias * 0.25;
  #else
    float zPush = uOutlineDepthBias;
  #endif
  clipPos.z += zPush * clipPos.w;
  gl_Position = clipPos;
}
`;

export const outlineFragmentShader = /* glsl */ `
#include <common>
uniform vec4 uOutlineColor;
uniform vec4 uColor;
uniform vec3 uLightColor;
uniform float uLightPower;
uniform sampler2D uMainTex;
uniform float uCutoff;
varying vec2 vUv;

void main() {
  vec4 base = texture2D( uMainTex, vUv );
  #ifdef OUTLINE_CUTOUT
    if ( base.a < uCutoff ) discard;
  #endif
  // Game formula: MainTex.rgb * mix(1, OutlineColor.rgb, OutlineColor.a) * Color.rgb * LightColor
  vec3 tint = mix( vec3( 1.0 ), uOutlineColor.rgb, uOutlineColor.a );
  vec3 outRgb = base.rgb * tint * uColor.rgb * uLightColor * uLightPower;
  gl_FragColor = vec4( outRgb, 1.0 );
  #include <tonemapping_fragment>
  #include <colorspace_fragment>
}
`;
