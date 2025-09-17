public interface ISystem
{
    void Construct(IGameMode gameMode);
    void BeginPlay(IGameMode gameMode);
    void Destruction(IGameMode gameMode);
}