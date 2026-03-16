import type { GameState } from '../types';
import { LIVES } from '../constants';

interface Props {
  state:    GameState;
  onStart:  () => void;
  onPause:  () => void;
  onResume: () => void;
}

export function HUD({ state, onStart, onPause, onResume }: Props) {
  const { score, highScore, lives, status } = state;

  return (
    <div className="hud">
      <div className="hud-scores">
        <div className="score-block">
          <span className="score-label">SCORE</span>
          <span className="score-value">{String(score).padStart(6, '0')}</span>
        </div>
        <div className="score-block">
          <span className="score-label">BEST</span>
          <span className="score-value">{String(highScore).padStart(6, '0')}</span>
        </div>
      </div>

      <div className="hud-lives">
        {Array.from({ length: LIVES }).map((_, i) => (
          <div key={i} className={`life ${i < lives ? 'life--on' : 'life--off'}`} />
        ))}
      </div>

      {status === 'idle' && (
        <div className="overlay">
          <h1 className="game-title">PAC-REACT</h1>
          <p className="hint">Arrow keys or WASD to move</p>
          <button className="btn" onClick={onStart}>START GAME</button>
        </div>
      )}

      {status === 'paused' && (
        <div className="overlay">
          <p className="overlay-msg">PAUSED</p>
          <button className="btn" onClick={onResume}>RESUME</button>
        </div>
      )}

      {status === 'dead' && (
        <div className="overlay overlay--brief">
          <p className="overlay-msg">💀  LIFE LOST</p>
        </div>
      )}

      {status === 'won' && (
        <div className="overlay">
          <p className="overlay-msg overlay--win">YOU WIN! 🎉</p>
          <p className="hint">Score: {score}</p>
          <button className="btn" onClick={onStart}>PLAY AGAIN</button>
        </div>
      )}

      {status === 'gameover' && (
        <div className="overlay">
          <p className="overlay-msg overlay--lose">GAME OVER</p>
          <p className="hint">Score: {score}</p>
          <button className="btn" onClick={onStart}>TRY AGAIN</button>
        </div>
      )}

      {status === 'playing' && (
        <div className="hud-controls">
          <button className="btn btn--sm" onClick={onPause}>PAUSE</button>
        </div>
      )}
    </div>
  );
}
