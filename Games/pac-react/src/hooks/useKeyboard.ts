import { useEffect } from 'react';
import type { Direction } from '../types';

const KEY_MAP: Record<string, Direction> = {
  ArrowUp: 'UP',   w: 'UP',   W: 'UP',
  ArrowDown: 'DOWN', s: 'DOWN', S: 'DOWN',
  ArrowLeft: 'LEFT', a: 'LEFT', A: 'LEFT',
  ArrowRight: 'RIGHT', d: 'RIGHT', D: 'RIGHT',
};

export function useKeyboard(
  onDirection: (dir: Direction) => void,
  onTogglePause: () => void,
) {
  useEffect(() => {
    function handle(e: KeyboardEvent) {
      const dir = KEY_MAP[e.key];
      if (dir) { e.preventDefault(); onDirection(dir); return; }
      if (e.key === 'p' || e.key === 'P' || e.key === 'Escape') onTogglePause();
    }
    window.addEventListener('keydown', handle);
    return () => window.removeEventListener('keydown', handle);
  }, [onDirection, onTogglePause]);
}
