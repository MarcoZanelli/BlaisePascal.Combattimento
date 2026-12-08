namespace BlaisePascal.Combattimento.Domain
{
    public interface IAttacker
    {
        bool CanAttack { get; }
        int Attack();
        string GetActionDescription();
    }
}