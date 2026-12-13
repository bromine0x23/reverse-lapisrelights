// =============================================================================
//  Lapis Re:Lights 1.5.0 — Assembly-CSharp.dll
//  FindUtil（GameObject 扩展）
//  来源：dump_model.json + libil2cpp.so ARM64（离线 capstone 反汇编）
//        DeepFindEqual 0x1754ED4 / DeepFind 0x17552C8 / DeepFinds 0x17556DC
//        GetChild 0x1755AEC / GetChild(name) 0x1755C20
//  证据：.agents/workspaces/il2cpp-restore/asm.py 输出；DISPLAY 类 lambda
//        0x1A2BDC4/0x1A2BE64/0x1A2BF04/0x1A2BFA4 均为 c.gameObject != self。
// =============================================================================

using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

public static class FindUtil
{
    // RVA: 0x1754ED4
    public static GameObject DeepFindEqual(this GameObject self, string name, bool includeInactive = false)
    {
        foreach (Transform c in self.GetComponentsInChildren<Transform>(includeInactive)
                     .Where(t => t.gameObject != self))
        {
            if (c == self.transform)
            {
                continue;
            }

            if (c.name.Equals(name))
            {
                return c.gameObject;
            }
        }

        return null;
    }

    // RVA: 0x17552C8
    public static GameObject DeepFind(this GameObject self, string name, bool includeInactive = false)
    {
        foreach (Transform c in self.GetComponentsInChildren<Transform>(includeInactive)
                     .Where(t => t.gameObject != self))
        {
            if (c == self.transform)
            {
                continue;
            }

            if (Regex.IsMatch(c.name, name))
            {
                return c.gameObject;
            }
        }

        return null;
    }

    // RVA: 0x17556DC
    public static List<GameObject> DeepFinds(this GameObject self, string name, bool includeInactive = false)
    {
        List<GameObject> result = new List<GameObject>();

        foreach (Transform c in self.GetComponentsInChildren<Transform>(includeInactive)
                     .Where(t => t.gameObject != self))
        {
            if (c == self.transform)
            {
                continue;
            }

            if (Regex.IsMatch(c.name, name))
            {
                result.Add(c.gameObject);
            }
        }

        return result;
    }

    // RVA: 0x1755AEC
    public static GameObject GetChild(this GameObject self, bool includeInactive = false)
    {
        foreach (Transform c in self.GetComponentsInChildren<Transform>(includeInactive))
        {
            if (c == self.transform)
            {
                continue;
            }

            return c.gameObject;
        }

        return null;
    }

    // RVA: 0x1755C20
    public static GameObject GetChild(this GameObject self, string name, bool includeInactive = false)
    {
        foreach (Transform c in self.GetComponentsInChildren<Transform>(includeInactive)
                     .Where(t => t.gameObject != self))
        {
            if (c == self.transform)
            {
                continue;
            }

            if (c.name == name)
            {
                return c.gameObject;
            }
        }

        return null;
    }
}
