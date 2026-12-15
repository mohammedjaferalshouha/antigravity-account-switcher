# Antigravity Account Switcher

[![Windows](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest)
[![Release](https://img.shields.io/github/v/release/mohammedjaferalshouha/antigravity-account-switcher)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest)
[![Download Latest](https://img.shields.io/badge/Download-Latest%20Portable-059669?logo=github)](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

A small, open-source Windows utility for adding multiple Antigravity accounts
once and switching between them without repeated manual sign-out and sign-in.

> عربي؟ اقرأ [الدليل العربي](README.ar.md).

![Antigravity Account Switcher interface preview](interface-preview.svg)

## Highlights

- Arabic and English interface with automatic Windows-language detection.
- Supports both unified and legacy Antigravity credential sessions.
- Save the currently signed-in account without signing out, or add new accounts.
- One-click account switching after initial setup.
- Rename saved accounts and customize desktop shortcut names (Arabic and English supported).
- Shared local project and conversation files across profiles.
- Credentials remain protected by Windows for the current user and computer.
- Portable executable with optional local installation and desktop shortcuts.
- No telemetry, advertising, installer service, or background process.

## Download

Download the latest portable package directly from
[Latest Portable ZIP](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip)
or browse all files on
[Releases](https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest).

### PowerShell

```powershell
$url = "https://github.com/mohammedjaferalshouha/antigravity-account-switcher/releases/latest/download/AntigravityAccountSwitcher-Portable.zip"
$zip = Join-Path $env:TEMP "AntigravityAccountSwitcher.zip"
$folder = Join-Path $env:USERPROFILE "Downloads\AntigravityAccountSwitcher"
Invoke-WebRequest -Uri $url -OutFile $zip
Expand-Archive -LiteralPath $zip -DestinationPath $folder -Force
Start-Process (Join-Path $folder "AntigravityAccountSwitcher.exe")
```

## First use

1. Run the switcher and optionally install it locally.
2. Select **Save Current Account** to save the account currently signed in to Antigravity without signing out.
3. Select **Add New Account**, choose a short profile name, and complete sign-in inside Antigravity.
4. Return to the switcher after the correct email appears and select **OK**.
5. Select a saved profile and choose **Launch Selected Account**, or use its
   desktop shortcut. Use **Rename** at any time to change the saved account name
   or customize its desktop shortcut name.

Use the language button at the top of the window to switch between Arabic and
English. The preference is saved for the current Windows user.

## Privacy and safety

- The utility stores no plaintext credential export.
- Windows protects credentials for the current user and computer.
- Saved credentials do not travel with the executable or a flash drive.
- The utility does not delete local project or conversation files.
- Each user must add their own accounts once on each computer.

Review [SECURITY.md](SECURITY.md) before reporting a security concern.

## Build from source

```powershell
Set-ExecutionPolicy -Scope Process Bypass
.\build.ps1
```

The build script uses the Windows C# compiler included with the .NET Framework
and creates the executable in the `dist` directory.

## Verify a release

```powershell
Get-FileHash .\AntigravityAccountSwitcher-Portable.zip -Algorithm SHA256
```

## Contributing

Bug reports and focused pull requests are welcome. See
[CONTRIBUTING.md](CONTRIBUTING.md).

## Disclaimer

This is an independent community utility. It is not affiliated with, endorsed
by, or supported by Google.

## License

Released under the [MIT License](LICENSE).
