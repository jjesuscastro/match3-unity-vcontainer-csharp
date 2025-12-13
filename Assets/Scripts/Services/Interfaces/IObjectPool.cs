namespace Services.Interfaces {
    public interface IObjectPool<T> where T : class {
        T Get();
        void Fill();
        void Release(T gameObject);
        void Clear();
    }
}