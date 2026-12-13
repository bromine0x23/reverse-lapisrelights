namespace Jigbox.SceneTransition
{
    public interface IBackKeyNoticeTarget
    {
        int Priority { get; }
        bool Enable { get; }
        void OnEscape();
    }
}
