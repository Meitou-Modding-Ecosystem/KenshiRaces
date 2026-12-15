# Shared reading and writing of a one-clip reference .glb for loop.py and head.py.
import json, struct, numpy as np

COUNTS = {'SCALAR': 1, 'VEC3': 3, 'VEC4': 4, 'MAT4': 16}


def load(path):
    """(json, bytearray of the binary chunk) of a .glb."""
    b = open(path, 'rb').read()
    jl = struct.unpack('<I', b[12:16])[0]
    j = json.loads(b[20:20 + jl])
    o = 20 + jl
    bl = struct.unpack('<I', b[o:o + 4])[0]
    return j, bytearray(b[o + 8:o + 8 + bl])


def read(j, b, i):
    """A float accessor's values, one row per element."""
    a = j['accessors'][i]
    bv = j['bufferViews'][a['bufferView']]
    n = COUNTS[a['type']]
    off = bv.get('byteOffset', 0) + a.get('byteOffset', 0)
    return np.frombuffer(bytes(b[off:off + a['count'] * n * 4]), dtype='<f4').reshape(a['count'], n).copy()


def write_over(j, b, i, values):
    """Writes values (no more than it held) over a float accessor, setting its count, min and max."""
    a = j['accessors'][i]
    bv = j['bufferViews'][a['bufferView']]
    off = bv.get('byteOffset', 0) + a.get('byteOffset', 0)
    data = values.astype('<f4').tobytes()
    b[off:off + len(data)] = data
    a['count'] = len(values)
    if 'min' in a:
        a['min'] = values.min(0).tolist()
        a['max'] = values.max(0).tolist()


def save(path, j, b):
    while len(b) % 4: b += b'\0'
    j['buffers'][0]['byteLength'] = len(b)
    s = json.dumps(j).encode()
    s += b' ' * ((4 - len(s) % 4) % 4)
    body = struct.pack('<II', len(s), 0x4E4F534A) + s + struct.pack('<II', len(b), 0x004E4942) + bytes(b)
    open(path, 'wb').write(struct.pack('<III', 0x46546C67, 2, 12 + len(body)) + body)


def quat_matrix(q):
    x, y, z, w = q
    return np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)],
                     [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)],
                     [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]])


def rest_worlds(j):
    """Each node's world matrix in the rest pose (the nodes' own transforms)."""
    nodes = j['nodes']
    parent = {c: i for i, n in enumerate(nodes) for c in n.get('children', [])}
    worlds = {}

    def world(i):
        if i in worlds: return worlds[i]
        n = nodes[i]
        m = np.eye(4)
        if 'matrix' in n: m = np.array(n['matrix']).reshape(4, 4).T
        else:
            m[:3, :3] = quat_matrix(n.get('rotation', [0, 0, 0, 1])) * np.array(n.get('scale', [1, 1, 1]))
            m[:3, 3] = n.get('translation', [0, 0, 0])
        worlds[i] = world(parent[i]) @ m if i in parent else m
        return worlds[i]

    return [world(i) for i in range(len(nodes))]
