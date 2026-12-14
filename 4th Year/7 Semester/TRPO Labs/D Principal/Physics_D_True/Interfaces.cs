namespace Physics_D_True
{
    // Абстракции для систем
    public interface ICoolingSystem
    {
        void CoolDown(double intensity);
    }

    public interface IParticleEmitter
    {
        void EmitParticles(int count);
    }
}