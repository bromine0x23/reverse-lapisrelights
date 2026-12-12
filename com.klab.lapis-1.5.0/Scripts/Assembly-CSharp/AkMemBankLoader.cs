// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  AkMemBankLoader（Wwise 内存 Bank 加载组件，全局命名空间）
//  来源：Il2CppDumper 元数据 + IDA 反汇编（逐指令还原）
// =============================================================================

using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;

public class AkMemBankLoader : MonoBehaviour
{
    private const int WaitMs = 50;
    private const long AK_BANK_PLATFORM_DATA_ALIGNMENT = 16;
    private const long AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK = 15;

    public string bankName = string.Empty;   // 0x18
    public bool isLocalizedBank;             // 0x20
    private string m_bankPath;               // 0x28
    public uint ms_bankID;                   // 0x30
    private IntPtr ms_pInMemoryBankPtr;      // 0x38
    private GCHandle ms_pinnedArray;         // 0x40
    private UnityWebRequest ms_www;          // 0x48

    // RVA: 0x1591D6C
    private void Start()
    {
        if (isLocalizedBank)   // 0x1591D74
        {
            LoadLocalizedBank(bankName);
        }
        else
        {
            LoadNonLocalizedBank(bankName);
        }
    }

    // RVA: 0x1591D80
    public void LoadLocalizedBank(string in_bankFilename)
    {
        string path = Path.Combine(
            Path.Combine(AkBasePathGetter.SoundBankBasePath, AkSoundEngine.GetCurrentLanguage()),
            in_bankFilename);   // 0x1591E80 / 0x1591E8C

        m_bankPath = "file://" + path;   // 0x1591EA8
        StartCoroutine(LoadFile());      // 0x1591ED0
    }

    // RVA: 0x1591ED4
    public void LoadNonLocalizedBank(string in_bankFilename)
    {
        string path = Path.Combine(AkBasePathGetter.SoundBankBasePath, in_bankFilename);   // 0x1591FA8

        m_bankPath = "file://" + path;   // 0x1591FC4
        StartCoroutine(LoadFile());      // 0x1591FEC
    }

    // RVA: 0x1591FF0
    private void DoLoadBank(string in_bankPath)
    {
        m_bankPath = in_bankPath;        // 0x1592000
        StartCoroutine(LoadFile());      // 0x159201C
    }

    // RVA: 0x15920B0
    private uint AllocateAlignedBuffer(byte[] data)
    {
        ms_pinnedArray = GCHandle.Alloc(data, GCHandleType.Pinned);   // 0x159210C
        ms_pInMemoryBankPtr = ms_pinnedArray.AddrOfPinnedObject();    // 0x1592120

        if ((ms_pInMemoryBankPtr.ToInt64() & AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK) != 0)   // 0x1592140
        {
            byte[] alignedData = new byte[data.Length + (int)AK_BANK_PLATFORM_DATA_ALIGNMENT];   // 0x159215C
            GCHandle alignedHandle = GCHandle.Alloc(alignedData, GCHandleType.Pinned);           // 0x159216C
            IntPtr alignedPtr = alignedHandle.AddrOfPinnedObject();                              // 0x159217C
            int offset = 0;

            if ((alignedPtr.ToInt64() & AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK) != 0)              // 0x1592190
            {
                long alignedAddress = (alignedPtr.ToInt64() + AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK)
                    & ~AK_BANK_PLATFORM_DATA_ALIGNMENT_MASK;                                     // 0x15921BC
                offset = (int)(alignedAddress - alignedPtr.ToInt64());                           // 0x15921D0
                alignedPtr = new IntPtr(alignedAddress);                                         // 0x15921CC
            }

            Array.Copy(data, 0, alignedData, offset, data.Length);   // 0x15921F0
            ms_pInMemoryBankPtr = alignedPtr;                        // 0x15921F8
            ms_pinnedArray.Free();                                   // 0x1592204
            ms_pinnedArray = alignedHandle;                          // 0x159220C
        }

        return (uint)data.Length;   // 0x1592210
    }

    // RVA: 0x15922DC
    private IEnumerator LoadFile()
    {
        ms_www = UnityWebRequest.Get(m_bankPath);   // 0x1592560
        yield return ms_www.SendWebRequest();       // 0x1592570

        uint numBytes = AllocateAlignedBuffer(ms_www.downloadHandler.data);   // 0x15925B4

        AKRESULT result = AkSoundEngine.LoadBankMemoryView(
            ms_pInMemoryBankPtr, numBytes, out ms_bankID);   // 0x15925F0

        if (result != AKRESULT.AK_Success)   // 0x15925F4
        {
            Debug.LogError("WwiseUnity: AkMemBankLoader: bank loading failed with result " + result);   // 0x1592664
        }
    }

    // RVA: 0x1592378
    private void OnDestroy()
    {
        if (ms_pInMemoryBankPtr != IntPtr.Zero)   // 0x15923BC
        {
            if (AkSoundEngine.UnloadBank(ms_bankID, ms_pInMemoryBankPtr) == AKRESULT.AK_Success)   // 0x15923F4
            {
                ms_pinnedArray.Free();   // 0x1592414
            }
        }
    }

    // RVA: 0x15924A0
    public AkMemBankLoader()
    {
        ms_pInMemoryBankPtr = IntPtr.Zero;   // 0x15924E8
        bankName = string.Empty;             // 0x15924EC
    }
}
