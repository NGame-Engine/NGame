using System.Runtime.InteropServices.JavaScript;

namespace NGame.Platform.Web.Audio;



internal static partial class WebAudioInterop
{
	[JSImport("audio.createClip", "main.js")]
	internal static partial int CreateClip(
		string base64Pcm,
		int channels,
		int sampleRate
	);


	[JSImport("audio.deleteClip", "main.js")]
	internal static partial void DeleteClip(int clipId);


	[JSImport("audio.createVoice", "main.js")]
	internal static partial int CreateVoice(
		int clipId,
		bool loop,
		bool positional,
		double volume
	);


	[JSImport("audio.deleteVoice", "main.js")]
	internal static partial void DeleteVoice(int voiceId);


	[JSImport("audio.playVoice", "main.js")]
	internal static partial void PlayVoice(int voiceId);


	[JSImport("audio.stopVoice", "main.js")]
	internal static partial void StopVoice(int voiceId);


	[JSImport("audio.isVoicePlaying", "main.js")]
	internal static partial bool IsVoicePlaying(int voiceId);


	[JSImport("audio.setVoiceLooping", "main.js")]
	internal static partial void SetVoiceLooping(int voiceId, bool loop);


	[JSImport("audio.setVoiceVolume", "main.js")]
	internal static partial void SetVoiceVolume(int voiceId, double volume);


	[JSImport("audio.setVoicePositional", "main.js")]
	internal static partial void SetVoicePositional(int voiceId, bool positional);


	[JSImport("audio.setVoicePosition", "main.js")]
	internal static partial void SetVoicePosition(
		int voiceId,
		double x,
		double y,
		double z
	);


	[JSImport("audio.setListener", "main.js")]
	internal static partial void SetListener(
		double positionX,
		double positionY,
		double positionZ,
		double forwardX,
		double forwardY,
		double forwardZ,
		double upX,
		double upY,
		double upZ
	);


	[JSImport("audio.dispose", "main.js")]
	internal static partial void Dispose();
}
