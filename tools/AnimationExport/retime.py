# A reference clip played along a path through its own time: straight at its own speed from each given time to the next (backwards
# where a time is earlier than the one before), sampled at its key rate. docs/animations.md "Making them".
# python retime.py <clip.glb> <out.glb> <seconds> <seconds> [<seconds> ...]
import sys, numpy as np
from glbclip import load, read, save
from loop import slerp


def times(path, rate):
    """The source times to sample, one per output key: each leg from one path time to the next, at the clip's own speed."""
    out = [path[0]]
    for a, b in zip(path, path[1:]):
        n = max(1, int(round(abs(b - a) * rate)))
        out += [a + (b - a) * k / n for k in range(1, n + 1)]
    return np.array(out)


def sample(t, values, at):
    """values (one row per key time t) at the times `at`: rotations slerped, everything else straight."""
    at = np.clip(at, t[0], t[-1])
    i = np.clip(np.searchsorted(t, at, side='right') - 1, 0, len(t) - 2)
    w = (at - t[i]) / (t[i + 1] - t[i])
    if values.shape[1] == 4: return slerp(values[i], values[i + 1], w)
    return values[i] * (1 - w)[:, None] + values[i + 1] * w[:, None]


def append(j, b, values):
    """A new float accessor (with its own buffer view at the end of the binary chunk) holding values; its index."""
    while len(b) % 4: b += b'\0'
    data = values.astype('<f4').tobytes()
    j['bufferViews'].append({'buffer': 0, 'byteOffset': len(b), 'byteLength': len(data)})
    b += data
    kind = {1: 'SCALAR', 3: 'VEC3', 4: 'VEC4'}[values.shape[1]]
    j['accessors'].append({'bufferView': len(j['bufferViews']) - 1, 'componentType': 5126, 'count': len(values), 'type': kind,
                           'min': values.min(0).tolist(), 'max': values.max(0).tolist()})
    return len(j['accessors']) - 1


def main(src, dst, path):
    j, b = load(src)
    samplers = j['animations'][0]['samplers']
    t = read(j, b, samplers[0]['input'])[:, 0]
    rate = (len(t) - 1) / (t[-1] - t[0])
    at = times(path, rate)
    new_t = append(j, b, (np.arange(len(at)) / rate)[:, None])
    for s in samplers:
        values = sample(read(j, b, s['input'])[:, 0], read(j, b, s['output']), at)
        s['input'], s['output'] = new_t, append(j, b, values)
    save(dst, j, b)
    print(dst, len(at), 'keys', round(float((len(at) - 1) / rate), 3), 's')


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2], [float(x) for x in sys.argv[3:]])
