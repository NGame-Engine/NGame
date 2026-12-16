namespace NGame.Engine;



[Component(Discriminator = "NGame.Engine.AudioSource")]
public struct AudioSource()
{
	public AudioClip? AudioClip { get; set; }
	public float Volume { get; set; } = 1.0f;
	public bool Loop { get; set; }
	public bool PlayOnEnable { get; set; }
}
