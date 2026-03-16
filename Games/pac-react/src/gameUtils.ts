import _ from 'lodash';
import type { CellType, Direction, Ghost, Position } from './types';
import { COLS, MAP_ROWS, ROWS } from './constants';

export const ALL_DIRS: Direction[] = ['UP', 'DOWN', 'LEFT', 'RIGHT'];

export const DELTA: Record<Direction, Position> = {
  UP:    { row: -1, col:  0 },
  DOWN:  { row:  1, col:  0 },
  LEFT:  { row:  0, col: -1 },
  RIGHT: { row:  0, col:  1 },
};

const OPPOSITE: Record<Direction, Direction> = {
  UP: 'DOWN', DOWN: 'UP', LEFT: 'RIGHT', RIGHT: 'LEFT',
};

// Parse the string map into a 2D CellType array using .map()
export function buildGrid(): CellType[][] {
  return MAP_ROWS.map(rowStr =>
    rowStr.split('').map((ch): CellType => {
      if (ch === '#') return 'wall';
      if (ch === 'o') return 'power';
      if (ch === '.') return 'dot';
      return 'empty';
    })
  );
}

// Flatten the 2D grid with lodash and count remaining dots
export function countDots(grid: CellType[][]): number {
  return _.flatten(grid).filter(c => c === 'dot' || c === 'power').length;
}

export function step(pos: Position, dir: Direction): Position {
  const d = DELTA[dir];
  return { row: pos.row + d.row, col: pos.col + d.col };
}

export function inBounds(pos: Position): boolean {
  return pos.row >= 0 && pos.row < ROWS && pos.col >= 0 && pos.col < COLS;
}

export function isWalkable(grid: CellType[][], pos: Position): boolean {
  return inBounds(pos) && grid[pos.row][pos.col] !== 'wall';
}

export function samePos(a: Position, b: Position): boolean {
  return a.row === b.row && a.col === b.col;
}

// Ghost AI: prefer to keep going straight, pick randomly from valid turns.
// Uses _.sample() to choose a random valid direction.
export function chooseGhostDir(ghost: Ghost, grid: CellType[][]): Direction {
  const back = OPPOSITE[ghost.dir];

  const valid = ALL_DIRS.filter(dir => {
    if (dir === back) return false;
    return isWalkable(grid, step(ghost.pos, dir));
  });

  if (valid.length === 0) return back; // dead end — reverse

  // Keep going straight when possible (60 % of the time) for smoother movement
  if (valid.includes(ghost.dir) && Math.random() < 0.6) return ghost.dir;

  // _.sample picks a random element from the array
  return _.sample(valid) ?? ghost.dir;
}

// Deep-clone the grid for immutable state updates using lodash cloneDeep
export function cloneGrid(grid: CellType[][]): CellType[][] {
  return _.cloneDeep(grid);
}
