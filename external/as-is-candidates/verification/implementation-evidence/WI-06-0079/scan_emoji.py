import re, subprocess, sys
src = open('src/verification/src/IP.Verification.Application/EmojiTextPolicy.Generated.cs', encoding='utf-8').read()
ranges = [(int(a, 16), int(b, 16)) for a, b in re.findall(r'\(0x([0-9A-F]+), 0x([0-9A-F]+)\)', src)]
def emoji(cp): return cp in (0xFE0F, 0x20E3) or 0xE0020 <= cp <= 0xE007F or any(s <= cp <= e for s, e in ranges)
# Tracked and untracked (not ignored) files: a new file is checked before it is staged.
files = subprocess.run(['git', 'ls-files', '--cached', '--others', '--exclude-standard', '--', *sys.argv[1:]],
                       capture_output=True, text=True).stdout.split()
hits = 0
for f in files:
    try: text = open(f, encoding='utf-8').read()
    except (UnicodeDecodeError, IsADirectoryError, FileNotFoundError): continue
    for n, line in enumerate(text.splitlines(), 1):
        found = [c for c in line if emoji(ord(c))]
        if found:
            hits += 1; print(f'{f}:{n}: {" ".join("U+%04X" % ord(c) for c in found)}')
print('hits', hits)
