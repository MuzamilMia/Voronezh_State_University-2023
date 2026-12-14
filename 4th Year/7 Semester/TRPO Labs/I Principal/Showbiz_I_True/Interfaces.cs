namespace Showbiz_I_True
{
    // Разделенные интерфейсы. Теперь каждый отвечает за свое.
    public interface ISinger
    {
        void Sing();
    }

    public interface IDancer
    {
        void Dance();
    }

    public interface IActor
    {
        void ActInMovie();
    }

    public interface IInterviewable
    {
        void GiveInterview();
    }
}