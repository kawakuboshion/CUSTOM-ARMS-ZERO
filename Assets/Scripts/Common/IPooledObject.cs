namespace Common
{
    public interface IPooledObject
    {
        /// <summary>
        /// プールに戻す処理
        /// </summary>
        void ReturnToPool();
    }
}
