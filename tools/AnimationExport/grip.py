# Puts the weapon in the hand across the palm in every clip of a Kenshi .skeleton: each key of the `Bip01 Prop2` track is set to the game's
# own grip, the first Prop2 key of its `combatstance` clip. The retargeted clips have no weapon, so Prop2 stayed at its bind pose, which lies
# along the forearm. Usage: python grip.py <library.skeleton> <game skeleton.skeleton> (the library file is rewritten in place).
import struct, sys

BONE, ANIMATION, BASE_INFO, TRACK, KEY = 0x2000, 0x4000, 0x4010, 0x4100, 0x4110
PROP, GRIP_CLIP = 'Bip01 Prop2', 'combatstance'


def chunks(b):
    """Yields (id, start, length, fields at) of each chunk, walking into animations; a bone chunk's length leaves out its name."""
    assert struct.unpack_from('<H', b, 0)[0] == 0x1000
    p = b.index(b'\n') + 1
    while p < len(b):
        cid, ln = struct.unpack_from('<HI', b, p)
        yield cid, p, ln, p + 6
        if cid == ANIMATION:
            p = b.index(b'\n', p + 6) + 1 + 4
        elif cid == TRACK:
            p += 6 + 2
        elif cid == BONE:
            p = b.index(b'\n', p + 6) + 1 + (ln - 6)
        else:
            p += ln


def read_string(b, at):
    return b[at:b.index(b'\n', at)].decode('latin1')


def prop_handle(b):
    for cid, _, _, at in chunks(b):
        if cid == BONE and read_string(b, at) == PROP:
            return struct.unpack_from('<H', b, b.index(b'\n', at) + 1)[0]
    raise SystemExit('no ' + PROP)


def keys(b, handle):
    """Yields (clip, key fields at) of every Prop2 key."""
    clip, track = None, None
    for cid, _, _, at in chunks(b):
        if cid == ANIMATION: clip = read_string(b, at)
        elif cid == TRACK: track = struct.unpack_from('<H', b, at)[0]
        elif cid == KEY and track == handle: yield clip, at


def grip(game):
    handle = prop_handle(game)
    at = next(at for clip, at in keys(game, handle) if clip == GRIP_CLIP)
    return game[at + 4:at + 4 + 28]


def main(library_path, game_path):
    library = bytearray(open(library_path, 'rb').read())
    pose = grip(open(game_path, 'rb').read())
    n = 0
    for _, at in list(keys(bytes(library), prop_handle(library))):
        library[at + 4:at + 4 + 28] = pose
        n += 1
    open(library_path, 'wb').write(library)
    print(library_path, n, 'Prop2 keys set to the', GRIP_CLIP, 'grip')


if __name__ == '__main__':
    main(*sys.argv[1:3])
