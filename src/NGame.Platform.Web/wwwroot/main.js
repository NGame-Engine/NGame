// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

import { dotnet } from './_framework/dotnet.js'

const { setModuleImports, getAssemblyExports, getConfig, runMain } = await dotnet
    .withApplicationArguments("start")
    .create();

let audioContext = null;
const audioClips = new Map();
const audioVoices = new Map();
let nextAudioClipId = 1;
let nextAudioVoiceId = 1;
const audioListener = {
    position: [0, 0, 0],
    forward: [0, 0, -1],
    up: [0, 1, 0],
};

function getAudioContext() {
    if (!audioContext) {
        audioContext = new AudioContext();
        applyAudioListener();
    }

    if (audioContext.state === 'suspended') {
        audioContext.resume().catch(() => {});
    }

    return audioContext;
}

function applyAudioListener() {
    if (!audioContext) return;

    const listener = audioContext.listener;
    const [px, py, pz] = audioListener.position;
    const [fx, fy, fz] = audioListener.forward;
    const [ux, uy, uz] = audioListener.up;

    if (listener.positionX) {
        listener.positionX.value = px;
        listener.positionY.value = py;
        listener.positionZ.value = pz;
        listener.forwardX.value = fx;
        listener.forwardY.value = fy;
        listener.forwardZ.value = fz;
        listener.upX.value = ux;
        listener.upY.value = uy;
        listener.upZ.value = uz;
    } else {
        listener.setPosition(px, py, pz);
        listener.setOrientation(fx, fy, fz, ux, uy, uz);
    }
}

function setPannerPosition(panner, x, y, z) {
    if (panner.positionX) {
        panner.positionX.value = x;
        panner.positionY.value = y;
        panner.positionZ.value = z;
    } else {
        panner.setPosition(x, y, z);
    }
}

function decodeBase64(base64) {
    const binary = atob(base64);
    const bytes = new Uint8Array(binary.length);
    for (let i = 0; i < binary.length; i++) {
        bytes[i] = binary.charCodeAt(i);
    }
    return bytes;
}

function getAudioVoice(voiceId) {
    const voice = audioVoices.get(voiceId);
    if (!voice) throw new Error(`Audio voice ${voiceId} does not exist.`);
    return voice;
}

function connectVoiceGraph(voice) {
    voice.gain.disconnect();
    voice.panner.disconnect();

    if (voice.positional) {
        voice.gain.connect(voice.panner);
        voice.panner.connect(audioContext.destination);
        setPannerPosition(voice.panner, ...voice.position);
    } else {
        voice.gain.connect(audioContext.destination);
    }
}

function stopVoiceSource(voice) {
    if (voice.source) {
        const source = voice.source;
        voice.source = null;
        voice.playing = false;
        source.onended = null;
        try {
            source.stop();
        } catch {
        }
        source.disconnect();
    }
    voice.playing = false;
}

