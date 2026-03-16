import { useEffect } from 'react';
import type { GameStatus } from '../types';
import { TICK_MS } from '../constants';

export function useGameLoop(status: GameStatus, onTick: () => void) {
  useEffect(() => {
    if (status !== 'playing') return;
    const id = setInterval(onTick, TICK_MS);
    return () => clearInterval(id);
  }, [status, onTick]);
}
