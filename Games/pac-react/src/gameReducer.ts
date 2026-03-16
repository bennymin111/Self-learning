import _ from 'lodash';
import type { Direction, GameState } from './types';
import {
  GHOST_CONFIGS, GHOST_SCORE, LIVES, PLAYER_START,
  POWER_DURATION, DOT_SCORE, POWER_SCORE,
} from './constants';
import {
  ALL_DIRS, buildGrid, chooseGhostDir,
  cloneGrid, countDots, isWalkable, samePos, step,
} from './gameUtils';

export type Action =
  | { type: 'START' }
  | { type: 'TICK' }
  | { type: 'SET_DIR'; dir: Direction }
  | { type: 'PAUSE' }
  | { type: 'RESUME' };

export function createInitialState(highScore = 0): GameState {
  const grid = buildGrid();

  // Remove dots at entity start positions so they don't immediately get eaten
  const g = cloneGrid(grid);
  GHOST_CONFIGS.forEach(({ row, col }) => { g[row][col] = 'empty'; });
  g[PLAYER_START.row][PLAYER_START.col] = 'empty';

  return {
    grid:          g,
    player:        { ...PLAYER_START },
    playerDir:     'LEFT',
    nextDir:       'LEFT',
    score:         0,
    highScore,
    lives:         LIVES,
    ghosts:        GHOST_CONFIGS.map(gc => ({
      id:         gc.id,
      pos:        { row: gc.row, col: gc.col },
      dir:        _.sample(ALL_DIRS) ?? 'LEFT',
      color:      gc.color,
      frightened: false,
    })),
    status:        'idle',
    frightenTimer: 0,
    dotsLeft:      countDots(g),
  };
}

export function gameReducer(state: GameState, action: Action): GameState {
  switch (action.type) {
    case 'START':
      return { ...createInitialState(state.highScore), status: 'playing' };
    case 'PAUSE':
      return state.status === 'playing' ? { ...state, status: 'paused' } : state;
    case 'RESUME':
      return (state.status === 'paused' || state.status === 'dead')
        ? { ...state, status: 'playing' }
        : state;
    case 'SET_DIR':
      return { ...state, nextDir: action.dir };
    case 'TICK':
      return state.status === 'playing' ? tick(state) : state;
    default:
      return state;
  }
}

// ── Core tick: called every TICK_MS ms ───────────────────────────────────────

function tick(s: GameState): GameState {
  let { grid, player, playerDir, nextDir, score, lives, ghosts, frightenTimer, dotsLeft, highScore } = s;

  // ── 1. Move player (try requested direction first, fall back to current) ──
  const tryNext = step(player, nextDir);
  const dir     = isWalkable(grid, tryNext) ? nextDir : playerDir;
  const tryMove = step(player, dir);

  if (isWalkable(grid, tryMove)) {
    player    = tryMove;
    playerDir = dir;
  }

  // ── 2. Eat cell ───────────────────────────────────────────────────────────
  grid = cloneGrid(grid);
  const cell = grid[player.row][player.col];

  if (cell === 'dot') {
    grid[player.row][player.col] = 'empty';
    score += DOT_SCORE;
    dotsLeft--;
  } else if (cell === 'power') {
    grid[player.row][player.col] = 'empty';
    score += POWER_SCORE;
    dotsLeft--;
    frightenTimer = POWER_DURATION;
    ghosts = ghosts.map(g => ({ ...g, frightened: true }));
  }

  highScore = Math.max(highScore, score);

  if (dotsLeft === 0) {
    return { ...s, grid, player, playerDir, score, highScore, ghosts, dotsLeft, status: 'won' };
  }

  // ── 3. Tick frighten timer ────────────────────────────────────────────────
  if (frightenTimer > 0) {
    frightenTimer--;
    if (frightenTimer === 0) ghosts = ghosts.map(g => ({ ...g, frightened: false }));
  }

  // ── 4. Move ghosts ────────────────────────────────────────────────────────
  ghosts = ghosts.map(ghost => {
    const nextDir = chooseGhostDir(ghost, grid);
    const nextPos = step(ghost.pos, nextDir);
    return isWalkable(grid, nextPos)
      ? { ...ghost, pos: nextPos, dir: nextDir }
      : ghost;
  });

  // ── 5. Collision check ────────────────────────────────────────────────────
  let lostLife = false;

  ghosts = ghosts.map(ghost => {
    if (!samePos(ghost.pos, player)) return ghost;

    if (ghost.frightened) {
      score += GHOST_SCORE;
      highScore = Math.max(highScore, score);
      // Respawn ghost at its home position
      const home = GHOST_CONFIGS[ghost.id];
      return { ...ghost, pos: { row: home.row, col: home.col }, frightened: false };
    }

    lostLife = true;
    return ghost;
  });

  if (lostLife) {
    lives--;
    if (lives <= 0) return { ...s, grid, score, highScore, lives: 0, ghosts, status: 'gameover' };

    // Reset positions for next life
    return {
      ...s,
      grid, score, highScore,
      lives,
      player:        { ...PLAYER_START },
      playerDir:     'LEFT',
      nextDir:       'LEFT',
      ghosts:        GHOST_CONFIGS.map((gc, i) => ({
        ...ghosts[i],
        pos:        { row: gc.row, col: gc.col },
        frightened: false,
        dir:        'LEFT' as const,
      })),
      frightenTimer: 0,
      dotsLeft,
      status:        'dead',
    };
  }

  return { ...s, grid, player, playerDir, nextDir, score, highScore, lives, ghosts, frightenTimer, dotsLeft };
}
