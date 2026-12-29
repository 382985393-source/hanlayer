"""Review a fixed set of public files. Optionally create a source-only ZIP."""
import argparse
import hashlib
from pathlib import Path
import re
import zipfile

VERSION = "1.0.1"
PROJECT = "hanlayer"
ROOT = Path(__file__).resolve().parents[1]
FILES = (
    ".gitattributes", ".github/PULL_REQUEST_TEMPLATE.md", ".gitignore",
    "AGENTS.md", "Build.ps1", "CHANGELOG.md", "LICENSE", "NOTICE.md", "README.md", "README.en.md",
    "docs/compatibility.md", "docs/lexicon.md",
    "SECURITY.md", "docs/release.md", "src/Icon.cs", "src/Labels.cs",
    "src/Launcher.cs", "src/Program.cs", "src/Render.cs", "src/zh.txt",
    "tests/HomeTest.cs", "tests/LauncherCheck.cs", "tools/check_release.py",
)
PRIVATE = {
    "drive or profile": r"(?i)(?<!\w)[a-z]:[\\/]|/(?:Users|home)/[^ /]+/",
    "email": r"(?i)[\w.+-]+@[\w-]+(?:\.[\w-]+)+",
    "network address": r"(?<![\d.])(?:\d{1,3}\.){3}\d{1,3}(?![\d.])",
    "web address": r"(?i)https?://|git[@]",
    "private key": r"-----BEGIN [A-Z ]*PRIVATE KEY-----",
    "token": r"(?:gh[pousr]_|github_pat_|sk-)[a-zA-Z0-9_-]{12,}",
    "credential": r"(?i)(?:password|api[_-]?key|access[_-]?token|secret)\s*[:=]\s*['\"][^'\"]{5,}",
}
REVIEW = r"""(?ix)
    \b(?:System\.Net|WebClient|HttpClient|TcpClient|Socket|Process\.Start|ProcessStartInfo|
    SendKeys|SendInput|SetWindowsHookEx|WriteProcessMemory|CreateRemoteThread|ReadProcessMemory|
    GetAsyncKeyState|Clipboard|CopyFromScreen|BitBlt|TextPattern|ValuePattern|RegistryKey|
    Invoke-Expression|Invoke-WebRequest|Invoke-RestMethod|Start-Process|DownloadString|
    DownloadFile|FromBase64String|Add-MpPreference|EncodedCommand)\b
"""


def require(ok, message):
    if not ok:
        raise SystemExit("Review required - " + message)


def check(name, data):
    s = data.decode("utf-8")
    require(s.strip() and "\0" not in s and "\r" not in s, name + " text format")
    # The assembly version is a four-component number, not a network address.
    if name == "src/Program.cs":
        line = '[assembly:AssemblyVersion("' + VERSION + '.0")]'
        require(line in s, "assembly version")
        s = s.replace(line, "")
    for key, pattern in PRIVATE.items():
        require(not re.search(pattern, s), name + " " + key)
    if name.endswith((".cs", ".ps1")):
        require(not re.search(REVIEW, s), name + " sensitive API")
        for dll in re.findall(r'DllImport\("([^"]+)"', s):
            require(dll in {"user32.dll", "gdi32.dll", "dwmapi.dll"}, name + " native library")
    return s


def inputs():
    content = {}
    for name in FILES:
        path = ROOT / name
        require(path.is_file() and path.resolve() == path and path.stat().st_nlink == 1,
                name + " missing or linked")
        content[name] = path.read_bytes()
        check(name, content[name])
    info = content["docs/release.md"].decode()
    for word in (PROJECT, "v" + VERSION, "SEO", "安全", "隐私", "Topics"):
        require(word in info, "release entry " + word)
    row = next((line for line in info.splitlines() if line.startswith("| Topics |")), "")
    topics = [t.strip() for t in row.split("|")[2].split(",")] if row else []
    require(0 < len(topics) <= 20 and len(set(topics)) == len(topics) and
            all(re.fullmatch("[a-z0-9][a-z0-9-]{0,49}", t) for t in topics), "topics")
    terms = {}
    for row in content["src/zh.txt"].decode().splitlines():
        if not row or row.startswith("#"):
            continue
        fields = row.split("|")
        require(len(fields) == 3 and all(s == s.strip() and s for s in fields), "term fields")
        style, key, value = fields
        require(style in {"nav","head","action","title","body","value","chip","section","option"},
                "term style")
        require(key not in terms and re.fullmatch(r"[\x20-\x7e]+\u2026?", key) and len(key) <= 64 and len(value) <= 24,
                "term length or duplicate")
        require(not re.search(r"[\u0000-\u001f\u200b-\u200f\u202a-\u202e\u2066-\u2069]", row),
                "hidden text in term")
        terms[key] = value
    require(len(terms) > 0 and list(terms) == sorted(terms), "term order")
    require("Terms.Count!=" + str(len(terms)) in content["tests/HomeTest.cs"].decode(), "term test")
    for name in ("README.md", "README.en.md", "CHANGELOG.md"):
        s = content[name].decode()
        for term in ("GitHub Copilot", "Windows", "Simplified Chinese", str(len(terms)), "1.8.0"):
            require(term in s, name + " " + term)
        if name != "README.en.md":
            require("简体中文" in s, name + " Chinese description")
    for name in FILES:
        if name.endswith(".md"):
            for dest in re.findall(r"\]\(([^)]+)\)", content[name].decode()):
                if dest.startswith("#"):
                    continue
                link = (ROOT / Path(name).parent / dest.split("#",1)[0]).resolve()
                require(link.is_relative_to(ROOT) and link.relative_to(ROOT).as_posix() in FILES, "broken link " + name)
    require("HanLayer" in content["LICENSE"].decode(), "license holder")
    require("v" + VERSION in content["CHANGELOG.md"].decode(), "changelog version")
    return content


def package(target, content):
    require(not target.resolve().is_relative_to(ROOT) and target.suffix.lower() == ".zip",
            "choose a new .zip path outside this directory")
    prefix = PROJECT + "-" + VERSION + "/"
    with zipfile.ZipFile(target, "x") as z:
        for name, data in sorted(content.items()):
            entry = zipfile.ZipInfo(prefix + name, (1980, 1, 1, 0, 0, 0))
            entry.create_system = 3
            entry.external_attr = 0o100644 << 16
            z.writestr(entry, data, compress_type=zipfile.ZIP_DEFLATED, compresslevel=9)
    with zipfile.ZipFile(target) as z:
        require(not z.comment and not z.testzip(), "archive checksum")
        require(z.namelist() == [prefix + n for n in sorted(content)], "archive names")
        for name, data in content.items():
            item = z.getinfo(prefix + name)
            require(not item.extra and not item.comment and z.read(item) == data, "file " + name)
    print("SHA-256", hashlib.sha256(target.read_bytes()).hexdigest())


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path, nargs="?")
    args = parser.parse_args()
    files = inputs()
    print("PASS", len(files), "allowlisted text files. Manual review still required.")
    if args.archive:
        package(args.archive, files)
