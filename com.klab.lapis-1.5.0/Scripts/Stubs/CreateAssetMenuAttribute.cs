// 仅供编译验证：Android Player 元数据裁掉了编辑器属性的访问器。
namespace UnityEngine
{
    public sealed class CreateAssetMenuAttribute : System.Attribute
    {
        public string fileName { get; set; }
        public string menuName { get; set; }
    }
}
