# Gives a reference clip from a rig without a head joint (Meshy's reduced rig) a mixamorig:Head child of the neck, LENGTH metres on along the
# line from Spine2, without keys: the head turns with the neck. The Motion Lab needs a head. python head.py <clip.glb> [length]
import sys, numpy as np
from glbclip import load, save, rest_worlds


def main(path, length=0.12):
    j, b = load(path)
    names = [n.get('name') for n in j['nodes']]
    neck, chest = names.index('mixamorig:Neck'), names.index('mixamorig:Spine2')
    worlds = rest_worlds(j)
    up = worlds[neck][:3, 3] - worlds[chest][:3, 3]
    local = np.linalg.inv(worlds[neck][:3, :3]) @ (up / np.linalg.norm(up) * length)
    j['nodes'].append({'name': 'mixamorig:Head', 'translation': local.tolist()})
    head = len(j['nodes']) - 1
    j['nodes'][neck].setdefault('children', []).append(head)
    skin = j['skins'][0]
    skin['joints'].append(head)
    if 'inverseBindMatrices' in skin: add_bind(j, b, skin['inverseBindMatrices'], worlds[neck], local)
    save(path, j, b)


def add_bind(j, b, accessor, neck_world, local):
    """Copies the inverse bind matrices to the end of the buffer with the head's appended."""
    a = j['accessors'][accessor]
    bv = j['bufferViews'][a['bufferView']]
    off = bv.get('byteOffset', 0) + a.get('byteOffset', 0)
    old = bytes(b[off:off + a['count'] * 64])
    head = neck_world.copy()
    head[:3, 3] = neck_world[:3, :3] @ local + neck_world[:3, 3]
    new = np.linalg.inv(head).T.astype('<f4').tobytes()
    while len(b) % 4: b += b'\0'
    j['bufferViews'].append({'buffer': 0, 'byteOffset': len(b), 'byteLength': len(old) + len(new)})
    b += old + new
    a['bufferView'] = len(j['bufferViews']) - 1
    a['byteOffset'] = 0
    a['count'] += 1


if __name__ == '__main__':
    main(sys.argv[1], *(float(x) for x in sys.argv[2:3]))
