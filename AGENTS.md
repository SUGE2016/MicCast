# MicCast

Keep the app a small, draggable, borderless microphone widget. One click starts or stops; the context menu exits. Do not add a main window, web UI, or bundled drivers.

Route the built-in microphone directly to the current Windows multimedia render endpoint. Do not require VB-CABLE or change default devices while starting/stopping a route. Keep legacy recovery support for older versions, retaining the recovery journal until restoration verifies successfully.

Build: `powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1`.
Logic tests: `powershell -NoProfile -ExecutionPolicy Bypass -File .\test.ps1`.
Hardware tests: `powershell -NoProfile -ExecutionPolicy Bypass -File .\test.ps1 -Hardware`.

Hardware tests temporarily activate the microphone and verify that default playback remains unchanged. Run them only when explicitly authorized for the current test session. Classroom dongle tests require the device to be present.

Public repository: SUGE2016/MicCast. License: MIT. Public author: 新BUG主理人. The owner authorized GitHub publication with downloadable EXE releases. Preserve this metadata. Version tags publish through CI; ordinary main pushes only build and test. Do not bundle third-party drivers. Keep local device IDs and generated logs out of version control.