const audio = {
    createClip(base64Pcm, channels, sampleRate) {
        const context = getAudioContext();
        if (channels !== 1 && channels !== 2) {
            throw new Error('Only mono and stereo audio is supported.');
        }

        const bytes = decodeBase64(base64Pcm);
        const bytesPerFrame = channels * 2;
        if (bytes.length === 0 || bytes.length % bytesPerFrame !== 0) {
            throw new Error('PCM data is not aligned to whole frames.');
        }

        const frameCount = bytes.length / bytesPerFrame;
        const buffer = context.createBuffer(channels, frameCount, sampleRate);
        const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);

        for (let channel = 0; channel < channels; channel++) {
            const channelData = buffer.getChannelData(channel);
            let offset = channel * 2;
            for (let frame = 0; frame < frameCount; frame++) {
                channelData[frame] = view.getInt16(offset, true) / 32768;
                offset += bytesPerFrame;
            }
        }

        const clipId = nextAudioClipId++;
        audioClips.set(clipId, buffer);
        return clipId;
    },

    deleteClip(clipId) {
        audioClips.delete(clipId);
    },

    createVoice(clipId, loop, positional, volume) {
        const context = getAudioContext();
        if (!audioClips.has(clipId)) {
            throw new Error(`Audio clip ${clipId} does not exist.`);
        }

        const gain = context.createGain();
        gain.gain.value = volume;

        const panner = context.createPanner();
        panner.panningModel = 'equalpower';
        panner.distanceModel = 'inverse';
        panner.refDistance = 1;
        panner.maxDistance = 10000;
        panner.rolloffFactor = 1;

        const voice = {
            clipId,
            loop,
            positional,
            volume,
            gain,
            panner,
            source: null,
            playing: false,
            position: [0, 0, 0],
        };
        connectVoiceGraph(voice);

        const voiceId = nextAudioVoiceId++;
        audioVoices.set(voiceId, voice);
        return voiceId;
    },

    deleteVoice(voiceId) {
        const voice = getAudioVoice(voiceId);
        stopVoiceSource(voice);
        voice.gain.disconnect();
        voice.panner.disconnect();
        audioVoices.delete(voiceId);
    },

    playVoice(voiceId) {
        const voice = getAudioVoice(voiceId);
        const context = getAudioContext();
        const clip = audioClips.get(voice.clipId);
        if (!clip) throw new Error(`Audio clip ${voice.clipId} does not exist.`);

        stopVoiceSource(voice);

        const source = context.createBufferSource();
        source.buffer = clip;
        source.loop = voice.loop;
        source.connect(voice.gain);
        source.onended = () => {
            if (voice.source === source) {
                voice.source = null;
                voice.playing = false;
            }
        };

        voice.source = source;
        voice.playing = true;
        source.start();
    },

    stopVoice(voiceId) {
        stopVoiceSource(getAudioVoice(voiceId));
    },

    isVoicePlaying(voiceId) {
        const voice = audioVoices.get(voiceId);
        return voice ? voice.playing : false;
    },

    setVoiceLooping(voiceId, loop) {
        const voice = getAudioVoice(voiceId);
        voice.loop = loop;
        if (voice.source) {
            voice.source.loop = loop;
        }
    },

    setVoiceVolume(voiceId, volume) {
        const voice = getAudioVoice(voiceId);
        voice.volume = volume;
        if (audioContext) {
            voice.gain.gain.setTargetAtTime(volume, audioContext.currentTime, 0.01);
        } else {
            voice.gain.gain.value = volume;
        }
    },

    setVoicePositional(voiceId, positional) {
        const voice = getAudioVoice(voiceId);
        voice.positional = positional;
        connectVoiceGraph(voice);
    },

    setVoicePosition(voiceId, x, y, z) {
        const voice = getAudioVoice(voiceId);
        voice.position = [x, y, z];
        if (voice.positional) {
            setPannerPosition(voice.panner, x, y, z);
        }
    },

    setListener(px, py, pz, fx, fy, fz, ux, uy, uz) {
        audioListener.position = [px, py, pz];
        audioListener.forward = [fx, fy, fz];
        audioListener.up = [ux, uy, uz];
        applyAudioListener();
    },

    dispose() {
        for (const voice of audioVoices.values()) {
            stopVoiceSource(voice);
            voice.gain.disconnect();
            voice.panner.disconnect();
        }
        audioVoices.clear();
        audioClips.clear();

        if (audioContext) {
            const context = audioContext;
            audioContext = null;
            context.close().catch(() => {});
        }
    },
};

if (typeof window !== 'undefined') {
    const resumeAudio = () => {
        if (audioContext && audioContext.state === 'suspended') {
            audioContext.resume().catch(() => {});
        }
    };
    window.addEventListener('pointerdown', resumeAudio);
    window.addEventListener('keydown', resumeAudio);
}

setModuleImports('main.js', {
    dom: {
        setInnerText: (selector, time) => document.querySelector(selector).innerText = time
    },
    audio,
});

const config = getConfig();
const exports = await getAssemblyExports(config.mainAssemblyName);

document.getElementById('reset').addEventListener('click', e => {
    exports.StopwatchSample.Reset();
    e.preventDefault();
});

const pauseButton = document.getElementById('pause');
pauseButton.addEventListener('click', e => {
    const isRunning = exports.StopwatchSample.Toggle();
    pauseButton.innerText = isRunning ? 'Pause' : 'Start';
    e.preventDefault();
});


// ======================================
if (!exports.Renderer.Start()) throw new Error("WebGL2 init failed");

function loop(t) {
    exports.Renderer.Frame(t);
    requestAnimationFrame(loop);
}
requestAnimationFrame(loop);
// ======================================


// run the C# Main() method and keep the runtime process running and executing further API calls
await runMain();
