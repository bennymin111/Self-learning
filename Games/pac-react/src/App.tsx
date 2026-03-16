import { useCallback, useEffect, useReducer } from 'react';
import { createInitialState, gameReducer } from './gameReducer';
import { useGameLoop } from './hooks/useGameLoop';
import { useKeyboard } from './hooks/useKeyboard';
import { Board }       from './components/Board';
import { HUD }         from './components/HUD';
import type { Direction } from './types';

export default function App() {
  const [state, dispatch] = useReducer(
    gameReducer,
    undefined,
    () => createInitialState(),
  );

  const tick        = useCallback(() => dispatch({ type: 'TICK' }), []);
  const setDir      = useCallback((dir: Direction) => dispatch({ type: 'SET_DIR', dir }), []);
  const togglePause = useCallback(() => {
    if (state.status === 'playing') dispatch({ type: 'PAUSE' });
    if (state.status === 'paused')  dispatch({ type: 'RESUME' });
  }, [state.status]);

  useGameLoop(state.status, tick);
  useKeyboard(setDir, togglePause);

  // After losing a life, show the overlay briefly then resume automatically
  useEffect(() => {
    if (state.status !== 'dead') return;
    const id = setTimeout(() => dispatch({ type: 'RESUME' }), 1400);
    return () => clearTimeout(id);
  }, [state.status]);

  return (
    <div className="app">
      <HUD
        state={state}
        onStart={() => dispatch({ type: 'START' })}
        onPause={() => dispatch({ type: 'PAUSE' })}
        onResume={() => dispatch({ type: 'RESUME' })}
      />
      <Board state={state} />

      {/* Mobile d-pad */}
      <div className="dpad">
        <button className="dpad-btn dpad-up"    onClick={() => setDir('UP')}>▲</button>
        <button className="dpad-btn dpad-left"  onClick={() => setDir('LEFT')}>◀</button>
        <button className="dpad-btn dpad-right" onClick={() => setDir('RIGHT')}>▶</button>
        <button className="dpad-btn dpad-down"  onClick={() => setDir('DOWN')}>▼</button>
      </div>
    </div>
  );
}
