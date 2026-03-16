import type { GameState } from '../types';
import { Cell } from './Cell';
import { COLS } from '../constants';

export function Board({ state }: { state: GameState }) {
  const { grid, player, ghosts, playerDir, frightenTimer } = state;

  // Flatten the 2D grid into a 1D array, then render each cell.
  // We use .map() on the outer rows, then another .map() on each row's cells —
  // this is how React renders grid data: one component per cell.
  return (
    <div className="board" style={{ gridTemplateColumns: `repeat(${COLS}, 1fr)` }}>
      {grid.map((row, r) =>
        row.map((cell, c) => {
          const isPlayer = player.row === r && player.col === c;
          const ghost    = ghosts.find(g => g.pos.row === r && g.pos.col === c);

          if (isPlayer) {
            return (
              <div key={`${r}-${c}`} className="cell">
                <div className={`pacman pacman--${playerDir.toLowerCase()}`} />
              </div>
            );
          }

          if (ghost) {
            const flashing = ghost.frightened && frightenTimer < 8;
            return (
              <div key={`${r}-${c}`} className="cell">
                <div
                  className={`ghost ${ghost.frightened ? 'ghost--scared' : ''} ${flashing ? 'ghost--flash' : ''}`}
                  style={{ '--ghost-color': ghost.frightened ? '#1e40af' : ghost.color } as React.CSSProperties}
                />
              </div>
            );
          }

          return <Cell key={`${r}-${c}`} type={cell} />;
        })
      )}
    </div>
  );
}
