namespace Showbiz_I_False
{
    // ОГРОМНЫЙ интерфейс. Нарушение ISP.
    public interface IArtist
    {
        void Sing();
        void Dance();
        void ActInMovie();
        void GiveInterview();
    }
}