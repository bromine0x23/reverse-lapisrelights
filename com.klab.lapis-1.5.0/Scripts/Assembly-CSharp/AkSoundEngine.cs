// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkSoundEngine（Wwise 托管包装层，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编
//  主类 373 个方法 RVA（含属性访问器和构造函数），按元数据签名核对。
// =============================================================================

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class AkSoundEngine
{
    public const int AK_SIMD_ALIGNMENT = 16;
    public const int AK_BUFFER_ALIGNMENT = 16;
    public const int AK_MAX_PATH = 260;
    public const int AK_BANK_PLATFORM_DATA_ALIGNMENT = 16;
    public const uint AK_INVALID_PLUGINID = 4294967295;
    public const ulong AK_INVALID_GAME_OBJECT = 18446744073709551615;
    public const uint AK_INVALID_UNIQUE_ID = 0;
    public const uint AK_INVALID_RTPC_ID = 0;
    public const uint AK_INVALID_LISTENER_INDEX = 4294967295;
    public const uint AK_INVALID_PLAYING_ID = 0;
    public const uint AK_DEFAULT_SWITCH_STATE = 0;
    public const int AK_INVALID_POOL_ID = -1;
    public const int AK_DEFAULT_POOL_ID = -1;
    public const uint AK_INVALID_AUX_ID = 0;
    public const uint AK_INVALID_FILE_ID = 4294967295;
    public const uint AK_INVALID_DEVICE_ID = 4294967295;
    public const uint AK_INVALID_BANK_ID = 0;
    public const uint AK_FALLBACK_ARGUMENTVALUE_ID = 0;
    public const uint AK_INVALID_CHANNELMASK = 0;
    public const uint AK_INVALID_OUTPUT_DEVICE_ID = 0;
    public const uint AK_MIXER_FX_SLOT = 4294967295;
    public const ulong AK_DEFAULT_LISTENER_OBJ = 0;
    public const uint AK_DEFAULT_PRIORITY = 50;
    public const uint AK_MIN_PRIORITY = 0;
    public const uint AK_MAX_PRIORITY = 100;
    public const uint AK_DEFAULT_BANK_IO_PRIORITY = 50;
    public const double AK_DEFAULT_BANK_THROUGHPUT = 1048.576;
    public const uint AKCOMPANYID_AUDIOKINETIC = 0;
    public const uint AK_LISTENERS_MASK_ALL = 4294967295;
    public const int NULL = 0;
    public const int AKCURVEINTERPOLATION_NUM_STORAGE_BIT = 5;
    public const int AK_MAX_LANGUAGE_NAME_SIZE = 32;
    public const int AKCOMPANYID_PLUGINDEV_MIN = 64;
    public const int AKCOMPANYID_PLUGINDEV_MAX = 255;
    public const int AKCOMPANYID_AUDIOKINETIC_EXTERNAL = 1;
    public const int AKCOMPANYID_MCDSP = 256;
    public const int AKCOMPANYID_WAVEARTS = 257;
    public const int AKCOMPANYID_PHONETICARTS = 258;
    public const int AKCOMPANYID_IZOTOPE = 259;
    public const int AKCOMPANYID_CRANKCASEAUDIO = 261;
    public const int AKCOMPANYID_IOSONO = 262;
    public const int AKCOMPANYID_AUROTECHNOLOGIES = 263;
    public const int AKCOMPANYID_DOLBY = 264;
    public const int AKCOMPANYID_TWOBIGEARS = 265;
    public const int AKCOMPANYID_OCULUS = 266;
    public const int AKCOMPANYID_BLUERIPPLESOUND = 267;
    public const int AKCOMPANYID_ENZIEN = 268;
    public const int AKCOMPANYID_KROTOS = 269;
    public const int AKCOMPANYID_NURULIZE = 270;
    public const int AKCOMPANYID_SUPERPOWERED = 271;
    public const int AKCOMPANYID_GOOGLE = 272;
    public const int AKCOMPANYID_VISISONICS = 277;
    public const int AKCODECID_BANK = 0;
    public const int AKCODECID_PCM = 1;
    public const int AKCODECID_ADPCM = 2;
    public const int AKCODECID_XMA = 3;
    public const int AKCODECID_VORBIS = 4;
    public const int AKCODECID_WIIADPCM = 5;
    public const int AKCODECID_PCMEX = 7;
    public const int AKCODECID_EXTERNAL_SOURCE = 8;
    public const int AKCODECID_XWMA = 9;
    public const int AKCODECID_AAC = 10;
    public const int AKCODECID_FILE_PACKAGE = 11;
    public const int AKCODECID_ATRAC9 = 12;
    public const int AKCODECID_VAG = 13;
    public const int AKCODECID_PROFILERCAPTURE = 14;
    public const int AKCODECID_ANALYSISFILE = 15;
    public const int AKCODECID_MIDI = 16;
    public const int AKCODECID_OPUSNX = 17;
    public const int AKCODECID_CAF = 18;
    public const int AKCODECID_AKOPUS = 19;
    public const int AKCODECID_AKOPUS_WEM = 20;
    public const int AKPLUGINID_METER = 129;
    public const int AKPLUGINID_RECORDER = 132;
    public const int AKEXTENSIONID_SPATIALAUDIO = 800;
    public const int AKEXTENSIONID_INTERACTIVEMUSIC = 801;
    public const int AKEXTENSIONID_EVENTMGRTHREAD = 900;
    public const int AK_WAVE_FORMAT_VAG = 65531;
    public const int AK_WAVE_FORMAT_AT9 = 65532;
    public const int AK_WAVE_FORMAT_VORBIS = 65535;
    public const int AK_WAVE_FORMAT_AAC = 43712;
    public const int AK_WAVE_FORMAT_OPUSNX = 12345;
    public const int AK_WAVE_FORMAT_OPUS = 12352;
    public const int AK_WAVE_FORMAT_OPUS_WEM = 12353;
    public const int WAVE_FORMAT_XMA2 = 358;
    public const int AK_PANNER_NUM_STORAGE_BITS = 3;
    public const int AK_POSSOURCE_NUM_STORAGE_BITS = 3;
    public const int AK_SPAT_NUM_STORAGE_BITS = 3;
    public const int AK_MAX_BITS_METERING_FLAGS = 5;
    public const int AK_OS_STRUCT_ALIGN = 4;
    public const int AK_64B_OS_STRUCT_ALIGN = 8;
    public const bool AK_ASYNC_OPEN_DEFAULT = false;
    public const int AK_COMM_DEFAULT_DISCOVERY_PORT = 24024;
    public const int AK_MIDI_EVENT_TYPE_INVALID = 0;
    public const int AK_MIDI_EVENT_TYPE_NOTE_OFF = 128;
    public const int AK_MIDI_EVENT_TYPE_NOTE_ON = 144;
    public const int AK_MIDI_EVENT_TYPE_NOTE_AFTERTOUCH = 160;
    public const int AK_MIDI_EVENT_TYPE_CONTROLLER = 176;
    public const int AK_MIDI_EVENT_TYPE_PROGRAM_CHANGE = 192;
    public const int AK_MIDI_EVENT_TYPE_CHANNEL_AFTERTOUCH = 208;
    public const int AK_MIDI_EVENT_TYPE_PITCH_BEND = 224;
    public const int AK_MIDI_EVENT_TYPE_SYSEX = 240;
    public const int AK_MIDI_EVENT_TYPE_ESCAPE = 247;
    public const int AK_MIDI_EVENT_TYPE_META = 255;
    public const int AK_MIDI_CC_BANK_SELECT_COARSE = 0;
    public const int AK_MIDI_CC_MOD_WHEEL_COARSE = 1;
    public const int AK_MIDI_CC_BREATH_CTRL_COARSE = 2;
    public const int AK_MIDI_CC_CTRL_3_COARSE = 3;
    public const int AK_MIDI_CC_FOOT_PEDAL_COARSE = 4;
    public const int AK_MIDI_CC_PORTAMENTO_COARSE = 5;
    public const int AK_MIDI_CC_DATA_ENTRY_COARSE = 6;
    public const int AK_MIDI_CC_VOLUME_COARSE = 7;
    public const int AK_MIDI_CC_BALANCE_COARSE = 8;
    public const int AK_MIDI_CC_CTRL_9_COARSE = 9;
    public const int AK_MIDI_CC_PAN_POSITION_COARSE = 10;
    public const int AK_MIDI_CC_EXPRESSION_COARSE = 11;
    public const int AK_MIDI_CC_EFFECT_CTRL_1_COARSE = 12;
    public const int AK_MIDI_CC_EFFECT_CTRL_2_COARSE = 13;
    public const int AK_MIDI_CC_CTRL_14_COARSE = 14;
    public const int AK_MIDI_CC_CTRL_15_COARSE = 15;
    public const int AK_MIDI_CC_GEN_SLIDER_1 = 16;
    public const int AK_MIDI_CC_GEN_SLIDER_2 = 17;
    public const int AK_MIDI_CC_GEN_SLIDER_3 = 18;
    public const int AK_MIDI_CC_GEN_SLIDER_4 = 19;
    public const int AK_MIDI_CC_CTRL_20_COARSE = 20;
    public const int AK_MIDI_CC_CTRL_21_COARSE = 21;
    public const int AK_MIDI_CC_CTRL_22_COARSE = 22;
    public const int AK_MIDI_CC_CTRL_23_COARSE = 23;
    public const int AK_MIDI_CC_CTRL_24_COARSE = 24;
    public const int AK_MIDI_CC_CTRL_25_COARSE = 25;
    public const int AK_MIDI_CC_CTRL_26_COARSE = 26;
    public const int AK_MIDI_CC_CTRL_27_COARSE = 27;
    public const int AK_MIDI_CC_CTRL_28_COARSE = 28;
    public const int AK_MIDI_CC_CTRL_29_COARSE = 29;
    public const int AK_MIDI_CC_CTRL_30_COARSE = 30;
    public const int AK_MIDI_CC_CTRL_31_COARSE = 31;
    public const int AK_MIDI_CC_BANK_SELECT_FINE = 32;
    public const int AK_MIDI_CC_MOD_WHEEL_FINE = 33;
    public const int AK_MIDI_CC_BREATH_CTRL_FINE = 34;
    public const int AK_MIDI_CC_CTRL_3_FINE = 35;
    public const int AK_MIDI_CC_FOOT_PEDAL_FINE = 36;
    public const int AK_MIDI_CC_PORTAMENTO_FINE = 37;
    public const int AK_MIDI_CC_DATA_ENTRY_FINE = 38;
    public const int AK_MIDI_CC_VOLUME_FINE = 39;
    public const int AK_MIDI_CC_BALANCE_FINE = 40;
    public const int AK_MIDI_CC_CTRL_9_FINE = 41;
    public const int AK_MIDI_CC_PAN_POSITION_FINE = 42;
    public const int AK_MIDI_CC_EXPRESSION_FINE = 43;
    public const int AK_MIDI_CC_EFFECT_CTRL_1_FINE = 44;
    public const int AK_MIDI_CC_EFFECT_CTRL_2_FINE = 45;
    public const int AK_MIDI_CC_CTRL_14_FINE = 46;
    public const int AK_MIDI_CC_CTRL_15_FINE = 47;
    public const int AK_MIDI_CC_CTRL_20_FINE = 52;
    public const int AK_MIDI_CC_CTRL_21_FINE = 53;
    public const int AK_MIDI_CC_CTRL_22_FINE = 54;
    public const int AK_MIDI_CC_CTRL_23_FINE = 55;
    public const int AK_MIDI_CC_CTRL_24_FINE = 56;
    public const int AK_MIDI_CC_CTRL_25_FINE = 57;
    public const int AK_MIDI_CC_CTRL_26_FINE = 58;
    public const int AK_MIDI_CC_CTRL_27_FINE = 59;
    public const int AK_MIDI_CC_CTRL_28_FINE = 60;
    public const int AK_MIDI_CC_CTRL_29_FINE = 61;
    public const int AK_MIDI_CC_CTRL_30_FINE = 62;
    public const int AK_MIDI_CC_CTRL_31_FINE = 63;
    public const int AK_MIDI_CC_HOLD_PEDAL = 64;
    public const int AK_MIDI_CC_PORTAMENTO_ON_OFF = 65;
    public const int AK_MIDI_CC_SUSTENUTO_PEDAL = 66;
    public const int AK_MIDI_CC_SOFT_PEDAL = 67;
    public const int AK_MIDI_CC_LEGATO_PEDAL = 68;
    public const int AK_MIDI_CC_HOLD_PEDAL_2 = 69;
    public const int AK_MIDI_CC_SOUND_VARIATION = 70;
    public const int AK_MIDI_CC_SOUND_TIMBRE = 71;
    public const int AK_MIDI_CC_SOUND_RELEASE_TIME = 72;
    public const int AK_MIDI_CC_SOUND_ATTACK_TIME = 73;
    public const int AK_MIDI_CC_SOUND_BRIGHTNESS = 74;
    public const int AK_MIDI_CC_SOUND_CTRL_6 = 75;
    public const int AK_MIDI_CC_SOUND_CTRL_7 = 76;
    public const int AK_MIDI_CC_SOUND_CTRL_8 = 77;
    public const int AK_MIDI_CC_SOUND_CTRL_9 = 78;
    public const int AK_MIDI_CC_SOUND_CTRL_10 = 79;
    public const int AK_MIDI_CC_GENERAL_BUTTON_1 = 80;
    public const int AK_MIDI_CC_GENERAL_BUTTON_2 = 81;
    public const int AK_MIDI_CC_GENERAL_BUTTON_3 = 82;
    public const int AK_MIDI_CC_GENERAL_BUTTON_4 = 83;
    public const int AK_MIDI_CC_REVERB_LEVEL = 91;
    public const int AK_MIDI_CC_TREMOLO_LEVEL = 92;
    public const int AK_MIDI_CC_CHORUS_LEVEL = 93;
    public const int AK_MIDI_CC_CELESTE_LEVEL = 94;
    public const int AK_MIDI_CC_PHASER_LEVEL = 95;
    public const int AK_MIDI_CC_DATA_BUTTON_P1 = 96;
    public const int AK_MIDI_CC_DATA_BUTTON_M1 = 97;
    public const int AK_MIDI_CC_NON_REGISTER_COARSE = 98;
    public const int AK_MIDI_CC_NON_REGISTER_FINE = 99;
    public const int AK_MIDI_CC_ALL_SOUND_OFF = 120;
    public const int AK_MIDI_CC_ALL_CONTROLLERS_OFF = 121;
    public const int AK_MIDI_CC_LOCAL_KEYBOARD = 122;
    public const int AK_MIDI_CC_ALL_NOTES_OFF = 123;
    public const int AK_MIDI_CC_OMNI_MODE_OFF = 124;
    public const int AK_MIDI_CC_OMNI_MODE_ON = 125;
    public const int AK_MIDI_CC_OMNI_MONOPHONIC_ON = 126;
    public const int AK_MIDI_CC_OMNI_POLYPHONIC_ON = 127;
    public const int AK_SPEAKER_FRONT_LEFT = 1;
    public const int AK_SPEAKER_FRONT_RIGHT = 2;
    public const int AK_SPEAKER_FRONT_CENTER = 4;
    public const int AK_SPEAKER_LOW_FREQUENCY = 8;
    public const int AK_SPEAKER_BACK_LEFT = 16;
    public const int AK_SPEAKER_BACK_RIGHT = 32;
    public const int AK_SPEAKER_BACK_CENTER = 256;
    public const int AK_SPEAKER_SIDE_LEFT = 512;
    public const int AK_SPEAKER_SIDE_RIGHT = 1024;
    public const int AK_SPEAKER_TOP = 2048;
    public const int AK_SPEAKER_HEIGHT_FRONT_LEFT = 4096;
    public const int AK_SPEAKER_HEIGHT_FRONT_CENTER = 8192;
    public const int AK_SPEAKER_HEIGHT_FRONT_RIGHT = 16384;
    public const int AK_SPEAKER_HEIGHT_BACK_LEFT = 32768;
    public const int AK_SPEAKER_HEIGHT_BACK_CENTER = 65536;
    public const int AK_SPEAKER_HEIGHT_BACK_RIGHT = 131072;
    public const int AK_SPEAKER_SETUP_MONO = 4;
    public const int AK_SPEAKER_SETUP_0POINT1 = 8;
    public const int AK_SPEAKER_SETUP_1POINT1 = 12;
    public const int AK_SPEAKER_SETUP_STEREO = 3;
    public const int AK_SPEAKER_SETUP_2POINT1 = 11;
    public const int AK_SPEAKER_SETUP_3STEREO = 7;
    public const int AK_SPEAKER_SETUP_3POINT1 = 15;
    public const int AK_SPEAKER_SETUP_4 = 1539;
    public const int AK_SPEAKER_SETUP_4POINT1 = 1547;
    public const int AK_SPEAKER_SETUP_5 = 1543;
    public const int AK_SPEAKER_SETUP_5POINT1 = 1551;
    public const int AK_SPEAKER_SETUP_6 = 1587;
    public const int AK_SPEAKER_SETUP_6POINT1 = 1595;
    public const int AK_SPEAKER_SETUP_7 = 1591;
    public const int AK_SPEAKER_SETUP_7POINT1 = 1599;
    public const int AK_SPEAKER_SETUP_SURROUND = 259;
    public const int AK_SPEAKER_SETUP_DPL2 = 1539;
    public const int AK_SPEAKER_SETUP_HEIGHT_4 = 184320;
    public const int AK_SPEAKER_SETUP_HEIGHT_5 = 192512;
    public const int AK_SPEAKER_SETUP_HEIGHT_ALL = 258048;
    public const int AK_SPEAKER_SETUP_AURO_222 = 22019;
    public const int AK_SPEAKER_SETUP_AURO_8 = 185859;
    public const int AK_SPEAKER_SETUP_AURO_9 = 185863;
    public const int AK_SPEAKER_SETUP_AURO_9POINT1 = 185871;
    public const int AK_SPEAKER_SETUP_AURO_10 = 187911;
    public const int AK_SPEAKER_SETUP_AURO_10POINT1 = 187919;
    public const int AK_SPEAKER_SETUP_AURO_11 = 196103;
    public const int AK_SPEAKER_SETUP_AURO_11POINT1 = 196111;
    public const int AK_SPEAKER_SETUP_AURO_11_740 = 185911;
    public const int AK_SPEAKER_SETUP_AURO_11POINT1_740 = 185919;
    public const int AK_SPEAKER_SETUP_AURO_13_751 = 196151;
    public const int AK_SPEAKER_SETUP_AURO_13POINT1_751 = 196159;
    public const int AK_SPEAKER_SETUP_DOLBY_5_0_2 = 22023;
    public const int AK_SPEAKER_SETUP_DOLBY_5_1_2 = 22031;
    public const int AK_SPEAKER_SETUP_DOLBY_6_0_2 = 22067;
    public const int AK_SPEAKER_SETUP_DOLBY_6_1_2 = 22075;
    public const int AK_SPEAKER_SETUP_DOLBY_6_0_4 = 185907;
    public const int AK_SPEAKER_SETUP_DOLBY_6_1_4 = 185915;
    public const int AK_SPEAKER_SETUP_DOLBY_7_0_2 = 22071;
    public const int AK_SPEAKER_SETUP_DOLBY_7_1_2 = 22079;
    public const int AK_SPEAKER_SETUP_DOLBY_7_0_4 = 185911;
    public const int AK_SPEAKER_SETUP_DOLBY_7_1_4 = 185919;
    public const int AK_SPEAKER_SETUP_ALL_SPEAKERS = 261951;
    public const int AK_IDX_SETUP_FRONT_LEFT = 0;
    public const int AK_IDX_SETUP_FRONT_RIGHT = 1;
    public const int AK_IDX_SETUP_CENTER = 2;
    public const int AK_IDX_SETUP_NOCENTER_BACK_LEFT = 2;
    public const int AK_IDX_SETUP_NOCENTER_BACK_RIGHT = 3;
    public const int AK_IDX_SETUP_NOCENTER_SIDE_LEFT = 4;
    public const int AK_IDX_SETUP_NOCENTER_SIDE_RIGHT = 5;
    public const int AK_IDX_SETUP_WITHCENTER_BACK_LEFT = 3;
    public const int AK_IDX_SETUP_WITHCENTER_BACK_RIGHT = 4;
    public const int AK_IDX_SETUP_WITHCENTER_SIDE_LEFT = 5;
    public const int AK_IDX_SETUP_WITHCENTER_SIDE_RIGHT = 6;
    public const int AK_IDX_SETUP_0_LFE = 0;
    public const int AK_IDX_SETUP_1_CENTER = 0;
    public const int AK_IDX_SETUP_1_LFE = 1;
    public const int AK_IDX_SETUP_2_LEFT = 0;
    public const int AK_IDX_SETUP_2_RIGHT = 1;
    public const int AK_IDX_SETUP_2_LFE = 2;
    public const int AK_IDX_SETUP_3_LEFT = 0;
    public const int AK_IDX_SETUP_3_RIGHT = 1;
    public const int AK_IDX_SETUP_3_CENTER = 2;
    public const int AK_IDX_SETUP_3_LFE = 3;
    public const int AK_IDX_SETUP_4_FRONTLEFT = 0;
    public const int AK_IDX_SETUP_4_FRONTRIGHT = 1;
    public const int AK_IDX_SETUP_4_REARLEFT = 2;
    public const int AK_IDX_SETUP_4_REARRIGHT = 3;
    public const int AK_IDX_SETUP_4_LFE = 4;
    public const int AK_IDX_SETUP_5_FRONTLEFT = 0;
    public const int AK_IDX_SETUP_5_FRONTRIGHT = 1;
    public const int AK_IDX_SETUP_5_CENTER = 2;
    public const int AK_IDX_SETUP_5_REARLEFT = 3;
    public const int AK_IDX_SETUP_5_REARRIGHT = 4;
    public const int AK_IDX_SETUP_5_LFE = 5;
    public const int AK_IDX_SETUP_6_FRONTLEFT = 0;
    public const int AK_IDX_SETUP_6_FRONTRIGHT = 1;
    public const int AK_IDX_SETUP_6_REARLEFT = 2;
    public const int AK_IDX_SETUP_6_REARRIGHT = 3;
    public const int AK_IDX_SETUP_6_SIDELEFT = 4;
    public const int AK_IDX_SETUP_6_SIDERIGHT = 5;
    public const int AK_IDX_SETUP_6_LFE = 6;
    public const int AK_IDX_SETUP_7_FRONTLEFT = 0;
    public const int AK_IDX_SETUP_7_FRONTRIGHT = 1;
    public const int AK_IDX_SETUP_7_CENTER = 2;
    public const int AK_IDX_SETUP_7_REARLEFT = 3;
    public const int AK_IDX_SETUP_7_REARRIGHT = 4;
    public const int AK_IDX_SETUP_7_SIDELEFT = 5;
    public const int AK_IDX_SETUP_7_SIDERIGHT = 6;
    public const int AK_IDX_SETUP_7_LFE = 7;
    public const int AK_SPEAKER_SETUP_0_1 = 8;
    public const int AK_SPEAKER_SETUP_1_0_CENTER = 4;
    public const int AK_SPEAKER_SETUP_1_1_CENTER = 12;
    public const int AK_SPEAKER_SETUP_2_0 = 3;
    public const int AK_SPEAKER_SETUP_2_1 = 11;
    public const int AK_SPEAKER_SETUP_3_0 = 7;
    public const int AK_SPEAKER_SETUP_3_1 = 15;
    public const int AK_SPEAKER_SETUP_FRONT = 7;
    public const int AK_SPEAKER_SETUP_4_0 = 1539;
    public const int AK_SPEAKER_SETUP_4_1 = 1547;
    public const int AK_SPEAKER_SETUP_5_0 = 1543;
    public const int AK_SPEAKER_SETUP_5_1 = 1551;
    public const int AK_SPEAKER_SETUP_6_0 = 1587;
    public const int AK_SPEAKER_SETUP_6_1 = 1595;
    public const int AK_SPEAKER_SETUP_7_0 = 1591;
    public const int AK_SPEAKER_SETUP_7_1 = 1599;
    public const int AK_SPEAKER_SETUP_DEFAULT_PLANE = 1599;
    public const int AK_SUPPORTED_STANDARD_CHANNEL_MASK = 261951;
    public const int AK_STANDARD_MAX_NUM_CHANNELS = 8;
    public const int AK_MAX_AMBISONICS_ORDER = 5;
    public const int AK_MAX_NUM_TEXTURE = 4;
    public const int AK_MAX_REFLECT_ORDER = 4;
    public const int AK_MAX_REFLECTION_PATH_LENGTH = 8;
    public const int AK_MAX_SOUND_PROPAGATION_DEPTH = 8;
    public const double AK_DEFAULT_DIFFR_SHADOW_DEGREES = 30;
    public const double AK_DEFAULT_DIFFR_SHADOW_ATTEN = 1;
    public const double AK_DEFAULT_MOVEMENT_THRESHOLD = 1;
    public const int AK_DEFAULT_REFLECTIONS_ORDER = 1;
    public const double AK_SA_EPSILON = 0.001;
    public const double AK_SA_DIFFRACTION_EPSILON = 0.002;
    public const double AK_SA_PLANE_THICKNESS_RATIO = 0.005;
    public const string Deprecation_2018_1_2 = "This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.";
    public const string Deprecation_2018_1_6 = "This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.";
    public const string Deprecation_2019_2_0 = "This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.";
    public const string Deprecation_2019_2_2 = "This functionality is deprecated as of Wwise v2019.2.2 and will be removed in a future release.";

    public delegate ulong GameObjectHashFunction(GameObject gameObject);

    private static GameObjectHashFunction gameObjectHash;                       // 0x0
    private static readonly HashSet<ulong> RegisteredGameObjects;               // 0x8

    // ARM64: Wwise settings, queries and monitoring
    // RVA: 0x15A29E8
    public static uint AK_SOUNDBANK_VERSION
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_SOUNDBANK_VERSION_get(); }
    }

    // RVA: 0x15A2A48
    public static ushort AK_INT
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_INT_get(); }
    }

    // RVA: 0x15A2AA8
    public static ushort AK_FLOAT
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_FLOAT_get(); }
    }

    // RVA: 0x15A2B08
    public static byte AK_INTERLEAVED
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_INTERLEAVED_get(); }
    }

    // RVA: 0x15A2B68
    public static byte AK_NONINTERLEAVED
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_NONINTERLEAVED_get(); }
    }

    // RVA: 0x15A2BC8
    public static uint AK_LE_NATIVE_BITSPERSAMPLE
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_BITSPERSAMPLE_get(); }
    }

    // RVA: 0x15A2C28
    public static uint AK_LE_NATIVE_SAMPLETYPE
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_SAMPLETYPE_get(); }
    }

    // RVA: 0x15A2C88
    public static uint AK_LE_NATIVE_INTERLEAVE
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_LE_NATIVE_INTERLEAVE_get(); }
    }

    // RVA: 0x15A39D4
    public static AKRESULT GetAudioSettings(AkAudioSettings out_audioSettings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetAudioSettings(AkAudioSettings.getCPtr(out_audioSettings));
    }

    // RVA: 0x15A3A50
    public static AkChannelConfig GetSpeakerConfiguration(ulong in_idOutput)
    {
        return new AkChannelConfig(AkSoundEnginePINVOKE.CSharp_GetSpeakerConfiguration__SWIG_0(in_idOutput), true);
    }

    // RVA: 0x15A3AEC
    public static AkChannelConfig GetSpeakerConfiguration()
    {
        return new AkChannelConfig(AkSoundEnginePINVOKE.CSharp_GetSpeakerConfiguration__SWIG_1(), true);
    }

    // RVA: 0x15A3B80
    public static AKRESULT GetPanningRule(out int out_ePanningRule, ulong in_idOutput)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPanningRule__SWIG_0(out out_ePanningRule, in_idOutput);
    }

    // RVA: 0x15A3BF8
    public static AKRESULT GetPanningRule(out int out_ePanningRule)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPanningRule__SWIG_1(out out_ePanningRule);
    }

    // RVA: 0x15A3C60
    public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule, ulong in_idOutput)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPanningRule__SWIG_0((int)in_ePanningRule, in_idOutput);
    }

    // RVA: 0x15A3CD8
    public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPanningRule__SWIG_1((int)in_ePanningRule);
    }

    // RVA: 0x15A3D40
    public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle, ulong in_idOutput)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSpeakerAngles__SWIG_0(io_pfSpeakerAngles, ref io_uNumAngles, out out_fHeightAngle, in_idOutput);
    }

    // RVA: 0x15A3DD0
    public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, ref uint io_uNumAngles, out float out_fHeightAngle)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSpeakerAngles__SWIG_1(io_pfSpeakerAngles, ref io_uNumAngles, out out_fHeightAngle);
    }

    // RVA: 0x15A3E50
    public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle, ulong in_idOutput)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSpeakerAngles__SWIG_0(in_pfSpeakerAngles, in_uNumAngles, in_fHeightAngle, in_idOutput);
    }

    // RVA: 0x15A3EE0
    public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSpeakerAngles__SWIG_1(in_pfSpeakerAngles, in_uNumAngles, in_fHeightAngle);
    }

    // RVA: 0x15A3F68
    public static AKRESULT SetVolumeThreshold(float in_fVolumeThresholdDB)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetVolumeThreshold(in_fVolumeThresholdDB);
    }

    // RVA: 0x15A3FD8
    public static AKRESULT SetMaxNumVoicesLimit(ushort in_maxNumberVoices)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMaxNumVoicesLimit(in_maxNumberVoices);
    }

    // RVA: 0x15A4108
    public static AKRESULT RegisterPluginDLL(string in_DllName, string in_DllPath)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterPluginDLL__SWIG_0(in_DllName, in_DllPath);
    }

    // RVA: 0x15A4180
    public static AKRESULT RegisterPluginDLL(string in_DllName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterPluginDLL__SWIG_1(in_DllName);
    }

    // RVA: 0x15A5684
    public static AKRESULT StopMIDIOnEvent()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_2();
    }

    // RVA: 0x15A56E4
    public static AKRESULT PinEventInStreamCache(uint in_eventID, sbyte in_uActivePriority, sbyte in_uInactivePriority)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PinEventInStreamCache__SWIG_0(in_eventID, in_uActivePriority, in_uInactivePriority);
    }

    // RVA: 0x15A5764
    public static AKRESULT PinEventInStreamCache(string in_pszEventName, sbyte in_uActivePriority, sbyte in_uInactivePriority)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PinEventInStreamCache__SWIG_1(in_pszEventName, in_uActivePriority, in_uInactivePriority);
    }

    // RVA: 0x15A57E4
    public static AKRESULT UnpinEventInStreamCache(uint in_eventID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnpinEventInStreamCache__SWIG_0(in_eventID);
    }

    // RVA: 0x15A584C
    public static AKRESULT UnpinEventInStreamCache(string in_pszEventName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnpinEventInStreamCache__SWIG_1(in_pszEventName);
    }

    // RVA: 0x15A58B4
    public static AKRESULT GetBufferStatusForPinnedEvent(uint in_eventID, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetBufferStatusForPinnedEvent__SWIG_0(in_eventID, out out_fPercentBuffered, out out_bCachePinnedMemoryFull);
    }

    // RVA: 0x15A5934
    public static AKRESULT GetBufferStatusForPinnedEvent(string in_pszEventName, out float out_fPercentBuffered, out int out_bCachePinnedMemoryFull)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetBufferStatusForPinnedEvent__SWIG_1(in_pszEventName, out out_fPercentBuffered, out out_bCachePinnedMemoryFull);
    }

    // RVA: 0x15A6314
    public static void CancelEventCallbackCookie(object in_pCookie)
    {
        AkCallbackManager.RemoveEventCallbackCookie(in_pCookie);
    }

    // RVA: 0x15A641C
    public static void CancelEventCallback(uint in_playingID)
    {
        AkCallbackManager.RemoveEventCallback(in_playingID);
    }

    // RVA: 0x15AB954
    public static byte AK_INVALID_MIDI_CHANNEL
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_INVALID_MIDI_CHANNEL_get(); }
    }

    // RVA: 0x15AB9B4
    public static byte AK_INVALID_MIDI_NOTE
    {
        get { return AkSoundEnginePINVOKE.CSharp_AK_INVALID_MIDI_NOTE_get(); }
    }

    // RVA: 0x15AC374
    public static uint GetNumNonZeroBits(uint in_uWord)
    {
        return AkSoundEnginePINVOKE.CSharp_GetNumNonZeroBits(in_uWord);
    }

    // RVA: 0x15AC3DC
    public static void AkGetDefaultHighPriorityThreadProperties(AkThreadProperties out_threadProperties)
    {
        AkSoundEnginePINVOKE.CSharp_AkGetDefaultHighPriorityThreadProperties(AkThreadProperties.getCPtr(out_threadProperties));
    }

    // RVA: 0x15AC458
    public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments, uint in_idSequence)
    {
        return AkSoundEnginePINVOKE.CSharp_ResolveDialogueEvent__SWIG_0(in_eventID, in_aArgumentValues, in_uNumArguments, in_idSequence);
    }

    // RVA: 0x15AC4E8
    public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments)
    {
        return AkSoundEnginePINVOKE.CSharp_ResolveDialogueEvent__SWIG_1(in_eventID, in_aArgumentValues, in_uNumArguments);
    }

    // RVA: 0x15AC568
    public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out int out_iValue)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDialogueEventCustomPropertyValue__SWIG_0(in_eventID, in_uPropID, out out_iValue);
    }

    // RVA: 0x15AC5E8
    public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, out float out_fValue)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDialogueEventCustomPropertyValue__SWIG_1(in_eventID, in_uPropID, out out_fValue);
    }

    // RVA: 0x15AD2D4
    public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out int out_iValue)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetCustomPropertyValue__SWIG_0(in_ObjectID, in_uPropID, out out_iValue);
    }

    // RVA: 0x15AD354
    public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, out float out_fValue)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetCustomPropertyValue__SWIG_1(in_ObjectID, in_uPropID, out out_fValue);
    }

    // RVA: 0x15AD3D4
    public static void AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref uint io_uChannelMask)
    {
        AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(ref io_uChannelMask);
    }

    // RVA: 0x15AD43C
    public static void AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref uint io_uChannelMask)
    {
        AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(ref io_uChannelMask);
    }

    // RVA: 0x15AD4A4
    public static void AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref uint io_uChannelMask)
    {
        AkSoundEnginePINVOKE.CSharp_AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(ref io_uChannelMask);
    }

    // RVA: 0x15AD50C
    public static byte ChannelMaskToNumChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_ChannelMaskToNumChannels(in_uChannelMask);
    }

    // RVA: 0x15AD574
    public static uint ChannelMaskFromNumChannels(uint in_uNumChannels)
    {
        return AkSoundEnginePINVOKE.CSharp_ChannelMaskFromNumChannels(in_uNumChannels);
    }

    // RVA: 0x15AD5DC
    public static byte ChannelBitToIndex(uint in_uChannelBit, uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_ChannelBitToIndex(in_uChannelBit, in_uChannelMask);
    }

    // RVA: 0x15AD654
    public static bool HasSurroundChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_HasSurroundChannels(in_uChannelMask);
    }

    // RVA: 0x15AD6BC
    public static bool HasStrictlyOnePairOfSurroundChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_HasStrictlyOnePairOfSurroundChannels(in_uChannelMask);
    }

    // RVA: 0x15AD724
    public static bool HasSideAndRearChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_HasSideAndRearChannels(in_uChannelMask);
    }

    // RVA: 0x15AD78C
    public static bool HasHeightChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_HasHeightChannels(in_uChannelMask);
    }

    // RVA: 0x15AD7F4
    public static uint BackToSideChannels(uint in_uChannelMask)
    {
        return AkSoundEnginePINVOKE.CSharp_BackToSideChannels(in_uChannelMask);
    }

    // RVA: 0x15AD85C
    public static uint StdChannelIndexToDisplayIndex(AkChannelOrdering in_eOrdering, uint in_uChannelMask, uint in_uChannelIdx)
    {
        return AkSoundEnginePINVOKE.CSharp_StdChannelIndexToDisplayIndex((int)in_eOrdering, in_uChannelMask, in_uChannelIdx);
    }

    // RVA: 0x15AD8DC
    public static float kDefaultMaxPathLength
    {
        get { return AkSoundEnginePINVOKE.CSharp_kDefaultMaxPathLength_get(); }
    }

    // RVA: 0x15AD93C
    public static uint kDefaultDiffractionMaxEdges
    {
        get { return AkSoundEnginePINVOKE.CSharp_kDefaultDiffractionMaxEdges_get(); }
    }

    // RVA: 0x15AD99C
    public static uint kDefaultDiffractionMaxPaths
    {
        get { return AkSoundEnginePINVOKE.CSharp_kDefaultDiffractionMaxPaths_get(); }
    }

    // RVA: 0x15AD9FC
    public static float kMaxDiffraction
    {
        get { return AkSoundEnginePINVOKE.CSharp_kMaxDiffraction_get(); }
    }

    // RVA: 0x15ADA5C
    public static uint kDiffractionMaxEdges
    {
        get { return AkSoundEnginePINVOKE.CSharp_kDiffractionMaxEdges_get(); }
    }

    // RVA: 0x15ADABC
    public static uint kDiffractionMaxPaths
    {
        get { return AkSoundEnginePINVOKE.CSharp_kDiffractionMaxPaths_get(); }
    }

    // RVA: 0x15ADB1C
    public static uint kPortalToPortalDiffractionMaxPaths
    {
        get { return AkSoundEnginePINVOKE.CSharp_kPortalToPortalDiffractionMaxPaths_get(); }
    }

    // RVA: 0x15ADFD4
    public static AKRESULT SetReflectionsOrder(uint in_uReflectionsOrder, bool in_bUpdatePaths)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetReflectionsOrder(in_uReflectionsOrder, in_bUpdatePaths);
    }

    // RVA: 0x15AE04C
    public static AKRESULT SetNumberOfPrimaryRays(uint in_uNbPrimaryRays)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetNumberOfPrimaryRays(in_uNbPrimaryRays);
    }

    // RVA: 0x15AE214
    public static AKRESULT QueryWetDiffraction(ulong in_portal, out float out_wetDiffraction)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryWetDiffraction(in_portal, out out_wetDiffraction);
    }

    // RVA: 0x15AE368
    public static AKRESULT GetFastPathSettings(AkInitSettings in_settings, AkPlatformInitSettings in_pfSettings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetFastPathSettings(AkInitSettings.getCPtr(in_settings), AkPlatformInitSettings.getCPtr(in_pfSettings));
    }

    // RVA: 0x15AE9D8
    public static AKRESULT LoadFilePackage(string in_pszFilePackageName, out uint out_uPackageID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadFilePackage(in_pszFilePackageName, out out_uPackageID);
    }

    // RVA: 0x15AEAB8
    public static AKRESULT SetGameName(string in_GameName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameName(in_GameName);
    }

    // RVA: 0x15AEC08
    public static AKRESULT LoadAndDecodeBankFromMemory(IntPtr in_BankData, uint in_BankDataSize, bool in_bSaveDecodedBank, string in_DecodedBankName, bool in_bIsLanguageSpecific, out uint out_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadAndDecodeBankFromMemory(in_BankData, in_BankDataSize, in_bSaveDecodedBank, in_DecodedBankName, in_bIsLanguageSpecific, out out_bankID);
    }

    // RVA: 0x15AF14C
    public static AKRESULT UnloadFilePackage(uint in_uPackageID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadFilePackage(in_uPackageID);
    }

    // RVA: 0x15AF1B4
    public static AKRESULT UnloadAllFilePackages()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadAllFilePackages();
    }

    // RVA: 0x15AF314
    public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, ref uint io_pcPositions, bool in_bExtrapolate)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceMultiplePlayPositions__SWIG_0(in_PlayingID, out_audioNodeID, out_mediaID, out_msTime, ref io_pcPositions, in_bExtrapolate);
    }

    // RVA: 0x15AF3BC
    public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, ref uint io_pcPositions)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceMultiplePlayPositions__SWIG_1(in_PlayingID, out_audioNodeID, out_mediaID, out_msTime, ref io_pcPositions);
    }

    // RVA: 0x15AF50C
    public static AKRESULT SetDefaultListeners(ulong[] in_pListenerObjs, uint in_uNumListeners)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDefaultListeners(in_pListenerObjs, in_uNumListeners);
    }

    // RVA: 0x15AF824
    public static void GetDefaultStreamSettings(AkStreamMgrSettings out_settings)
    {
        AkSoundEnginePINVOKE.CSharp_GetDefaultStreamSettings(AkStreamMgrSettings.getCPtr(out_settings));
    }

    // RVA: 0x15AF8A0
    public static void GetDefaultDeviceSettings(AkDeviceSettings out_settings)
    {
        AkSoundEnginePINVOKE.CSharp_GetDefaultDeviceSettings(AkDeviceSettings.getCPtr(out_settings));
    }

    // RVA: 0x15AF91C
    public static void GetDefaultMusicSettings(AkMusicSettings out_settings)
    {
        AkSoundEnginePINVOKE.CSharp_GetDefaultMusicSettings(AkMusicSettings.getCPtr(out_settings));
    }

    // RVA: 0x15AF9B0
    public static void GetDefaultInitSettings(AkInitSettings out_settings)
    {
        AkSoundEnginePINVOKE.CSharp_GetDefaultInitSettings(AkInitSettings.getCPtr(out_settings));
    }

    // RVA: 0x15AFA2C
    public static void GetDefaultPlatformInitSettings(AkPlatformInitSettings out_settings)
    {
        AkSoundEnginePINVOKE.CSharp_GetDefaultPlatformInitSettings(AkPlatformInitSettings.getCPtr(out_settings));
    }

    // RVA: 0x15AFB80
    public static void StartResourceMonitoring()
    {
        AkSoundEnginePINVOKE.CSharp_StartResourceMonitoring();
    }

    // RVA: 0x15AFBE0
    public static void StopResourceMonitoring()
    {
        AkSoundEnginePINVOKE.CSharp_StopResourceMonitoring();
    }

    // RVA: 0x15AFC40
    public static void GetResourceMonitorDataSummary(AkResourceMonitorDataSummary resourceMonitorDataSummary)
    {
        AkSoundEnginePINVOKE.CSharp_GetResourceMonitorDataSummary(AkResourceMonitorDataSummary.getCPtr(resourceMonitorDataSummary));
    }

    // RVA: 0x15B0F84
    public AkSoundEngine() { }

    // RVA: 0x15B0F8C
    static AkSoundEngine()
    {
        gameObjectHash = new GameObjectHashFunction(InternalGameObjectHash);   // 0x15B0FE4
        RegisteredGameObjects = new HashSet<ulong>();                          // 0x15B1028
    }

    // RVA: 0x15B042C
    public static GameObjectHashFunction GameObjectHash
    {
        set { gameObjectHash = value ?? new GameObjectHashFunction(InternalGameObjectHash); }
    }

    // RVA: 0x15B0398
    private static ulong InternalGameObjectHash(GameObject gameObject)
    {
        if (gameObject == null)                 // 0x15B03F8
        {
            return ulong.MaxValue;
        }

        return (ulong)(long)gameObject.GetInstanceID();   // 0x15B0418
    }

    // RVA: 0x1590FFC
    public static ulong GetAkGameObjectID(GameObject gameObject)
    {
        return gameObjectHash(gameObject);      // 0x1591070
    }

    // RVA: 0x1591078
    public static void PreGameObjectAPICall(GameObject gameObject, ulong id)
    {
        PreGameObjectAPICallUserHook(gameObject, id);
    }

    // RVA: 0x15B0CC0
    private static void PreGameObjectAPICallUserHook(GameObject gameObject, ulong id)
    {
        if (!IsInRegisteredList(id) && IsInitialized())
            AutoRegister(gameObject, id);
    }

    // RVA: 0x15B0D84
    private static bool IsInRegisteredList(ulong id)
    {
        return RegisteredGameObjects.Contains(id);
    }

    // RVA: 0x15B0E08
    private static void AutoRegister(GameObject gameObject, ulong id)
    {
        if (gameObject == null || !gameObject.activeInHierarchy)
            new AutoObject(gameObject);
        else if (gameObject.GetComponent<AkGameObj>() == null)
            gameObject.AddComponent<AkGameObj>();
    }

    // RVA: 0x15B0F1C
    public static bool IsGameObjectRegistered(GameObject in_gameObject)
    {
        return IsInRegisteredList(GetAkGameObjectID(in_gameObject));
    }

    // RVA: 0x15B04C8
    public static AKRESULT RegisterGameObj(GameObject gameObject)
    {
        ulong id = GetAkGameObjectID(gameObject);
        AKRESULT result = (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal(id);
        PostRegisterGameObjUserHook(result, gameObject, id);
        return result;
    }

    // RVA: 0x15B0A04
    public static AKRESULT SetObjectPosition(GameObject gameObject, Transform transform)
    {
        ulong id = GetAkGameObjectID(gameObject);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(
            id, transform.position, transform.forward, transform.up);
    }

    // RVA: 0x15B0B40
    public static AKRESULT SetObjectPosition(GameObject gameObject, float posX, float posY, float posZ,
        float frontX, float frontY, float frontZ, float topX, float topY, float topZ)
    {
        ulong id = GetAkGameObjectID(gameObject);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(id,
            new Vector3(posX, posY, posZ), new Vector3(frontX, frontY, frontZ), new Vector3(topX, topY, topZ));
    }

    // RVA: 0x15A4D48
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_0(
            in_eventID, (int)in_ActionType, id, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
    }

    // RVA: 0x15A4EF8
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_2(
            in_eventID, (int)in_ActionType, id, in_uTransitionDuration);
    }

    // RVA: 0x15A4FC0
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_3(
            in_eventID, (int)in_ActionType, id);
    }

    // RVA: 0x15A50F0
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_5(
            in_pszEventName, (int)in_ActionType, id, in_uTransitionDuration, (int)in_eFadeCurve, in_PlayingID);
    }

    // RVA: 0x15A51D0
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_6(
            in_pszEventName, (int)in_ActionType, id, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A52A0
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID, int in_uTransitionDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_7(
            in_pszEventName, (int)in_ActionType, id, in_uTransitionDuration);
    }

    // RVA: 0x15A5368
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_8(
            in_pszEventName, (int)in_ActionType, id);
    }

    // RVA: 0x15A637C
    public static void CancelEventCallbackGameObject(GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        AkSoundEnginePINVOKE.CSharp_CancelEventCallbackGameObject(
            id);
    }

    // RVA: 0x15A6B14
    public static AKRESULT SendPluginCustomGameData(uint in_busID, GameObject in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, IntPtr in_pData, uint in_uSizeInBytes)
    {
        ulong id = GetAkGameObjectID(in_busObjectID);
        PreGameObjectAPICall(in_busObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SendPluginCustomGameData(
            in_busID, id, (int)in_eType, in_uCompanyID, in_uPluginID, in_pData, in_uSizeInBytes);
    }

    // RVA: 0x15A90DC
    public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets)
    {
        ulong id = GetAkGameObjectID(in_uListenerID);
        PreGameObjectAPICall(in_uListenerID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_0(
            id, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig), in_pVolumeOffsets);
    }

    // RVA: 0x15A91B8
    public static AKRESULT SetListenerSpatialization(GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig)
    {
        ulong id = GetAkGameObjectID(in_uListenerID);
        PreGameObjectAPICall(in_uListenerID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListenerSpatialization__SWIG_1(
            id, in_bSpatialized, AkChannelConfig.getCPtr(in_channelConfig));
    }

    // RVA: 0x15ABB64
    public static void LocalOutput(AkMonitorErrorCode in_eErrorCode, string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, GameObject in_gameObjID)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        AkSoundEnginePINVOKE.CSharp_LocalOutput(
            (int)in_eErrorCode, in_pszError, (int)in_eErrorLevel, in_playingID, id);
    }

    // RVA: 0x15ADEF8
    public static AKRESULT QueryReflectionPaths(GameObject in_gameObjectID, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkReflectionPathInfoArray out_aPaths, out uint io_uArraySize)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryReflectionPaths(
            id, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
    }

    // RVA: 0x15AE28C
    public static AKRESULT QueryDiffractionPaths(GameObject in_gameObjectID, ref Vector3 out_listenerPos, ref Vector3 out_emitterPos, AkDiffractionPathInfoArray out_aPaths, out uint io_uArraySize)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryDiffractionPaths(
            id, ref out_listenerPos, ref out_emitterPos, out_aPaths.GetBuffer(), out io_uArraySize);
    }

    // RVA: 0x15AE730
    public static AKRESULT RegisterGameObjInternal(GameObject in_GameObj)
    {
        ulong id = GetAkGameObjectID(in_GameObj);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal(
            id);
    }

    // RVA: 0x15AE7C8
    public static AKRESULT UnregisterGameObjInternal(GameObject in_GameObj)
    {
        ulong id = GetAkGameObjectID(in_GameObj);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal(
            id);
    }

    // RVA: 0x15AE860
    public static AKRESULT RegisterGameObjInternal_WithName(GameObject in_GameObj, string in_pszObjName)
    {
        ulong id = GetAkGameObjectID(in_GameObj);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal_WithName(
            id, in_pszObjName);
    }

    // RVA: 0x15A8EFC
    public static AKRESULT AddDefaultListener(GameObject in_listenerGameObj)
    {
        ulong id = GetAkGameObjectID(in_listenerGameObj);   // 0x15A8F54
        PreGameObjectAPICall(in_listenerGameObj, id);       // 0x15A8F64

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddDefaultListener(id);   // 0x15A8F98
    }

    // RVA: 0x15A8F9C
    public static AKRESULT RemoveDefaultListener(GameObject in_listenerGameObj)
    {
        ulong id = GetAkGameObjectID(in_listenerGameObj);   // 0x15A8FF4
        PreGameObjectAPICall(in_listenerGameObj, id);       // 0x15A9004

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveDefaultListener(id);   // 0x15A9038
    }

    // RVA: 0x15A8D6C
    public static AKRESULT AddListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
    {
        ulong emitterId = GetAkGameObjectID(in_emitterGameObj);       // 0x15A8DD0
        PreGameObjectAPICall(in_emitterGameObj, emitterId);           // 0x15A8DDC
        ulong listenerId = GetAkGameObjectID(in_listenerGameObj);     // 0x15A8DE4
        PreGameObjectAPICall(in_listenerGameObj, listenerId);         // 0x15A8DF4

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddListener(emitterId, listenerId);   // 0x15A8E30
    }

    // RVA: 0x15A8E34
    public static AKRESULT RemoveListener(GameObject in_emitterGameObj, GameObject in_listenerGameObj)
    {
        ulong emitterId = GetAkGameObjectID(in_emitterGameObj);       // 0x15A8E98
        PreGameObjectAPICall(in_emitterGameObj, emitterId);           // 0x15A8EA4
        ulong listenerId = GetAkGameObjectID(in_listenerGameObj);     // 0x15A8EB0
        PreGameObjectAPICall(in_listenerGameObj, listenerId);         // 0x15A8EBC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveListener(emitterId, listenerId);   // 0x15A8EF8
    }

    // RVA: 0x15A903C
    public static AKRESULT ResetListenersToDefault(GameObject in_emitterGameObj)
    {
        ulong id = GetAkGameObjectID(in_emitterGameObj);              // 0x15A9098
        PreGameObjectAPICall(in_emitterGameObj, id);                  // 0x15A90A4

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetListenersToDefault(id);   // 0x15A90D8
    }

    // RVA: 0x15AF214
    public static AKRESULT SetObjectPosition(GameObject in_GameObjectID, Vector3 Pos, Vector3 Front, Vector3 Top)
    {
        ulong id = GetAkGameObjectID(in_GameObjectID);                // 0x15AF2A0

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectPosition(id, Pos, Front, Top);   // 0x15AF310
    }

    // RVA: 0x15AF454
    public static AKRESULT SetListeners(GameObject in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners)
    {
        ulong id = GetAkGameObjectID(in_emitterGameObj);              // 0x15AF4BC
        PreGameObjectAPICall(in_emitterGameObj, id);                  // 0x15AF4C8

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetListeners(id, in_pListenerGameObjs, in_uNumListeners);   // 0x15AF508
    }

    // RVA: 0x15B061C
    public static AKRESULT RegisterGameObj(GameObject gameObject, string name)
    {
        ulong id = GetAkGameObjectID(gameObject);                     // 0x15B0680
        AKRESULT result = (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterGameObjInternal_WithName(id, name);   // 0x15B06B4
        PostRegisterGameObjUserHook(result, gameObject, id);          // 0x15B06C0

        return result;
    }

    // RVA: 0x15B06D8
    public static AKRESULT UnregisterGameObj(GameObject gameObject)
    {
        ulong id = GetAkGameObjectID(gameObject);                     // 0x15B0730
        AKRESULT result = (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterGameObjInternal(id);   // 0x15B0764
        PostUnregisterGameObjUserHook(result, gameObject, id);        // 0x15B0770

        return result;
    }

    // RVA: 0x15B0574
    private static void PostRegisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
    {
        if (result == AKRESULT.AK_Success)                            // 0x15B05B0
        {
            RegisteredGameObjects.Add(id);                            // 0x15B0604
        }
    }

    // RVA: 0x15B0784
    private static void PostUnregisterGameObjUserHook(AKRESULT result, GameObject gameObject, ulong id)
    {
        if (result == AKRESULT.AK_Success)                            // 0x15B07C0
        {
            RegisteredGameObjects.Remove(id);                         // 0x15B0814
        }
    }

    // RVA: 0x15AA944
    public static AKRESULT SetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);            // 0x15AA9AC
        PreGameObjectAPICall(in_gameObjectID, id);                // 0x15AA9B8

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectAuxSendValues(
            id, in_aAuxSendValues.GetBuffer(), in_uNumSendValues);   // 0x15AAA00
    }

    // RVA: 0x15ACBDC
    public static AKRESULT GetGameObjectAuxSendValues(GameObject in_gameObjectID, AkAuxSendArray out_paAuxSendValues, ref uint io_ruNumSendValues)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);            // 0x15ACC44
        PreGameObjectAPICall(in_gameObjectID, id);                // 0x15ACC50

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectAuxSendValues(
            id, out_paAuxSendValues.GetBuffer(), ref io_ruNumSendValues);   // 0x15ACC98
    }

    // RVA: 0x15A4040
    public static AKRESULT RenderAudio(bool in_bAllowSyncRender)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RenderAudio__SWIG_0(in_bAllowSyncRender);
    }

    // RVA: 0x15A40A8
    public static AKRESULT RenderAudio()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RenderAudio__SWIG_1();
    }

    // RVA: 0x15AB7CC
    public static AKRESULT Suspend(bool in_bRenderAnyway)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Suspend__SWIG_0(in_bRenderAnyway);
    }

    // RVA: 0x15AB894
    public static AKRESULT WakeupFromSuspend()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_WakeupFromSuspend();
    }

    // RVA: 0x15AE41C
    public static void SetErrorLogger(AkLogger.ErrorLoggerInteropDelegate logger)
    {
        AkSoundEnginePINVOKE.CSharp_SetErrorLogger__SWIG_0(logger);
    }

    // RVA: 0x15AE484
    public static void SetErrorLogger()
    {
        AkSoundEnginePINVOKE.CSharp_SetErrorLogger__SWIG_1();
    }

    // RVA: 0x1591C90
    public static string StringFromIntPtrString(IntPtr ptr)
    {
        return Marshal.PtrToStringAnsi(ptr);
    }

    // RVA: 0x15B0330
    public static string StringFromIntPtrWString(IntPtr ptr)
    {
        return Marshal.PtrToStringUni(ptr);
    }

    // RVA: 0x15B082C
    public static string WwiseVersion
    {
        get
        {
            uint majorMinor = GetMajorMinorVersion();       // 0x15B0888
            uint subminor = GetSubminorBuildVersion();      // 0x15B0890

            return string.Format("{0}.{1}.{2} Build {3}",   // 0x15B09CC
                majorMinor >> 16, majorMinor & 0xFFFF,
                subminor >> 16, subminor & 0xFFFF);
        }
    }

    // RVA: 0x15AE55C
    public static AKRESULT Init(AkInitializationSettings settings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Init(AkInitializationSettings.getCPtr(settings));
    }

    // RVA: 0x15AE5D8
    public static AKRESULT InitSpatialAudio(AkSpatialAudioInitSettings settings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_InitSpatialAudio(AkSpatialAudioInitSettings.getCPtr(settings));
    }

    // RVA: 0x15AE654
    public static AKRESULT InitCommunication(AkCommunicationSettings settings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_InitCommunication(AkCommunicationSettings.getCPtr(settings));
    }

    // RVA: 0x15AEA50
    public static AKRESULT AddBasePath(string in_pszBasePath)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddBasePath(in_pszBasePath);
    }

    // RVA: 0x15AEB20
    public static AKRESULT SetDecodedBankPath(string in_DecodedPath)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetDecodedBankPath(in_DecodedPath);
    }

    // RVA: 0x15AE970
    public static AKRESULT SetCurrentLanguage(string in_pszAudioSrcPath)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetCurrentLanguage(in_pszAudioSrcPath);
    }

    // RVA: 0x15A669C
    public static void StopAll()
    {
        AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_1();
    }

    // RVA: 0x15AE6D0
    public static void Term()
    {
        AkSoundEnginePINVOKE.CSharp_Term();
    }

    // RVA: 0x15A7004
    public static AKRESULT ClearBanks()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearBanks();
    }

    // RVA: 0x15AFAC0
    public static uint GetMajorMinorVersion()
    {
        return AkSoundEnginePINVOKE.CSharp_GetMajorMinorVersion();
    }

    // RVA: 0x15AFB20
    public static uint GetSubminorBuildVersion()
    {
        return AkSoundEnginePINVOKE.CSharp_GetSubminorBuildVersion();
    }

    // RVA: 0x159D8F0
    public static AKRESULT SetRoom(ulong in_RoomID, AkRoomParams in_roomParams, string in_pName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRoom(
            in_RoomID, AkRoomParams.getCPtr(in_roomParams), in_pName);
    }

    // RVA: 0x159E00C
    public static AKRESULT RemoveRoom(ulong in_RoomID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveRoom(in_RoomID);
    }

    // RVA: 0x15A0AA8
    public static AKRESULT SetRoomPortal(ulong in_PortalID, AkTransform Transform, Vector3 Extent, bool bEnabled, ulong FrontRoom, ulong BackRoom)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRoomPortal(
            in_PortalID, AkTransform.getCPtr(Transform), Extent, bEnabled, FrontRoom, BackRoom);
    }

    // RVA: 0x15A0B7C
    public static AKRESULT RemovePortal(ulong in_PortalID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemovePortal(in_PortalID);
    }

    // RVA: 0x15ADE90
    public static AKRESULT RemoveGeometry(ulong in_SetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveGeometry(in_SetID);
    }

    // RVA: 0x15AFE14
    public static AKRESULT SetGeometry(
        ulong in_GeomSetID,
        AkTriangleArray Triangles,
        uint NumTriangles,
        Vector3[] Vertices,
        uint NumVertices,
        AkAcousticSurfaceArray Surfaces,
        uint NumSurfaces,
        ulong RoomID,
        bool EnableDiffraction,
        bool EnableDiffractionOnBoundaryEdges)
    {
        // 汇编对 Triangles / Surfaces 各做一次空引用检查（0x15AFEBC、0x15AFEC0）；
        // Vertices 直接交给 P/Invoke 封送，无检查。
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGeometry(
            in_GeomSetID,
            Triangles.GetBuffer(),   // 0x15AFECC
            NumTriangles,
            Vertices,
            NumVertices,
            Surfaces.GetBuffer(),    // 0x15AFED0
            NumSurfaces,
            RoomID,
            EnableDiffraction,
            EnableDiffractionOnBoundaryEdges);
    }

    // RVA: 0x159F5E4
    public static AKRESULT SetGameObjectInRoom(GameObject in_gameObjectID, ulong in_CurrentRoomID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x159F648
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x159F654

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectInRoom(id, in_CurrentRoomID);   // 0x159F690
    }

    // RVA: 0x159E3D8
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID)
    {
        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_7(in_eventID, in_roomID);   // 0x159E440
        AkCallbackManager.SetLastAddedPlayingID(playingID);                                            // 0x159E474
        return playingID;
    }

    // RVA: 0x15AE0B4
    public static AKRESULT SetEarlyReflectionsAuxSend(GameObject in_gameObjectID, uint in_auxBusID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);    // 0x15AE114
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15AE124

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsAuxSend(id, in_auxBusID);   // 0x15AE160
    }

    // RVA: 0x15AE164
    public static AKRESULT SetEarlyReflectionsVolume(GameObject in_gameObjectID, float in_fSendVolume)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);    // 0x15AE1C4
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15AE1D4

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetEarlyReflectionsVolume(id, in_fSendVolume);
    }

    // RVA: 0x15A5FF4
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A605C
        PreGameObjectAPICall(in_gameObjectID, id);       // 0x15A606C

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_8(
            in_eventID, id, in_fPercent);                // 0x15A60B0
    }

    // RVA: 0x15AAE68
    public static AKRESULT SetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel)
    {
        ulong emitterId = GetAkGameObjectID(in_EmitterID);          // 0x15AAED4
        PreGameObjectAPICall(in_EmitterID, emitterId);              // 0x15AAEE4

        ulong listenerId = GetAkGameObjectID(in_ListenerID);        // 0x15AAEEC
        PreGameObjectAPICall(in_ListenerID, listenerId);            // 0x15AAEFC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetObjectObstructionAndOcclusion(
            emitterId, listenerId, in_fObstructionLevel, in_fOcclusionLevel);   // 0x15AAF44
    }

    // RVA: 0x15A1978
    public static AKRESULT SetPortalObstructionAndOcclusion(ulong in_PortalID, float in_fObstruction, float in_fOcclusion)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetPortalObstructionAndOcclusion(
            in_PortalID, in_fObstruction, in_fOcclusion);
    }

    // RVA: 0x15A46E0
    public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A4740
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A4750

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_3(in_eventID, id);   // 0x15A4780
        AkCallbackManager.SetLastAddedPlayingID(playingID);                               // 0x15A47B4
        return playingID;
    }

    // RVA: 0x15A4578
    public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A45E8
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A45F8

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A460C

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)                               // 0x15A4618
        {
            callbackPtr = (IntPtr)1;                      // 0x15A4624
        }
        if (package != null)                              // 0x15A462C
        {
            cookiePtr = (IntPtr)package.GetHashCode();    // 0x15A4644
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_2(
            in_eventID, id, in_uFlags, callbackPtr, cookiePtr);   // 0x15A4684
        AkCallbackManager.SetLastAddedPlayingID(playingID);        // 0x15A46B8
        return playingID;
    }

    // RVA: 0x15A4E28
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType,
        GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A4E98
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A4EA8

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_1(
            in_eventID, (int)in_ActionType, id, in_uTransitionDuration, (int)in_eFadeCurve);   // 0x15A4EF4
    }

    // RVA: 0x15A5078
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_4(in_eventID, (int)in_ActionType);
    }

    // RVA: 0x15A5420
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ExecuteActionOnEvent__SWIG_9(in_pszEventName, (int)in_ActionType);
    }

    // RVA: 0x15A5498
    public static AKRESULT PostMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID,
        AkMIDIPostArray in_pPosts, ushort in_uNumPosts)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A5504
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A5514

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostMIDIOnEvent(
            in_eventID, id, in_pPosts.GetBuffer(), in_uNumPosts);   // 0x15A5564
    }

    // RVA: 0x15A556C
    public static AKRESULT StopMIDIOnEvent(uint in_eventID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A55CC
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A55DC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_0(in_eventID, id);   // 0x15A5618
    }

    // RVA: 0x15A561C
    public static AKRESULT StopMIDIOnEvent(uint in_eventID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopMIDIOnEvent__SWIG_1(in_eventID);   // 0x15A5680
    }

    // RVA: 0x15A3974
    public static bool IsInitialized()
    {
        return AkSoundEnginePINVOKE.CSharp_IsInitialized();
    }

    // RVA: 0x1592020
    public static string GetCurrentLanguage()
    {
        return StringFromIntPtrOSString(AkSoundEnginePINVOKE.CSharp_GetCurrentLanguage());
    }

    // RVA: 0x15A70DC
    public static AKRESULT LoadBank(string in_pszString, out uint out_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_0(in_pszString, out out_bankID);
    }

    // RVA: 0x15A723C
    public static AKRESULT LoadBank(
        string in_pszString,
        AkCallbackManager.BankCallback in_pfnBankCallback,
        object in_pCookie,
        out uint out_bankID)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();   // 0x15A72B8（虚调用 slot 2）

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_2(
            in_pszString, IntPtr.Zero, cookie, out out_bankID);
    }

    // RVA: 0x1592680
    public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize,
        out uint out_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_0(
            in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID);   // 0x15926FC
    }

    // RVA: 0x1592428
    public static AKRESULT UnloadBank(uint in_bankID, IntPtr in_pInMemoryBankPtr)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_1(
            in_bankID, in_pInMemoryBankPtr);   // 0x159249C
    }

    // RVA: 0x15A75AC
    public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_0(in_pszString, in_pInMemoryBankPtr);
    }

    // RVA: 0x15A7700
    public static AKRESULT UnloadBank(
        uint in_bankID,
        IntPtr in_pInMemoryBankPtr,
        AkCallbackManager.BankCallback in_pfnBankCallback,
        object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();   // 0x15A777C

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_3(
            in_bankID, in_pInMemoryBankPtr, IntPtr.Zero, cookie);
    }

    // RVA: 0x15A79BC
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_3(
            (int)in_PreparationType, in_bankID);
    }

    // RVA: 0x15AE908
    public static AKRESULT SetBasePath(string in_pszBasePath)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBasePath(in_pszBasePath);
    }

    // RVA: 0x15AEB88
    public static AKRESULT LoadAndDecodeBank(string in_pszString, bool in_bSaveDecodedBank, out uint out_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadAndDecodeBank(
            in_pszString, in_bSaveDecodedBank, out out_bankID);
    }

    // RVA: 0x15AA584
    public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_0(
            in_switchGroup, in_switchState, id);   // 0x15AA638
    }

    // RVA: 0x15AA63C
    public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetSwitch__SWIG_1(
            in_pszSwitchGroup, in_pszSwitchState, id);   // 0x15AA6F0
    }

    // RVA: 0x15AA854
    public static AKRESULT SetState(uint in_stateGroup, uint in_state)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetState__SWIG_0(in_stateGroup, in_state);   // 0x15AA8C8
    }

    // RVA: 0x15AA8CC
    public static AKRESULT SetState(string in_pszStateGroup, string in_pszState)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetState__SWIG_1(in_pszStateGroup, in_pszState);   // 0x15AA940
    }

    // RVA: 0x15AA6F4
    public static AKRESULT PostTrigger(uint in_triggerID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_0(in_triggerID, id);   // 0x15AA7A0
    }

    // RVA: 0x15AA7A4
    public static AKRESULT PostTrigger(string in_pszTrigger, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostTrigger__SWIG_1(in_pszTrigger, id);   // 0x15AA850
    }

    // RVA: 0x15A9504
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_3(
            in_rtpcID, in_value, id);   // 0x15A95C0
    }

    // RVA: 0x15A95C4
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_4(in_rtpcID, in_value);   // 0x15A9638
    }

    // RVA: 0x15AC7E4
    public static AKRESULT GetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, uint in_playingID,
        out float out_rValue, ref int io_rValueType)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_0(
            in_rtpcID, id, in_playingID, out out_rValue, ref io_rValueType);   // 0x15AC8B0
    }

    // RVA: 0x15AC8B4
    public static AKRESULT GetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, uint in_playingID,
        out float out_rValue, ref int io_rValueType)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetRTPCValue__SWIG_1(
            in_pszRtpcName, id, in_playingID, out out_rValue, ref io_rValueType);   // 0x15AC980
    }

    // RVA: 0x15AE4E4
    public static void SetAudioInputCallbacks(
        AkAudioInputManager.AudioSamplesInteropDelegate getAudioSamples,
        AkAudioInputManager.AudioFormatInteropDelegate getAudioFormat)
    {
        AkSoundEnginePINVOKE.CSharp_SetAudioInputCallbacks(getAudioSamples, getAudioFormat);   // 0x15AE558
    }

    // RVA: 0x15AFCD4
    public static AKRESULT RegisterSpatialAudioListener(GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RegisterSpatialAudioListener(id);   // 0x15AFD70
    }

    // RVA: 0x15AFD74
    public static AKRESULT UnregisterSpatialAudioListener(GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterSpatialAudioListener(id);   // 0x15AFE10
    }

    // RVA: 0x15A3864
    public static AkPlaylist DynamicSequenceLockPlaylist(uint in_playingID)
    {
        IntPtr cPtr = AkSoundEnginePINVOKE.CSharp_DynamicSequenceLockPlaylist(in_playingID);   // 0x15A38C0

        // 汇编以 IntPtr.op_Equality(cPtr, IntPtr.Zero) 判空（0x15A38D0）。
        return cPtr == IntPtr.Zero ? null : new AkPlaylist(cPtr, false);
    }

    // RVA: 0x15A4250
    public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A42D4
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A42E4

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A42F8

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)                               // 0x15A4304
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();    // 0x15A4334
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_0(
            in_eventID, id, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer(), in_PlayingID);   // 0x15A4384
        AkCallbackManager.SetLastAddedPlayingID(playingID);   // 0x15A43B8
        return playingID;
    }

    // RVA: 0x15A43EC
    public static uint PostEvent(uint in_eventID, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A4468
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A4478

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A448C

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)                               // 0x15A4498
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();    // 0x15A44C8
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_1(
            in_eventID, id, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer());   // 0x15A4514
        AkCallbackManager.SetLastAddedPlayingID(playingID);   // 0x15A4548
        return playingID;
    }

    // RVA: 0x15A47CC
    public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_4(
            in_pszEventName, id, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer(), in_PlayingID);
        AkCallbackManager.SetLastAddedPlayingID(playingID);
        return playingID;
    }

    // RVA: 0x15A4968
    public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_5(
            in_pszEventName, id, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer());
        AkCallbackManager.SetLastAddedPlayingID(playingID);
        return playingID;
    }

    // RVA: 0x15A6C5C
    public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions,
        ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_0(
            GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer,
            in_NumPositions, (int)in_eMultiPositionType);   // 0x15A6D1C
    }

    // RVA: 0x15A6D24
    public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkPositionArray in_pPositions,
        ushort in_NumPositions)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_1(
            GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions);   // 0x15A6DD4
    }

    // RVA: 0x15A6DDC
    public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions,
        ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType)
    {
        // 汇编直接读取 AkChannelEmitterArray 的公开缓冲字段 m_Buffer（0x10），
        // 且只调用 GetAkGameObjectID、没有 PreGameObjectAPICall。
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_2(
            GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer,
            in_NumPositions, (int)in_eMultiPositionType);   // 0x15A6E9C
    }

    // RVA: 0x15A6EA4
    public static AKRESULT SetMultiplePositions(GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions,
        ushort in_NumPositions)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultiplePositions__SWIG_3(
            GetAkGameObjectID(in_GameObjectID), in_pPositions.m_Buffer, in_NumPositions);   // 0x15A6F54
    }

    // RVA: 0x15A8514
    public static AKRESULT SetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMedia(
            in_pSourceSettings.GetBuffer(), in_uNumSourceSettings);   // 0x15A8590
    }

    // RVA: 0x15A8598
    public static AKRESULT UnsetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnsetMedia(
            in_pSourceSettings.GetBuffer(), in_uNumSourceSettings);   // 0x15A8614
    }

    // RVA: 0x15AAF48
    public static AKRESULT SetMultipleObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_uListenerID,
        AkObstructionOcclusionValuesArray in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction)
    {
        ulong emitterID = GetAkGameObjectID(in_EmitterID);      // 0x15AAFB4
        PreGameObjectAPICall(in_EmitterID, emitterID);           // 0x15AAFC4
        ulong listenerID = GetAkGameObjectID(in_uListenerID);   // 0x15AAFCC
        PreGameObjectAPICall(in_uListenerID, listenerID);        // 0x15AAFDC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMultipleObstructionAndOcclusion(
            emitterID, listenerID, in_fObstructionOcclusionValues.GetBuffer(),
            in_uNumOcclusionObstruction);   // 0x15AB02C
    }

    // RVA: 0x15AB5C4
    public static AKRESULT GetDeviceList(uint in_ulCompanyID, uint in_ulPluginID, out uint io_maxNumDevices,
        AkDeviceDescriptionArray out_deviceDescriptions)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceList__SWIG_0(
            in_ulCompanyID, in_ulPluginID, out io_maxNumDevices,
            out_deviceDescriptions.GetBuffer());   // 0x15AB658
    }

    // RVA: 0x15AB660
    public static AKRESULT GetDeviceList(uint in_audioDeviceShareSetID, out uint io_maxNumDevices,
        AkDeviceDescriptionArray out_deviceDescriptions)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceList__SWIG_1(
            in_audioDeviceShareSetID, out io_maxNumDevices,
            out_deviceDescriptions.GetBuffer());   // 0x15AB6E4
    }

    // RVA: 0x15ACE50
    public static AKRESULT QueryAudioObjectIDs(uint in_eventID, ref uint io_ruNumItems,
        AkObjectInfoArray out_aObjectInfos)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryAudioObjectIDs__SWIG_0(
            in_eventID, ref io_ruNumItems, out_aObjectInfos.GetBuffer());   // 0x15ACED4
    }

    // RVA: 0x15ACEDC
    public static AKRESULT QueryAudioObjectIDs(string in_pszEventName, ref uint io_ruNumItems,
        AkObjectInfoArray out_aObjectInfos)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_QueryAudioObjectIDs__SWIG_1(
            in_pszEventName, ref io_ruNumItems, out_aObjectInfos.GetBuffer());   // 0x15ACF60
    }

    // RVA: 0x15AECB0
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15AED20

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;                       // 0x15AED38
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();     // 0x15AED58
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_0(
            in_pszEventName, in_roomID, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer(), in_PlayingID);   // 0x15AEDCC
        AkCallbackManager.SetLastAddedPlayingID(playingID);   // 0x15AEDE0
        return playingID;
    }

    // RVA: 0x15AEE14
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_1(
            in_pszEventName, in_roomID, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer());
        AkCallbackManager.SetLastAddedPlayingID(playingID);
        return playingID;
    }

    // RVA: 0x15AFF48
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_4(
            in_eventID, in_roomID, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer(), in_PlayingID);
        AkCallbackManager.SetLastAddedPlayingID(playingID);
        return playingID;
    }

    // RVA: 0x15B00AC
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals,
        AkExternalSourceInfoArray in_pExternalSources)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_5(
            in_eventID, in_roomID, in_uFlags, callbackPtr, cookiePtr, in_cExternals,
            in_pExternalSources.GetBuffer());
        AkCallbackManager.SetLastAddedPlayingID(playingID);
        return playingID;
    }

    // RVA: 0x15A4AF4
    public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A4B64
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A4B74

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A4B88

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_6(
            in_pszEventName, id, in_uFlags, callbackPtr, cookiePtr);   // 0x15A4C00
        AkCallbackManager.SetLastAddedPlayingID(playingID);            // 0x15A4C34
        return playingID;
    }

    // RVA: 0x15A4C5C
    public static uint PostEvent(string in_pszEventName, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);   // 0x15A4CBC
        PreGameObjectAPICall(in_gameObjectID, id);        // 0x15A4CCC

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEvent__SWIG_7(in_pszEventName, id);   // 0x15A4CFC
        AkCallbackManager.SetLastAddedPlayingID(playingID);                                    // 0x15A4D30
        return playingID;
    }

    // RVA: 0x15A6484
    public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition, bool in_bExtrapolate)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourcePlayPosition__SWIG_0(
            in_PlayingID, out out_puPosition, in_bExtrapolate);   // 0x15A6500
    }

    // RVA: 0x15A6504
    public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, out int out_puPosition)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourcePlayPosition__SWIG_1(
            in_PlayingID, out out_puPosition);   // 0x15A6578
    }

    // RVA: 0x15A6F5C
    public static AKRESULT SetScalingFactor(GameObject in_GameObjectID, float in_fAttenuationScalingFactor)
    {
        // 汇编只调用 GetAkGameObjectID，没有 PreGameObjectAPICall（0x15A6FBC）。
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetScalingFactor(
            GetAkGameObjectID(in_GameObjectID), in_fAttenuationScalingFactor);   // 0x15A7000
    }

    // RVA: 0x15AEF68
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15AEFC4

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_2(
            in_pszEventName, in_roomID, in_uFlags, callbackPtr, cookiePtr);   // 0x15AF03C
        AkCallbackManager.SetLastAddedPlayingID(playingID);                   // 0x15AF070
        return playingID;
    }

    // RVA: 0x15AF098
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID)
    {
        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_3(in_pszEventName, in_roomID);   // 0x15AF100
        AkCallbackManager.SetLastAddedPlayingID(playingID);                                                // 0x15AF134
        return playingID;
    }

    // RVA: 0x15B0200
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
    {
        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15B025C

        IntPtr callbackPtr = IntPtr.Zero;
        IntPtr cookiePtr = IntPtr.Zero;
        if (in_uFlags != 0)
        {
            callbackPtr = (IntPtr)1;
        }
        if (package != null)
        {
            cookiePtr = (IntPtr)package.GetHashCode();
        }

        uint playingID = AkSoundEnginePINVOKE.CSharp_PostEventOnRoom__SWIG_6(
            in_eventID, in_roomID, in_uFlags, callbackPtr, cookiePtr);   // 0x15B02D4
        AkCallbackManager.SetLastAddedPlayingID(playingID);              // 0x15B0308
        return playingID;
    }


    // RVA: 0x15A65FC
    public static void StopAll(GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        AkSoundEnginePINVOKE.CSharp_StopAll__SWIG_0(id);
    }

    // RVA: 0x15A59B4
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_0(
            in_eventID, id, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
    }

    // RVA: 0x15A5A84
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_1(
            in_eventID, id, in_iPosition, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A5B4C
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, int in_iPosition)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_2(in_eventID, id, in_iPosition);
    }

    // RVA: 0x15A5C04
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_3(
            in_pszEventName, id, in_iPosition, in_bSeekToNearestMarker, in_PlayingID);
    }

    // RVA: 0x15A5CD4
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_4(
            in_pszEventName, id, in_iPosition, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A5D9C
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, int in_iPosition)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_5(in_pszEventName, id, in_iPosition);
    }

    // RVA: 0x15A5E54
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_6(
            in_eventID, id, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
    }

    // RVA: 0x15A5F2C
    public static AKRESULT SeekOnEvent(uint in_eventID, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_7(
            in_eventID, id, in_fPercent, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A60B4
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_9(
            in_pszEventName, id, in_fPercent, in_bSeekToNearestMarker, in_PlayingID);
    }

    // RVA: 0x15A618C
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_10(
            in_pszEventName, id, in_fPercent, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A6254
    public static AKRESULT SeekOnEvent(string in_pszEventName, GameObject in_gameObjectID, float in_fPercent)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SeekOnEvent__SWIG_11(in_pszEventName, id, in_fPercent);
    }

    // RVA: 0x15A66FC
    public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_0(
            in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A677C
    public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration)
    {
        AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_1(in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A67F4
    public static void StopPlayingID(uint in_playingID)
    {
        AkSoundEnginePINVOKE.CSharp_StopPlayingID__SWIG_2(in_playingID);
    }

    // RVA: 0x15A685C
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_0(
            (int)in_ActionType, in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A68EC
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration)
    {
        AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_1(
            (int)in_ActionType, in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A696C
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID)
    {
        AkSoundEnginePINVOKE.CSharp_ExecuteActionOnPlayingID__SWIG_2(
            (int)in_ActionType, in_playingID);
    }

    // RVA: 0x15A9284
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_0(
            in_rtpcID, in_value, id, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15A9364
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_1(
            in_rtpcID, in_value, id, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A943C
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_2(
            in_rtpcID, in_value, id, in_uValueChangeDuration);
    }

    // RVA: 0x15A963C
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_5(
            in_pszRtpcName, in_value, id, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15A971C
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_6(
            in_pszRtpcName, in_value, id, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A97F4
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID, int in_uValueChangeDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_7(
            in_pszRtpcName, in_value, id, in_uValueChangeDuration);
    }

    // RVA: 0x15A98BC
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_8(in_pszRtpcName, in_value, id);
    }

    // RVA: 0x15A997C
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValue__SWIG_9(in_pszRtpcName, in_value);
    }


    // RVA: 0x15A2CE8
    public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A2D7C

        uint playingID = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_0(
            id, in_uFlags,
            in_uFlags != 0 ? (IntPtr)1 : IntPtr.Zero,
            package != null ? (IntPtr)package.GetHashCode() : IntPtr.Zero,
            (int)in_eDynamicSequenceType);   // 0x15A2DF4

        AkCallbackManager.SetLastAddedPlayingID(playingID);   // 0x15A2E28
        return playingID;
    }

    // RVA: 0x15A2E50
    public static uint DynamicSequenceOpen(GameObject in_gameObjectID, uint in_uFlags,
        AkCallbackManager.EventCallback in_pfnCallback, object in_pCookie)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        AkCallbackManager.EventCallbackPackage package =
            AkCallbackManager.EventCallbackPackage.Create(in_pfnCallback, in_pCookie, ref in_uFlags);   // 0x15A2EE0

        uint playingID = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_1(
            id, in_uFlags,
            in_uFlags != 0 ? (IntPtr)1 : IntPtr.Zero,
            package != null ? (IntPtr)package.GetHashCode() : IntPtr.Zero);   // 0x15A2F54

        AkCallbackManager.SetLastAddedPlayingID(playingID);   // 0x15A2F88
        return playingID;
    }

    // RVA: 0x15A2FB0
    public static uint DynamicSequenceOpen(GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        uint playingID = AkSoundEnginePINVOKE.CSharp_DynamicSequenceOpen__SWIG_2(id);   // 0x15A3044
        AkCallbackManager.SetLastAddedPlayingID(playingID);                            // 0x15A3078
        return playingID;
    }

    // RVA: 0x15A308C
    public static AKRESULT DynamicSequenceClose(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceClose(in_playingID);
    }

    // RVA: 0x15A30F4
    public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_0(
            in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A3174
    public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_1(
            in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A31EC
    public static AKRESULT DynamicSequencePlay(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePlay__SWIG_2(in_playingID);
    }

    // RVA: 0x15A3254
    public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_0(
            in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A32D4
    public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_1(
            in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A334C
    public static AKRESULT DynamicSequencePause(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequencePause__SWIG_2(in_playingID);
    }

    // RVA: 0x15A33B4
    public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_0(
            in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A3434
    public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_1(
            in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A34AC
    public static AKRESULT DynamicSequenceResume(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceResume__SWIG_2(in_playingID);
    }

    // RVA: 0x15A3514
    public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_0(
            in_playingID, in_uTransitionDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A3594
    public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_1(
            in_playingID, in_uTransitionDuration);
    }

    // RVA: 0x15A360C
    public static AKRESULT DynamicSequenceStop(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceStop__SWIG_2(in_playingID);
    }

    // RVA: 0x15A3674
    public static AKRESULT DynamicSequenceBreak(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceBreak(in_playingID);
    }

    // RVA: 0x15A36DC
    public static AKRESULT Seek(uint in_playingID, int in_iPosition, bool in_bSeekToNearestMarker)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Seek__SWIG_0(
            in_playingID, in_iPosition, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A375C
    public static AKRESULT Seek(uint in_playingID, float in_fPercent, bool in_bSeekToNearestMarker)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Seek__SWIG_1(
            in_playingID, in_fPercent, in_bSeekToNearestMarker);
    }

    // RVA: 0x15A37E4
    public static AKRESULT DynamicSequenceGetPauseTimes(uint in_playingID, out uint out_uTime, out uint out_uDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceGetPauseTimes(
            in_playingID, out out_uTime, out out_uDuration);
    }

    // RVA: 0x15A390C
    public static AKRESULT DynamicSequenceUnlockPlaylist(uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_DynamicSequenceUnlockPlaylist(in_playingID);
    }


    // RVA: 0x15A69E4
    public static void SetRandomSeed(uint in_uSeed)
    {
        AkSoundEnginePINVOKE.CSharp_SetRandomSeed(in_uSeed);
    }

    // RVA: 0x15A6A4C
    public static void MuteBackgroundMusic(bool in_bMute)
    {
        AkSoundEnginePINVOKE.CSharp_MuteBackgroundMusic(in_bMute);
    }

    // RVA: 0x15A6AB4
    public static bool GetBackgroundMusicMute()
    {
        return AkSoundEnginePINVOKE.CSharp_GetBackgroundMusicMute();
    }

    // RVA: 0x15A6BFC
    public static AKRESULT UnregisterAllGameObj()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnregisterAllGameObj();
    }

    // RVA: 0x15A41E8
    public static uint GetIDFromString(string in_pszString)
    {
        return AkSoundEnginePINVOKE.CSharp_GetIDFromString(in_pszString);
    }

    // RVA: 0x15AB834
    public static AKRESULT Suspend()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_Suspend__SWIG_1();
    }

    // RVA: 0x15AB8F4
    public static uint GetBufferTick()
    {
        return AkSoundEnginePINVOKE.CSharp_GetBufferTick();
    }

    // RVA: 0x15AC314
    public static int GetTimeStamp()
    {
        return AkSoundEnginePINVOKE.CSharp_GetTimeStamp();
    }


    // RVA: 0x15A7064
    public static AKRESULT SetBankLoadIOSettings(float in_fThroughput, sbyte in_priority)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBankLoadIOSettings(in_fThroughput, in_priority);
    }

    // RVA: 0x15A7154
    public static AKRESULT LoadBank(uint in_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_1(in_bankID);
    }

    // RVA: 0x15A71BC
    public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, out uint out_bankID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_0(
            in_pInMemoryBankPtr, in_uInMemoryBankSize, out out_bankID);
    }

    // RVA: 0x15A7318
    public static AKRESULT LoadBank(uint in_bankID, AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);   // 0x15A7378
        IntPtr cookie = (IntPtr)package.GetHashCode();                                  // 0x15A7394

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBank__SWIG_3(in_bankID, IntPtr.Zero, cookie);   // 0x15A73E0
    }

    // RVA: 0x15A73E4
    public static AKRESULT LoadBankMemoryView(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryView__SWIG_1(
            in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, cookie, out out_bankID);
    }

    // RVA: 0x15A74C8
    public static AKRESULT LoadBankMemoryCopy(IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, out uint out_bankID)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_LoadBankMemoryCopy__SWIG_1(
            in_pInMemoryBankPtr, in_uInMemoryBankSize, IntPtr.Zero, cookie, out out_bankID);
    }

    // RVA: 0x15A7624
    public static AKRESULT UnloadBank(string in_pszString, IntPtr in_pInMemoryBankPtr,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);   // 0x15A768C
        IntPtr cookie = (IntPtr)package.GetHashCode();                                  // 0x15A76A8

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_UnloadBank__SWIG_2(
            in_pszString, in_pInMemoryBankPtr, IntPtr.Zero, cookie);                    // 0x15A76FC
    }

    // RVA: 0x15A77DC
    public static void CancelBankCallbackCookie(object in_pCookie)
    {
        AkCallbackManager.RemoveBankCallback(in_pCookie);   // 0x15A7840
    }

    // RVA: 0x15A7844
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkBankContent in_uFlags)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_0(
            (int)in_PreparationType, in_pszString, (int)in_uFlags);
    }

    // RVA: 0x15A78C4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_1(
            (int)in_PreparationType, in_pszString);
    }

    // RVA: 0x15A793C
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkBankContent in_uFlags)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_2(
            (int)in_PreparationType, in_bankID, (int)in_uFlags);
    }

    // RVA: 0x15A7A34
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);   // 0x15A7AA0
        IntPtr cookie = (IntPtr)package.GetHashCode();                                  // 0x15A7ABC

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_4(
            (int)in_PreparationType, in_pszString, IntPtr.Zero, cookie, (int)in_uFlags);   // 0x15A7B14
    }

    // RVA: 0x15A7B18
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_5(
            (int)in_PreparationType, in_pszString, IntPtr.Zero, cookie);
    }

    // RVA: 0x15A7BF4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_6(
            (int)in_PreparationType, in_bankID, IntPtr.Zero, cookie, (int)in_uFlags);
    }

    // RVA: 0x15A7CD8
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareBank__SWIG_7(
            (int)in_PreparationType, in_bankID, IntPtr.Zero, cookie);
    }

    // RVA: 0x15A7DB4
    public static AKRESULT ClearPreparedEvents()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearPreparedEvents();
    }


    // RVA: 0x15A7E14
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent)
    {
        int totalSize = 2;
        for (int i = 0; i < in_ppszString.Length; i++)
        {
            totalSize += in_ppszString[i].Length * 2 + 2;
        }

        IntPtr arrayPtr = Marshal.AllocHGlobal(totalSize);
        try
        {
            Marshal.WriteInt16(arrayPtr, (short)in_ppszString.Length);
            IntPtr p = arrayPtr + 2;
            for (int i = 0; i < in_ppszString.Length; i++)
            {
                char[] chars = in_ppszString[i].ToCharArray();
                Marshal.Copy(chars, 0, p, chars.Length);
                p += chars.Length * 2;
                Marshal.WriteInt16(p, 0);
                p += 2;
            }
            return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_0(
                (int)in_PreparationType, arrayPtr, in_uNumEvent);
        }
        finally
        {
            Marshal.FreeHGlobal(arrayPtr);
        }
    }

    // RVA: 0x15A80B0
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_1(
            (int)in_PreparationType, in_pEventID, in_uNumEvent);
    }


    // RVA: 0x15A8130
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        int totalSize = 2;
        for (int i = 0; i < in_ppszString.Length; i++)
        {
            totalSize += in_ppszString[i].Length * 2 + 2;
        }

        IntPtr arrayPtr = Marshal.AllocHGlobal(totalSize);
        try
        {
            Marshal.WriteInt16(arrayPtr, (short)in_ppszString.Length);
            IntPtr p = arrayPtr + 2;
            for (int i = 0; i < in_ppszString.Length; i++)
            {
                char[] chars = in_ppszString[i].ToCharArray();
                Marshal.Copy(chars, 0, p, chars.Length);
                p += chars.Length * 2;
                Marshal.WriteInt16(p, 0);
                p += 2;
            }
            return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_2(
                (int)in_PreparationType, arrayPtr, in_uNumEvent, IntPtr.Zero, cookie);
        }
        finally
        {
            Marshal.FreeHGlobal(arrayPtr);
        }
    }

    // RVA: 0x15A8430
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareEvent__SWIG_3(
            (int)in_PreparationType, in_pEventID, in_uNumEvent, IntPtr.Zero, cookie);
    }


    // RVA: 0x15A861C
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType,
        string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs)
    {
        int totalSize = 2;
        for (int i = 0; i < in_ppszGameSyncName.Length; i++)
        {
            totalSize += in_ppszGameSyncName[i].Length * 2 + 2;
        }

        IntPtr arrayPtr = Marshal.AllocHGlobal(totalSize);
        try
        {
            Marshal.WriteInt16(arrayPtr, (short)in_ppszGameSyncName.Length);
            IntPtr p = arrayPtr + 2;
            for (int i = 0; i < in_ppszGameSyncName.Length; i++)
            {
                char[] chars = in_ppszGameSyncName[i].ToCharArray();
                Marshal.Copy(chars, 0, p, chars.Length);
                p += chars.Length * 2;
                Marshal.WriteInt16(p, 0);
                p += 2;
            }
            return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_0(
                (int)in_PreparationType, (int)in_eGameSyncType, in_pszGroupName, arrayPtr, in_uNumGameSyncs);
        }
        finally
        {
            Marshal.FreeHGlobal(arrayPtr);
        }
    }

    // RVA: 0x15A88C8
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType,
        uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_1(
            (int)in_PreparationType, (int)in_eGameSyncType, in_GroupID, in_paGameSyncID, in_uNumGameSyncs);
    }


    // RVA: 0x15A8960
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType,
        string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        int totalSize = 2;
        for (int i = 0; i < in_ppszGameSyncName.Length; i++)
        {
            totalSize += in_ppszGameSyncName[i].Length * 2 + 2;
        }

        IntPtr arrayPtr = Marshal.AllocHGlobal(totalSize);
        try
        {
            Marshal.WriteInt16(arrayPtr, (short)in_ppszGameSyncName.Length);
            IntPtr p = arrayPtr + 2;
            for (int i = 0; i < in_ppszGameSyncName.Length; i++)
            {
                char[] chars = in_ppszGameSyncName[i].ToCharArray();
                Marshal.Copy(chars, 0, p, chars.Length);
                p += chars.Length * 2;
                Marshal.WriteInt16(p, 0);
                p += 2;
            }
            return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_2(
                (int)in_PreparationType, (int)in_eGameSyncType, in_pszGroupName, arrayPtr, in_uNumGameSyncs,
                IntPtr.Zero, cookie);
        }
        finally
        {
            Marshal.FreeHGlobal(arrayPtr);
        }
    }

    // RVA: 0x15A8C70
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType,
        uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs,
        AkCallbackManager.BankCallback in_pfnBankCallback, object in_pCookie)
    {
        AkCallbackManager.BankCallbackPackage package =
            new AkCallbackManager.BankCallbackPackage(in_pfnBankCallback, in_pCookie);
        IntPtr cookie = (IntPtr)package.GetHashCode();

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PrepareGameSyncs__SWIG_3(
            (int)in_PreparationType, (int)in_eGameSyncType, in_GroupID, in_paGameSyncID, in_uNumGameSyncs,
            IntPtr.Zero, cookie);
    }


    // RVA: 0x15AB034
    public static AKRESULT StartOutputCapture(string in_CaptureFileName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StartOutputCapture(in_CaptureFileName);
    }

    // RVA: 0x15AB09C
    public static AKRESULT StopOutputCapture()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopOutputCapture();
    }

    // RVA: 0x15AB0FC
    public static AKRESULT AddOutputCaptureMarker(string in_MarkerText)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutputCaptureMarker(in_MarkerText);
    }

    // RVA: 0x15AB164
    public static AKRESULT StartProfilerCapture(string in_CaptureFileName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StartProfilerCapture(in_CaptureFileName);
    }

    // RVA: 0x15AB1CC
    public static AKRESULT StopProfilerCapture()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_StopProfilerCapture();
    }

    // RVA: 0x15AB22C
    public static AKRESULT RemoveOutput(ulong in_idOutput)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveOutput(in_idOutput);
    }

    // RVA: 0x15AB3E4
    public static ulong GetOutputID(uint in_idShareset, uint in_idDevice)
    {
        return AkSoundEnginePINVOKE.CSharp_GetOutputID__SWIG_0(in_idShareset, in_idDevice);
    }

    // RVA: 0x15AB45C
    public static ulong GetOutputID(string in_szShareSet, uint in_idDevice)
    {
        return AkSoundEnginePINVOKE.CSharp_GetOutputID__SWIG_1(in_szShareSet, in_idDevice);
    }

    // RVA: 0x15AB6EC
    public static AKRESULT SetOutputVolume(ulong in_idOutput, float in_fVolume)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetOutputVolume(in_idOutput, in_fVolume);
    }

    // RVA: 0x15AB4D4
    public static AKRESULT SetBusDevice(uint in_idBus, uint in_idNewDevice)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusDevice__SWIG_0(in_idBus, in_idNewDevice);
    }

    // RVA: 0x15AB54C
    public static AKRESULT SetBusDevice(string in_BusName, string in_DeviceName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusDevice__SWIG_1(in_BusName, in_DeviceName);
    }

    // RVA: 0x15AB764
    public static AKRESULT GetDeviceSpatialAudioSupport(uint in_idDevice)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetDeviceSpatialAudioSupport(in_idDevice);
    }


    // RVA: 0x15ADB7C
    public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, uint in_AuxBusID,
        ulong in_roomID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetImageSource(
            in_srcID, AkImageSourceSettings.getCPtr(in_info), in_AuxBusID, in_roomID, id);
    }

    // RVA: 0x15ADC60
    public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_RemoveImageSource(in_srcID, in_AuxBusID, id);
    }

    // RVA: 0x15ADD18
    public static AKRESULT ClearImageSources(uint in_AuxBusID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_0(in_AuxBusID, id);
    }

    // RVA: 0x15ADDC8
    public static AKRESULT ClearImageSources(uint in_AuxBusID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_1(in_AuxBusID);
    }

    // RVA: 0x15ADE30
    public static AKRESULT ClearImageSources()
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ClearImageSources__SWIG_2();
    }

    // RVA: 0x15AC984
    public static AKRESULT GetSwitch(uint in_switchGroup, GameObject in_gameObjectID, out uint out_rSwitchState)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_0(
            in_switchGroup, id, out out_rSwitchState);
    }

    // RVA: 0x15ACA3C
    public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, GameObject in_GameObj, out uint out_rSwitchState)
    {
        ulong id = GetAkGameObjectID(in_GameObj);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSwitch__SWIG_1(
            in_pstrSwitchGroupName, id, out out_rSwitchState);
    }

    // RVA: 0x15ACAEC
    public static AKRESULT GetState(uint in_stateGroup, out uint out_rState)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetState__SWIG_0(in_stateGroup, out out_rState);
    }

    // RVA: 0x15ACB64
    public static AKRESULT GetState(string in_pstrStateGroupName, out uint out_rState)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetState__SWIG_1(in_pstrStateGroupName, out out_rState);
    }

    // RVA: 0x15AC668
    public static AKRESULT GetPosition(GameObject in_GameObjectID, AkTransform out_rPosition)
    {
        ulong id = GetAkGameObjectID(in_GameObjectID);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPosition(id, AkTransform.getCPtr(out_rPosition));
    }

    // RVA: 0x15AC720
    public static AKRESULT GetListenerPosition(GameObject in_uIndex, AkTransform out_rPosition)
    {
        ulong id = GetAkGameObjectID(in_uIndex);
        PreGameObjectAPICall(in_uIndex, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetListenerPosition(id, AkTransform.getCPtr(out_rPosition));
    }

    // RVA: 0x15ABA14
    public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo, bool in_bExtrapolate)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingSegmentInfo__SWIG_0(
            in_PlayingID, AkSegmentInfo.getCPtr(out_segmentInfo), in_bExtrapolate);
    }

    // RVA: 0x15ABAC0
    public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingSegmentInfo__SWIG_1(
            in_PlayingID, AkSegmentInfo.getCPtr(out_segmentInfo));
    }

    // RVA: 0x15A657C
    public static AKRESULT GetSourceStreamBuffering(uint in_PlayingID, out int out_buffering, out int out_bIsBuffering)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetSourceStreamBuffering(
            in_PlayingID, out out_buffering, out out_bIsBuffering);
    }

    // RVA: 0x15AAA08
    public static AKRESULT SetGameObjectOutputBusVolume(GameObject in_emitterObjID, GameObject in_listenerObjID,
        float in_fControlValue)
    {
        ulong emitterId = GetAkGameObjectID(in_emitterObjID);
        PreGameObjectAPICall(in_emitterObjID, emitterId);
        ulong listenerId = GetAkGameObjectID(in_listenerObjID);
        PreGameObjectAPICall(in_listenerObjID, listenerId);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetGameObjectOutputBusVolume(
            emitterId, listenerId, in_fControlValue);
    }

    // RVA: 0x15ACCA0
    public static AKRESULT GetGameObjectDryLevelValue(GameObject in_EmitterID, GameObject in_ListenerID,
        out float out_rfControlValue)
    {
        ulong emitterId = GetAkGameObjectID(in_EmitterID);
        PreGameObjectAPICall(in_EmitterID, emitterId);
        ulong listenerId = GetAkGameObjectID(in_ListenerID);
        PreGameObjectAPICall(in_ListenerID, listenerId);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetGameObjectDryLevelValue(
            emitterId, listenerId, out out_rfControlValue);
    }

    // RVA: 0x15ACD70
    public static AKRESULT GetObjectObstructionAndOcclusion(GameObject in_EmitterID, GameObject in_ListenerID,
        out float out_rfObstructionLevel, out float out_rfOcclusionLevel)
    {
        ulong emitterId = GetAkGameObjectID(in_EmitterID);
        PreGameObjectAPICall(in_EmitterID, emitterId);
        ulong listenerId = GetAkGameObjectID(in_ListenerID);
        PreGameObjectAPICall(in_ListenerID, listenerId);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetObjectObstructionAndOcclusion(
            emitterId, listenerId, out out_rfObstructionLevel, out out_rfOcclusionLevel);
    }

    // RVA: 0x15AD00C
    public static bool GetIsGameObjectActive(GameObject in_GameObjId)
    {
        ulong id = GetAkGameObjectID(in_GameObjId);
        PreGameObjectAPICall(in_GameObjId, id);
        return AkSoundEnginePINVOKE.CSharp_GetIsGameObjectActive(id);
    }

    // RVA: 0x15AD0AC
    public static float GetMaxRadius(GameObject in_GameObjId)
    {
        ulong id = GetAkGameObjectID(in_GameObjId);
        PreGameObjectAPICall(in_GameObjId, id);
        return AkSoundEnginePINVOKE.CSharp_GetMaxRadius(id);
    }

    // RVA: 0x15AD14C
    public static uint GetEventIDFromPlayingID(uint in_playingID)
    {
        return AkSoundEnginePINVOKE.CSharp_GetEventIDFromPlayingID(in_playingID);
    }

    // RVA: 0x15AD1B4
    public static ulong GetGameObjectFromPlayingID(uint in_playingID)
    {
        return AkSoundEnginePINVOKE.CSharp_GetGameObjectFromPlayingID(in_playingID);
    }

    // RVA: 0x15AD21C
    public static AKRESULT GetPlayingIDsFromGameObject(GameObject in_GameObjId, ref uint io_ruNumIDs, uint[] out_aPlayingIDs)
    {
        ulong id = GetAkGameObjectID(in_GameObjId);
        PreGameObjectAPICall(in_GameObjId, id);

        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPlayingIDsFromGameObject(
            id, ref io_ruNumIDs, out_aPlayingIDs);
    }


    // RVA: 0x15A9EB4
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_0(
            in_rtpcID, id, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15A9F84
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_1(
            in_rtpcID, id, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15AA04C
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID, int in_uValueChangeDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_2(in_rtpcID, id, in_uValueChangeDuration);
    }

    // RVA: 0x15AA104
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_3(in_rtpcID, id);
    }

    // RVA: 0x15AA1B4
    public static AKRESULT ResetRTPCValue(uint in_rtpcID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_4(in_rtpcID);
    }

    // RVA: 0x15AA21C
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_5(
            in_pszRtpcName, id, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15AA2EC
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_6(
            in_pszRtpcName, id, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15AA3B4
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID, int in_uValueChangeDuration)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_7(in_pszRtpcName, id, in_uValueChangeDuration);
    }

    // RVA: 0x15AA46C
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, GameObject in_gameObjectID)
    {
        ulong id = GetAkGameObjectID(in_gameObjectID);
        PreGameObjectAPICall(in_gameObjectID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_8(in_pszRtpcName, id);
    }

    // RVA: 0x15AA51C
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ResetRTPCValue__SWIG_9(in_pszRtpcName);
    }

    // RVA: 0x15A99F4
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_0(
            in_rtpcID, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15A9A9C
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_1(
            in_rtpcID, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A9B3C
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_2(
            in_rtpcID, in_value, in_playingID, in_uValueChangeDuration);
    }

    // RVA: 0x15A9BCC
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_3(
            in_rtpcID, in_value, in_playingID);
    }

    // RVA: 0x15A9C54
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_4(
            in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve, in_bBypassInternalValueInterpolation);
    }

    // RVA: 0x15A9CFC
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID,
        int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_5(
            in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration, (int)in_eFadeCurve);
    }

    // RVA: 0x15A9D9C
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_6(
            in_pszRtpcName, in_value, in_playingID, in_uValueChangeDuration);
    }

    // RVA: 0x15A9E2C
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetRTPCValueByPlayingID__SWIG_7(
            in_pszRtpcName, in_value, in_playingID);
    }


    // RVA: 0x15AAAE0
    public static AKRESULT SetActorMixerEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetActorMixerEffect(
            in_audioNodeID, in_uFXIndex, in_shareSetID);
    }

    // RVA: 0x15AAB60
    public static AKRESULT SetBusEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusEffect__SWIG_0(
            in_audioNodeID, in_uFXIndex, in_shareSetID);
    }

    // RVA: 0x15AABE0
    public static AKRESULT SetBusEffect(string in_pszBusName, uint in_uFXIndex, uint in_shareSetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusEffect__SWIG_1(
            in_pszBusName, in_uFXIndex, in_shareSetID);
    }

    // RVA: 0x15AAC60
    public static AKRESULT SetMixer(uint in_audioNodeID, uint in_shareSetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMixer__SWIG_0(in_audioNodeID, in_shareSetID);
    }

    // RVA: 0x15AACD8
    public static AKRESULT SetMixer(string in_pszBusName, uint in_shareSetID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetMixer__SWIG_1(in_pszBusName, in_shareSetID);
    }

    // RVA: 0x15AAD50
    public static AKRESULT SetBusConfig(uint in_audioNodeID, AkChannelConfig in_channelConfig)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusConfig__SWIG_0(
            in_audioNodeID, AkChannelConfig.getCPtr(in_channelConfig));
    }

    // RVA: 0x15AADDC
    public static AKRESULT SetBusConfig(string in_pszBusName, AkChannelConfig in_channelConfig)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_SetBusConfig__SWIG_1(
            in_pszBusName, AkChannelConfig.getCPtr(in_channelConfig));
    }

    // RVA: 0x15AB294
    public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId, out ulong out_pOutputDeviceId)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ReplaceOutput__SWIG_0(
            AkOutputSettings.getCPtr(in_Settings), in_outputDeviceId, out out_pOutputDeviceId);
    }

    // RVA: 0x15AB340
    public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_ReplaceOutput__SWIG_1(
            AkOutputSettings.getCPtr(in_Settings), in_outputDeviceId);
    }

    // RVA: 0x15AF584
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID,
        ulong[] in_pListenerIDs, uint in_uNumListeners)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_0(
            AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID, in_pListenerIDs, in_uNumListeners);
    }

    // RVA: 0x15AF640
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID, ulong[] in_pListenerIDs)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_1(
            AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID, in_pListenerIDs);
    }

    // RVA: 0x15AF6EC
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, out ulong out_pDeviceID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_2(
            AkOutputSettings.getCPtr(in_Settings), out out_pDeviceID);
    }

    // RVA: 0x15AF790
    public static AKRESULT AddOutput(AkOutputSettings in_Settings)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_AddOutput__SWIG_3(
            AkOutputSettings.getCPtr(in_Settings));
    }

    // RVA: 0x15ABC34
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_0(
            (int)in_eError, (int)in_eErrorLevel, in_playingID, id, in_audioNodeID, in_bIsBus);
    }

    // RVA: 0x15ABD14
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_1(
            (int)in_eError, (int)in_eErrorLevel, in_playingID, id, in_audioNodeID);
    }

    // RVA: 0x15ABDE4
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_2(
            (int)in_eError, (int)in_eErrorLevel, in_playingID, id);
    }

    // RVA: 0x15ABEAC
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_3(
            (int)in_eError, (int)in_eErrorLevel, in_playingID);
    }

    // RVA: 0x15ABF2C
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostCode__SWIG_4(
            (int)in_eError, (int)in_eErrorLevel);
    }

    // RVA: 0x15ABFA4
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_0(
            in_pszError, (int)in_eErrorLevel, in_playingID, id, in_audioNodeID, in_bIsBus);
    }

    // RVA: 0x15AC084
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID, uint in_audioNodeID)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_1(
            in_pszError, (int)in_eErrorLevel, in_playingID, id, in_audioNodeID);
    }

    // RVA: 0x15AC154
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel,
        uint in_playingID, GameObject in_gameObjID)
    {
        ulong id = GetAkGameObjectID(in_gameObjID);
        PreGameObjectAPICall(in_gameObjID, id);
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_2(
            in_pszError, (int)in_eErrorLevel, in_playingID, id);
    }

    // RVA: 0x15AC21C
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_3(
            in_pszError, (int)in_eErrorLevel, in_playingID);
    }

    // RVA: 0x15AC29C
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_PostString__SWIG_4(
            in_pszError, (int)in_eErrorLevel);
    }

    // RVA: 0x15ACF68
    public static AKRESULT GetPositioningInfo(uint in_ObjectID, AkPositioningInfo out_rPositioningInfo)
    {
        return (AKRESULT)AkSoundEnginePINVOKE.CSharp_GetPositioningInfo(
            in_ObjectID, AkPositioningInfo.getCPtr(out_rPositioningInfo));
    }

    // 0x1591C90：Wwise 的 OSString 转换最终为 Marshal.PtrToStringAnsi
    // RVA: 0x1592C1C（dump 中为 public，供 SWIG 包装的字符串 getter 调用）
    public static string StringFromIntPtrOSString(IntPtr ptr)
    {
        return Marshal.PtrToStringAnsi(ptr);
    }

    // -------------------------------------------------------------------------
    // RVA: 0x2B373E8（.ctor）/ 0x2B374E8（Finalize）
    private class AutoObject
    {
        private readonly GameObject gameObject;   // 0x10

        public AutoObject(GameObject go)
        {
            gameObject = go;   // 0x2B37430
            string name = go != null
                ? "AkAutoObject for " + go.name   // 0x2B37478 / 0x2B37490
                : "AkAutoObject";                 // 0x2B3749C
            AkSoundEngine.RegisterGameObj(go, name);   // 0x2B374E0
        }

        ~AutoObject()
        {
            AkSoundEngine.UnregisterGameObj(gameObject);   // 0x2B37548
        }
    }
}
