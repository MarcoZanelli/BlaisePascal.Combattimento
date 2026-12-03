namespace BlaisePascal.Combattimento.Domain
{
    public interface IAttacker
    {
        public bool canAttack { get; }

        public string Attack();

        public string GetActionDescription();
    }
}
