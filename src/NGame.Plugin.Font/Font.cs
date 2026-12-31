using NGame.Engine;

namespace NGame.Plugin.Font;



[Asset(Discriminator = FontDiscriminators.Font, DataExtensions = [".otf", ".ttf"])]
public class Font : Asset;
