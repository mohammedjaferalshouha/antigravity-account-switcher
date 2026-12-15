# Changelog

## 1.2.0 - 2026-12-15

- Added support for Antigravity unified session credentials (`gemini:antigravity-unified` and `%USERPROFILE%\.gemini\antigravity-unified-session`) alongside legacy credentials (`gemini:antigravity`).
- Ensured Antigravity's `language_server.exe` process is terminated before modifying credentials, including when `runInBackground` is enabled.
- Cleared `%APPDATA%\Antigravity\credential-user-scope` on account add/switch and restored full session state on cancel or error.
- Added **Save Current Account** to store the active signed-in account without signing out.
- Added **Rename** to rename a saved account, customize its desktop shortcut name (supporting Arabic, English, and spaces), or both.
- Displayed custom shortcut names directly in the Saved Accounts list while keeping internal account names unchanged.
- Renamed desktop shortcuts in place (`MoveFileExW`) and triggered immediate Windows Explorer refresh (`SHChangeNotify`) to avoid duplicate or stale icons.

## 1.1.1 - 2026-07-27

- Added a complete Arabic and English interface.
- Added automatic Windows-language detection and a saved language preference.
- Fixed mixed-language text in dynamic status messages.
- Added bilingual documentation and portable release packaging.
