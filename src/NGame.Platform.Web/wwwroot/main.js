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

function readTag(bytes, offset) {
    return String.fromCharCode(
        bytes[offset],
        bytes[offset + 1],
        bytes[offset + 2],
        bytes[offset + 3]
    );
}

function decodeWav(bytes) {
    if (
        bytes.length < 12 ||
        readTag(bytes, 0) !== 'RIFF' ||
        readTag(bytes, 8) !== 'WAVE'
    ) {
        throw new Error('File is not a RIFF WAVE file.');
    }

    const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
    let format = null;
    let dataOffset = -1;
    let dataSize = 0;
    let offset = 12;

    while (offset + 8 <= bytes.length) {
        const chunkId = readTag(bytes, offset);
        const chunkSize = view.getUint32(offset + 4, true);
        const payloadOffset = offset + 8;

        if (payloadOffset + chunkSize > bytes.length) {
            throw new Error('WAV chunk extends past the end of the file.');
        }

        if (chunkId === 'fmt ') {
            if (chunkSize < 16) {
                throw new Error('WAV fmt chunk is shorter than 16 bytes.');
            }

            format = {
                audioFormat: view.getUint16(payloadOffset, true),
                channels: view.getUint16(payloadOffset + 2, true),
                sampleRate: view.getUint32(payloadOffset + 4, true),
                bitsPerSample: view.getUint16(payloadOffset + 14, true),
            };
        } else if (chunkId === 'data') {
            dataOffset = payloadOffset;
            dataSize = chunkSize;
            break;
        }

        const nextOffset = payloadOffset + chunkSize + (chunkSize & 1);
        if (nextOffset >= bytes.length) break;
        offset = nextOffset;
    }

    if (!format) throw new Error('WAV file has no fmt chunk.');
    if (dataOffset < 0) throw new Error('WAV file has no data chunk.');
    if (format.audioFormat !== 1) {
        throw new Error(`Only PCM WAV files are supported, found format ${format.audioFormat}.`);
    }
    if (format.channels !== 1 && format.channels !== 2) {
        throw new Error('Only mono and stereo WAV files are supported.');
    }
    if (format.bitsPerSample !== 8 && format.bitsPerSample !== 16) {
        throw new Error('Only 8-bit and 16-bit WAV files are supported.');
    }
    if (format.sampleRate <= 0) {
        throw new Error('WAV sample rate must be positive.');
    }
    if (dataSize === 0) {
        throw new Error('WAV file contains no audio data.');
    }

    const bytesPerSample = format.bitsPerSample / 8;
    const blockAlign = format.channels * bytesPerSample;
    if (dataSize % blockAlign !== 0) {
        throw new Error('WAV data chunk size is not aligned to whole samples.');
    }

    const frameCount = dataSize / blockAlign;
    const context = getAudioContext();
    const buffer = context.createBuffer(
        format.channels,
        frameCount,
        format.sampleRate
    );
    const channelData = [];
    for (let channel = 0; channel < format.channels; channel++) {
        channelData.push(buffer.getChannelData(channel));
    }

    let sampleOffset = dataOffset;
    for (let frame = 0; frame < frameCount; frame++) {
        for (let channel = 0; channel < format.channels; channel++) {
            if (format.bitsPerSample === 8) {
                channelData[channel][frame] = (bytes[sampleOffset++] - 128) / 128;
            } else {
                channelData[channel][frame] =
                    view.getInt16(sampleOffset, true) / 32768;
                sampleOffset += 2;
            }
        }
    }

    return buffer;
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
    createClip(base64Data) {
        const context = getAudioContext();
        const bytes = decodeBase64(base64Data);
        const buffer = decodeWav(bytes);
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
