using NGame.Engine;

namespace NGame.Scripts;



public interface IScriptSystem<in TScript>
	: ISystem<TScript>
	where TScript : Script;
