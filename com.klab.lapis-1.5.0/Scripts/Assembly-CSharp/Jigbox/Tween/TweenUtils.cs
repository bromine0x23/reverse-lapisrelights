using System;
using UnityEngine;
using UnityEngine.UI;

namespace Jigbox.Tween
{
    public static class TweenUtils
    {
        // RVA: 0x1690880
        public static TweenVector3 MoveTo(Transform transform, float duration, float x, float y)
        {
            var order = new TweenPositionOrder(duration, x, y);
            return MoveTo(transform, order);
        }
        // RVA: 0x16909F8
        public static TweenVector3 MoveTo(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenPositionOrder(duration, x, y, z);
            return MoveTo(transform, order);
        }
        // RVA: 0x1690B78
        public static TweenVector3 MoveTo(Transform transform, float duration, Vector2 to)
        {
            var order = new TweenPositionOrder(duration, to);
            return MoveTo(transform, order);
        }
        // RVA: 0x1690B7C
        public static TweenVector3 MoveTo(Transform transform, float duration, Vector3 to)
        {
            var order = new TweenPositionOrder(duration, to);
            return MoveTo(transform, order);
        }
        // RVA: 0x1690B80
        public static TweenVector3 MoveTo(Transform transform, TweenPositionOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localPosition;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1690C70
        public static TweenVector3 MoveToX(Transform transform, float duration, float x)
        {
            var order = new TweenPositionOrder(duration);
            order.X = x;
            return MoveTo(transform, order);
        }
        // RVA: 0x1690D34
        public static TweenVector3 MoveToY(Transform transform, float duration, float y)
        {
            var order = new TweenPositionOrder(duration);
            order.Y = y;
            return MoveTo(transform, order);
        }
        // RVA: 0x1690DF8
        public static TweenVector3 MoveToZ(Transform transform, float duration, float z)
        {
            var order = new TweenPositionOrder(duration);
            order.Z = z;
            return MoveTo(transform, order);
        }
        // RVA: 0x1690EBC
        public static TweenVector3 MoveFrom(Transform transform, float duration, float x, float y)
        {
            var order = new TweenPositionOrder(duration, x, y);
            return MoveFrom(transform, order);
        }
        // RVA: 0x1691034
        public static TweenVector3 MoveFrom(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenPositionOrder(duration, x, y, z);
            return MoveFrom(transform, order);
        }
        // RVA: 0x16911B4
        public static TweenVector3 MoveFrom(Transform transform, float duration, Vector2 from)
        {
            var order = new TweenPositionOrder(duration, from);
            return MoveFrom(transform, order);
        }
        // RVA: 0x16911B8
        public static TweenVector3 MoveFrom(Transform transform, float duration, Vector3 from)
        {
            var order = new TweenPositionOrder(duration, from);
            return MoveFrom(transform, order);
        }
        // RVA: 0x16911BC
        public static TweenVector3 MoveFrom(Transform transform, TweenPositionOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = order.GetFromValue();
            tween.Final = transform.localPosition;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x16912AC
        public static TweenVector3 MoveFromX(Transform transform, float duration, float x)
        {
            var order = new TweenPositionOrder(duration);
            return MoveFrom(transform, order);
        }
        // RVA: 0x1691370
        public static TweenVector3 MoveFromY(Transform transform, float duration, float y)
        {
            var order = new TweenPositionOrder(duration);
            return MoveFrom(transform, order);
        }
        // RVA: 0x1691434
        public static TweenVector3 MoveFromZ(Transform transform, float duration, float z)
        {
            var order = new TweenPositionOrder(duration);
            return MoveFrom(transform, order);
        }
        // RVA: 0x16914F8
        public static TweenVector3 MoveBy(Transform transform, float duration, float x, float y)
        {
            var order = new TweenPositionOrder(duration, x, y);
            return MoveBy(transform, order);
        }
        // RVA: 0x169167C
        public static TweenVector3 MoveBy(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenPositionOrder(duration, x, y, z);
            return MoveBy(transform, order);
        }
        // RVA: 0x1691810
        public static TweenVector3 MoveBy(Transform transform, float duration, Vector2 offset)
        {
            var order = new TweenPositionOrder(duration, offset);
            return MoveBy(transform, order);
        }
        // RVA: 0x1691814
        public static TweenVector3 MoveBy(Transform transform, float duration, Vector3 offset)
        {
            var order = new TweenPositionOrder(duration, offset);
            return MoveBy(transform, order);
        }
        // RVA: 0x1691818
        public static TweenVector3 MoveBy(Transform transform, TweenPositionOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localPosition;
            tween.Final = order.GetByValue(transform.localPosition);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1691914
        public static TweenVector3 MoveByX(Transform transform, float duration, float x)
        {
            var order = new TweenPositionOrder(duration);
            order.X = x;
            return MoveBy(transform, order);
        }
        // RVA: 0x16919D8
        public static TweenVector3 MoveByY(Transform transform, float duration, float y)
        {
            var order = new TweenPositionOrder(duration);
            order.Y = y;
            return MoveBy(transform, order);
        }
        // RVA: 0x1691A9C
        public static TweenVector3 MoveByZ(Transform transform, float duration, float z)
        {
            var order = new TweenPositionOrder(duration);
            order.Z = z;
            return MoveBy(transform, order);
        }
        // RVA: 0x1691B60
        public static TweenVector3 RotateTo(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenRotationOrder(duration, x, y, z);
            return RotateTo(transform, order);
        }
        // RVA: 0x1691CE0
        public static TweenVector3 RotateTo(Transform transform, float duration, Vector3 to)
        {
            var order = new TweenRotationOrder(duration, to);
            return RotateTo(transform, order);
        }
        // RVA: 0x1691CE4
        public static TweenVector3 RotateTo(Transform transform, TweenRotationOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localEulerAngles;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1691DD4
        public static TweenVector3 RotateToX(Transform transform, float duration, float x)
        {
            var order = new TweenRotationOrder(duration);
            order.X = x;
            return RotateTo(transform, order);
        }
        // RVA: 0x1691E98
        public static TweenVector3 RotateToY(Transform transform, float duration, float y)
        {
            var order = new TweenRotationOrder(duration);
            order.Y = y;
            return RotateTo(transform, order);
        }
        // RVA: 0x1691F5C
        public static TweenVector3 RotateToZ(Transform transform, float duration, float z)
        {
            var order = new TweenRotationOrder(duration);
            order.Z = z;
            return RotateTo(transform, order);
        }
        // RVA: 0x1692020
        public static TweenVector3 RotateFrom(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenRotationOrder(duration, x, y, z);
            return RotateFrom(transform, order);
        }
        // RVA: 0x16921A0
        public static TweenVector3 RotateFrom(Transform transform, float duration, Vector3 from)
        {
            var order = new TweenRotationOrder(duration, from);
            return RotateFrom(transform, order);
        }
        // RVA: 0x16921A4
        public static TweenVector3 RotateFrom(Transform transform, TweenRotationOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = order.GetFromValue();
            tween.Final = transform.localEulerAngles;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1692294
        public static TweenVector3 RotateFromX(Transform transform, float duration, float x)
        {
            var order = new TweenRotationOrder(duration);
            return RotateFrom(transform, order);
        }
        // RVA: 0x1692358
        public static TweenVector3 RotateFromY(Transform transform, float duration, float y)
        {
            var order = new TweenRotationOrder(duration);
            return RotateFrom(transform, order);
        }
        // RVA: 0x169241C
        public static TweenVector3 RotateFromZ(Transform transform, float duration, float z)
        {
            var order = new TweenRotationOrder(duration);
            return RotateFrom(transform, order);
        }
        // RVA: 0x16924E0
        public static TweenVector3 RotateBy(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenRotationOrder(duration, x, y, z);
            return RotateBy(transform, order);
        }
        // RVA: 0x1692674
        public static TweenVector3 RotateBy(Transform transform, float duration, Vector3 offset)
        {
            var order = new TweenRotationOrder(duration, offset);
            return RotateBy(transform, order);
        }
        // RVA: 0x1692678
        public static TweenVector3 RotateBy(Transform transform, TweenRotationOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localEulerAngles;
            tween.Final = order.GetByValue(transform.localEulerAngles);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1692774
        public static TweenVector3 RotateByX(Transform transform, float duration, float x)
        {
            var order = new TweenRotationOrder(duration);
            order.X = x;
            return RotateBy(transform, order);
        }
        // RVA: 0x1692838
        public static TweenVector3 RotateByY(Transform transform, float duration, float y)
        {
            var order = new TweenRotationOrder(duration);
            order.Y = y;
            return RotateBy(transform, order);
        }
        // RVA: 0x16928FC
        public static TweenVector3 RotateByZ(Transform transform, float duration, float z)
        {
            var order = new TweenRotationOrder(duration);
            order.Z = z;
            return RotateBy(transform, order);
        }
        // RVA: 0x16929C0
        public static TweenVector3 ScaleTo(Transform transform, float duration, float x, float y)
        {
            var order = new TweenScaleOrder(duration, x, y);
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692B38
        public static TweenVector3 ScaleTo(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenScaleOrder(duration, x, y, z);
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692CB8
        public static TweenVector3 ScaleTo(Transform transform, float duration, Vector2 to)
        {
            var order = new TweenScaleOrder(duration, to);
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692CBC
        public static TweenVector3 ScaleTo(Transform transform, float duration, Vector3 to)
        {
            var order = new TweenScaleOrder(duration, to);
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692CC0
        public static TweenVector3 ScaleTo(Transform transform, TweenScaleOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localScale;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1692DB0
        public static TweenVector3 ScaleToX(Transform transform, float duration, float x)
        {
            var order = new TweenScaleOrder(duration);
            order.X = x;
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692E74
        public static TweenVector3 ScaleToY(Transform transform, float duration, float y)
        {
            var order = new TweenScaleOrder(duration);
            order.Y = y;
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692F38
        public static TweenVector3 ScaleToZ(Transform transform, float duration, float z)
        {
            var order = new TweenScaleOrder(duration);
            order.Z = z;
            return ScaleTo(transform, order);
        }
        // RVA: 0x1692FFC
        public static TweenVector3 ScaleFrom(Transform transform, float duration, float x, float y)
        {
            var order = new TweenScaleOrder(duration, x, y);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x1693174
        public static TweenVector3 ScaleFrom(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenScaleOrder(duration, x, y, z);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x16932F4
        public static TweenVector3 ScaleFrom(Transform transform, float duration, Vector2 from)
        {
            var order = new TweenScaleOrder(duration, from);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x16932F8
        public static TweenVector3 ScaleFrom(Transform transform, float duration, Vector3 from)
        {
            var order = new TweenScaleOrder(duration, from);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x16932FC
        public static TweenVector3 ScaleFrom(Transform transform, TweenScaleOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = order.GetFromValue();
            tween.Final = transform.localScale;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x16933EC
        public static TweenVector3 ScaleFromX(Transform transform, float duration, float x)
        {
            var order = new TweenScaleOrder(duration);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x16934B0
        public static TweenVector3 ScaleFromY(Transform transform, float duration, float y)
        {
            var order = new TweenScaleOrder(duration);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x1693574
        public static TweenVector3 ScaleFromZ(Transform transform, float duration, float z)
        {
            var order = new TweenScaleOrder(duration);
            return ScaleFrom(transform, order);
        }
        // RVA: 0x1693638
        public static TweenVector3 ScaleBy(Transform transform, float duration, float x, float y)
        {
            var order = new TweenScaleOrder(duration, x, y);
            return ScaleBy(transform, order);
        }
        // RVA: 0x16937BC
        public static TweenVector3 ScaleBy(Transform transform, float duration, float x, float y, float z)
        {
            var order = new TweenScaleOrder(duration, x, y, z);
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693950
        public static TweenVector3 ScaleBy(Transform transform, float duration, Vector2 offset)
        {
            var order = new TweenScaleOrder(duration, offset);
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693954
        public static TweenVector3 ScaleBy(Transform transform, float duration, Vector3 offset)
        {
            var order = new TweenScaleOrder(duration, offset);
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693958
        public static TweenVector3 ScaleBy(Transform transform, TweenScaleOrder order)
        {
            var tween = new TweenVector3();
            tween.Begin = transform.localScale;
            tween.Final = order.GetByValue(transform.localScale);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(transform));
            tween.Start();
            return tween;
        }
        // RVA: 0x1693A54
        public static TweenVector3 ScaleByX(Transform transform, float duration, float x)
        {
            var order = new TweenScaleOrder(duration);
            order.X = x;
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693B18
        public static TweenVector3 ScaleByY(Transform transform, float duration, float y)
        {
            var order = new TweenScaleOrder(duration);
            order.Y = y;
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693BDC
        public static TweenVector3 ScaleByZ(Transform transform, float duration, float z)
        {
            var order = new TweenScaleOrder(duration);
            order.Z = z;
            return ScaleBy(transform, order);
        }
        // RVA: 0x1693CA0
        public static TweenColor ColorTo(Graphic graphic, float duration, float r, float g, float b)
        {
            return ColorTo(graphic, new TweenColorOrder(duration, r, g, b));
        }
        // RVA: 0x1693E20
        public static TweenColor ColorTo(Graphic graphic, float duration, float r, float g, float b, float a)
        {
            return ColorTo(graphic, new TweenColorOrder(duration, r, g, b, a));
        }
        // RVA: 0x1693FB0
        public static TweenColor ColorTo(Graphic graphic, float duration, int r, int g, int b)
        {
            return ColorTo(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f)));
        }
        // RVA: 0x1693FD4
        public static TweenColor ColorTo(Graphic graphic, float duration, int r, int g, int b, int a)
        {
            return ColorTo(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f), (a / 255f)));
        }
        // RVA: 0x1694000
        public static TweenColor ColorTo(Graphic graphic, float duration, Color to)
        {
            return ColorTo(graphic, new TweenColorOrder(duration, to));
        }
        // RVA: 0x1694004
        public static TweenColor ColorTo(Graphic graphic, TweenColorOrder order)
        {
            var tween = new TweenColor();
            tween.Begin = graphic.color;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x16940F0
        public static TweenColor ColorToR(Graphic graphic, float duration, float r)
        {
            var order = new TweenColorOrder(duration); order.R = r;
            return ColorTo(graphic, order);
        }
        // RVA: 0x16941B4
        public static TweenColor ColorToR(Graphic graphic, float duration, int r)
        {
            var order = new TweenColorOrder(duration); order.R = (r / 255f);
            return ColorTo(graphic, order);
        }
        // RVA: 0x16941C8
        public static TweenColor ColorToG(Graphic graphic, float duration, float g)
        {
            var order = new TweenColorOrder(duration); order.G = g;
            return ColorTo(graphic, order);
        }
        // RVA: 0x169428C
        public static TweenColor ColorToG(Graphic graphic, float duration, int g)
        {
            var order = new TweenColorOrder(duration); order.G = (g / 255f);
            return ColorTo(graphic, order);
        }
        // RVA: 0x16942A0
        public static TweenColor ColorToB(Graphic graphic, float duration, float b)
        {
            var order = new TweenColorOrder(duration); order.B = b;
            return ColorTo(graphic, order);
        }
        // RVA: 0x1694364
        public static TweenColor ColorToB(Graphic graphic, float duration, int b)
        {
            var order = new TweenColorOrder(duration); order.B = (b / 255f);
            return ColorTo(graphic, order);
        }
        // RVA: 0x1694378
        public static TweenColor ColorToA(Graphic graphic, float duration, float a)
        {
            var order = new TweenColorOrder(duration); order.A = a;
            return ColorTo(graphic, order);
        }
        // RVA: 0x169443C
        public static TweenColor ColorToA(Graphic graphic, float duration, int a)
        {
            var order = new TweenColorOrder(duration); order.A = (a / 255f);
            return ColorTo(graphic, order);
        }
        // RVA: 0x1694450
        public static TweenColor ColorFrom(Graphic graphic, float duration, float r, float g, float b)
        {
            return ColorFrom(graphic, new TweenColorOrder(duration, r, g, b));
        }
        // RVA: 0x16945D0
        public static TweenColor ColorFrom(Graphic graphic, float duration, float r, float g, float b, float a)
        {
            return ColorFrom(graphic, new TweenColorOrder(duration, r, g, b, a));
        }
        // RVA: 0x1694760
        public static TweenColor ColorFrom(Graphic graphic, float duration, int r, int g, int b)
        {
            return ColorFrom(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f)));
        }
        // RVA: 0x1694784
        public static TweenColor ColorFrom(Graphic graphic, float duration, int r, int g, int b, int a)
        {
            return ColorFrom(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f), (a / 255f)));
        }
        // RVA: 0x16947B0
        public static TweenColor ColorFrom(Graphic graphic, float duration, Color from)
        {
            return ColorFrom(graphic, new TweenColorOrder(duration, from));
        }
        // RVA: 0x16947B4
        public static TweenColor ColorFrom(Graphic graphic, TweenColorOrder order)
        {
            var tween = new TweenColor();
            tween.Begin = order.GetFromValue();
            tween.Final = graphic.color;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x16948A0
        public static TweenColor ColorFromR(Graphic graphic, float duration, float r)
        {
            var order = new TweenColorOrder(duration); order.R = r;
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694964
        public static TweenColor ColorFromR(Graphic graphic, float duration, int r)
        {
            var order = new TweenColorOrder(duration); order.R = (r / 255f);
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694978
        public static TweenColor ColorFromG(Graphic graphic, float duration, float g)
        {
            var order = new TweenColorOrder(duration); order.G = g;
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694A3C
        public static TweenColor ColorFromG(Graphic graphic, float duration, int g)
        {
            var order = new TweenColorOrder(duration); order.G = (g / 255f);
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694A50
        public static TweenColor ColorFromB(Graphic graphic, float duration, float b)
        {
            var order = new TweenColorOrder(duration); order.B = b;
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694B14
        public static TweenColor ColorFromB(Graphic graphic, float duration, int b)
        {
            var order = new TweenColorOrder(duration); order.B = (b / 255f);
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694B28
        public static TweenColor ColorFromA(Graphic graphic, float duration, float a)
        {
            var order = new TweenColorOrder(duration); order.A = a;
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694BEC
        public static TweenColor ColorFromA(Graphic graphic, float duration, int a)
        {
            var order = new TweenColorOrder(duration); order.A = (a / 255f);
            return ColorFrom(graphic, order);
        }
        // RVA: 0x1694C00
        public static TweenColor ColorBy(Graphic graphic, float duration, float r, float g, float b)
        {
            return ColorBy(graphic, new TweenColorOrder(duration, r, g, b));
        }
        // RVA: 0x1694DA8
        public static TweenColor ColorBy(Graphic graphic, float duration, float r, float g, float b, float a)
        {
            return ColorBy(graphic, new TweenColorOrder(duration, r, g, b, a));
        }
        // RVA: 0x1694F60
        public static TweenColor ColorBy(Graphic graphic, float duration, int r, int g, int b)
        {
            return ColorBy(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f)));
        }
        // RVA: 0x1694F84
        public static TweenColor ColorBy(Graphic graphic, float duration, int r, int g, int b, int a)
        {
            return ColorBy(graphic, new TweenColorOrder(duration, (r / 255f), (g / 255f), (b / 255f), (a / 255f)));
        }
        // RVA: 0x1694FB0
        public static TweenColor ColorBy(Graphic graphic, float duration, Color offset)
        {
            return ColorBy(graphic, new TweenColorOrder(duration, offset));
        }
        // RVA: 0x1694FB4
        public static TweenColor ColorBy(Graphic graphic, TweenColorOrder order)
        {
            var tween = new TweenColor();
            tween.Begin = graphic.color;
            tween.Final = order.GetByValue(graphic.color);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x16950B4
        public static TweenColor ColorByR(Graphic graphic, float duration, float r)
        {
            var order = new TweenColorOrder(duration); order.R = r;
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695178
        public static TweenColor ColorByR(Graphic graphic, float duration, int r)
        {
            var order = new TweenColorOrder(duration); order.R = (r / 255f);
            return ColorBy(graphic, order);
        }
        // RVA: 0x169518C
        public static TweenColor ColorByG(Graphic graphic, float duration, float g)
        {
            var order = new TweenColorOrder(duration); order.G = g;
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695250
        public static TweenColor ColorByG(Graphic graphic, float duration, int g)
        {
            var order = new TweenColorOrder(duration); order.G = (g / 255f);
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695264
        public static TweenColor ColorByB(Graphic graphic, float duration, float b)
        {
            var order = new TweenColorOrder(duration); order.B = b;
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695328
        public static TweenColor ColorByB(Graphic graphic, float duration, int b)
        {
            var order = new TweenColorOrder(duration); order.B = (b / 255f);
            return ColorBy(graphic, order);
        }
        // RVA: 0x169533C
        public static TweenColor ColorByA(Graphic graphic, float duration, float a)
        {
            var order = new TweenColorOrder(duration); order.A = a;
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695400
        public static TweenColor ColorByA(Graphic graphic, float duration, int a)
        {
            var order = new TweenColorOrder(duration); order.A = (a / 255f);
            return ColorBy(graphic, order);
        }
        // RVA: 0x1695414
        public static TweenSingle AlphaTo(Graphic graphic, float duration, float to)
        {
            return AlphaTo(graphic, new TweenAlphaOrder(duration, to));
        }
        // RVA: 0x1695560
        public static TweenSingle AlphaTo(CanvasGroup canvasGroup, float duration, float to)
        {
            return AlphaTo(canvasGroup, new TweenAlphaOrder(duration, to));
        }
        // RVA: 0x16956A0
        public static TweenSingle AlphaTo(Graphic graphic, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = graphic.color.a;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x169578C
        public static TweenSingle AlphaTo(CanvasGroup canvasGroup, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = canvasGroup.alpha;
            tween.Final = order.GetToValue();
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(canvasGroup));
            tween.Start();
            return tween;
        }
        // RVA: 0x169586C
        public static TweenSingle AlphaFrom(Graphic graphic, float duration, float from)
        {
            return AlphaFrom(graphic, new TweenAlphaOrder(duration, from));
        }
        // RVA: 0x16959B8
        public static TweenSingle AlphaFrom(CanvasGroup canvasGroup, float duration, float from)
        {
            return AlphaFrom(canvasGroup, new TweenAlphaOrder(duration, from));
        }
        // RVA: 0x1695AF8
        public static TweenSingle AlphaFrom(Graphic graphic, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = order.GetFromValue();
            tween.Final = graphic.color.a;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x1695BE4
        public static TweenSingle AlphaFrom(CanvasGroup canvasGroup, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = order.GetFromValue();
            tween.Final = canvasGroup.alpha;
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(canvasGroup));
            tween.Start();
            return tween;
        }
        // RVA: 0x1695CC4
        public static TweenSingle AlphaBy(Graphic graphic, float duration, float offset)
        {
            return AlphaBy(graphic, new TweenAlphaOrder(duration, offset));
        }
        // RVA: 0x1695E28
        public static TweenSingle AlphaBy(CanvasGroup canvasGroup, float duration, float offset)
        {
            return AlphaBy(canvasGroup, new TweenAlphaOrder(duration, offset));
        }
        // RVA: 0x1695F78
        public static TweenSingle AlphaBy(Graphic graphic, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = graphic.color.a;
            tween.Final = order.GetByValue(graphic.color.a);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(graphic));
            tween.Start();
            return tween;
        }
        // RVA: 0x169607C
        public static TweenSingle AlphaBy(CanvasGroup canvasGroup, TweenAlphaOrder order)
        {
            var tween = new TweenSingle();
            tween.Begin = canvasGroup.alpha;
            tween.Final = order.GetByValue(canvasGroup.alpha);
            order.SetProperties(tween);
            tween.OnUpdate(order.CreateOnUpdate(canvasGroup));
            tween.Start();
            return tween;
        }
        // RVA: 0x1696168
        public static AnimationCurve MirrorAnimationCurve(AnimationCurve anim)
        {
            if (anim == null) return null;
            var keys = anim.keys;
            for (int i = 0; i < keys.Length; i++) keys[i].value = 1f - keys[i].value;
            return new AnimationCurve(keys);
        }
    }
}
