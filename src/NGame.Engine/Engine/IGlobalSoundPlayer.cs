namespace NGame.Engine;



public interface IGlobalSoundPlayer
{
	int AudioSourceLimit { get; set; }
	void Play(AudioClip audioClip);
}
