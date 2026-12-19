[简体中文](README.md) | **English** | [繁體中文](README-ZH_TW.md)

<div align="center">

<img src="PCL.Launcher/Assets/Images/icon.svg" alt="Logo" width="80" height="80">

# PCL Community Edition

[Upstream repo](https://github.com/PCL-Community/PCL-CE)

</div>

This repository is a fork of PCL CE.

PCL CE is a community edition developed as a secondary project based on PCL’s open-source code. It includes features and improvements that have not yet been implemented in the main branch.

The version numbers of the community edition do not strictly correspond to those of the main branch, so please do not report community edition issues to the official repository.

Everyone is welcome to try it out!

## 💻 Supported Platforms

### Windows

| Version | Architecture | Support | Requirements |
|---|---|---|---|
| Windows 11 24H2 (E) / 25H2 or later | x64、ARM64 | ✅ Fully supported | [.NET 10 Runtime](https://get.dot.net/10) |
| Windows 10 21H2 / 22H2 | x64、ARM64 | ✅ Fully supported | [.NET 10 Runtime](https://get.dot.net/10) |
| Windows Server 2022 (20348) or later | x64、ARM64 | ✅ Fully supported | [.NET 10 Runtime](https://get.dot.net/10) |
| Windows 10 1607 (E) / 1809 (E) | x64 | ⚠️ Limited Support | [.NET 10 Runtime](https://get.dot.net/10) |
| Other Windows 11 / 10 / Windows Server、Windows 8.x、7 or earlier | / | ❌ Not supported | / |

<small>`(E)` means Enterprise LTSC / ESU / Server editions.</small>

<small>Windows Insider Preview versions with official support are usually fully supported as well, but sometimes a few features may not work properly. Please try to submit an Issue if you encounter any problems.</small>

### Linux

| Distribution | Architecture | Support | Requirements |
|---|---|---|---|
| Common glibc desktop distributions<br>(Ubuntu 22.04 or later, Fedora 43 or later, Arch Linux, etc.) | x64 | ✅ Supported | [.NET 10 Runtime](https://get.dot.net/10), X11, Wayland experimental |
| Same as above | ARM64 | ✅ Supported | [.NET 10 Runtime](https://get.dot.net/10), X11 |
| Other glibc desktop distributions | x64, ARM64 | ⚠️ Limited Support | Requires glibc 2.27 or later and a working X11 desktop |
| Alpine and other musl distributions | x64, ARM64 | ❌ Not supported | Current artifacts have not been tested on musl |

<small>X11 is used by default. Set `PCL_USE_WAYLAND=1` to try native Wayland. If initialization fails, it falls back to X11 automatically. Wayland also requires `libwayland-client` and `libxkbcommon`.</small>

### macOS

| Version | Architecture | Support | Requirements |
|---|---|---|---|
| macOS 15 Sequoia or later | Apple Silicon (ARM64), Intel (x64) | ✅ Supported | [.NET 10 Runtime](https://get.dot.net/10) |
| macOS 12 Monterey ~ 14 Sonoma | Apple Silicon (ARM64), Intel (x64) | ⚠️ Limited support | [.NET 10 Runtime](https://get.dot.net/10) |
| macOS 11 Big Sur or earlier | / | ❌ Not supported | / |

<small>The latest macOS Beta version is usually fully supported as well, but sometimes a few features may not work properly. Please try to submit an Issue if you encounter any problems.</small>

**✅ Fully supported**: We will provide as much support as possible. Please make sure you are using the latest version.

**⚠️ Limited support**: These platforms usually work, but we cannot guarantee that every feature will work correctly. The community will help when possible. You may have to upgrade to a fully supported platform before getting further support.

**❌ Not supported**: These platforms generally cannot run PCL CE, and may not even start. Please upgrade your system before using PCL CE.

**Note**:
- The community only supports the latest version of the launcher.
- Some issues depend on the system environment. For example, if system components are incomplete, you may still need to upgrade your system to get further support.
- We recommend a newer OS for a better experience.
- You can still try running PCL CE on unsupported systems, but you may run into more problems.

## 🔒 License

- `PCL.Launcher/` and `PCL.Launcher.Core/` use [Custom License](https://github.com/PCL-Community/PCL-CE/blob/dev/PCL.Launcher.Core/LICENCE)
- `All other directories` use [Apache License 2.0](https://github.com/PCL-Community/PCL-CE/blob/dev/LICENSE)
