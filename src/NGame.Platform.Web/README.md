# NGame Web Platform

WebAssembly/WebGL2 platform support for NGame, including audio and rendering.

Add the platform to a WebAssembly host with `AddNGameWebPlatform()` and
`UseNGameWebPlatform()`. The host page must expose a canvas and drive
`WebRenderHost.Render` from a `requestAnimationFrame` loop.
