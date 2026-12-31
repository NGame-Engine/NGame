namespace NGame.Engine;



public interface IFactory<out TService> where TService : class
{
	TService Create();
}
