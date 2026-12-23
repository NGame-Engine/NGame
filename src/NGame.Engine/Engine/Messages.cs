namespace NGame.Engine;



public static class Messages
{
	public const string Trimming =
		"Reflection registration is not compatible with trimming or native AOT. " +
		"Declare the types in a JsonSerializerContext and call the generated " +
		"UseAOTNGameTypesInThisAssembly instead.";
}
