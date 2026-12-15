# A reference clip cut at frame END (its frames after it dropped) and made to loop: its last BLEND frames blended into its first ones
# (smoothstep weights, rotations slerped, translations straight), so it ends on its first frame. docs/animations.md "Making them".
# python loop.py <clip.glb> <out.glb> <end frame> <blend frames>
import sys, numpy as np
from glbclip import load, read, write_over, save


def slerp(p, q, w):
    q = np.where(((p * q).sum(-1) < 0)[:, None], -q, q)
    th = np.arccos(np.clip((p * q).sum(-1), -1, 1))
    s = np.sin(th)
    small = s < 1e-6
    wa = np.where(small, 1 - w, np.sin((1 - w) * th) / np.where(small, 1, s))
    wb = np.where(small, w, np.sin(w * th) / np.where(small, 1, s))
    r = wa[:, None] * p + wb[:, None] * q
    return r / np.linalg.norm(r, axis=1, keepdims=True)


def looped(values, end, blend):
    """values[0..end] with the frames from end - blend blended into the first ones; end - blend + 1 frames."""
    k = np.arange(end - blend + 1)
    w = np.clip(k / blend, 0, 1)
    w = w * w * (3 - 2 * w)
    tail, head = values[np.minimum(k + end - blend, end)], values[k]  # past the blend the weight is 1: only the head counts
    return slerp(tail, head, w) if values.shape[1] == 4 else tail * (1 - w)[:, None] + head * w[:, None]


def main(src, dst, end, blend):
    j, b = load(src)
    done = set()
    for s in j['animations'][0]['samplers']:
        if s['input'] not in done:
            write_over(j, b, s['input'], read(j, b, s['input'])[:end - blend + 1])
            done.add(s['input'])
        write_over(j, b, s['output'], looped(read(j, b, s['output']), end, blend))
    save(dst, j, b)


if __name__ == '__main__':
    main(sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4]))
