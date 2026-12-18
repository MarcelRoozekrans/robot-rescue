"""Writes the three placeholder sounds to game/assets/sounds: push, door and rescue.

Plain synthesized tones, each well under one second, so the game has something to play until the
real sounds replace them. Run from the repository root: python scripts/make-placeholder-sounds.py
"""
import math
import random
import struct
import wave
from pathlib import Path

RATE = 22050
OUT = Path("game/assets/sounds")


def write(name, samples):
    OUT.mkdir(parents=True, exist_ok=True)
    with wave.open(str(OUT / f"{name}.wav"), "wb") as f:
        f.setnchannels(1)
        f.setsampwidth(2)
        f.setframerate(RATE)
        f.writeframes(b"".join(struct.pack("<h", int(max(-1, min(1, s)) * 32000)) for s in samples))


def envelope(i, n, attack=0.01):
    a = int(RATE * attack)
    rise = min(1.0, i / a) if a else 1.0
    return rise * (1 - i / n) ** 2


def push():
    # A short low thud with a little scrape: a crate sliding one square.
    rng = random.Random(1)
    n = int(RATE * 0.22)
    return [0.7 * envelope(i, n) * (math.sin(2 * math.pi * (110 - 40 * i / n) * i / RATE) + 0.25 * rng.uniform(-1, 1)) for i in range(n)]


def door():
    # A rising slide: a door sliding open.
    n = int(RATE * 0.4)
    phase = 0.0
    out = []
    for i in range(n):
        phase += 2 * math.pi * (260 + 420 * i / n) / RATE
        out.append(0.5 * envelope(i, n, 0.02) * (math.sin(phase) + 0.3 * math.sin(2 * phase)))
    return out


def rescue():
    # Three rising notes, C E G: a happy chime.
    out = []
    for freq in (523.25, 659.25, 783.99):
        n = int(RATE * 0.18)
        out += [0.5 * envelope(i, n) * (math.sin(2 * math.pi * freq * i / RATE) + 0.2 * math.sin(4 * math.pi * freq * i / RATE)) for i in range(n)]
    return out


if __name__ == "__main__":
    write("push", push())
    write("door", door())
    write("rescue", rescue())
